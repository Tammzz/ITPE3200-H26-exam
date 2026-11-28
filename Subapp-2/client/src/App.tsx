import { createBrowserRouter, RouterProvider } from 'react-router-dom'
import LoginPage from './auth/LoginPage'
import ProtectedRoute from './auth/ProtectedRoute'
import RegisterPage from './auth/RegisterPage'
import DashboardPage from './home/DashboardPage'
import ChangePasswordPage from './profile/ChangePasswordPage'
import EditProfilePage from './profile/EditProfilePage'
import ProfilePage from './profile/ProfilePage'
import Layout, { type RouteHandle } from './shared/Layout'
import PlaceholderPage from './shared/PlaceholderPage'
import { ErrorPage, NotFoundPage, UnavailablePage } from './shared/StatusPages'

/* Every page of the client. The addresses follow Subapp 1's pages in lower case.
   Account pages use the narrow column (680px on desktop), as in Subapp 1.
   The pathless route between the layout and the pages catches an error while showing a page, so Something went
   wrong appears inside the header and page shell. */
const narrow: RouteHandle = { width: 'narrow' }

const router = createBrowserRouter([
  {
    element: <Layout />,
    children: [
      {
        errorElement: <ErrorPage />,
        children: [
          // Open to everyone.
          { path: 'login', element: <LoginPage />, handle: narrow },
          { path: 'register', element: <RegisterPage />, handle: narrow },
          { path: 'account/unavailable', element: <UnavailablePage />, handle: narrow },
          { path: 'rooms', element: <PlaceholderPage title="Book a room" /> },

          // Sign-in needed.
          {
            element: <ProtectedRoute />,
            children: [
              { index: true, element: <DashboardPage /> },
              { path: 'activities', element: <PlaceholderPage title="Join a room" /> },
              { path: 'bookings', element: <PlaceholderPage title="My bookings" /> },
              { path: 'profile', element: <ProfilePage />, handle: narrow },
              { path: 'profile/delete', element: <ProfilePage deleteDialog />, handle: narrow },
              { path: 'profile/edit', element: <EditProfilePage />, handle: narrow },
              { path: 'profile/password', element: <ChangePasswordPage />, handle: narrow },
            ],
          },

          { path: '*', element: <NotFoundPage />, handle: narrow },
        ],
      },
    ],
  },
])

export default function App() {
  return <RouterProvider router={router} />
}
