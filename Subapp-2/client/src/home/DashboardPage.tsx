import { useCallback, useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useSearchParams } from 'react-router-dom'
import type { BookingListResponse, InvitationListResponse } from '../api/types'
import { stateText } from '../auth/returnPath'
import { useAuth } from '../auth/AuthContext'
import BookingCard from '../bookings/BookingCard'
import { getBookings } from '../bookings/bookingService'
import DeclineDialog from '../invitations/DeclineDialog'
import InvitationCard from '../invitations/InvitationCard'
import { invitationHref } from '../invitations/invitationOrigin'
import { getInvitations } from '../invitations/invitationService'
import { useListDecline } from '../invitations/useListDecline'
import Banner from '../shared/Banner'
import Icon from '../shared/Icon'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import Toast from '../shared/Toast'
import { useOneOffNotice } from '../shared/useOneOffNotice'

/* Dashboard (Figma Account / dashboard and registered, Join a room / dashboard-*), as Subapp 1's Home/Index: the
   greeting from the profile, the "Account created" banner after registration, the two main actions, the next upcoming
   booking as a card with View all, then Invitations (n) with the soonest invitation. The API has no Dashboard
   endpoint: the greeting comes from the profile, the next booking from My bookings' Upcoming list and the
   invitations from the invitation list, as the contract describes. Next booking and Invitations only appear when
   there is something to show, as in the registered and dashboard-no-invitations masters.
   Decline on the invitation card opens "Decline invitation?" over the page at /?decline={bookingId}. Declining shows
   "Invitation declined" and the next invitation, or hides the section after the last one, and focus moves to the
   greeting. Keep invitation brings focus back to Decline. */
export default function DashboardPage() {
  const { student } = useAuth()
  const location = useLocation()
  const navigate = useNavigate()
  const [params] = useSearchParams()
  const [banner] = useOneOffNotice('banner')
  const [toast, dismissToast] = useOneOffNotice('toast') // "Invitation declined"
  const [bookings, setBookings] = useState<BookingListResponse | null>(null)
  const [invitations, setInvitations] = useState<InvitationListResponse | null>(null)
  const [failure, setFailure] = useState<{ error: unknown; mayHaveSaved: boolean } | null>(null)

  const reloadInvitations = useCallback(() => getInvitations().then(setInvitations), [])
  const { decline, expiredNotice } = useListDecline({
    from: 'dashboard', listHref: '/', reload: reloadInvitations, declinedFocusId: 'dashboard-heading', onFailure: setFailure,
  })

  useEffect(() => {
    Promise.all([getBookings(), getInvitations()])
      .then(([loadedBookings, loadedInvitations]) => {
        setBookings(loadedBookings)
        setInvitations(loadedInvitations)
      })
      .catch(error => setFailure({ error, mayHaveSaved: false }))
  }, [])

  // The dialog only opens for one of the listed invitations. Any other id shows the Dashboard without it.
  const declineId = Number(params.get('decline'))
  const declining = invitations?.invitations.find(invitation => invitation.bookingId === declineId) ?? null
  usePageTitle(declining ? 'Decline invitation?' : 'Dashboard')

  // Keep invitation and Escape: focus returns to Decline once the page behind is no longer inert.
  const returnFocus = stateText(location.state, 'focus')
  useEffect(() => {
    if (!invitations || !returnFocus) return
    const timer = window.setTimeout(() => document.getElementById(returnFocus)?.focus(), 0)
    return () => window.clearTimeout(timer)
  }, [invitations, returnFocus, location.key])

  if (failure) return <ApiErrorPage error={failure.error} changeMayHaveSaved={failure.mayHaveSaved} />
  // The greeting needs the profile, which the auth context loads with the token.
  if (!student) return null

  const next = bookings?.bookings[0]
  const nextInvitation = invitations?.invitations[0]
  const keep = (bookingId: number) => navigate('/', { state: { focus: `decline-${bookingId}` } })

  return (
    <div className="page-content">
      <div className="dashboard">
        {/* "Invitation declined" after a decline (Figma Join a room / invite-declined), or the warning for an
            invitation that had run out. */}
        {toast && !declining && <Toast message={toast} onDismiss={dismissToast} />}
        {expiredNotice && !declining && (
          <div id="invitation-expired" tabIndex={-1}><Banner type="warning" message={expiredNotice} /></div>
        )}

        <div className="dashboard-intro">
          <div className="page-heading">
            <h1 id="dashboard-heading">Hi, {student.name}</h1>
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

        {/* Invitations (n): the soonest invitation as a card, with View all for the My bookings Invitations tab.
            Declining the last invitation hides the section. */}
        {nextInvitation && invitations && (
          <section className="dashboard-next" aria-labelledby="invitations-title">
            <div className="section-header">
              <h2 id="invitations-title">Invitations ({invitations.invitations.length})</h2>
              <Link className="btn-text" to="/bookings?tab=invitations">
                View all<span className="sr-only"> invitations</span>
              </Link>
            </div>
            <InvitationCard invitation={nextInvitation} headingLevel={3}
              reviewTo={invitationHref(nextInvitation.bookingId, 'dashboard')} declineTo={`/?decline=${nextInvitation.bookingId}`} />
          </section>
        )}
      </div>

      {declining && (
        <DeclineDialog invitation={declining} keepTo="/" focusId={`decline-${declining.bookingId}`}
          onDecline={() => decline(declining)} onKeep={() => keep(declining.bookingId)} />
      )}
    </div>
  )
}
