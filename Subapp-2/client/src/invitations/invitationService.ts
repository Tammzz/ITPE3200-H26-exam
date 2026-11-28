import { apiRequest } from '../api/client'
import type {
  BookingMembersResponse, InvitationListResponse, InviteeCheckResponse, InviteeSuggestionsResponse, ParticipationResponse,
} from '../api/types'

// Invitations: Invite students on the booking form and the Members tab, the suggestions, the list, Accept and Decline.

// Add on the booking form: the list so far with the typed email last. Nothing is saved. The answer has each name.
export const checkInvitees = (roomId: number, invitees: string[]) =>
  apiRequest<InviteeCheckResponse>('/api/bookings/invitees/check', { method: 'POST', body: { roomId, invitees } })

// Invite students on the Members tab. The answer is the Members tab with the new invitation.
export const inviteStudent = (bookingId: number, email: string) =>
  apiRequest<BookingMembersResponse>(`/api/bookings/${bookingId}/invitations`, { method: 'POST', body: { email } })

/* Up to 5 students whose email starts with the typed text. The Members tab sends its booking, the booking form the
   emails already on its list. The API allows 30 a minute per account. */
export function suggestStudents(q: string, scope: { bookingId?: number; added?: string[] }, signal?: AbortSignal) {
  const params = new URLSearchParams({ q })
  if (scope.bookingId !== undefined) params.append('bookingId', String(scope.bookingId))
  for (const email of scope.added ?? []) params.append('added', email)
  return apiRequest<InviteeSuggestionsResponse>(`/api/bookings/invitees/suggestions?${params}`, { signal })
}

// The invitations the student can still answer, soonest first: the Dashboard and the My bookings Invitations tab.
export function getInvitations(search?: string | null) {
  const params = new URLSearchParams()
  if (search) params.append('search', search)
  const query = params.toString()
  return apiRequest<InvitationListResponse>(`/api/invitations${query ? `?${query}` : ''}`)
}

// Accept invitation. Accepted and AlreadyMember are 200.
export const acceptInvitation = (bookingId: number) =>
  apiRequest<ParticipationResponse>(`/api/bookings/${bookingId}/invitation/accept`, { method: 'POST' })

// Decline invitation. 204 when it was removed.
export const declineInvitation = (bookingId: number) =>
  apiRequest<void>(`/api/bookings/${bookingId}/invitation`, { method: 'DELETE' })
