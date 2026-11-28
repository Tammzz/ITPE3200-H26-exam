import { useEffect, useState, type FormEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { ApiError, type FieldErrors } from '../api/client'
import type { BookingResponse, ProgrammeOption, RoomOptionsResponse } from '../api/types'
import { getActivityOptions, getRoom, getRoomOptions } from '../rooms/roomService'
import { searchHref } from '../rooms/roomSearch'
import BackLink from '../shared/BackLink'
import Banner from '../shared/Banner'
import { campusValues, dateValueText } from '../shared/campusTime'
import Field from '../shared/Field'
import Icon from '../shared/Icon'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { useBookingDraft } from './BookingDraftContext'
import { draftFor, type BookingFormValues } from './draft'
import { ActivityFields, DateTimeSection, RoomSummary, type SummaryRoom } from './BookingFormParts'
import { bookingMessages, formBanner, textErrors } from './bookingMessages'
import { checkBooking, getBooking, updateBooking } from './bookingService'
import { readableDate, timeFieldErrors, validateEditTime, validateTime } from './bookingTime'
import { DraftUnavailablePage, StaleSelectionPage } from './SelectionUnavailablePage'

const number = (value: string | null) => (value !== null && /^\d+$/.test(value) ? Number(value) : null)

// What the form starts with, once its lists, room and (on Edit booking) saved booking have loaded.
interface Setup {
  values: BookingFormValues
  room: SummaryRoom
  options: RoomOptionsResponse
  programmes: ProgrammeOption[]
  booking: BookingResponse | null // Edit booking only
  errors: FieldErrors
  banner: string | null
  timeRefused: boolean
}

type Outcome = { setup: Setup } | { page: 'stale' | 'draftUnavailable' | 'closed' } | { failure: unknown }

/* Add booking details (Figma Book / create-form, Step 2 of 3) and Edit booking (Figma Manage / edit-form, edit-date,
   edit-refused and edit-locked), as Subapp 1's Bookings/Create and Bookings/Edit. One component, as the two views
   share their partials. Invite students on Add booking details comes with the invitation pages.
   - Add booking details opens with the room, date and times from the address. Review booking checks the form here
     with Subapp 1's rules, then with the API (POST /api/bookings/check), and opens Check your booking. Nothing is
     saved until Confirm booking.
   - Edit booking opens with the saved booking. Save changes checks the form, then saves it (PUT).
   - Change room and the room link keep what was typed in the draft, and Book a room or the room page brings it
     back with draftReturn=selection. Cancel there brings it back as it was (draftReturn=restore). */
export default function BookingFormPage({ mode }: { mode: 'create' | 'edit' }) {
  const { id } = useParams()
  const [params] = useSearchParams()
  const location = useLocation()
  const { draft } = useBookingDraft()
  const [outcome, setOutcome] = useState<{ key: string; outcome: Outcome } | null>(null)
  const bookingId = mode === 'edit' ? number(id ?? null) : null
  usePageTitle(mode === 'edit' ? 'Edit booking' : 'Add booking details')

  // Loaded again for each visit, so a return from Book a room starts from the draft and the new selection.
  const visitKey = location.key
  useEffect(() => {
    let current = true
    const finish = (result: Outcome) => { if (current) setOutcome({ key: visitKey, outcome: result }) }
    load(mode, bookingId, params, draftFor(draft, bookingId)).then(finish).catch(failure => finish({ failure }))
    return () => { current = false }
    // The draft is read once per visit: the form keeps its own copy while it is open.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [visitKey])

  if (mode === 'edit' && bookingId === null) return <ApiErrorPage error={new ApiError(404)} />
  const result = outcome?.key === visitKey ? outcome.outcome : null
  if (!result) return null
  if ('failure' in result) return <ApiErrorPage error={result.failure} />
  if ('page' in result) {
    if (result.page === 'closed') return <Navigate to={`/bookings/details/${bookingId}`} replace />
    return result.page === 'draftUnavailable'
      ? <DraftUnavailablePage bookingId={bookingId!} />
      : <StaleSelectionPage roomId={number(params.get('roomId'))} />
  }
  return <BookingForm key={visitKey} setup={result.setup} bookingId={bookingId} />
}

// The lists, the saved booking, the starting values and the room, with the draft and the address applied.
async function load(mode: 'create' | 'edit', bookingId: number | null, params: URLSearchParams,
  draft: ReturnType<typeof draftFor>): Promise<Outcome> {
  const [options, activityOptions, booking] = await Promise.all([
    getRoomOptions(), getActivityOptions(), bookingId !== null ? getBooking(bookingId) : Promise.resolve(null),
  ])

  // Only the organiser may edit, until the booking ends. A member gets Access denied, as from the API.
  if (booking && booking.access !== 'Organiser') return { failure: new ApiError(403) }
  if (booking && !booking.canEdit) return { page: 'closed' }

  const draftReturn = params.get('draftReturn')
  if ((draftReturn === 'restore' || draftReturn === 'selection') && !draft) {
    return { page: mode === 'edit' ? 'draftUnavailable' : 'stale' }
  }

  let values: BookingFormValues
  if (draft) values = { ...draft.values }
  else if (booking) values = savedValues(booking)
  else values = {
    roomId: number(params.get('roomId')) ?? 0, title: '', description: '', date: '', start: '', end: '',
    visibility: 'Private', activityProgramme: '', courseCode: '',
  }

  // The selection from the address. On Cancel (restore) nothing in the address applies.
  const sent = (name: string) => draftReturn !== 'restore' && params.has(name)
  if (sent('roomId')) values.roomId = number(params.get('roomId')) ?? 0
  if (sent('date')) values.date = params.get('date') ?? ''
  if (sent('start')) values.start = params.get('start') ?? ''
  if (sent('end')) values.end = params.get('end') ?? ''
  let timeSent = sent('date') || sent('start') || sent('end')

  // Once the room and time are locked, the form shows the saved ones whatever the address or draft says.
  if (booking?.roomAndTimeLocked) {
    const saved = savedValues(booking)
    values = { ...values, roomId: saved.roomId, date: saved.date, start: saved.start, end: saved.end }
    timeSent = false
  }
  values.date = readableDate(values.date) ?? ''

  // The room summary: the booking's own room, or the chosen one. An unknown room is Not found.
  const room: SummaryRoom = booking && values.roomId === booking.room.roomId
    ? booking.room
    : await getRoom(values.roomId, { date: values.date || options.today })

  /* On Edit booking a date or time from the address is checked straight away with the edit rules, as Subapp 1 does.
     A refused Confirm booking brings the API's messages back in the draft. */
  let errors: FieldErrors = draft?.refusal?.fieldErrors ?? {}
  let banner = draft?.refusal?.banner ?? null
  if (booking && timeSent) {
    const saved = savedValues(booking)
    const timeErrors = validateEditTime(options, values.date || null, values.start || null, values.end || null, saved.date, saved.start)
    errors = timeFieldErrors(timeErrors)
    banner = formBanner(values.title, errors, true, timeErrors)
  }

  return {
    setup: {
      values, room, options, programmes: activityOptions.programmes, booking, errors, banner,
      timeRefused: draft?.refusal?.timeRefused ?? false,
    },
  }
}

// A saved booking as form values, with its UTC times as a campus date, start and end.
function savedValues(booking: BookingResponse): BookingFormValues {
  const start = campusValues(booking.startUtc)
  return {
    roomId: booking.room.roomId, title: booking.title, description: booking.description ?? '',
    date: start.date, start: start.time, end: campusValues(booking.endUtc).time, visibility: booking.visibility ?? 'Private',
    activityProgramme: booking.activityProgramme ?? '', courseCode: booking.courseCode ?? '',
  }
}

function BookingForm({ setup, bookingId }: { setup: Setup; bookingId: number | null }) {
  const navigate = useNavigate()
  const { setDraft } = useBookingDraft()
  const { options, programmes, booking, room } = setup
  const isEdit = booking !== null
  const locked = booking?.roomAndTimeLocked ?? false

  const [values, setValues] = useState(setup.values)
  const [errors, setErrors] = useState(setup.errors)
  const [banner, setBanner] = useState(setup.banner)
  const [timeRefused, setTimeRefused] = useState(setup.timeRefused)
  // Each refusal shows the banner afresh, so screen readers announce it again even when the text is the same.
  const [attempt, setAttempt] = useState(0)
  const [submitting, setSubmitting] = useState(false)
  const [failure, setFailure] = useState<{ error: unknown; mayHaveSaved: boolean } | null>(null)

  // The Date & time card opens by itself while the times are missing, off the lists or refused.
  const timesNeedFixing = (shown: BookingFormValues, fieldErrors: FieldErrors) =>
    !shown.date || !options.startTimes.includes(shown.start) || !options.endTimes.includes(shown.end)
    || ['date', 'start', 'end'].some(field => fieldErrors[field])
  const [timeOpen, setTimeOpen] = useState(setup.timeRefused || timesNeedFixing(setup.values, setup.errors))

  if (failure) return <ApiErrorPage error={failure.error} changeMayHaveSaved={failure.mayHaveSaved} />

  const change = (update: Partial<BookingFormValues>) => setValues(previous => ({ ...previous, ...update }))
  const courseCodes = programmes.find(option => option.value === values.activityProgramme)?.courses.map(course => course.code) ?? []

  function refuse(fieldErrors: FieldErrors, message: string | null, refusedTimes = false) {
    setErrors(fieldErrors)
    setBanner(message)
    setTimeRefused(refusedTimes)
    setAttempt(count => count + 1)
    if (refusedTimes || timesNeedFixing(values, fieldErrors)) setTimeOpen(true)
    window.scrollTo(0, 0) // The banner is at the top of the form
  }

  // The values as the API takes them: empty optional fields as null.
  const request = () => ({
    roomId: values.roomId, title: values.title, description: values.description || null,
    date: values.date || null, start: values.start || null, end: values.end || null, visibility: values.visibility,
    activityProgramme: values.activityProgramme || null, courseCode: values.courseCode || null,
  })

  // Change room and the room link: the draft keeps what was typed while the student chooses another room or time.
  function leaveFor(path: '/rooms' | `/rooms/details/${number}`) {
    setDraft({ bookingId, values })
    navigate(searchHref(path, {
      date: values.date || undefined, start: values.start || undefined, end: values.end || undefined,
      bookingId, draftReturn: 'selection',
    }))
  }

  async function submit(event: FormEvent) {
    event.preventDefault()
    if (submitting) return

    // Subapp 1's form rules first, with the edit rules on Edit booking.
    const saved = booking ? savedValues(booking) : null
    const timeErrors = saved
      ? validateEditTime(options, values.date || null, values.start || null, values.end || null, saved.date, saved.start)
      : validateTime(options, values.date || null, values.start || null, values.end || null)
    const fieldErrors = { ...textErrors(values, courseCodes), ...timeFieldErrors(timeErrors) }
    if (Object.keys(fieldErrors).length > 0) {
      refuse(fieldErrors, formBanner(values.title, fieldErrors, isEdit, timeErrors))
      return
    }

    setSubmitting(true)
    try {
      if (isEdit) await save()
      else await review()
    } finally {
      setSubmitting(false)
    }
  }

  // Review booking: the API runs the same checks without saving, then Check your booking opens.
  async function review() {
    try {
      await checkBooking({ ...request(), invitees: [] })
      setDraft({ bookingId: null, values })
      navigate('/bookings/review')
    } catch (error) {
      if (!(error instanceof ApiError)) throw error
      if (error.result === 'OrganiserBusy') refuse({}, bookingMessages.organiserBusy, true)
      else if (error.status === 400) refuse(error.fieldErrors, formBanner(values.title, error.fieldErrors, false))
      else if (error.status !== 401) setFailure({ error, mayHaveSaved: false })
    }
  }

  // Save changes: one save, which checks the room and clashes. Booking details then shows "Changes saved".
  async function save() {
    try {
      await updateBooking(bookingId!, request())
      setDraft(null)
      navigate(`/bookings/details/${bookingId}`, { state: { toast: bookingMessages.changesSaved } })
    } catch (error) {
      if (!(error instanceof ApiError)) throw error
      if (error.result === 'Clash') refuse({}, bookingMessages.editConflict)
      else if (error.result === 'RoomOrTimeChangeRefused') refuse({}, bookingMessages.changeRefused)
      // The booking ended while the form was open: Subapp 1 no longer offers Edit booking then.
      else if (error.result === 'BookingClosed') navigate(`/bookings/details/${bookingId}`, { replace: true })
      else if (error.status === 400) refuse(error.fieldErrors, formBanner(values.title, error.fieldErrors, true))
      else if (error.status !== 401) setFailure({ error, mayHaveSaved: error.status === 0 || error.status >= 500 })
    }
  }

  const heading = isEdit ? (
    <div className="page-heading">
      <h1>Edit booking</h1>
      <p className="page-lead">Update your booking details, then save your changes.</p>
    </div>
  ) : (
    <div className="page-heading">
      <p className="caption-caps">Step 2 of 3</p>
      <h1>Add booking details</h1>
      <p className="page-lead">Add a title and check your selected room and time.</p>
    </div>
  )

  const textFields = (
    <div className="booking-text-fields">
      {locked && <Banner type="information" message={bookingMessages.roomTimeLocked} />}
      {banner && <Banner key={attempt} type="error" message={banner} />}
      <Field id="title" label="Booking title" value={values.title} error={errors.title} onChange={title => change({ title })} />
      <Field id="description" label="Description (optional)" kind="textarea" value={values.description}
        error={errors.description} onChange={description => change({ description })} />
      <ActivityFields values={values} errors={errors} programmes={programmes} onChange={change} />
    </div>
  )

  const selectedRoom = (
    <section className="booking-selected booking-panel" aria-labelledby="selected-room-heading">
      <h2 id="selected-room-heading">Your selected room</h2>
      <RoomSummary room={room} />
      {!locked && <button type="button" className="btn btn-secondary w-full" onClick={() => leaveFor('/rooms')}>Change room</button>}
    </section>
  )

  const dateTime = (
    <DateTimeSection key={attempt} values={values} errors={errors} options={options} open={timeOpen} refused={timeRefused}
      isEdit={isEdit} onChange={change} onOpen={setTimeOpen} />
  )

  return (
    <>
      {isEdit ? (
        <BackLink label="Booking details" to={`/bookings/details/${bookingId}`} />
      ) : (
        // Mobile and tablet go back to the room page, desktop to Book a room. Both keep what was typed.
        <div className="back-row">
          <button type="button" className="back-link booking-back desktop:hidden" onClick={() => leaveFor(`/rooms/details/${values.roomId}`)}>
            <Icon name="back" /><span><span className="sr-only">Back to </span>Room {room.name}</span>
          </button>
          <button type="button" className="back-link booking-back max-desktop:hidden" onClick={() => leaveFor('/rooms')}>
            <Icon name="back" /><span><span className="sr-only">Back to </span>Book a room</span>
          </button>
        </div>
      )}

      <div className="page-content booking-page">
        {heading}

        {/* One form. Its grid areas change the layout for each width without repeating the fields. */}
        <form className="booking-form" onSubmit={submit} noValidate>
          <div className="booking-form-surface" aria-hidden="true"></div>
          {textFields}

          {isEdit ? (
            <>
              {/* Once the room and time are locked there is no Change room, and Date & time is read-only. */}
              <div className="booking-side">
                {selectedRoom}
                {locked && (
                  <section className="booking-panel booking-time-locked" aria-labelledby="booking-time-heading">
                    <h2 id="booking-time-heading">Date &amp; time</h2>
                    <div className="booking-time-summary">
                      <p className="icon-text"><Icon name="calendar" /><span>{dateValueText(values.date)}</span></p>
                      <p className="icon-text"><Icon name="clock" /><span>{values.start}–{values.end}</span></p>
                    </div>
                  </section>
                )}
              </div>
              {!locked && dateTime}
              <div className="booking-form-actions booking-form-actions-edit">
                {!locked && <p className="booking-note">Your current booking stays reserved until changes are saved.</p>}
                <div className="booking-edit-buttons">
                  <button type="submit" className="btn btn-primary">Save changes</button>
                  <Link className="btn btn-secondary" to={`/bookings/details/${bookingId}`}>Discard changes</Link>
                </div>
              </div>
            </>
          ) : (
            <>
              {selectedRoom}
              {dateTime}
              <div className="booking-form-actions">
                <button type="submit" className="btn btn-primary">Review booking</button>
              </div>
            </>
          )}
        </form>
      </div>
    </>
  )
}
