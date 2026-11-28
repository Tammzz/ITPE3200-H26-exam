import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { ApiError } from '../api/client'
import type { BookingResponse } from '../api/types'
import { locationText } from '../rooms/roomDisplay'
import { campusValues, shortDateText } from '../shared/campusTime'
import Icon from '../shared/Icon'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { organiserText, receiptTimeText } from './bookingDisplay'
import { getBooking } from './bookingService'
import { BookingTicket, FloorPlan } from './Receipt'

/* Room reserved (Figma Booking continuation / confirmed), as Subapp 1's Bookings/Confirmation. It reads the saved
   booking, so it never shows a success the API didn't save. It is the organiser's receipt: anyone else gets Access
   denied, as on Edit booking. The approved design has no back navigation at any width. */
export default function ConfirmationPage() {
  usePageTitle('Room reserved')
  const { id } = useParams()
  const bookingId = /^\d+$/.test(id ?? '') ? Number(id) : null
  const [booking, setBooking] = useState<BookingResponse | null>(null)
  const [failure, setFailure] = useState<unknown>(null)

  useEffect(() => {
    if (bookingId === null) return
    getBooking(bookingId).then(setBooking).catch(setFailure)
  }, [bookingId])

  if (bookingId === null) return <ApiErrorPage error={new ApiError(404)} />
  if (failure) return <ApiErrorPage error={failure} />
  if (booking && booking.access !== 'Organiser') return <ApiErrorPage error={new ApiError(403)} />

  const start = booking && campusValues(booking.startUtc)
  const end = booking && campusValues(booking.endUtc)
  return (
    <div className="page-content booking-page">
      <div className="booking-confirmation-heading">
        <div className="booking-success" aria-hidden="true"><Icon name="success" /></div>
        <div className="page-heading">
          <h1>Room reserved</h1>
          <p className="page-lead">Your booking is confirmed. You can view or manage it in My bookings.</p>
        </div>
      </div>
      {booking && start && end && (
        <>
          <BookingTicket roomName={booking.room.name} location={locationText(booking.room)}
            ticketTime={`${shortDateText(booking.startUtc)} · ${receiptTimeText(start.time, end.time)}`}
            title={booking.title} description={booking.description} bookedBy={organiserText(booking.organiserName)} />
          <FloorPlan roomName={booking.room.name} location={locationText(booking.room)} floorPlan={booking.room.floorPlan} />
          <div className="booking-confirmation-actions">
            <Link className="btn btn-primary" to={`/bookings/details/${booking.bookingId}`}>View booking</Link>
            <Link className="btn btn-secondary" to="/bookings">My bookings</Link>
          </div>
        </>
      )}
    </div>
  )
}
