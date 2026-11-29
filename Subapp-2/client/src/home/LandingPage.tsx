import { useEffect } from 'react'
import { Link } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import Icon from '../shared/Icon'
import { usePageWidth } from '../shared/Layout'
import DashboardPage from './DashboardPage'

/* The address /: the Dashboard for a signed-in student, the landing page for everyone else. There is no redirect,
   so a student whose session ends on the Dashboard stays at / and sees the landing page. */
export function HomeRoute() {
  const { isSignedIn } = useAuth()
  return isSignedIn ? <DashboardPage /> : <LandingPage />
}

/* Landing page for signed-out visitors (Figma Account / landing): the Dashboard's heading block and its two main
   actions, then a sign-in prompt where the Dashboard shows Next booking and Invitations.
   The prompt uses the profile page's container: on the white page on mobile and tablet, a white card on desktop.
   Create an account has the Select room fill, with a regular-weight label like Sign in beside it.
   On desktop the page uses the narrow column, centred like Sign in, and the tiles fill it. The Dashboard at the same
   address keeps the wide column. */
export default function LandingPage() {
  usePageWidth('narrow')

  // The site name is the page's heading, so the tab shows it once instead of "Alderwick Study Spaces – Alderwick Study Spaces".
  useEffect(() => {
    document.title = 'Alderwick Study Spaces'
  }, [])

  return (
    <div className="page-content">
      <div className="dashboard">
        <div className="dashboard-intro">
          <div className="page-heading">
            <h1>Alderwick Study Spaces</h1>
            <p className="page-lead">Book a room or join a study session.</p>
          </div>

          {/* The same two actions as the Dashboard. Join a room shows "Sign in to join a room" to a visitor. */}
          <div className="dashboard-actions dashboard-actions-fill">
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

        {/* Sign-in prompt (Figma Dashboard / Sign in prompt). */}
        <section className="account-content landing-prompt" aria-labelledby="landing-prompt-title">
          <h2 id="landing-prompt-title">Sign in to see your bookings</h2>
          <p className="account-note">Your next booking and invitations appear here.</p>
          <Link className="btn btn-secondary w-full" to="/login">Sign in</Link>
          <Link className="btn btn-select w-full" to="/register">Create an account</Link>
        </section>
      </div>
    </div>
  )
}
