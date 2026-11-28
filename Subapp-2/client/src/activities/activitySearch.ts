import type {
  ActivityOptionsResponse, ActivityPreviewResponse, LocationOptionsResponse, ProgrammeOption, RoomOptionsResponse,
} from '../api/types'
import { courseText } from '../bookings/bookingDisplay'
import { readableDate } from '../bookings/bookingTime'
import { readMonth, readRoomFilters } from '../rooms/roomSearch'
import { dateText, timeRangeText } from '../shared/campusTime'
import type { InfoRow } from '../shared/InfoList'

/* The Join a room search as it lives in the address (Subapp 1's ActivitySearchInput and ActivitySearchBuilder), so
   every search has its own address and Back works. The pages read it with readActivitySearch and build links with
   activityHref.
   - date, start, end: the campus date and times.
   - campus, building, floor, minSeats, equipment: the room filters, as on Book a room.
   - programme, course: the activity's labels.
   - month: the desktop calendar, while it shows another month than the chosen date's. */

export interface ActivitySearch {
  date: string
  start: string
  end: string
  campus: string | null
  building: string | null
  floor: number | null
  minSeats: number | null
  equipment: string[]
  programme: string | null
  course: string | null
  month: string | null
}

const text = (value: string | null) => (value?.trim() ? value.trim() : null)

/* The search from the address, made usable as Subapp 1's ApplyDefaults does:
   - Date: today when it is missing, unreadable or in the past.
   - Start: today, the half hour that's running now (from the API's default window), so a session in progress is
     still found. Another day, opening time. A start off the list gets the same default.
   - End: closing time, so the search shows everything still to come that day.
   End not after start is kept: the page shows the field message and lists nothing.
   - Programme: a known one. Course: a known one, from the chosen programme when one is chosen. */
export function readActivitySearch(params: URLSearchParams, roomOptions: RoomOptionsResponse,
  activityOptions: ActivityOptionsResponse, locations: LocationOptionsResponse): ActivitySearch {
  const today = roomOptions.today
  const asked = readableDate(params.get('date'))
  const date = asked && asked >= today ? asked : today

  const start = params.get('start')
  const end = params.get('end')
  const defaultStart = date === today ? activityOptions.defaultWindow.start : roomOptions.startTimes[0]

  const programmes = activityOptions.programmes
  const programme = programmes.find(option => option.value === text(params.get('programme')))?.value ?? null
  const courseCode = text(params.get('course'))
  const course = programmes
    .filter(option => !programme || option.value === programme)
    .flatMap(option => option.courses)
    .find(option => option.code === courseCode)?.code ?? null

  return {
    date,
    start: start && roomOptions.startTimes.includes(start) ? start : defaultStart,
    end: end && roomOptions.endTimes.includes(end) ? end : roomOptions.endTimes[roomOptions.endTimes.length - 1],
    ...readRoomFilters(params, roomOptions, locations),
    programme,
    course,
    month: readMonth(params, today, date),
  }
}

// The search as address fields, in Subapp 1's fixed order. Empty values are left out.
export function activityParams(search: Partial<ActivitySearch>): URLSearchParams {
  const params = new URLSearchParams()
  const add = (name: string, value: string | number | null | undefined) => {
    if (value !== null && value !== undefined && value !== '') params.append(name, String(value))
  }
  add('date', search.date)
  add('start', search.start)
  add('end', search.end)
  add('campus', search.campus)
  add('building', search.building)
  add('floor', search.floor)
  add('minSeats', search.minSeats)
  search.equipment?.forEach(item => add('equipment', item))
  add('programme', search.programme)
  add('course', search.course)
  add('month', search.month)
  return params
}

export function activityHref(path: string, search: Partial<ActivitySearch>): string {
  const query = activityParams(search).toString()
  return query ? `${path}?${query}` : path
}

// The search without its filters, for Clear filters.
export function withoutActivityFilters(search: ActivitySearch): ActivitySearch {
  return { ...search, campus: null, building: null, floor: null, minSeats: null, equipment: [], programme: null, course: null }
}

// "Filters (n)": one each for campus, building, floor, minimum seats, programme and course, and one per equipment item.
export function activityFilterCount(search: ActivitySearch): number {
  return [search.campus, search.building, search.floor, search.minSeats, search.programme, search.course]
    .filter(value => value !== null).length + search.equipment.length
}

// "4/8 seats reserved" on the cards: members and unexpired invitations, the organiser once, against the room's seats.
export const seatsReservedText = (reserved: number, capacity: number) => `${reserved}/${capacity} seats reserved`

// "4 seats available" on the preview, or "No seats available" when every seat is reserved.
export function seatsAvailableText(reserved: number, capacity: number): string {
  const free = Math.max(0, capacity - reserved)
  return free === 0 ? 'No seats available' : free === 1 ? '1 seat available' : `${free} seats available`
}

/* The activity card on the activity and invitation previews, as Subapp 1's ActivitySearchBuilder.PreviewRows: the room,
   the location, the date and time, the programme and course when the activity has them, and the free seats. */
export function previewRows(preview: ActivityPreviewResponse, programmes: ProgrammeOption[]): InfoRow[] {
  const rows: InfoRow[] = [
    { icon: 'room', text: `Room ${preview.roomName}` },
    { icon: 'campus-and-area', text: `${preview.campus} · ${preview.building} · Floor ${preview.floor}` },
    { icon: 'date-and-time', text: `${dateText(preview.startUtc)} · ${timeRangeText(preview.startUtc, preview.endUtc)}` },
  ]
  if (preview.activityProgramme) rows.push({ icon: 'status-information', text: preview.activityProgramme })
  if (preview.courseCode) rows.push({ icon: 'status-information', text: courseText(programmes, preview.courseCode) })
  rows.push({ icon: 'seat', text: seatsAvailableText(preview.seatsReserved, preview.capacity) })
  return rows
}
