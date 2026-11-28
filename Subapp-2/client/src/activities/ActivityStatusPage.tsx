import { Link, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import BackLink from '../shared/BackLink'
import { usePageTitle, usePageWidth } from '../shared/Layout'

/* Join a room status pages (Figma Join a room / ended, released, not-found and sign-in-required), as Subapp 1's
   ActivityStatus view: the heading, one sentence and one primary button, with no card. The texts are Subapp 1's
   ActivityPages. They always use the narrow column, as that view does, also at /activities, which is full width
   for the search. */

interface StatusLink {
  label: string
  to: string
}

interface ActivityStatus {
  heading: string
  lead: string
  button: { label: string; to: string; state?: unknown }
  back: { label: string; to: string }
}

export default function ActivityStatusPage({ heading, lead, button, back }: ActivityStatus) {
  usePageTitle(heading)
  usePageWidth('narrow')
  return (
    <>
      <BackLink label={back.label} to={back.to} />
      <div className="page-content activity-status">
        <div className="page-heading">
          <h1>{heading}</h1>
          <p className="page-lead">{lead}</p>
        </div>
        <Link className="btn btn-primary w-full" to={button.to} state={button.state}>{button.label}</Link>
      </div>
    </>
  )
}

const joinARoom = { label: 'Join a room', to: '/activities' }
const backToActivities = { label: 'Back to activities', to: '/activities' }

/* Ended or released: the booking can no longer be joined. A released booking ended because too few members checked in.
   The invitation preview passes the back link and button for where it was opened from. */
export function ActivityClosedPage({ released, back = joinARoom, button = backToActivities }:
  { released: boolean; back?: StatusLink; button?: StatusLink }) {
  return released
    ? <ActivityStatusPage heading="This booking has been released" back={back} button={button}
        lead="The room is no longer reserved for this activity. You cannot join it." />
    : <ActivityStatusPage heading="This activity has ended" back={back} button={button}
        lead="You can no longer join this activity. Choose another public activity." />
}

/* A booking that doesn't exist or is hidden from the student, or an invitation that is no longer there. Outside
   Join a room the lead doesn't mention activity search. */
export function ActivityNotFoundPage({ back = joinARoom, button = backToActivities }: { back?: StatusLink; button?: StatusLink }) {
  return <ActivityStatusPage heading="Page not found" back={back} button={button}
    lead={button.to === '/activities' ? 'This page is unavailable. Return to activity search.' : 'This page is unavailable.'} />
}

/* A guest: Join a room needs a student account. Sign in comes back to the same address afterwards. Guests have no
   Dashboard, so the back link goes to Book a room, which is open to them. */
export function SignInRequiredPage({ from }: { from: { pathname: string; search: string } }) {
  return <ActivityStatusPage heading="Sign in to join a room" back={{ label: 'Book a room', to: '/rooms' }}
    button={{ label: 'Sign in', to: '/login', state: { from } }}
    lead="Activity search and previews require a student account. Sign in to continue." />
}

/* The Join a room pages need sign-in, as in Subapp 1. A guest, or a student whose session the API has just ended,
   gets "Sign in to join a room" at the same address instead of being sent to Sign in straight away. */
export function JoinARoomRoute() {
  const { isSignedIn } = useAuth()
  const location = useLocation()
  if (!isSignedIn) return <SignInRequiredPage from={{ pathname: location.pathname, search: location.search }} />
  return <Outlet />
}
