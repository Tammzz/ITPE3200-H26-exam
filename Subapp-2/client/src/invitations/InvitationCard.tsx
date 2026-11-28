import { Link } from 'react-router-dom'
import type { InvitationCard as Invitation } from '../api/types'
import { BookingCardDetails } from '../bookings/BookingCard'
import { organiserText } from '../bookings/bookingDisplay'
import Icon from '../shared/Icon'

/* Invitation card (Figma Booking / Invitation card), as Subapp 1's _InvitationCard, on the Dashboard and the My bookings
   Invitations tab: the booking card with "From" and the organiser under the title, then Review invitation and
   Decline on the right. Decline opens "Decline invitation?" over the same page, and Keep invitation brings focus
   back to it (decline-{bookingId}). */
export default function InvitationCard({ invitation, reviewTo, declineTo, headingLevel = 2 }:
  { invitation: Invitation; reviewTo: string; declineTo: string; headingLevel?: 2 | 3 }) {
  const titleId = `invitation-${invitation.bookingId}-title`
  const Heading = `h${headingLevel}` as 'h2' | 'h3'

  return (
    <article className="booking-card">
      <div className="booking-card-summary">
        <div className="invitation-card-heading">
          <Heading className="booking-card-title" id={titleId}>{invitation.title}</Heading>
          <p className="invitation-card-from">From {organiserText(invitation.organiserName)}</p>
        </div>
        <BookingCardDetails item={invitation} />
      </div>
      <div className="booking-card-actions invitation-card-actions">
        <Link className="btn btn-secondary" to={reviewTo} aria-describedby={titleId}>
          Review invitation
          <Icon name="forward" />
        </Link>
        <Link className="btn btn-secondary" id={`decline-${invitation.bookingId}`} to={declineTo} aria-describedby={titleId}>Decline</Link>
      </div>
    </article>
  )
}
