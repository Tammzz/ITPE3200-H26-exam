import type { ProgrammeOption } from '../api/types'
import { durationText } from '../shared/campusTime'

// Booking texts shared by Check your booking, Room reserved and the booking page, as Subapp 1's BookingDisplay.

// The Who can join row, worded after the two choices on the form.
export const visibilityText = (visibility: string) =>
  visibility === 'Public' ? 'Public · students can find and join' : 'Private · only students you invite'

// "IT2100 · Database Systems", as the Course dropdown shows it. An unknown code is shown as it is.
export function courseText(programmes: ProgrammeOption[], code: string): string {
  const course = programmes.flatMap(programme => programme.courses).find(option => option.code === code)
  return course ? `${course.code} · ${course.name}` : code
}

// The Activity row: "Bachelor in IT · IT2100 Database Systems", the programme alone, or null without labels.
export function activityText(programmes: ProgrammeOption[], programme: string | null, code: string | null): string | null {
  if (!programme) return null
  const course = programmes.find(option => option.value === programme)?.courses.find(option => option.code === code)
  return course ? `${programme} · ${course.code} ${course.name}` : programme
}

// "14:00–16:00 (2 hours)", the receipt's time with its length.
export const receiptTimeText = (start: string, end: string) => `${start}–${end} (${durationText(start, end)})`

// The organiser's name, or "Deleted user" once they have deleted their account.
export const organiserText = (name: string | null) => name ?? 'Deleted user'
