import type { FieldErrors } from '../api/client'
import type { BookingVisibility, CheckedInvitee } from '../api/types'

// The booking form's values and its draft between the steps (BookingDraftContext keeps it).

export interface BookingFormValues {
  roomId: number
  title: string
  description: string
  date: string
  start: string
  end: string
  visibility: BookingVisibility
  activityProgramme: string
  courseCode: string
  // Invite students, on Add booking details only: the students added so far, and the email typed but not added yet.
  invitees: CheckedInvitee[]
  inviteeEmail: string
}

export interface BookingDraft {
  bookingId: number | null // The booking being edited, or null for a new booking
  values: BookingFormValues
  // After a refused Confirm booking: the messages to show on Add booking details.
  refusal?: { fieldErrors: FieldErrors; banner: string | null; timeRefused: boolean }
}

/* The draft for this page, or null: a new booking's draft on Book a room without bookingId and on Add booking
   details, or the edited booking's own draft. So one never opens as the other. */
/* The API's messages for the invited students, as the form shows them: one beside each refused student
   ("invitees[1]"), and one under the email field ("inviteeEmail") for the typed email or a group too big for the room
   ("invitees"). typedIndex is the place of the typed email in the list that was sent, if it was sent. */
export function inviteeErrors(fieldErrors: FieldErrors, typedIndex: number | null): FieldErrors {
  const errors: FieldErrors = {}
  for (const [field, message] of Object.entries(fieldErrors)) {
    if (field === 'invitees' || field === `invitees[${typedIndex}]`) errors.inviteeEmail ??= message
    else if (field.startsWith('invitees[')) errors[field] = message
  }
  return errors
}

// The other fields' messages, without the invited students'.
export function withoutInviteeErrors(fieldErrors: FieldErrors): FieldErrors {
  return Object.fromEntries(Object.entries(fieldErrors).filter(([field]) => field !== 'inviteeEmail' && !field.startsWith('invitees')))
}

export function draftFor(draft: BookingDraft | null, bookingId: number | null): BookingDraft | null {
  return draft && draft.bookingId === bookingId ? draft : null
}
