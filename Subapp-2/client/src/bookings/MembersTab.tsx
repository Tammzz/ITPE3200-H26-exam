import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { ApiError } from '../api/client'
import type { BookingMember, BookingMembersResponse } from '../api/types'
import { emailError } from '../auth/accountMessages'
import { inviteStudent } from '../invitations/invitationService'
import StudentSearchField from '../invitations/StudentSearchField'
import Banner from '../shared/Banner'
import Toast from '../shared/Toast'
import type { TabFailure } from './bookingTab'
import { getMembers } from './bookingService'

interface MemberRow {
  name: string
  role: string
  status: string
}

// Subapp 1's texts for Invite students on the Members tab (BookingsController.InviteStudent).
const inviteMessages = {
  emailMissing: 'Enter the student’s email address.',
  alreadyIn: 'This student is already in this booking.',
  notStudent: 'No student uses this email.',
  full: 'The room is full.',
  ended: 'This booking has ended, so you can’t invite anyone.',
  sent: 'Invitation sent',
}

// "SA" for Sara Adams: the first letters of the first and last names, as Subapp 1 shows them.
function initials(name: string): string {
  const parts = name.split(' ').filter(Boolean)
  return parts.length === 0 ? '' : `${parts[0][0]}${parts.length > 1 ? parts[parts.length - 1][0] : ''}`.toUpperCase()
}

// The student's own row says so: "Organiser · You" for the organiser, just "You" for a member (as in Figma).
const memberRole = (member: BookingMember) =>
  !member.isYou ? member.role : member.role === 'Member' ? 'You' : `${member.role} · You`

/* The Members tab (Figma Join a room / members, organiser-members, -invite-error and -invite-sent), as Subapp 1's:
   the seats reserved, the joined members with the organiser first, then the invitations that still hold a seat,
   Invite students for the organiser while canInvite is true, and the back button.
   Checked-out members, expired invitations and deleted accounts aren't listed: the API leaves them out.
   - Invite: an empty or badly formed email is refused here first. An invitation shows the tab from the answer with
     "Invitation sent" and the new Pending row, and the field is emptied for the next student. A refused one keeps
     the email with Subapp 1's message under it. Focus stays in the field either way.
   - A booking that ended while the tab was open gets Subapp 1's banner, which takes focus, and the tab is read
     again without Invite students. */
export default function MembersTab({ bookingId, back, onFailure }:
  { bookingId: number; back: { label: string; to: string }; onFailure: (failure: TabFailure) => void }) {
  const [members, setMembers] = useState<BookingMembersResponse | null>(null)
  const [email, setEmail] = useState('')
  const [inviteError, setInviteError] = useState<string | null>(null)
  const [sentCount, setSentCount] = useState(0) // Each invitation shows the toast afresh, so it is announced again
  const [toastShown, setToastShown] = useState(false)
  const [ended, setEnded] = useState(false)
  const [inviting, setInviting] = useState(false)
  const emailRef = useRef<HTMLInputElement>(null)
  const bannerRef = useRef<HTMLDivElement>(null)

  // A failure shows the page for it in place of the whole booking page, as Subapp 1 has no designed error here.
  useEffect(() => {
    getMembers(bookingId).then(setMembers).catch(error => onFailure({ error, mayHaveSaved: false }))
  }, [bookingId, onFailure])

  useEffect(() => {
    if (ended) bannerRef.current?.focus()
  }, [ended])

  if (!members) return null

  function refuse(message: string) {
    setInviteError(message)
    emailRef.current?.focus()
  }

  async function invite(event: FormEvent) {
    event.preventDefault()
    if (inviting) return
    const trimmed = email.trim()
    if (trimmed === '') return refuse(inviteMessages.emailMissing)
    const formatError = emailError(trimmed)
    if (formatError) return refuse(formatError)

    setInviting(true)
    try {
      setMembers(await inviteStudent(bookingId, trimmed))
      setEmail('')
      setInviteError(null)
      setSentCount(count => count + 1)
      setToastShown(true)
      emailRef.current?.focus()
    } catch (error) {
      if (!(error instanceof ApiError) || error.status === 0 || error.status >= 500) {
        onFailure({ error, mayHaveSaved: true })
      } else if (error.result === 'BookingClosed') {
        setInviteError(null)
        setEnded(true)
        await getMembers(bookingId).then(setMembers).catch(loadError => onFailure({ error: loadError, mayHaveSaved: false }))
      } else if (error.result === 'AlreadyMember' || error.result === 'AlreadyInvited') {
        refuse(inviteMessages.alreadyIn)
      } else if (error.result === 'StudentNotFound') {
        refuse(error.fieldErrors.email ?? inviteMessages.notStudent)
      } else if (error.result === 'Full') {
        refuse(inviteMessages.full)
      } else if (error.status === 400) {
        refuse(error.fieldErrors.email ?? inviteMessages.emailMissing)
      } else if (error.status !== 401) {
        onFailure({ error, mayHaveSaved: false })
      }
    } finally {
      setInviting(false)
    }
  }

  return (
    <>
      {toastShown && <Toast key={sentCount} message={inviteMessages.sent} onDismiss={() => setToastShown(false)} />}
      {ended && <div ref={bannerRef} tabIndex={-1}><Banner type="error" message={inviteMessages.ended} /></div>}
      <section className="booking-section booking-seats-section" aria-labelledby="members-heading">
        <h2 id="members-heading" className="booking-section-title">Members</h2>
        <p className="booking-seats">{members.seatsReserved} of {members.capacity} seats reserved</p>
      </section>
      <MemberList title="Joined" headingId="joined-heading"
        rows={members.members.map(member => ({ name: member.name, role: memberRole(member), status: 'Joined' }))} />
      {members.invited.length > 0 && (
        <MemberList title="Invitations" headingId="invitations-heading"
          rows={members.invited.map(invitee => ({ name: invitee.name, role: 'Seat reserved', status: 'Pending' }))} />
      )}
      {members.canInvite && (
        <section className="booking-section" aria-labelledby="invite-students-heading">
          <h2 id="invite-students-heading" className="booking-section-title">Invite students</h2>
          <p className="booking-form-hint" id="invite-students-hint">Invited students hold a seat until they answer.</p>
          <form className="invite-add" onSubmit={invite} noValidate>
            <StudentSearchField id="invite-email" value={email} onChange={setEmail} error={inviteError}
              hintId="invite-students-hint" scope={{ bookingId }} inputRef={emailRef} />
            <button type="submit" className="btn btn-secondary">Add</button>
          </form>
        </section>
      )}
      <Link className="btn btn-secondary w-full" to={back.to}>{back.label}</Link>
    </>
  )
}

/* One group on the Members tab, as Subapp 1's _MemberList: a heading, then one row per person between dividers, with
   the initials avatar (hidden from screen readers, which read the name), the name over the role, and the status. */
function MemberList({ title, headingId, rows }: { title: string; headingId: string; rows: MemberRow[] }) {
  return (
    <section className="booking-section" aria-labelledby={headingId}>
      <h2 id={headingId} className="booking-section-title">{title}</h2>
      <ul className="member-list" role="list">
        {rows.map((member, i) => (
          <li className="member" key={`${member.name}-${i}`}>
            <span className="member-avatar" aria-hidden="true">{initials(member.name)}</span>
            <span className="member-person">
              <span>{member.name}</span>
              <span className="member-role">{member.role}</span>
            </span>
            <span className="member-status">{member.status}</span>
          </li>
        ))}
      </ul>
    </section>
  )
}
