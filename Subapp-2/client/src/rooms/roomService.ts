import { apiRequest } from '../api/client'
import type {
  ActivityOptionsResponse, LocationOptionsResponse, RoomOptionsResponse, RoomResponse, RoomSearchResponse,
} from '../api/types'

/* Rooms and the lists the room and booking pages offer (/api/rooms and /api/options). Guests can use all of them;
   only bookingId (Change room on Edit booking) needs a token. */

// The values a room query sends. Empty values are left out of the address.
export interface RoomQuery {
  date: string
  start?: string
  end?: string
  campus?: string | null
  building?: string | null
  floor?: number | null
  minSeats?: number | null
  equipment?: string[]
  bookingId?: number | null
}

function queryString(query: RoomQuery): string {
  const params = new URLSearchParams()
  for (const [name, value] of Object.entries(query)) {
    if (Array.isArray(value)) value.forEach(item => params.append(name, item))
    else if (value !== null && value !== undefined && value !== '') params.append(name, String(value))
  }
  return params.toString()
}

// The time lists and today's default selection. They follow campus time, so pages fetch them when they open.
export const getRoomOptions = () => apiRequest<RoomOptionsResponse>('/api/options/rooms')

export const getLocations = () => apiRequest<LocationOptionsResponse>('/api/options/locations')

export const getActivityOptions = () => apiRequest<ActivityOptionsResponse>('/api/options/activities')

// Book a room: every room that passes the filters, with the day's timeline and whether it is free then.
export const searchRooms = (query: RoomQuery) => apiRequest<RoomSearchResponse>(`/api/rooms?${queryString(query)}`)

// The room page, the booking form's room summary and the room's timeline for one day.
export const getRoom = (roomId: number, query: RoomQuery) =>
  apiRequest<RoomResponse>(`/api/rooms/${roomId}?${queryString(query)}`)

/* Continue to booking: 204 when the date and times pass the rules and the room is free, 400 with field errors,
   409 Clash when the room is taken. */
export const checkAvailability = (roomId: number, query: RoomQuery) =>
  apiRequest<void>(`/api/rooms/${roomId}/availability?${queryString(query)}`)
