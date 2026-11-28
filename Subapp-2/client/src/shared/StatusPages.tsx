import { Link } from 'react-router-dom'
import { ApiError } from '../api/client'
import { usePageTitle } from './Layout'
import MessagePanel from './MessagePanel'

/* The pages for refusals and failures, with Subapp 1's wording and layout (Figma Account / not-found,
   access-denied and account-unavailable, and Something went wrong). They are shown at the address the student
   asked for, as Subapp 1 does, so Back and Try again keep working. */

// Page not found: an unknown address, or a 404 from the API for a page's record.
export function NotFoundPage() {
  usePageTitle('Page not found')
  return (
    <div className="page-content account-page">
      <div className="page-heading">
        <h1>Page not found</h1>
        <p className="page-lead">This page is unavailable.</p>
      </div>
      <div className="account-content">
        <Link className="btn btn-primary w-full" to="/rooms">Book a room</Link>
      </div>
    </div>
  )
}

// Access denied: a 403 from the API. One sentence for every refused action.
export function AccessDeniedPage() {
  usePageTitle('Access denied')
  return (
    <div className="page-content account-page">
      <div className="page-heading">
        <h1>Access denied</h1>
        <p className="page-lead">You do not have permission to do this.</p>
      </div>
      <div className="account-content">
        <Link className="btn btn-primary w-full" to="/">Go to Dashboard</Link>
      </div>
    </div>
  )
}

// Account unavailable: the account has no Student profile, so the student was signed out.
export function UnavailablePage() {
  usePageTitle('Unable to open your account')
  return (
    <div className="page-content account-page">
      <div className="page-heading">
        <h1>Unable to open your account</h1>
        <p className="page-lead">You have been signed out. Try signing in again.</p>
      </div>
      <div className="account-content">
        <Link className="btn btn-primary w-full" to="/login">Sign in</Link>
        <Link className="btn btn-secondary w-full" to="/rooms">Book a room</Link>
      </div>
    </div>
  )
}

/* The page for an API answer the page itself doesn't handle: Not found for 404, Access denied for 403,
   Something went wrong for the rest. A 401 never gets here: the student is already on their way to Sign in. */
export function ApiErrorPage({ error, changeMayHaveSaved }: { error: unknown; changeMayHaveSaved?: boolean }) {
  if (error instanceof ApiError && error.status === 404) return <NotFoundPage />
  if (error instanceof ApiError && error.status === 403) return <AccessDeniedPage />
  return <ErrorPage changeMayHaveSaved={changeMayHaveSaved} />
}

/* Something went wrong: a 500, an API that can't be reached, or an error while showing a page.
   After a failed save the change may still have been saved, so the student checks before trying again.
   Try again reloads the page the student is on. */
export function ErrorPage({ changeMayHaveSaved = false }: { changeMayHaveSaved?: boolean }) {
  usePageTitle('Something went wrong')
  const description = changeMayHaveSaved
    ? "We couldn't confirm whether your change was saved. Check before you try again."
    : "We couldn't finish your request. Try again in a moment."

  return (
    <div className="page-content">
      <MessagePanel type="empty" headingLevel={1} title="Something went wrong" description={description}
        actions={
          <>
            <button type="button" className="btn btn-primary w-full" onClick={() => window.location.reload()}>Try again</button>
            <Link className="btn btn-secondary w-full" to="/bookings">Go to My bookings</Link>
          </>
        } />
    </div>
  )
}
