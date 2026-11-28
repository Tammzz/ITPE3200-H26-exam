import { tabHref } from '../bookings/bookingTab'
import { timeText } from '../shared/campusTime'

/* Where the invitation preview was opened from, as Subapp 1's InvitationsController.Origin: from=dashboard,
   from=activities (Join a room), or the My bookings Invitations tab for anything else. The back link, the last
   button, the header item and where Decline returns to follow it. */

export type InvitationFrom = 'dashboard' | 'activities' | null

export interface InvitationOrigin {
  from: InvitationFrom
  label: string // The back link
  button: string // The last button
  to: string // Both lead here, and Decline returns here
}

export function readInvitationFrom(value: string | null): InvitationFrom {
  return value === 'dashboard' || value === 'activities' ? value : null
}

export function invitationOrigin(from: InvitationFrom): InvitationOrigin {
  if (from === 'dashboard') return { from, label: 'Dashboard', button: 'Back to dashboard', to: '/' }
  if (from === 'activities') return { from, label: 'Join a room', button: 'Back to activities', to: '/activities' }
  return { from, label: 'My bookings', button: 'Back to My bookings', to: '/bookings?tab=invitations' }
}

// The invitation preview, with its "Decline invitation?" dialog when decline is true.
export function invitationHref(bookingId: number, from: InvitationFrom, decline = false): string {
  const params = new URLSearchParams()
  if (from) params.set('from', from)
  if (decline) params.set('decline', 'true')
  const query = params.toString()
  return `/invitations/${bookingId}${query ? `?${query}` : ''}`
}

// The booking page after an accepted invitation, keeping where the preview was opened from.
export const acceptedHref = (bookingId: number, from: InvitationFrom) => tabHref(bookingId, 'overview', from)

// Subapp 1's texts for the invitation pages (InvitationsController and InvitationDisplay).
export const invitationMessages = {
  seatReserved: 'Your seat is reserved, but you must accept before getting member access.',
  conflict: 'You have another joined booking at this time, so you can’t accept this invitation.',
  alreadyJoined: 'You have already joined this activity.',
  declined: 'Invitation declined',
  accepted: (title: string) => `You accepted the invitation to ${title}.`,
  // A deleted organiser is "the organiser" here, as in Subapp 1.
  expired: (startUtc: string, organiserName: string | null) =>
    `This invitation expired when the activity started at ${timeText(startUtc)}. Ask ${organiserName ?? 'the organiser'} if you still want to join.`,
}
