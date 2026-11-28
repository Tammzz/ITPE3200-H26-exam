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

// "Thu, 1 Oct 2026": the campus date of a UTC time.
export function dateText(utc: string): string {
  const parts = Object.fromEntries(dateParts.formatToParts(new Date(utc)).map(part => [part.type, part.value]))
  return `${parts.weekday}, ${parts.day} ${parts.month} ${parts.year}`
}

// "14:00": the campus time of day of a UTC time.
export function timeText(utc: string): string {
  return timeFormat.format(new Date(utc))
}

// "14:00–16:00", with an en dash and no spaces.
export function timeRangeText(startUtc: string, endUtc: string): string {
  return `${timeText(startUtc)}–${timeText(endUtc)}`
}
