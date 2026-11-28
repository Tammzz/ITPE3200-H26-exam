import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import type { BookingMember, BookingMembersResponse } from '../api/types'
import type { TabFailure } from './bookingTab'
import { getMembers } from './bookingService'

interface MemberRow {
  name: string
  role: string
  status: string
}

// "SA" for Sara Adams: the first letters of the first and last names, as Subapp 1 shows them.
function initials(name: string): string {
  const parts = name.split(' ').filter(Boolean)
  return parts.length === 0 ? '' : `${parts[0][0]}${parts.length > 1 ? parts[parts.length - 1][0] : ''}`.toUpperCase()
}

// The student's own row says so: "Organiser · You" for the organiser, just "You" for a member (as in Figma).
const memberRole = (member: BookingMember) =>
  !member.isYou ? member.role : member.role === 'Member' ? 'You' : `${member.role} · You`

/* The Members tab (Figma Join a room / members and organiser-members), as Subapp 1's: the seats reserved, the joined
   members with the organiser first, then the invitations that still hold a seat, and the back button.
   Checked-out members, expired invitations and deleted accounts aren't listed: the API leaves them out.
   //TODO: S06T02 adds Invite students under the invitations while canInvite is true. */
export default function MembersTab({ bookingId, back, onFailure }:
  { bookingId: number; back: { label: string; to: string }; onFailure: (failure: TabFailure) => void }) {
  const [members, setMembers] = useState<BookingMembersResponse | null>(null)

  // A failure shows the page for it in place of the whole booking page, as Subapp 1 has no designed error here.
  useEffect(() => {
    getMembers(bookingId).then(setMembers).catch(error => onFailure({ error, mayHaveSaved: false }))
  }, [bookingId, onFailure])

  if (!members) return null

  return (
    <>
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
