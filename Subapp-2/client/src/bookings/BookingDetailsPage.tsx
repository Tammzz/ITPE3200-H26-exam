import { useEffect, useState } from 'react'
import { Link, Navigate, useLocation, useNavigate, useParams, useSearchParams } from 'react-router-dom'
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
import ChatTab from '../chat/ChatTab'
import { readTab, tabHref, type TabFailure } from './bookingTab'
import BookingTabs from './BookingTabs'
import MembersTab from './MembersTab'
import { FloorPlan } from './Receipt'

// Where the page was opened from: the back link and the last button follow it. Anything else counts as My bookings.
const origins = {
  dashboard: { label: 'Dashboard', to: '/', button: 'Back to dashboard' },
  activities: { label: 'Join a room', to: '/activities', button: 'Back to activities' },
}

/* The booking page (Figma Manage / organiser-overview, edit-saved, Join a room / joined, members and chat), as
   Subapp 1's Bookings/Details: the title with the booking's labels, date and room, the Overview, Members and Chat
   tabs, then the open tab. ?tab=members or ?tab=chat picks the tab, the Overview otherwise.
   - Overview: About this booking, Room information and Directions. The organiser also gets Edit booking until the
     booking ends, and Cancel booking before it starts. A member gets the back button there instead.
   - Members and Chat load their own data under the same heading.
   A student who may see the booking but isn't a member (403) gets the activity preview in place of the Overview, as
   Subapp 1 redirects there, and Access denied on the Members and Chat tabs.
   //TODO: S07T02 adds the attendance card and End booking.
   Cancel booking opens /bookings/delete/{id}, this page with the "Cancel booking?" dialog over it, so the dialog has
   its own address as in Subapp 1 and Back closes it. Keep booking and Escape return to the Cancel booking button. */
export default function BookingDetailsPage({ cancelDialog = false, deleteMessageDialog = false }:
  { cancelDialog?: boolean; deleteMessageDialog?: boolean }) {
  const { id, messageId } = useParams()
  // Delete message opens /bookings/{id}/messages/{messageId}/delete: the Chat tab with its dialog over it.
  const deletingId = deleteMessageDialog && /^\d+$/.test(messageId ?? '') ? Number(messageId) : null
  const bookingId = /^\d+$/.test(id ?? '') ? Number(id) : null
  const [params] = useSearchParams()
  const location = useLocation()
  const navigate = useNavigate()
  const from = params.get('from') === 'dashboard' || params.get('from') === 'activities' ? params.get('from') as keyof typeof origins : null
  const tab = cancelDialog ? 'overview' : deleteMessageDialog ? 'chat' : readTab(params.get('tab'))

  const [booking, setBooking] = useState<BookingResponse | null>(null)
  const [programmes, setProgrammes] = useState<ProgrammeOption[]>([])
  const [failure, setFailure] = useState<{ error: unknown; mayHaveSaved: boolean } | null>(null)
  const [tabFailure, setTabFailure] = useState<TabFailure | null>(null) // A tab that couldn't load or save
  const [cancelling, setCancelling] = useState(false)
  const [loadedAt, setLoadedAt] = useState(0) // When the booking was read, to tell whether it has ended
  // "Changes saved" after Edit booking, the banner when a cancellation was refused, and "You joined …" after Join activity.
  const [toast, dismissToast] = useOneOffNotice('toast')
  const [banner] = useOneOffNotice('banner')
  const [notice] = useOneOffNotice('notice')
  usePageTitle(cancelDialog ? 'Cancel booking?' : deletingId !== null ? 'Delete message?' : booking?.title ?? 'Booking details')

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

  if (bookingId === null || (deleteMessageDialog && deletingId === null)) return <ApiErrorPage error={new ApiError(404)} />
  if (failure) {
    const { error } = failure
    // Not a member: the Overview becomes the activity preview, which also sends an invited student on.
    if (error instanceof ApiError && error.status === 403 && tab === 'overview' && !cancelDialog) {
      return <Navigate replace to={`/activities/${bookingId}`} />
    }
    return <ApiErrorPage error={error} changeMayHaveSaved={failure.mayHaveSaved} />
  }
  // A tab that can't load its data shows the page for that answer in place of the booking page.
  if (tabFailure) return <ApiErrorPage error={tabFailure.error} changeMayHaveSaved={tabFailure.mayHaveSaved} />
  if (!booking) return null
  const isOrganiser = booking.access === 'Organiser'
  // Cancel booking is the organiser's only, as in Subapp 1. Anyone else gets Access denied.
  if (cancelDialog && !isOrganiser) return <ApiErrorPage error={new ApiError(403)} />

  // An ended booking is listed under Past, so My bookings opens on that tab.
  const ended = ['Ended', 'EndedEarly', 'Released'].includes(booking.attendance?.state ?? '') || Date.parse(booking.endUtc) <= loadedAt
  const origin = from ? origins[from] : { label: 'My bookings', to: ended ? '/bookings?tab=past' : '/bookings', button: 'Back to My bookings' }
  const fromQuery = from ? `?from=${from}` : ''
  const detailsHref = tabHref(booking.bookingId, 'overview', from)
  const dateTime = `${dateText(booking.startUtc)} · ${timeRangeText(booking.startUtc, booking.endUtc)}`
  const backButton = { label: origin.button, to: origin.to }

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
  // The Overview's toast sits above the title. The Members and Chat tabs show theirs at the top of the tab, as in Figma.
  const shownToast = toast && !cancelDialog && deletingId === null ? <Toast message={toast} onDismiss={dismissToast} /> : null

  return (
    <>
      <BackLink label={origin.label} to={origin.to} />
      <div className="page-content booking-heading">
        {tab === 'overview' && shownToast}
        <h1>{booking.title}</h1>
        <InfoList compact plain rows={rows} />
      </div>

      <BookingTabs bookingId={booking.bookingId} tab={tab} from={from} />

      <div className="page-content booking-tab-content">
        {tab !== 'overview' && shownToast}

        {tab === 'members' && <MembersTab bookingId={booking.bookingId} back={backButton} onFailure={setTabFailure} />}
        {tab === 'chat' && (
          <ChatTab bookingId={booking.bookingId} from={from} back={backButton} deletingId={deletingId} onFailure={setTabFailure} />
        )}

        {tab === 'overview' && (
          <>
            {/* "You joined …" and a refused cancellation sit closer together than the sections below. */}
            {((notice && !cancelDialog) || (banner && !cancelDialog)) && (
              <div className="booking-status">
                {notice && !cancelDialog && <Banner type="information" message={notice} />}
                {banner && !cancelDialog && <Banner type="error" message={banner} />}
              </div>
            )}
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
                <Link className="btn btn-secondary w-full" to={backButton.to}>{backButton.label}</Link>
              )}
            </div>
          </>
        )}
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
