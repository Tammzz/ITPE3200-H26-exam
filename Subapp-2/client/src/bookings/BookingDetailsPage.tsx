import { useEffect, useState } from 'react'
import { Link, Navigate, useLocation, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { ApiError } from '../api/client'
import type { BookingResponse, ProgrammeOption } from '../api/types'
import { joinBooking } from '../activities/activityService'
import { stateText } from '../auth/returnPath'
import ChatTab from '../chat/ChatTab'
import { invitationHref } from '../invitations/invitationOrigin'
import { locationText, seatsText } from '../rooms/roomDisplay'
import { getActivityOptions } from '../rooms/roomService'
import BackLink from '../shared/BackLink'
import Banner, { type BannerContent } from '../shared/Banner'
import { dateText, timeRangeText } from '../shared/campusTime'
import InfoList, { type InfoRow } from '../shared/InfoList'
import { usePageTitle } from '../shared/Layout'
import MessagePanel from '../shared/MessagePanel'
import Modal from '../shared/Modal'
import { ApiErrorPage } from '../shared/StatusPages'
import Toast from '../shared/Toast'
import { useOneOffNotice } from '../shared/useOneOffNotice'
import AttendanceCard from './AttendanceCard'
import { attendanceCardView, attendanceMessages, checkOutDialogText } from './attendanceDisplay'
import { checkIn, checkOut, endBooking } from './attendanceService'
import { courseText } from './bookingDisplay'
import { bookingMessages } from './bookingMessages'
import { cancelBooking, getBooking } from './bookingService'
import { readTab, tabHref, type TabFailure } from './bookingTab'
import BookingTabs from './BookingTabs'
import MembersTab from './MembersTab'
import { FloorPlan } from './Receipt'

// Where the page was opened from: the back link and the last button follow it. Anything else counts as My bookings.
const origins = {
  dashboard: { label: 'Dashboard', to: '/', button: 'Back to dashboard' },
  activities: { label: 'Join a room', to: '/activities', button: 'Back to activities' },
}

/* What an attendance action left to show above the card: a toast after a success, a banner after a refusal, and the
   new organiser's name after a check-out that handed the booking over. id tells one result from the next, so each
   is announced and takes focus again. */
interface AttendanceResult {
  id: number
  toast?: string
  banner?: BannerContent
  handedOverTo?: string | null
}

/* The booking page (Figma Manage / organiser-overview, edit-saved, Join a room / joined, members and chat, Attend / *),
   as Subapp 1's Bookings/Details: the title with the booking's labels, date and room, the Overview, Members and Chat
   tabs, then the open tab. ?tab=members or ?tab=chat picks the tab, the Overview otherwise.
   - Overview: the attendance card, About this booking, Room information and Directions. The organiser also gets Edit
     booking until the booking ends, Cancel booking before it starts and End booking from the start until the end.
     Edit booking is Primary only while the card has no action, so the page has one Primary button. A member gets the
     back button there instead, while the card has no action.
   - Members and Chat load their own data under the same heading.
   A student who may see the booking but isn't a member (403) gets the invitation or activity preview in place of the
   Overview, as Subapp 1 redirects there, and Access denied on the Members and Chat tabs.
   The Overview's dialogs each have their own address, as in Subapp 1, so Back closes them. Their Keep button and
   Escape return focus to the button that opened them:
   - /bookings/delete/{id}: "Cancel booking?".
   - /bookings/checkout/{id}?attendanceId={n}: "Check out?". The booking is read again first, so the dialog describes
     who is checked in now. If check-in n is no longer open, the Overview opens without the dialog.
   - /bookings/end/{id}: "End booking?", for the organiser while End booking is offered.
   Check in, Rejoin, Check out and End booking read the booking again afterwards, so the card shows where the student
   is now. A success shows its toast above the card and focus moves to the card. A refusal shows Subapp 1's banner,
   which takes focus. */
export default function BookingDetailsPage({ cancelDialog = false, deleteMessageDialog = false, checkOutDialog = false, endDialog = false }:
  { cancelDialog?: boolean; deleteMessageDialog?: boolean; checkOutDialog?: boolean; endDialog?: boolean }) {
  const { id, messageId } = useParams()
  // Delete message opens /bookings/{id}/messages/{messageId}/delete: the Chat tab with its dialog over it.
  const deletingId = deleteMessageDialog && /^\d+$/.test(messageId ?? '') ? Number(messageId) : null
  const bookingId = /^\d+$/.test(id ?? '') ? Number(id) : null
  const [params] = useSearchParams()
  const location = useLocation()
  const navigate = useNavigate()
  const from = params.get('from') === 'dashboard' || params.get('from') === 'activities' ? params.get('from') as keyof typeof origins : null
  const overviewDialog = cancelDialog || checkOutDialog || endDialog
  const tab = overviewDialog ? 'overview' : deleteMessageDialog ? 'chat' : readTab(params.get('tab'))
  const attendanceId = Number(params.get('attendanceId'))

  const [booking, setBooking] = useState<BookingResponse | null>(null)
  const [programmes, setProgrammes] = useState<ProgrammeOption[]>([])
  const [failure, setFailure] = useState<{ error: unknown; mayHaveSaved: boolean } | null>(null)
  const [tabFailure, setTabFailure] = useState<TabFailure | null>(null) // A tab that couldn't load or save
  const [cancelling, setCancelling] = useState(false)
  const [acting, setActing] = useState(false) // An attendance action is on its way, so a second press does nothing
  const [checkOutReadFor, setCheckOutReadFor] = useState<string | null>(null) // The dialog's visit the booking was read for
  const [loadedAt, setLoadedAt] = useState(0) // When the booking was read, to tell whether it has ended
  // "Changes saved" after Edit booking, the banner when a cancellation was refused, and "You joined …" after Join activity.
  const [toast, dismissToast] = useOneOffNotice('toast')
  const [banner] = useOneOffNotice('banner')
  const [notice] = useOneOffNotice('notice')

  /* The last attendance result, for one visit of the address: key is that visit. After an action in a dialog the
     page moves to the Overview's address first, so the result waits (key null) for the visit after `after`. */
  const [result, setResult] = useState<{ result: AttendanceResult; key: string | null; after: string } | null>(null)
  if (result && result.key === null && result.after !== location.key) setResult({ ...result, key: location.key })
  const shown = result && result.key === location.key ? result.result : null

  const checkOutText = booking?.attendance ? checkOutDialogText(booking.attendance) : null
  usePageTitle(cancelDialog ? 'Cancel booking?' : deletingId !== null ? 'Delete message?' : endDialog ? 'End booking?'
    : checkOutDialog && checkOutText ? checkOutText.title : booking?.title ?? 'Booking details')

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

  // The check-out dialog reads the booking again, so it describes who is checked in now, as Subapp 1's does.
  useEffect(() => {
    if (!checkOutDialog || bookingId === null) return
    let current = true
    getBooking(bookingId)
      .then(fresh => {
        if (!current) return
        setBooking(fresh)
        setLoadedAt(Date.now())
        if (fresh.attendance?.openAttendanceId === attendanceId) setCheckOutReadFor(location.key)
        else navigate(tabHref(bookingId, 'overview', from), { replace: true })
      })
      .catch(error => { if (current) setFailure({ error, mayHaveSaved: false }) })
    return () => { current = false }
  }, [checkOutDialog, bookingId, attendanceId, from, location.key, navigate])

  // Back from a dialog: focus returns to the button that opened it once the page behind it is no longer inert.
  const returnFocus = stateText(location.state, 'focus')
  useEffect(() => {
    if (!booking || !returnFocus) return
    const timer = window.setTimeout(() => document.getElementById(returnFocus)?.focus(), 0)
    return () => window.clearTimeout(timer)
  }, [booking, returnFocus, location.key])

  // After an attendance action: focus moves to its banner, or to the card, whose button may have changed or gone.
  const shownId = shown?.id
  const focusBanner = !!shown?.banner
  useEffect(() => {
    if (shownId === undefined) return
    const timer = window.setTimeout(() => {
      const target = document.getElementById(focusBanner ? 'attendance-banner' : 'attendance-title') ?? document.querySelector<HTMLElement>('main h1')
      target?.focus()
    }, 0)
    return () => window.clearTimeout(timer)
  }, [shownId, focusBanner])

  if (bookingId === null || (deleteMessageDialog && deletingId === null)) return <ApiErrorPage error={new ApiError(404)} />
  if (failure) {
    const { error } = failure
    /* Not a member: the Overview becomes the invitation preview for a pending invitee, keeping where the page was
       opened from. Anyone else is sent on from there to the activity preview. */
    if (error instanceof ApiError && error.status === 403 && tab === 'overview' && !overviewDialog) {
      return <Navigate replace to={invitationHref(bookingId, from)} />
    }
    return <ApiErrorPage error={error} changeMayHaveSaved={failure.mayHaveSaved} />
  }
  // A tab that can't load its data shows the page for that answer in place of the booking page.
  if (tabFailure) return <ApiErrorPage error={tabFailure.error} changeMayHaveSaved={tabFailure.mayHaveSaved} />
  if (!booking) return null
  const isOrganiser = booking.access === 'Organiser'
  // Cancel and End booking are the organiser's only, as in Subapp 1. Anyone else gets Access denied.
  if ((cancelDialog || endDialog) && !isOrganiser) return <ApiErrorPage error={new ApiError(403)} />

  // An ended booking is listed under Past, so My bookings opens on that tab.
  const ended = ['Ended', 'EndedEarly', 'Released'].includes(booking.attendance?.state ?? '') || Date.parse(booking.endUtc) <= loadedAt
  const origin = from ? origins[from] : { label: 'My bookings', to: ended ? '/bookings?tab=past' : '/bookings', button: 'Back to My bookings' }
  const fromQuery = from ? `?from=${from}` : ''
  const detailsHref = tabHref(booking.bookingId, 'overview', from)
  // End booking is only offered from the start until the end, so its dialog opens only then (Subapp 1's End).
  if (endDialog && !booking.canEnd) return <Navigate replace to={detailsHref} />
  const dateTime = `${dateText(booking.startUtc)} · ${timeRangeText(booking.startUtc, booking.endUtc)}`
  const backButton = { label: origin.button, to: origin.to }

  /* Under the title: the programme with the graduation cap, the course with an empty icon space so it lines up with
     the programme, the date and time, and the room. Labels the booking doesn't have are left out. */
  const rows: InfoRow[] = []
  if (booking.activityProgramme) rows.push({ icon: 'programme', text: `Programme: ${booking.activityProgramme}` })
  if (booking.courseCode) rows.push({ icon: '', text: `Course: ${courseText(programmes, booking.courseCode)}` })
  rows.push({ icon: 'date-and-time', text: dateTime }, { icon: 'room', text: `Room ${booking.room.name}` })

  const keepBooking = () => navigate(detailsHref, { state: { focus: 'cancel-booking' } })
  const stayCheckedIn = () => navigate(detailsHref, { state: { focus: 'check-out' } })
  const keepAfterEnd = () => navigate(detailsHref, { state: { focus: 'end-booking' } })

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

  /* Runs one attendance action. send returns what to show for a success. A 409 is a refusal: refusal turns its result
     name into a banner, or null when the card says enough (the booking ended or was released meanwhile). Either way
     the booking is read again, and the banner uses that reading, as Subapp 1's does. From a dialog, the page then
     moves back to the Overview's address. A failure with no answer may still have saved the change (Something went
     wrong says so). */
  async function act(send: () => Promise<Omit<AttendanceResult, 'id'>>,
    refusal: (result: string | null, fresh: BookingResponse) => BannerContent | null, fromDialog: boolean) {
    if (acting || !booking) return
    setActing(true)
    let outcome: Omit<AttendanceResult, 'id'> | undefined
    let refusedWith: string | null | undefined // The refusal's result name, when the API refused the action
    try {
      outcome = await send()
    } catch (error) {
      if (!(error instanceof ApiError) || error.status === 0 || error.status >= 500) {
        setFailure({ error, mayHaveSaved: true })
      } else if (error.status === 409) {
        outcome = {}
        refusedWith = error.result
      } else if (error.status !== 401) {
        setFailure({ error, mayHaveSaved: false })
      }
    }
    let fresh: BookingResponse | null = null
    if (outcome !== undefined) {
      try {
        fresh = await getBooking(booking.bookingId)
      } catch (error) {
        setFailure({ error, mayHaveSaved: false })
      }
    }
    if (outcome === undefined || fresh === null) {
      setActing(false)
      return
    }
    setBooking(fresh)
    setLoadedAt(Date.now())
    if (refusedWith !== undefined) outcome = { banner: refusal(refusedWith, fresh) ?? undefined }
    const shownResult = { ...outcome, id: Date.now() }
    if (fromDialog) {
      setResult({ result: shownResult, key: null, after: location.key })
      navigate(detailsHref, { replace: true })
    } else {
      setResult({ result: shownResult, key: location.key, after: location.key })
    }
    setActing(false)
  }

  const errorBanner = (message: string): BannerContent => ({ type: 'error', message })

  // Check in. A second press (AlreadyCheckedIn) only reads the booking again.
  const startCheckIn = () => act(
    async () => ((await checkIn(booking.bookingId)).result === 'Success' ? { toast: attendanceMessages.checkedIn } : {}),
    (result, fresh) => result === 'TooEarly' && fresh.attendance ? errorBanner(attendanceMessages.tooEarly(fresh.attendance.checkInOpensUtc))
      : result === 'RoomOccupied' ? errorBanner(attendanceMessages.roomOccupied(fresh.room.name))
        : result === 'NotMember' ? errorBanner(attendanceMessages.outOfDate) : null,
    false)

  // Rejoin, through joining. A second press (AlreadyMember) only reads the booking again.
  const startRejoin = () => act(
    async () => {
      const { result: joined } = await joinBooking(booking.bookingId)
      return joined === 'Rejoined' || joined === 'Joined' ? { toast: attendanceMessages.rejoined } : {}
    },
    result => result === 'Full' ? errorBanner(attendanceMessages.rejoinFull)
      : result === 'Conflict' ? errorBanner(attendanceMessages.rejoinConflict) : null,
    false)

  // Check out in the dialog, naming the check-in the dialog was opened for. A handover names the new organiser once.
  const confirmCheckOut = () => act(
    async () => {
      const { newOrganiserName } = await checkOut(booking.bookingId, attendanceId)
      return { toast: attendanceMessages.checkedOut, handedOverTo: newOrganiserName }
    },
    result => result === 'NoOpenAttendance' || result === 'NotMember' ? errorBanner(attendanceMessages.outOfDate) : null,
    true)

  // End booking in the dialog. Before the start the banner links to Cancel booking instead.
  const confirmEnd = () => act(
    async () => {
      await endBooking(booking.bookingId)
      return { toast: attendanceMessages.ended }
    },
    result => result === 'NotStarted'
      ? { type: 'error', message: attendanceMessages.notStarted, link: { text: 'Cancel it', to: `/bookings/delete/${booking.bookingId}${fromQuery}` } }
      : null,
    true)

  const card = booking.attendance ? attendanceCardView(booking.attendance, booking.endUtc, shown?.handedOverTo ?? null) : null
  const cardHasAction = !!card?.action
  const checkOutTo = booking.attendance?.openAttendanceId != null
    ? `/bookings/checkout/${booking.bookingId}?attendanceId=${booking.attendance.openAttendanceId}${from ? `&from=${from}` : ''}`
    : null
  const hasActions = isOrganiser && (booking.canEdit || booking.canCancel || booking.canEnd)
  const dialogOpen = overviewDialog || deletingId !== null
  // The Overview's toast sits above the title. The Members and Chat tabs show theirs at the top of the tab, as in Figma.
  const shownToast = toast && !dialogOpen ? <Toast message={toast} onDismiss={dismissToast} /> : null
  const dismissResultToast = () => setResult(current => current && { ...current, result: { ...current.result, toast: undefined } })
  const showCheckOut = checkOutDialog && checkOutReadFor === location.key && booking.attendance?.state === 'CheckedIn' && checkOutText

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
            {/* The attendance toast, the banners and the attendance card sit closer together than the sections below
                (Figma "Status and attendance"). Under a dialog the toast and banners wait. */}
            {(card || (!dialogOpen && (notice || banner || shown))) && (
              <div className="booking-status">
                {!dialogOpen && shown?.toast && <Toast key={shown.id} message={shown.toast} onDismiss={dismissResultToast} />}
                {!dialogOpen && notice && <Banner type="information" message={notice} />}
                {!dialogOpen && banner && <Banner type="error" message={banner} />}
                {!dialogOpen && shown?.banner && (
                  <div id="attendance-banner" tabIndex={-1}><Banner key={shown.id} {...shown.banner} /></div>
                )}
                {card && (
                  <AttendanceCard view={card} checkOutTo={checkOutTo} busy={acting} onCheckIn={startCheckIn} onRejoin={startRejoin} />
                )}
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

            {/* Directions with the organiser's actions under it. A member gets the back button there instead, while
                the attendance card has no action. */}
            <div className="booking-card-and-actions">
              <FloorPlan headingOutside roomName={booking.room.name} location={locationText(booking.room)} floorPlan={booking.room.floorPlan} />
              {hasActions ? (
                <div className="booking-details-actions">
                  {booking.canEdit && (
                    <Link className={`btn ${cardHasAction ? 'btn-secondary' : 'btn-primary'}`} to={`/bookings/edit/${booking.bookingId}`}>Edit booking</Link>
                  )}
                  {booking.canCancel && (
                    <Link className="btn btn-secondary" id="cancel-booking" to={`/bookings/delete/${booking.bookingId}${fromQuery}`}>Cancel booking</Link>
                  )}
                  {/* Once the booking has started, End booking takes Cancel booking's place. */}
                  {booking.canEnd && (
                    <Link className="btn btn-secondary" id="end-booking" to={`/bookings/end/${booking.bookingId}${fromQuery}`}>End booking</Link>
                  )}
                </div>
              ) : !isOrganiser && !cardHasAction && (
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

      {/* "Check out?" or "Check out and end the booking?" (Figma Attend / checkout-confirm and checkout-ends-confirm). */}
      {showCheckOut && (
        <Modal titleId="check-out-title" onClose={stayCheckedIn}>
          <MessagePanel type="dialog" title={checkOutText.title} titleId="check-out-title" focusTitle
            details={checkOutText.showsBooking ? [`${booking.title} · ${booking.room.name}`, dateTime] : []}
            description={checkOutText.description}
            actions={
              <>
                <button type="button" className="btn btn-primary w-full" onClick={confirmCheckOut} aria-disabled={acting || undefined}>
                  {checkOutText.action}
                </button>
                <Link className="btn btn-secondary w-full" to={detailsHref} state={{ focus: 'check-out' }}>Stay checked in</Link>
              </>
            } />
        </Modal>
      )}

      {/* "End booking?" (Figma Attend / end-confirm). */}
      {endDialog && (
        <Modal titleId="end-dialog-title" onClose={keepAfterEnd}>
          <MessagePanel type="dialog" title="End booking?" titleId="end-dialog-title" focusTitle
            details={[`${booking.title} · ${booking.room.name}`, dateTime]}
            description="Everyone still here is checked out and the room is freed for others. Pending invitations expire."
            actions={
              <>
                <button type="button" className="btn btn-primary w-full" onClick={confirmEnd} aria-disabled={acting || undefined}>End booking</button>
                <Link className="btn btn-secondary w-full" to={detailsHref} state={{ focus: 'end-booking' }}>Keep booking</Link>
              </>
            } />
        </Modal>
      )}
    </>
  )
}
