import { apiRequest } from '../api/client'
import type {
  BookingCreatedResponse, BookingDetailsRequest, BookingListResponse, BookingMembersResponse, BookingResponse,
  NewBookingRequest,
} from '../api/types'

// Bookings (/api/bookings): My bookings, the booking page, Review and Confirm booking, Edit and Cancel booking.

// My bookings: Upcoming (soonest first) or Past (most recent first), with an optional search.
export function getBookings(tab: 'Upcoming' | 'Past' = 'Upcoming', search?: string | null) {
  const params = new URLSearchParams({ tab })
  if (search) params.append('search', search)
  return apiRequest<BookingListResponse>(`/api/bookings?${params}`)
}

// The booking page, the confirmation and the edit form's starting values.
export const getBooking = (bookingId: number) => apiRequest<BookingResponse>(`/api/bookings/${bookingId}`)

// Review booking: the same checks as Confirm booking, without saving. 204 when everything passes.
export const checkBooking = (request: NewBookingRequest) =>
  apiRequest<void>('/api/bookings/check', { method: 'POST', body: request })

// Confirm booking. The signed-in student is the organiser.
export const createBooking = (request: NewBookingRequest) =>
  apiRequest<BookingCreatedResponse>('/api/bookings', { method: 'POST', body: request })

// Save changes on Edit booking. The answer is the saved booking.
export const updateBooking = (bookingId: number, request: BookingDetailsRequest) =>
  apiRequest<BookingResponse>(`/api/bookings/${bookingId}`, { method: 'PUT', body: request })

// Cancel booking, before the start. It removes the booking with its chat, members and invitations.
export const cancelBooking = (bookingId: number) =>
  apiRequest<void>(`/api/bookings/${bookingId}`, { method: 'DELETE' })

// The Members tab: the joined members with the organiser first, the invitations that still hold a seat, and the seats.
export const getMembers = (bookingId: number) =>
  apiRequest<BookingMembersResponse>(`/api/bookings/${bookingId}/members`)
