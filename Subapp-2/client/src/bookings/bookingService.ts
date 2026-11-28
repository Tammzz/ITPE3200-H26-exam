import { apiRequest } from '../api/client'
import type { BookingListResponse } from '../api/types'

// Bookings (/api/bookings). The booking pages add their calls here.

// My bookings: Upcoming (soonest first) or Past (most recent first).
export const getBookings = (tab: 'Upcoming' | 'Past' = 'Upcoming') =>
  apiRequest<BookingListResponse>(`/api/bookings?tab=${tab}`)
