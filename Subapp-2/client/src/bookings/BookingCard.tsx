import { Link } from 'react-router-dom'
import type { BookingListItem } from '../api/types'
import { dateText, timeRangeText } from '../shared/campusTime'
import Icon from '../shared/Icon'

/* Booking card (Figma Booking / Booking card, Surface=Outlined), as Subapp 1's _BookingCard: the title, room and
   campus on the left, the time and date on the right, then View booking. The icons are decorative, so each detail
   has a label for screen readers. headingLevel fits the title under the page's own headings. */
export default function BookingCard({ booking, to, headingLevel = 2 }:
  { booking: BookingListItem; to: string; headingLevel?: 2 | 3 }) {
  // Ties View booking to this card's title, so screen readers can tell the cards' links apart.
  const titleId = `booking-${booking.bookingId}-title`
  const Heading = `h${headingLevel}` as 'h2' | 'h3'

  return (
    <article className="booking-card">
      <div className="booking-card-summary">
        <Heading className="booking-card-title" id={titleId}>{booking.title}</Heading>
        <BookingCardDetails item={booking} />
      </div>
      <div className="booking-card-actions">
        <Link className="btn btn-secondary" to={to} aria-describedby={titleId}>
          View booking
          <Icon name="forward" />
        </Link>
      </div>
    </article>
  )
}

// The room and campus on the left, the time and date on the right. The invitation card shows the same rows.
export function BookingCardDetails({ item }: { item: { roomName: string; campus: string; startUtc: string; endUtc: string } }) {
  return (
    <div className="booking-card-details">
      <div className="booking-card-place">
        <p className="booking-card-detail"><Icon name="room" /><span><span className="sr-only">Room: </span>{item.roomName}</span></p>
        <p className="booking-card-detail"><Icon name="campus-and-area" /><span><span className="sr-only">Campus: </span>{item.campus}</span></p>
      </div>
      <div className="booking-card-schedule">
        <p className="booking-card-detail">
          <Icon name="clock" /><span><span className="sr-only">Time: </span>{timeRangeText(item.startUtc, item.endUtc)}</span>
        </p>
        <p className="booking-card-detail">
          <Icon name="calendar" /><span><span className="sr-only">Date: </span>{dateText(item.startUtc)}</span>
        </p>
      </div>
    </div>
  )
}
