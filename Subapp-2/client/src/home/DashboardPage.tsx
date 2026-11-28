import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import type { BookingListResponse } from '../api/types'
import { useAuth } from '../auth/AuthContext'
import { getBookings } from '../bookings/bookingService'
import Banner from '../shared/Banner'
import { dateText, timeRangeText } from '../shared/campusTime'
import Icon from '../shared/Icon'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { useOneOffNotice } from '../shared/useOneOffNotice'

/* Dashboard (Figma Account / dashboard and registered), as Subapp 1's Home/Index: the greeting from the profile,
   the "Account created" banner after registration and the two main actions.
   //TODO: S03T04 builds the full Dashboard: the Next booking card and the Invitations section. Until then the next
   upcoming booking is one line of text, which shows a UTC time from the API in campus time. */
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

        {next && bookings && (
          <section className="dashboard-next" aria-labelledby="next-booking-title">
            <div className="section-header">
              <h2 id="next-booking-title">Next booking</h2>
              <Link className="btn-text" to="/bookings">
                View all<span className="sr-only"> upcoming bookings</span> ({bookings.bookings.length})
              </Link>
            </div>
            <p>
              {next.title}, {next.roomName}, {dateText(next.startUtc)} {timeRangeText(next.startUtc, next.endUtc)}
            </p>
          </section>
        )}
      </div>
    </div>
  )
}
