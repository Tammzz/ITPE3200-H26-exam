import { apiRequest } from '../api/client'
import type { ActivityPreviewResponse, ActivitySearchResponse, ParticipationResponse } from '../api/types'
import { activityParams, type ActivitySearch } from './activitySearch'

// Join a room (/api/activities) and joining (/api/bookings/{id}/join). Both need a token.

// The Public activities that overlap the chosen window, soonest first. The calendar month isn't sent.
export function searchActivities(search: ActivitySearch) {
  const params = activityParams({ ...search, month: null })
  return apiRequest<ActivitySearchResponse>(`/api/activities?${params}`)
}

// The activity preview before joining, with the student's own place in it.
export const getActivity = (bookingId: number) => apiRequest<ActivityPreviewResponse>(`/api/activities/${bookingId}`)

// Join activity. Joined, Rejoined and AlreadyMember are 200. Full, Conflict, AlreadyInvited and BookingClosed are 409.
export const joinBooking = (bookingId: number) =>
  apiRequest<ParticipationResponse>(`/api/bookings/${bookingId}/join`, { method: 'POST' })
