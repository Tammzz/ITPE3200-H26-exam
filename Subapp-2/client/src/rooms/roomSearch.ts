import type { LocationOptionsResponse, RoomOptionsResponse } from '../api/types'
import { resolveTime } from '../bookings/bookingTime'

/* The Book a room search as it lives in the address (Subapp 1's RoomSearchInput and RoomSearchBuilder), so every
   state has its own address and Back works. The pages read it with readSearch and build links with searchHref.
   - date, start, end: the campus date and times. Missing or unusable values get the defaults.
   - campus, building, floor, minSeats, equipment: the filters. Values that can't match are dropped.
   - vacantOnly, page, month: the desktop columns and calendar.
   - roomId: the selected room on desktop. bookingId: Change room on Edit booking.
   - draftReturn: "selection" while the booking form's draft waits for a new room or time. */

export const roomsPerPage = 5 // Desktop shows this many room columns per page, as Subapp 1 does

export interface RoomSearch {
  date: string
  start: string
  end: string
  campus: string | null
  building: string | null
  floor: number | null
  minSeats: number | null
  equipment: string[]
  vacantOnly: boolean
  roomId: number | null
  bookingId: number | null
  draftReturn: string | null
  month: string | null
  page: number
}

const number = (value: string | null) => (value !== null && /^\d+$/.test(value) ? Number(value) : null)
const text = (value: string | null) => (value?.trim() ? value.trim() : null)

/* The search from the address, cleaned up as Subapp 1 does: default date and times, filters checked against the
   lists, and the calendar month only kept while it differs from the chosen date's month. */
export function readSearch(params: URLSearchParams, options: RoomOptionsResponse, locations: LocationOptionsResponse): RoomSearch {
  const time = resolveTime(options, params.get('date'), params.get('start'), params.get('end'))
  return {
    ...time,
    ...readRoomFilters(params, options, locations),
    vacantOnly: params.get('vacantOnly') === 'true',
    roomId: number(params.get('roomId')),
    bookingId: number(params.get('bookingId')),
    draftReturn: params.get('draftReturn'),
    month: readMonth(params, options.today, time.date),
    page: Math.max(number(params.get('page')) ?? 1, 1),
  }
}

/* The room filters from the address, checked against the lists. Join a room uses the same rules.
   A building belongs to its campus and a floor to its building, so a value that doesn't fit is dropped with
   everything below it. */
export function readRoomFilters(params: URLSearchParams, options: RoomOptionsResponse, locations: LocationOptionsResponse) {
  let campus = text(params.get('campus'))
  const campusOption = locations.campuses.find(option => option.name === campus)
  if (!campusOption) campus = null
  let building = text(params.get('building'))
  const buildingOption = campusOption?.buildings.find(option => option.name === building)
  if (!buildingOption) building = null
  let floor = number(params.get('floor'))
  if (floor === null || !buildingOption?.floors.includes(floor)) floor = null

  const minSeats = number(params.get('minSeats'))
  const chosen = params.getAll('equipment')
  return {
    campus,
    building,
    floor,
    minSeats: minSeats !== null && options.minimumSeats.includes(minSeats) ? minSeats : null,
    equipment: options.equipment.filter(item => chosen.includes(item)), // In the fixed order of the filter list
  }
}

// The calendar month, only kept while it is this month or later and differs from the chosen date's month.
export function readMonth(params: URLSearchParams, today: string, date: string): string | null {
  const month = params.get('month')
  const monthOk = month !== null && /^\d{4}-\d{2}$/.test(month) && month >= today.slice(0, 7)
  return monthOk && month !== date.slice(0, 7) ? month : null
}

// The search as address fields, in a fixed order. Defaults and empty values are left out.
export function searchParams(search: Partial<RoomSearch>): URLSearchParams {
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
  add('vacantOnly', search.vacantOnly ? 'true' : null)
  add('roomId', search.roomId)
  add('bookingId', search.bookingId)
  add('draftReturn', search.draftReturn)
  add('month', search.month)
  add('page', search.page && search.page > 1 ? search.page : null)
  return params
}

export function searchHref(path: string, search: Partial<RoomSearch>): string {
  const query = searchParams(search).toString()
  return query ? `${path}?${query}` : path
}

// The search without its filters, for Clear filters. The page goes back to the first.
export function withoutFilters(search: RoomSearch): RoomSearch {
  return { ...search, campus: null, building: null, floor: null, minSeats: null, equipment: [], page: 1 }
}

// "Filters (n)": one each for campus, building, floor and minimum seats, and one per equipment item.
export function activeFilterCount(search: RoomSearch): number {
  return [search.campus, search.building, search.floor, search.minSeats].filter(value => value !== null).length
    + search.equipment.length
}

// One desktop page of room columns. A page past the end becomes the last page.
export function pageOf<T>(items: T[], page: number) {
  const pageCount = Math.max(1, Math.ceil(items.length / roomsPerPage))
  const current = Math.min(Math.max(page, 1), pageCount)
  return { items: items.slice((current - 1) * roomsPerPage, current * roomsPerPage), page: current, pageCount }
}

// The line under the selection on Book a room and the room page, only while a booking is edited.
export function reserveNote(bookingId: number | null): string | null {
  return bookingId === null ? null : 'Your current booking stays reserved until changes are saved.'
}
