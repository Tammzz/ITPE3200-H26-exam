import { Link, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import BackLink from '../shared/BackLink'
import { usePageTitle } from '../shared/Layout'

/* Join a room status pages (Figma Join a room / ended, released, not-found and sign-in-required), as Subapp 1's
   ActivityStatus view: the heading, one sentence and one primary button, with no card. The texts are Subapp 1's
   ActivityPages. */

interface ActivityStatus {
  heading: string
  lead: string
  button: { label: string; to: string; state?: unknown }
  back: { label: string; to: string }
}

export default function ActivityStatusPage({ heading, lead, button, back }: ActivityStatus) {
  usePageTitle(heading)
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

// Ended or released: the booking can no longer be joined. A released booking ended because too few members checked in.
export function ActivityClosedPage({ released }: { released: boolean }) {
  return released
    ? <ActivityStatusPage heading="This booking has been released" back={joinARoom} button={backToActivities}
        lead="The room is no longer reserved for this activity. You cannot join it." />
    : <ActivityStatusPage heading="This activity has ended" back={joinARoom} button={backToActivities}
        lead="You can no longer join this activity. Choose another public activity." />
}

// A booking that doesn't exist or is hidden from the student.
export function ActivityNotFoundPage() {
  return <ActivityStatusPage heading="Page not found" back={joinARoom} button={backToActivities}
    lead="This page is unavailable. Return to activity search." />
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
