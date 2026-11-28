import type { AttendanceCard } from '../api/types'
import { timeText } from '../shared/campusTime'

/* Subapp 1's texts for the attendance card and its dialogs (Helpers/AttendanceDisplay.cs and BookingsController), in
   campus time. They only describe what the API said when the page read the booking. The API decides again when an
   action is sent, so an old page can never check anyone in or out, hand over or end a booking on its own. */

export type CardAction = 'checkIn' | 'checkOut' | 'rejoin'

export interface CardView {
  title: string
  description: string
  action: CardAction | null // Check in and Rejoin are Primary, Check out is Secondary
}

// "2 members must check in" with nobody there yet, "1 more member must check in" with one.
const membersStillNeeded = (needed: number) => (needed >= 2 ? '2 members must check in' : '1 more member must check in')

/* The card for the signed-in student. endUtc is the booking's end. handedOverTo is the new organiser's name, shown once
   on the checked-out card right after the student checked out and handed the booking over. */
export function attendanceCardView(card: AttendanceCard, endUtc: string, handedOverTo: string | null): CardView {
  const end = timeText(endUtc)
  const deadline = card.deadlineUtc ? timeText(card.deadlineUtc) : ''
  const keepTheRoom = card.membersNeeded !== null ? `${membersStillNeeded(card.membersNeeded)} by ${deadline} to keep the room.` : null
  const checkInWhenHere = `Check in when you’re in the room. The booking ends at ${end}.`

  switch (card.state) {
    case 'Upcoming':
      // A booking without attendance rules (the sample bookings) says when check-in opens instead.
      return { title: 'Your booking is upcoming', description: keepTheRoom ?? `Check-in opens at ${timeText(card.checkInOpensUtc)}.`, action: null }
    case 'CheckInOpen':
      return { title: 'Check-in is open', description: keepTheRoom ?? checkInWhenHere, action: 'checkIn' }
    case 'NotCheckedIn':
      return { title: 'You’re not checked in', description: checkInWhenHere, action: 'checkIn' }
    case 'CheckedIn': {
      const count = card.checkedInCount
      return {
        title: 'You’re checked in',
        description: keepTheRoom ?? `${count} ${count === 1 ? 'member is' : 'members are'} checked in. The room is yours until ${end}.`,
        action: 'checkOut',
      }
    }
    case 'CheckedOut':
      return {
        title: card.checkedOutUtc ? `You checked out at ${timeText(card.checkedOutUtc)}` : 'You checked out',
        description: `${handedOverTo ? `${handedOverTo} is now the organiser. ` : ''}You can rejoin while the booking is active.`,
        action: 'rejoin',
      }
    case 'Released':
      return {
        title: 'The room was released',
        description: `Fewer than 2 members checked in by ${deadline}, so the booking ended.${card.checkedOutAutomatically ? ' You were checked out automatically.' : ''}`,
        action: null,
      }
    case 'EndedEarly':
      return { title: 'This booking has ended', description: 'It ended early, so the room is free for others. Anyone still checked in was checked out.', action: null }
    default:
      return { title: 'This booking has ended', description: `It ended at ${end}. Anyone still checked in was checked out.`, action: null }
  }
}

// The "Check out?" dialog, chosen from who is checked in now (the card's checkOut).
export function checkOutDialogText(card: AttendanceCard) {
  const rejoin = 'You can rejoin while the booking is active.'
  if (card.checkOut?.endsBooking) {
    return {
      title: 'Check out and end the booking?',
      description: 'Checking out leaves fewer than 2 members checked in, so it ends the booking for everyone and frees the room.',
      action: 'Check out and end',
      showsBooking: false,
    }
  }
  const next = card.checkOut?.nextOrganiserName
  return { title: 'Check out?', description: next ? `${next} becomes the organiser. ${rejoin}` : rejoin, action: 'Check out', showsBooking: true }
}

// The banners after a refused action, as Subapp 1 words them.
export const attendanceMessages = {
  outOfDate: 'This page was out of date, so nothing changed.',
  tooEarly: (opensUtc: string) => `Check-in opens at ${timeText(opensUtc)}.`,
  roomOccupied: (room: string) => `You can’t check in yet. ${room} is still in use. Try again when the room is free.`,
  rejoinFull: 'The room is full. The last available seat has been taken.',
  rejoinConflict: 'You have another joined booking at this time. Check out of it first, then rejoin.',
  notStarted: 'This booking hasn’t started yet, so you can’t end it. Cancel it instead.',
  checkedIn: 'You checked in',
  checkedOut: 'You checked out',
  rejoined: 'You rejoined',
  ended: 'Booking ended',
}
