import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import type { BookingListResponse } from '../api/types'
import { useAuth } from '../auth/AuthContext'
import BookingCard from '../bookings/BookingCard'
import { getBookings } from '../bookings/bookingService'
import Banner from '../shared/Banner'
import Icon from '../shared/Icon'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { useOneOffNotice } from '../shared/useOneOffNotice'

/* Dashboard (Figma Account / dashboard and registered, Join a room / dashboard-no-invitations), as Subapp 1's
   Home/Index: the greeting from the profile, the "Account created" banner after registration, the two main actions,
   then the next upcoming booking as a card with View all. The API has no Dashboard endpoint: the greeting comes from
   the profile and the next booking from My bookings' Upcoming list, as the contract describes. Next booking only
   appears when there is one, as in the registered master.
   //TODO: S06T02 adds the Invitations section under Next booking. */
export default function DashboardPage() {
  usePageTitle('Dashboard')
  const { student } = useAuth()
  const [banner] = useOneOffNotice('banner')
  const [bookings, setBookings] = useState<BookingListResponse | null>(null)
  const [failure, setFailure] = useState<unknown>(null)

  useEffect(() => {
    getBookings().then(setBookings).catch(setFailure)
  }, [])

  if (failure) return <ApiErrorPage error={failure} />
  // The greeting needs the profile, which the auth context loads with the token.
  if (!student) return null

  const next = bookings?.bookings[0]

  return (
    <div className="page-content">
      <div className="dashboard">
        <div className="dashboard-intro">
          <div className="page-heading">
            <h1>Hi, {student.name}</h1>
            <p className="page-lead">Book a room or manage your bookings.</p>
          </div>

          {/* The banner and the actions are one group (Figma Dashboard / Welcome actions): on desktop the banner is
              as wide as the two buttons. */}
          <div className="dashboard-welcome">
            {banner && <Banner type="information" message={banner} />}
            <div className="dashboard-actions">
              <Link className="btn btn-primary btn-top" to="/rooms">
                <Icon name="calendar" />
                Book a room
              </Link>
              <Link className="btn btn-secondary btn-top" to="/activities">
                <Icon name="student" />
                Join a room
              </Link>
            </div>
          </div>
        </div>

        {/* Next booking: the first upcoming booking, with a link to the full list. The visible link text is
            "View all (n)", and screen readers get "View all upcoming bookings (n)". The booking page opened from here
            leads back to the Dashboard. */}
        {next && bookings && (
          <section className="dashboard-next" aria-labelledby="next-booking-title">
            <div className="section-header">
              <h2 id="next-booking-title">Next booking</h2>
              <Link className="btn-text" to="/bookings">
                View all<span className="sr-only"> upcoming bookings</span> ({bookings.bookings.length})
              </Link>
            </div>
            <BookingCard booking={next} to={`/bookings/details/${next.bookingId}?from=dashboard`} headingLevel={3} />
          </section>
        )}
      </div>
    </div>
  )
}
