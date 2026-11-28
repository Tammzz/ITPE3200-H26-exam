import type { FieldErrors } from '../api/client'
import type { BookingVisibility } from '../api/types'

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
}

export interface BookingDraft {
  bookingId: number | null // The booking being edited, or null for a new booking
  values: BookingFormValues
  // After a refused Confirm booking: the messages to show on Add booking details.
  refusal?: { fieldErrors: FieldErrors; banner: string | null; timeRefused: boolean }
}

/* The draft for this page, or null: a new booking's draft on Book a room without bookingId and on Add booking
   details, or the edited booking's own draft. So one never opens as the other. */
export function draftFor(draft: BookingDraft | null, bookingId: number | null): BookingDraft | null {
  return draft && draft.bookingId === bookingId ? draft : null
}
