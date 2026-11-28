import type { Ref } from 'react'
import type { FieldErrors } from '../api/client'
import type { CheckedInvitee } from '../api/types'
import StudentSearchField from '../invitations/StudentSearchField'

/* Invite students on Add booking details (Figma Book / create-form, invite-search and invite-error), as Subapp 1's
   Create view: the student email field with its suggestion menu and Add, then the students added so far, each with
   Remove. Nothing is saved here: the list goes with the booking at Confirm booking.
   - Add, and Enter in the field, check the typed email with the list (POST /api/bookings/invitees/check).
   - The status line tells screen readers what Add or Remove changed. Focus stays in the email field. */
export default function InviteStudents({ invitees, email, errors, status, emailRef, onEmailChange, onAdd, onRemove }: {
  invitees: CheckedInvitee[]
  email: string
  errors: FieldErrors
  status: string
  emailRef: Ref<HTMLInputElement>
  onEmailChange: (email: string) => void
  onAdd: () => void
  onRemove: (index: number) => void
}) {
  return (
    <section className="booking-form-section" aria-labelledby="invite-heading">
      <h2 id="invite-heading" className="booking-form-section-title">Invite students</h2>
      <p className="booking-form-hint" id="invite-hint">Invited students hold a seat until they answer.</p>
      <div className="invite-add">
        {/* The suggestion search leaves out the students already on the list. */}
        <StudentSearchField id="invitee-email" value={email} onChange={onEmailChange} error={errors.inviteeEmail}
          hintId="invite-hint" scope={{ added: invitees.map(invitee => invitee.email) }} onEnter={onAdd} inputRef={emailRef} />
        <button type="button" className="btn btn-secondary" onClick={onAdd}>Add</button>
      </div>

      {invitees.length > 0 && (
        <ul className="invitee-list" role="list" aria-label="Invited students">
          {invitees.map((invitee, i) => {
            const error = errors[`invitees[${i}]`]
            return (
              <li className="invitee" key={`${invitee.email}-${i}`}>
                <div className="invitee-person">
                  <span>{invitee.name}</span>
                  <span className="invitee-email">{invitee.email}</span>
                  {error && <span className="field-error field-validation-error" id={`invitee-${i}-error`}>{error}</span>}
                </div>
                <button type="button" className="invitee-remove" id={`invitee-${i}-remove`} onClick={() => onRemove(i)}
                  aria-describedby={error ? `invitee-${i}-error` : undefined}>
                  Remove<span className="sr-only"> {invitee.name}</span>
                </button>
              </li>
            )
          })}
        </ul>
      )}
      <p className="sr-only" role="status">{status}</p>
    </section>
  )
}
