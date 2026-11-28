import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { ApiError } from '../api/client'
import type { BookingResponse, ProgrammeOption } from '../api/types'
import { stateText } from '../auth/returnPath'
import { locationText, seatsText } from '../rooms/roomDisplay'
import { getActivityOptions } from '../rooms/roomService'
import BackLink from '../shared/BackLink'
import Banner from '../shared/Banner'
import { dateText, timeRangeText } from '../shared/campusTime'
import InfoList, { type InfoRow } from '../shared/InfoList'
import { usePageTitle } from '../shared/Layout'
import MessagePanel from '../shared/MessagePanel'
import Modal from '../shared/Modal'
import { ApiErrorPage } from '../shared/StatusPages'
import Toast from '../shared/Toast'
import { useOneOffNotice } from '../shared/useOneOffNotice'
import { courseText } from './bookingDisplay'
import { bookingMessages } from './bookingMessages'
import { cancelBooking, getBooking } from './bookingService'
import { FloorPlan } from './Receipt'

// Where the page was opened from: the back link and the last button follow it. Anything else counts as My bookings.
const origins = {
  dashboard: { label: 'Dashboard', to: '/', button: 'Back to dashboard' },
  activities: { label: 'Join a room', to: '/activities', button: 'Back to activities' },
}

/* The booking page's Overview (Figma Manage / organiser-overview, edit-saved and Join a room / joined), as Subapp 1's
   Bookings/Details: the title with the booking's labels, date and room, then About this booking, Room information
   and Directions. The organiser also gets Edit booking until the booking ends, and Cancel booking before it starts.
   A member gets the back button there instead.
   //TODO: S04T02 and S05T02 add the Overview, Members and Chat tabs under the title, S07T02 the attendance card and
   End booking, and S04T02 and S06T02 the activity or invitation preview for a student who isn't a member (403).
   Cancel booking opens /bookings/delete/{id}, this page with the "Cancel booking?" dialog over it, so the dialog has
   its own address as in Subapp 1 and Back closes it. Keep booking and Escape return to the Cancel booking button. */
export default function BookingDetailsPage({ cancelDialog = false }: { cancelDialog?: boolean }) {
  const { id } = useParams()
  const bookingId = /^\d+$/.test(id ?? '') ? Number(id) : null
  const [params] = useSearchParams()
  const location = useLocation()
  const navigate = useNavigate()
  const from = params.get('from') === 'dashboard' || params.get('from') === 'activities' ? params.get('from') as keyof typeof origins : null

  const [booking, setBooking] = useState<BookingResponse | null>(null)
  const [programmes, setProgrammes] = useState<ProgrammeOption[]>([])
  const [failure, setFailure] = useState<{ error: unknown; mayHaveSaved: boolean } | null>(null)
  const [cancelling, setCancelling] = useState(false)
  const [loadedAt, setLoadedAt] = useState(0) // When the booking was read, to tell whether it has ended
  // "Changes saved" after Edit booking, and the banner when a cancellation was refused.
  const [toast, dismissToast] = useOneOffNotice('toast')
  const [banner] = useOneOffNotice('banner')
  usePageTitle(cancelDialog ? 'Cancel booking?' : booking?.title ?? 'Booking details')

  useEffect(() => {
    if (bookingId === null) return
    Promise.all([getBooking(bookingId), getActivityOptions()])
      .then(([loaded, options]) => {
        setBooking(loaded)
        setLoadedAt(Date.now())
        setProgrammes(options.programmes)
      })
      .catch(error => setFailure({ error, mayHaveSaved: false }))
  }, [bookingId])

  // Back from the dialog: focus returns to Cancel booking once the page behind it is no longer inert.
  const returnFocus = stateText(location.state, 'focus')
  useEffect(() => {
    if (!booking || !returnFocus) return
    const timer = window.setTimeout(() => document.getElementById(returnFocus)?.focus(), 0)
    return () => window.clearTimeout(timer)
  }, [booking, returnFocus, location.key])

  if (bookingId === null) return <ApiErrorPage error={new ApiError(404)} />
  if (failure) return <ApiErrorPage error={failure.error} changeMayHaveSaved={failure.mayHaveSaved} />
  if (!booking) return null
  const isOrganiser = booking.access === 'Organiser'
  // Cancel booking is the organiser's only, as in Subapp 1. Anyone else gets Access denied.
  if (cancelDialog && !isOrganiser) return <ApiErrorPage error={new ApiError(403)} />

  // An ended booking is listed under Past, so My bookings opens on that tab.
  const ended = ['Ended', 'EndedEarly', 'Released'].includes(booking.attendance?.state ?? '') || Date.parse(booking.endUtc) <= loadedAt
  const origin = from ? origins[from] : { label: 'My bookings', to: ended ? '/bookings?tab=past' : '/bookings', button: 'Back to My bookings' }
  const fromQuery = from ? `?from=${from}` : ''
  const detailsHref = `/bookings/details/${booking.bookingId}${fromQuery}`
  const dateTime = `${dateText(booking.startUtc)} · ${timeRangeText(booking.startUtc, booking.endUtc)}`

  /* Under the title: the programme with the graduation cap, the course with an empty icon space so it lines up with
     the programme, the date and time, and the room. Labels the booking doesn't have are left out. */
  const rows: InfoRow[] = []
  if (booking.activityProgramme) rows.push({ icon: 'programme', text: `Programme: ${booking.activityProgramme}` })
  if (booking.courseCode) rows.push({ icon: '', text: `Course: ${courseText(programmes, booking.courseCode)}` })
  rows.push({ icon: 'date-and-time', text: dateTime }, { icon: 'room', text: `Room ${booking.room.name}` })

  const keepBooking = () => navigate(detailsHref, { state: { focus: 'cancel-booking' } })

  /* Cancel booking in the dialog. The API checks the organiser and the start again, so a booking that started while
     the dialog was open is refused, and the Overview says why. A cancellation opens My bookings with its toast. */
  async function confirmCancel() {
    if (cancelling) return
    setCancelling(true)
    try {
      await cancelBooking(booking!.bookingId)
      navigate('/bookings', { state: { toast: bookingMessages.bookingCancelled } })
    } catch (error) {
      if (error instanceof ApiError && error.result === 'AlreadyStarted') {
        // Read again, so the Overview no longer offers Cancel booking.
        setBooking(await getBooking(booking!.bookingId).catch(() => booking!))
        navigate(detailsHref, { state: { banner: bookingMessages.cancelStarted } })
      } else if (!(error instanceof ApiError && error.status === 401)) {
        setFailure({ error, mayHaveSaved: !(error instanceof ApiError) || error.status === 0 || error.status >= 500 })
      }
    } finally {
      setCancelling(false)
    }
  }

  const hasActions = isOrganiser && (booking.canEdit || booking.canCancel)

  return (
    <>
      <BackLink label={origin.label} to={origin.to} />
      <div className="page-content booking-heading">
        {toast && !cancelDialog && <Toast message={toast} onDismiss={dismissToast} />}
        <h1>{booking.title}</h1>
        <InfoList compact plain rows={rows} />
      </div>

      <div className="page-content booking-tab-content">
        {banner && !cancelDialog && <div className="booking-status"><Banner type="error" message={banner} /></div>}
        {booking.description?.trim() && (
          <section className="booking-section" aria-labelledby="about-heading">
            <h2 id="about-heading" className="booking-section-title">About this booking</h2>
            <p className="booking-description">{booking.description}</p>
          </section>
        )}
        <section className="booking-section" aria-labelledby="room-information-heading">
          <h2 id="room-information-heading" className="booking-section-title">Room information</h2>
          <p>{[seatsText(booking.room.capacity), ...booking.room.equipment].join(' · ')}</p>
        </section>

        {/* Directions with the organiser's actions under it. A member gets the back button there instead. */}
        <div className="booking-card-and-actions">
          <FloorPlan headingOutside roomName={booking.room.name} location={locationText(booking.room)} floorPlan={booking.room.floorPlan} />
          {hasActions ? (
            <div className="booking-details-actions">
              {booking.canEdit && <Link className="btn btn-primary" to={`/bookings/edit/${booking.bookingId}`}>Edit booking</Link>}
              {booking.canCancel && (
                <Link className="btn btn-secondary" id="cancel-booking" to={`/bookings/delete/${booking.bookingId}${fromQuery}`}>Cancel booking</Link>
              )}
            </div>
          ) : !isOrganiser && (
            <Link className="btn btn-secondary w-full" to={origin.to}>{origin.button}</Link>
          )}
        </div>
      </div>

      {cancelDialog && (
        <Modal titleId="cancel-dialog-title" onClose={keepBooking}>
          <MessagePanel type="dialog" title="Cancel booking?" titleId="cancel-dialog-title" focusTitle
            details={[`${booking.title} · ${booking.room.name}`, dateTime]}
            description="This removes the booking and its chat for everyone. Members and invited students lose their seats."
            actions={
              <>
                <button type="button" className="btn btn-primary w-full" onClick={confirmCancel}>Cancel booking</button>
                <Link className="btn btn-secondary w-full" to={detailsHref} state={{ focus: 'cancel-booking' }}>Keep booking</Link>
              </>
            } />
        </Modal>
      )}
    </>
  )
}
