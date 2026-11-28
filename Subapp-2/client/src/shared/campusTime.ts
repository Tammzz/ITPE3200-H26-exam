/* Campus time. The API sends every time in UTC, ending in Z. The pages show it in the campus time zone,
   whatever zone the browser is in, in Subapp 1's formats: "Thu, 1 Oct 2026" and "14:00–16:00".
   Forms send campus dates and times as they are, and the API converts them to UTC. */

export const campusTimeZone = 'Europe/Oslo'

/* en-US gives the short English names Subapp 1 uses ("Thu", "Oct"). en-GB was not used because it shortens
   September to "Sept", as Subapp 1's BookingDisplay notes. The parts are put together here, so the order
   and commas match Subapp 1 whatever the locale would do. */
const dateParts = new Intl.DateTimeFormat('en-US', {
  timeZone: campusTimeZone,
  weekday: 'short',
  day: 'numeric',
  month: 'short',
  year: 'numeric',
})

const timeFormat = new Intl.DateTimeFormat('en-GB', {
  timeZone: campusTimeZone,
  hour: '2-digit',
  minute: '2-digit',
  hourCycle: 'h23',
})

// The campus date and time of day of a moment, as numbers, for the date and time values below.
const numericParts = new Intl.DateTimeFormat('en-GB', {
  timeZone: campusTimeZone,
  year: 'numeric',
  month: '2-digit',
  day: '2-digit',
  hour: '2-digit',
  minute: '2-digit',
  hourCycle: 'h23',
})

function partsOf(format: Intl.DateTimeFormat, date: Date) {
  return Object.fromEntries(format.formatToParts(date).map(part => [part.type, part.value]))
}

// "Thu, 1 Oct 2026": the campus date of a UTC time.
export function dateText(utc: string): string {
  const parts = partsOf(dateParts, new Date(utc))
  return `${parts.weekday}, ${parts.day} ${parts.month} ${parts.year}`
}

// "Thu, 1 Oct": the ticket's short date, without the year.
export function shortDateText(utc: string): string {
  const parts = partsOf(dateParts, new Date(utc))
  return `${parts.weekday}, ${parts.day} ${parts.month}`
}

const dayHeadingParts = new Intl.DateTimeFormat('en-US', {
  timeZone: campusTimeZone,
  weekday: 'long',
  day: 'numeric',
  month: 'long',
})

// "Thursday, 1 October": the chat's day heading, the campus day of a UTC time, as Subapp 1's ChatBuilder writes it.
export function dayHeadingText(utc: string): string {
  const parts = partsOf(dayHeadingParts, new Date(utc))
  return `${parts.weekday}, ${parts.day} ${parts.month}`
}

// "14:00": the campus time of day of a UTC time.
export function timeText(utc: string): string {
  return timeFormat.format(new Date(utc))
}

// "14:00–16:00", with an en dash and no spaces.
export function timeRangeText(startUtc: string, endUtc: string): string {
  return `${timeText(startUtc)}–${timeText(endUtc)}`
}

/* A campus date and time of day ("2026-11-23" and "14:00") of a UTC time, as the forms and the address write them.
   Edit booking starts from these, and the timeline places each block with them. */
export function campusValues(utc: string | Date): { date: string; time: string; minutes: number } {
  const parts = partsOf(numericParts, typeof utc === 'string' ? new Date(utc) : utc)
  const hour = parts.hour === '24' ? '00' : parts.hour
  return {
    date: `${parts.year}-${parts.month}-${parts.day}`,
    time: `${hour}:${parts.minute}`,
    minutes: Number(hour) * 60 + Number(parts.minute),
  }
}

// The campus date and time now, by the browser's clock. The time rules on the forms compare with it.
export function campusNow() {
  return campusValues(new Date())
}

/* A campus date value ("2026-11-23") as Subapp 1 shows it, "Mon, 23 Nov 2026". Noon UTC is the same calendar day
   in campus time all year, so the date doesn't move. */
export function dateValueText(date: string): string {
  return dateText(`${date}T12:00:00Z`)
}

// The same date value as the ticket shows it, "Mon, 23 Nov".
export function shortDateValueText(date: string): string {
  return shortDateText(`${date}T12:00:00Z`)
}

// A date value some days later (or earlier with a negative number). Worked out in UTC, which has no clock changes.
export function addDays(date: string, days: number): string {
  const day = new Date(`${date}T00:00:00Z`)
  day.setUTCDate(day.getUTCDate() + days)
  return day.toISOString().slice(0, 10)
}

// A time value ("14:30") as minutes after midnight, or null when it isn't one.
export function minutesOf(time: string | null | undefined): number | null {
  const match = /^(\d{2}):(\d{2})$/.exec(time ?? '')
  return match ? Number(match[1]) * 60 + Number(match[2]) : null
}

// "14:00–16:00" for two time values, as the booking form's summary shows them.
export function timeValuesText(start: string, end: string): string {
  return `${start}–${end}`
}

/* How long a booking lasts, as the receipt says it: "30 minutes", "2 hours" or "1 hour 30 minutes".
   Bookings use 30-minute steps, so only whole and half hours occur. */
export function durationText(start: string, end: string): string {
  const minutes = (minutesOf(end) ?? 0) - (minutesOf(start) ?? 0)
  const hours = Math.floor(minutes / 60)
  if (hours === 0) return '30 minutes'
  return `${hours} ${hours === 1 ? 'hour' : 'hours'}${minutes % 60 === 0 ? '' : ' 30 minutes'}`
}
