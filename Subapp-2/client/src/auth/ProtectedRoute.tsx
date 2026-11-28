import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from './AuthContext'

/* Pages that need sign-in. A signed-out student, or one whose token the API has just refused, goes to Sign in.
   The page they asked for travels in the navigation state, and Sign in returns to it afterwards.
   Only this app's own addresses are kept, so sign-in can never send a student to another site. */
export default function ProtectedRoute() {
  const { isSignedIn } = useAuth()
  const location = useLocation()

  if (!isSignedIn) {
    const from = { pathname: location.pathname, search: location.search, hash: location.hash }
    return <Navigate to="/login" replace state={{ from }} />
  }
  return <Outlet />
}
