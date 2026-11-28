import { ApiError } from '../api/client'
import { declineInvitation } from './invitationService'

/* Decline invitation, from the dialog over the preview, the Dashboard or the Invitations tab. The answer, sorted the way
   the pages handle it:
   - declined: the invitation is gone and its seat is free. The page shows "Invitation declined".
   - member: the student had already accepted, so the booking page opens.
   - expired: it had already run out. The API removed it all the same, and the page shows the expired warning.
   - gone: the booking has ended or was released, or the invitation is no longer there. The invitation preview shows
     the closed page or Page not found for it.
   - failure: no answer, or the server failed, so the decline may still have happened (Something went wrong).
   - signedOut: the session ended, and the auth context has already opened Sign in. */
export type DeclineOutcome = 'declined' | 'member' | 'expired' | 'gone' | 'signedOut' | { error: unknown; mayHaveSaved: boolean }

export async function sendDecline(bookingId: number): Promise<DeclineOutcome> {
  try {
    await declineInvitation(bookingId)
    return 'declined'
  } catch (error) {
    if (!(error instanceof ApiError) || error.status === 0 || error.status >= 500) return { error, mayHaveSaved: true }
    if (error.status === 401) return 'signedOut'
    if (error.result === 'AlreadyMember') return 'member'
    if (error.result === 'InvitationExpired') return 'expired'
    if (error.result === 'BookingClosed' || error.status === 404) return 'gone'
    return { error, mayHaveSaved: false }
  }
}
