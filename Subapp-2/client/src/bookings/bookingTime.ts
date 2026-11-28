import type { FieldErrors } from '../api/client'
import type { RoomOptionsResponse } from '../api/types'
import { addDays, campusNow, dateValueText, minutesOf } from '../shared/campusTime'
import type { FieldOption } from '../shared/Field'

/* Subapp 1's date and time rules for a booking (BookingTimeValidator and BookingTimeOptions), so the room page and
   the booking forms show the same messages before anything is sent. The API checks every rule again with the
   same texts. The time lists come from GET /api/options/rooms, so the client keeps no copy of them. */

export type TimeLists = Pick<RoomOptionsResponse, 'startTimes' | 'endTimes' | 'today' | 'defaultSelection' | 'dateOptionDays'>

export type TimeField = 'date' | 'start' | 'end'
export type TimeRule = 'Missing' | 'PastDate' | 'OutsideHours' | 'EndNotAfterStart' | 'StartPassed'
export interface TimeError {
  field: TimeField
  rule: TimeRule
  message: string
}

// The banner when the date and times are fine but the room is taken then (room page and Add booking details).
export const roomUnavailable = 'This room is unavailable for your selected time. Choose another time or room.'

export const endAfterStartMessage = (start: string) => `Choose an end time after ${start}.`

// Opening and closing follow from the lists: the first start time and the last end time.
const opening = (lists: TimeLists) => minutesOf(lists.startTimes[0])!
const closing = (lists: TimeLists) => minutesOf(lists.endTimes[lists.endTimes.length - 1])!

// A date value ("2026-11-23") the pages can work with, or null.
export function readableDate(date: string | null | undefined): string | null {
  return /^\d{4}-\d{2}-\d{2}$/.test(date ?? '') && !Number.isNaN(Date.parse(`${date}T00:00:00Z`)) ? date! : null
}

// The message for End when it isn't after Start, or null when the range is fine.
export function endAfterStartError(start: string, end: string): string | null {
  return minutesOf(end)! > minutesOf(start)! ? null : endAfterStartMessage(start)
}

// One time on its own: outside the hours has its own message, and a time off the list counts as missing.
function timeError(lists: TimeLists, field: TimeField, time: string | null, allowed: string[], missing: string): TimeError | null {
  const minutes = minutesOf(time)
  if (minutes === null) return { field, rule: 'Missing', message: missing }
  if (minutes < opening(lists) || minutes > closing(lists)) {
    return { field, rule: 'OutsideHours', message: `Choose a time between ${lists.startTimes[0]} and ${lists.endTimes[lists.endTimes.length - 1]}.` }
  }
  return allowed.includes(time!) ? null : { field, rule: 'Missing', message: missing }
}

/* Every rule, in field order. An empty list means the values can be booked as far as the date and time go.
   Whether the room is free needs the room's bookings, so the API answers that. */
export function validateTime(lists: TimeLists, date: string | null, start: string | null, end: string | null): TimeError[] {
  const errors: TimeError[] = []
  const now = campusNow()
  const day = readableDate(date)

  if (day === null) errors.push({ field: 'date', rule: 'Missing', message: 'Choose a date.' })
  else if (day < now.date) errors.push({ field: 'date', rule: 'PastDate', message: 'Choose today or a future date.' })

  let startError = timeError(lists, 'start', start, lists.startTimes, 'Choose a start time.')
  let endError = timeError(lists, 'end', end, lists.endTimes, 'Choose an end time.')

  // The range is only judged when both times are usable, so a field never gets two messages.
  if (!startError && !endError) {
    const message = endAfterStartError(start!, end!)
    if (message) endError = { field: 'end', rule: 'EndNotAfterStart', message }
  }
  // A start that has passed is only judged today.
  if (!startError && day === now.date && minutesOf(start)! <= now.minutes) {
    startError = { field: 'start', rule: 'StartPassed', message: 'Choose a start time later than now.' }
  }

  if (startError) errors.push(startError)
  if (endError) errors.push(endError)
  return errors
}

/* Edit booking: the same rules, but a rule about the past only judges a value the student changed, so a booking
   in progress can still change its title. savedDate and savedStart are the booking's saved campus date and start. */
export function validateEditTime(lists: TimeLists, date: string | null, start: string | null, end: string | null,
  savedDate: string, savedStart: string): TimeError[] {
  const dateChanged = date !== savedDate
  const startChanged = start !== savedStart
  return validateTime(lists, date, start, end).filter(error =>
    error.rule === 'PastDate' ? dateChanged : error.rule === 'StartPassed' ? dateChanged || startChanged : true)
}

// The banner for the date and time errors: one rule gives its own sentence, different rules the general one.
export function timeBanner(errors: TimeError[]): string | null {
  if (errors.length === 0) return null
  const rules = [...new Set(errors.map(error => error.rule))]
  const messages = [...new Set(errors.map(error => error.message))]
  if (rules.length > 1) return 'Check the highlighted fields.'
  if (rules[0] === 'PastDate') return 'The selected date is in the past.'
  if (rules[0] === 'EndNotAfterStart') return 'The end time must be later than the start time.'
  return messages.length === 1 ? messages[0] : 'Check the highlighted fields.'
}

export function timeFieldErrors(errors: TimeError[]): FieldErrors {
  return Object.fromEntries(errors.map(error => [error.field, error.message]))
}

/* The API's messages for the date and times, back as rules, so its field errors give the same banner as the
   client's own check. A message that isn't one of the rules (such as a clock change) counts as Missing. */
export function timeErrorsFrom(fieldErrors: FieldErrors): TimeError[] {
  const rule = (message: string): TimeRule =>
    message === 'Choose today or a future date.' ? 'PastDate'
      : message.startsWith('Choose a time between') ? 'OutsideHours'
        : message.startsWith('Choose an end time after') ? 'EndNotAfterStart'
          : message === 'Choose a start time later than now.' ? 'StartPassed'
            : 'Missing'
  return (['date', 'start', 'end'] as const)
    .filter(field => fieldErrors[field])
    .map(field => ({ field, rule: rule(fieldErrors[field]), message: fieldErrors[field] }))
}

/* The date and times a page shows for what its address holds (Subapp 1's Resolve). A missing or past date becomes
   today. Times off the lists count as missing, and both then come from the default: the first two hours on a later
   day, otherwise the API's default selection. End not after start is kept: the pages handle it themselves. */
export function resolveTime(lists: TimeLists, date: string | null, start: string | null, end: string | null) {
  const usableDate = readableDate(date) && date! >= lists.today ? date! : null
  if (start && lists.startTimes.includes(start) && end && lists.endTimes.includes(end)) {
    return { date: usableDate ?? lists.today, start, end }
  }
  if (usableDate && usableDate > lists.today) return { date: usableDate, start: lists.startTimes[0], end: lists.startTimes[4] }
  return { ...lists.defaultSelection }
}

/* The Date dropdown: today and the days after it, plus the chosen date when it lies outside them, so the dropdown
   always shows the date in use. A past date only comes back after a refused Continue, next to its message. */
export function dateOptions(lists: TimeLists, selected: string | null): FieldOption[] {
  const dates = Array.from({ length: lists.dateOptionDays }, (_, i) => addDays(lists.today, i))
  if (selected && selected > dates[dates.length - 1]) dates.push(selected)
  else if (selected && selected < lists.today) dates.unshift(selected)
  return dates.map(value => ({ value, label: dateValueText(value) }))
}

/* A Start or End dropdown. When the value sent is missing or not on the list, a blank first option shows it as
   missing, except a time outside the hours, which is kept so the field shows what its message is about. */
export function timeOptions(lists: TimeLists, times: string[], selected?: string | null): FieldOption[] {
  const options = times.map(value => ({ value, label: value }))
  if (selected === undefined) return options
  const minutes = minutesOf(selected)
  if (minutes === null || (!times.includes(selected!) && minutes >= opening(lists) && minutes <= closing(lists))) {
    return [{ value: '', label: '' }, ...options]
  }
  if (!times.includes(selected!)) {
    const kept = { value: selected!, label: selected! }
    return minutes < opening(lists) ? [kept, ...options] : [...options, kept]
  }
  return options
}

// A blank first option for a dropdown whose value is missing.
export function withBlank(options: FieldOption[]): FieldOption[] {
  return [{ value: '', label: '' }, ...options]
}
