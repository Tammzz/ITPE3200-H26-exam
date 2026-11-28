import { dateValueText } from '../shared/campusTime'

/* Where Book a room and the room page lead, as in Subapp 1's RoomsController:
   - Continue to booking opens Add booking details, or the edit form of the booking whose room is being changed,
     with the chosen room, date and times. draftReturn=selection asks the form to bring back what was typed.
   - A guest signs in first. Sign in then comes back to the same address, and its notice names the selection.
   - Cancel goes back to the form the student came from, as it was. */

export interface Selection {
  roomId: number
  date: string
  start: string
  end: string
}

export function bookingFormHref(bookingId: number | null, selection: Selection, withDraft: boolean): string {
  const params = new URLSearchParams({
    roomId: String(selection.roomId), date: selection.date, start: selection.start, end: selection.end,
  })
  if (withDraft) params.append('draftReturn', 'selection')
  return `${bookingId === null ? '/bookings/create' : `/bookings/edit/${bookingId}`}?${params}`
}

// "A-204, Thu, 1 Oct 2026 14:00–16:00", for the Sign in and registration notice.
export function selectionText(roomName: string, selection: Selection): string {
  return `${roomName}, ${dateValueText(selection.date)} ${selection.start}–${selection.end}`
}

/* The link for Continue to booking: the form for a signed-in student, Sign in for a guest. The form's address goes
   in the navigation state, where Sign in finds the page to return to (as ProtectedRoute puts it there). */
export function continueLink(isSignedIn: boolean, formHref: string, notice: string): { to: string; state?: unknown } {
  if (isSignedIn) return { to: formHref }
  const [pathname, search] = formHref.split('?')
  return { to: '/login', state: { from: { pathname, search: `?${search}`, hash: '' }, selection: notice } }
}

// Cancel on Book a room and the room page, or null on an ordinary visit.
export function cancelHref(bookingId: number | null, hasDraft: boolean): string | null {
  if (bookingId === null && !hasDraft) return null
  const path = bookingId === null ? '/bookings/create' : `/bookings/edit/${bookingId}`
  return hasDraft ? `${path}?draftReturn=restore` : path
}

// The step counter for a signed-in student making a new booking. A guest hasn't started one, and Change room is part of Edit booking.
export function stepText(isSignedIn: boolean, bookingId: number | null, step: number): string | null {
  return isSignedIn && bookingId === null ? `Step ${step} of 3` : null
}

export const continueLabel = (isSignedIn: boolean) => (isSignedIn ? 'Continue to booking' : 'Sign in to book room')
