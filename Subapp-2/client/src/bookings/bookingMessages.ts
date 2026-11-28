import type { FieldErrors } from '../api/client'
import type { BookingFormValues } from './draft'
import { timeBanner, timeErrorsFrom, type TimeError } from './bookingTime'

/* Subapp 1's texts for the booking forms and pages (BookingsController and BookingTimeValidator). The API sends the
   result names and the field messages. The banners and refusal sentences live here, as the contract says. */
export const bookingMessages = {
  checkFields: 'Check the highlighted fields.',
  courseMismatch: 'Choose a course from the selected programme.',
  organiserBusy: "You're already in another booking at this time. Choose another time.",
  editConflict: 'Your changes were not saved because this time is unavailable; choose another time.',
  changeRefused: "We couldn't change the room or time. Check that the room is free and fits everyone, then try again.",
  roomTimeLocked: "The booking has started, so the room and time can't change. To finish early, use End booking.",
  cancelStarted: "This booking has started, so it can't be cancelled.",
  changesSaved: 'Changes saved',
  bookingCancelled: 'Booking cancelled',
}

/* The form rules the client can check before sending, with Subapp 1's messages: the title and description lengths
   and a course from another programme. The date and times have their own rules (bookingTime). The API checks
   everything again. */
export function textErrors(values: BookingFormValues, courseCodes: string[]): FieldErrors {
  const errors: FieldErrors = {}
  if (values.title.trim() === '') errors.title = 'Enter a booking title.'
  else if (values.title.length > 80) errors.title = 'Use 80 characters or fewer.'
  if (values.description.length > 300) errors.description = 'Use 300 characters or fewer.'
  if (values.courseCode && !courseCodes.includes(values.courseCode)) errors.courseCode = bookingMessages.courseMismatch
  return errors
}

/* The form's one banner, as Subapp 1's Validate chooses it. A missing title with no other problem, or together with
   missing times, has its own sentence. Edit booking adds one for a missing title with an end before the start.
   Any other text problem gives the general sentence, and the date and times otherwise give theirs. */
export function formBanner(title: string, fieldErrors: FieldErrors, editing: boolean, timeErrors?: TimeError[]): string | null {
  const times = timeErrors ?? timeErrorsFrom(fieldErrors)
  const missingTitle = title.trim() === ''
  const otherErrors = ['description', 'visibility', 'activityProgramme', 'courseCode'].some(field => fieldErrors[field])
  if (missingTitle && times.length === 0 && !otherErrors) return 'Enter a booking title.'
  if (missingTitle && times.length > 0 && times.every(error => error.rule === 'Missing') && !otherErrors) {
    return 'Enter a title and select a date, start time and end time.'
  }
  if (editing && missingTitle && times.length > 0 && times.every(error => error.rule === 'EndNotAfterStart') && !otherErrors) {
    return 'Enter a booking title and choose an end time after the start time.'
  }
  if (otherErrors || fieldErrors.title) return bookingMessages.checkFields
  return timeBanner(times) ?? (Object.keys(fieldErrors).length > 0 ? bookingMessages.checkFields : null)
}
