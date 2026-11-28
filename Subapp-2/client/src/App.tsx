import { createBrowserRouter, RouterProvider } from 'react-router-dom'
import ActivityFiltersPage from './activities/ActivityFiltersPage'
import ActivityPreviewPage from './activities/ActivityPreviewPage'
import ActivitySearchPage from './activities/ActivitySearchPage'
import { JoinARoomRoute } from './activities/ActivityStatusPage'
import LoginPage from './auth/LoginPage'
import ProtectedRoute from './auth/ProtectedRoute'
import RegisterPage from './auth/RegisterPage'
import BookingDetailsPage from './bookings/BookingDetailsPage'
import BookingFormPage from './bookings/BookingFormPage'
import ConfirmationPage from './bookings/ConfirmationPage'
import MyBookingsPage from './bookings/MyBookingsPage'
import ReviewPage from './bookings/ReviewPage'
import { HomeRoute } from './home/LandingPage'
import InvitationPreviewPage from './invitations/InvitationPreviewPage'
import ChangePasswordPage from './profile/ChangePasswordPage'
import EditProfilePage from './profile/EditProfilePage'
import ProfilePage from './profile/ProfilePage'
import RoomFiltersPage from './rooms/RoomFiltersPage'
import RoomPage from './rooms/RoomPage'
import RoomSearchPage from './rooms/RoomSearchPage'
import Layout, { type RouteHandle } from './shared/Layout'
import { ErrorPage, NotFoundPage, UnavailablePage } from './shared/StatusPages'

/* Every page of the client. The addresses follow Subapp 1's pages in lower case.
   Account pages, the room page and the booking steps after the form use the narrow column (680px on desktop), as
   in Subapp 1. Book a room uses the whole window width on desktop for its sidebar and room columns.
   The pathless route between the layout and the pages catches an error while showing a page, so Something went
   wrong appears inside the header and page shell. */
const narrow: RouteHandle = { width: 'narrow' }
const full: RouteHandle = { width: 'full' }

const router = createBrowserRouter([
  {
    element: <Layout />,
    children: [
      {
        errorElement: <ErrorPage />,
        children: [
          // Open to everyone. Guests get the landing page at /, can browse rooms, and sign in to book one.
          { index: true, element: <HomeRoute /> },
          { path: 'login', element: <LoginPage />, handle: narrow },
          { path: 'register', element: <RegisterPage />, handle: narrow },
          { path: 'account/unavailable', element: <UnavailablePage />, handle: narrow },
          { path: 'rooms', element: <RoomSearchPage />, handle: full },
          { path: 'rooms/filters', element: <RoomFiltersPage /> },
          { path: 'rooms/details/:id', element: <RoomPage />, handle: narrow },

          // Join a room: a guest gets "Sign in to join a room" at the same address, as in Subapp 1.
          {
            element: <JoinARoomRoute />,
            children: [
              { path: 'activities', element: <ActivitySearchPage />, handle: full },
              { path: 'activities/filters', element: <ActivityFiltersPage /> },
              { path: 'activities/:id', element: <ActivityPreviewPage />, handle: narrow },
            ],
          },

          // Sign-in needed.
          {
            element: <ProtectedRoute />,
            children: [
              { path: 'bookings', element: <MyBookingsPage /> },
              { path: 'bookings/create', element: <BookingFormPage mode="create" /> },
              { path: 'bookings/review', element: <ReviewPage />, handle: narrow },
              { path: 'bookings/confirmation/:id', element: <ConfirmationPage />, handle: narrow },
              { path: 'bookings/details/:id', element: <BookingDetailsPage />, handle: narrow },
              { path: 'bookings/delete/:id', element: <BookingDetailsPage cancelDialog />, handle: narrow },
              { path: 'bookings/:id/messages/:messageId/delete', element: <BookingDetailsPage deleteMessageDialog />, handle: narrow },
              { path: 'bookings/checkout/:id', element: <BookingDetailsPage checkOutDialog />, handle: narrow },
              { path: 'bookings/end/:id', element: <BookingDetailsPage endDialog />, handle: narrow },
              { path: 'bookings/edit/:id', element: <BookingFormPage mode="edit" /> },
              { path: 'invitations/:id', element: <InvitationPreviewPage />, handle: narrow },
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
