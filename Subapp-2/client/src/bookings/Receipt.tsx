import Icon from '../shared/Icon'

/* The booking's receipt pieces, as Subapp 1's _BookingOverview, _BookingTicket, _FloorPlan and _FloorPlanImage.
   Check your booking shows the overview, Room reserved the ticket and the directions, the booking page the
   directions. */

export interface ReceiptRows {
  title: string
  description: string | null
  roomName: string
  dateText: string
  timeText: string // "14:00–16:00 (2 hours)"
  visibility?: string // Who can join, on Check your booking only
  activity?: string | null // Left out when the booking has no labels
  invited?: string | null // The invited students' names, on Check your booking only. Left out when there are none
}

// A description list keeps each label with its value as the text wraps.
export function BookingOverview({ rows }: { rows: ReceiptRows }) {
  return (
    <dl className="booking-panel booking-overview">
      <div><dt>Title</dt><dd>{rows.title}</dd></div>
      {rows.description?.trim() && <div><dt>Description</dt><dd className="booking-description">{rows.description}</dd></div>}
      <div><dt>Room</dt><dd>{rows.roomName}</dd></div>
      <div><dt>Date &amp; time</dt><dd>{rows.dateText}</dd><dd>{rows.timeText}</dd></div>
      {rows.visibility && <div><dt>Who can join</dt><dd>{rows.visibility}</dd></div>}
      {rows.activity && <div><dt>Activity</dt><dd>{rows.activity}</dd></div>}
      {rows.invited && <div><dt>Invited</dt><dd>{rows.invited}</dd></div>}
    </dl>
  )
}

/* The ticket on Room reserved: a panel ticket on mobile and tablet, an outlined ticket on desktop. The perforation
   is decorative, so screen readers skip it. */
export function BookingTicket({ roomName, location, ticketTime, title, description, bookedBy }: {
  roomName: string; location: string; ticketTime: string; title: string; description: string | null; bookedBy: string
}) {
  return (
    <div className="booking-ticket">
      <div className="booking-ticket-room">
        <p className="booking-caption">Room</p>
        <h2>{roomName}</h2>
        <p className="booking-ticket-location">{location}</p>
        <p className="booking-ticket-time">{ticketTime}</p>
      </div>
      <div className="booking-perforation" aria-hidden="true">
        <svg width="100%" height="1"><line x1="0" y1="0.5" x2="100%" y2="0.5" stroke="currentColor" strokeDasharray="6 4" /></svg>
      </div>
      <dl className="booking-ticket-details booking-overview">
        <div><dt>Booking</dt><dd>{title}</dd></div>
        {description?.trim() && <div><dt>Description</dt><dd className="booking-description">{description}</dd></div>}
        <div><dt>Booked by</dt><dd>{bookedBy}</dd></div>
      </dl>
    </div>
  )
}

/* Directions with the floor plan. The maps are illustrations of the fictional campus, not a navigation service.
   Room reserved has one card with the heading and its icon inside (Booking continuation / confirmed). The booking
   page has a heading above a white card with the location and the plan (Join a room / Directions). A room without
   a map shows the location line only. */
export function FloorPlan({ roomName, location, floorPlan, headingOutside = false }:
  { roomName: string; location: string; floorPlan: string | null; headingOutside?: boolean }) {
  const image = floorPlan && (
    <div className="booking-floor-plan">
      <img src={`/maps/${floorPlan}.svg`}
        alt={`Illustrative floor plan, not to scale. Room ${roomName} highlighted. ${location}. Floor access via stairs or lift.`} />
    </div>
  )

  return headingOutside ? (
    <section className="booking-section" aria-labelledby="directions-heading">
      <h2 id="directions-heading" className="booking-section-title">Directions</h2>
      <div className="booking-panel booking-directions">
        <p>{location}</p>
        {image}
      </div>
    </section>
  ) : (
    <section className="booking-panel booking-directions" aria-labelledby="directions-heading">
      <h2 id="directions-heading" className="icon-text"><Icon name="campus-and-area" />Directions</h2>
      <p>{location}</p>
      {image}
    </section>
  )
}

