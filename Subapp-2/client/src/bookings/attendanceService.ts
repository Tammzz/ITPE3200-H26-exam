import { apiRequest } from '../api/client'
import type { CheckInResponse, CheckOutResponse } from '../api/types'

// The attendance card's actions on the booking page. Rejoin uses joinBooking (activities/activityService).

// Check in. Success and AlreadyCheckedIn are 200.
export const checkIn = (bookingId: number) =>
  apiRequest<CheckInResponse>(`/api/bookings/${bookingId}/check-in`, { method: 'POST' })

// Check out, naming the check-in the card showed, so an old page can't close a later one.
export const checkOut = (bookingId: number, attendanceId: number) =>
  apiRequest<CheckOutResponse>(`/api/bookings/${bookingId}/check-out`, { method: 'POST', body: { attendanceId } })

// End booking: everyone still checked in is checked out and pending invitations are removed. 204 when it ended.
export const endBooking = (bookingId: number) =>
  apiRequest<void>(`/api/bookings/${bookingId}/end`, { method: 'POST' })
