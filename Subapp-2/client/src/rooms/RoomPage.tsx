import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { ApiError, type FieldErrors } from '../api/client'
import type { RoomOptionsResponse, RoomResponse } from '../api/types'
import { useAuth } from '../auth/AuthContext'
import { useBookingDraft } from '../bookings/BookingDraftContext'
import { draftFor } from '../bookings/draft'
import {
  dateOptions, resolveTime, roomUnavailable, timeBanner, timeErrorsFrom, timeFieldErrors, timeOptions, validateTime,
  withBlank,
} from '../bookings/bookingTime'
import { DraftUnavailablePage, StaleSelectionPage } from '../bookings/SelectionUnavailablePage'
import BackLink from '../shared/BackLink'
import Banner from '../shared/Banner'
import Field from '../shared/Field'
import InfoList from '../shared/InfoList'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { bookingFormHref, cancelHref, continueLabel, continueLink, selectionText, stepText } from './bookingLinks'
import { equipmentIcon, seatsText } from './roomDisplay'
import { checkAvailability, getRoom, getRoomOptions } from './roomService'
import { reserveNote, searchHref } from './roomSearch'
import { TimelineGrid } from './Timeline'
import { columnLabel, gridBlocks } from './timelineBlocks'

const number = (value: string | null) => (value !== null && /^\d+$/.test(value) ? Number(value) : null)

/* The room page (Figma Book a room / room, validation / time and pastDate), as Subapp 1's Rooms/Details: the room,
   its equipment, the date and times with the day's timeline, then Continue to booking. Desktop has no design for it,
   so it shows the same content in the narrow column.
   - A changed Date, Start or End updates the address and the timeline, and checks nothing.
   - Continue to booking checks the date and times with Subapp 1's rules, then asks the API whether the room is free.
     Problems show here with the values kept, under a banner. Otherwise the booking form opens, or Sign in for a guest.
   - With bookingId (Change room on Edit booking) that booking is left out, so its own time reads as free. */
export default function RoomPage() {
  const { id } = useParams()
  const roomId = number(id ?? null)
  const [params] = useSearchParams()
  const navigate = useNavigate()
  const { isSignedIn } = useAuth()
  const { draft } = useBookingDraft()
  const bookingId = number(params.get('bookingId'))
  const draftReturn = params.get('draftReturn')

  const [options, setOptions] = useState<RoomOptionsResponse | null>(null)
  const [room, setRoom] = useState<{ key: string; room: RoomResponse } | null>(null)
  const [failure, setFailure] = useState<unknown>(null)
  // After a refused Continue to booking: the values as sent, their messages and the banner.
  const [refusal, setRefusal] = useState<{ date: string; start: string; end: string; errors: FieldErrors; banner: string } | null>(null)
  const [checking, setChecking] = useState(false)

  useEffect(() => {
    getRoomOptions().then(setOptions).catch(setFailure)
  }, [])

  // A visit cleans the date and times up as Book a room does. A refused Continue keeps them as they were sent.
  const visit = options ? resolveTime(options, params.get('date'), params.get('start'), params.get('end')) : null
  const shown = refusal ?? visit

  const roomKey = roomId !== null && shown ? JSON.stringify({ date: shown.date, start: shown.start, end: shown.end, bookingId }) : null
  useEffect(() => {
    if (roomId === null || !roomKey) return
    let current = true
    getRoom(roomId, JSON.parse(roomKey))
      .then(loaded => { if (current) setRoom({ key: roomKey, room: loaded }) })
      .catch(error => { if (current) setFailure(error) })
    return () => { current = false }
  }, [roomId, roomKey])

  const loaded = room?.room
  usePageTitle(loaded ? `Room ${loaded.name}` : 'Room')

  if (roomId === null) return <ApiErrorPage error={new ApiError(404)} />
  if (failure) return <ApiErrorPage error={failure} />
  if (!options || !shown) return null

  const ownDraft = draftFor(draft, bookingId)
  if (draftReturn === 'selection' && !ownDraft) {
    return bookingId !== null ? <DraftUnavailablePage bookingId={bookingId} /> : <StaleSelectionPage roomId={roomId} />
  }

  // Any change of Date, Start or End reloads the timeline for the new values and clears an earlier refusal.
  function change(field: 'date' | 'start' | 'end', value: string) {
    setRefusal(null)
    navigate(searchHref(`/rooms/details/${roomId}`, { ...shown!, [field]: value, bookingId, draftReturn }), { replace: true })
  }

  function refuse(errors: FieldErrors, banner: string) {
    setRefusal({ date: shown!.date, start: shown!.start, end: shown!.end, errors, banner })
    window.scrollTo(0, 0) // The banner is at the top, as when Subapp 1 opens the page again
  }

  async function continueToBooking(event: FormEvent) {
    event.preventDefault()
    if (checking || !loaded) return
    const values = { date: shown!.date, start: shown!.start, end: shown!.end }

    // Subapp 1's date and time rules first, with its messages.
    const errors = validateTime(options!, values.date, values.start, values.end)
    if (errors.length > 0) {
      refuse(timeFieldErrors(errors), timeBanner(errors)!)
      return
    }

    // Then the API checks the same rules and whether the room is free. Saving the booking checks again later.
    setChecking(true)
    try {
      await checkAvailability(roomId!, { ...values, bookingId })
      const selection = { roomId: roomId!, ...values }
      const link = continueLink(isSignedIn, bookingFormHref(bookingId, selection, ownDraft !== null),
        selectionText(loaded.name, selection))
      navigate(link.to, { state: link.state })
    } catch (error) {
      if (error instanceof ApiError && error.result === 'Clash') refuse({}, roomUnavailable)
      else if (error instanceof ApiError && error.status === 400) {
        refuse(error.fieldErrors, timeBanner(timeErrorsFrom(error.fieldErrors)) ?? 'Check the highlighted fields.')
      } else setFailure(error)
    } finally {
      setChecking(false)
    }
  }

  const step = stepText(isSignedIn, bookingId, 1)
  const cancel = cancelHref(bookingId, ownDraft !== null)
  const note = reserveNote(bookingId)
  const errors = refusal?.errors ?? {}
  // The Selected block shows while the chosen time passed the checks and is free.
  const current = room?.key === roomKey ? loaded : null
  const selection = !refusal && current?.isFree ? { start: shown.start, end: shown.end } : null

  return (
    <>
      <BackLink label="Book a room" to={searchHref('/rooms', { ...shown, bookingId, draftReturn })} />
      <div className="page-content">
        <div className="room-page">
          {refusal && <Banner type="error" message={refusal.banner} />}

          {/* Room identity (Figma Room / Identity): the name, then campus, building and floor, and seats. */}
          <div className="room-identity">
            {step && <p className="caption-caps">{step}</p>}
            <h1>{loaded ? `Room ${loaded.name}` : 'Room'}</h1>
            {loaded && (
              <InfoList compact plain rows={[
                { icon: 'campus-and-area', text: loaded.campus },
                { icon: 'building-and-floor', text: `${loaded.building} · Floor ${loaded.floor}` },
                { icon: 'seat', text: seatsText(loaded.capacity) },
              ]} />
            )}
          </div>

          {/* The room's own equipment, one row each. A room without equipment has no section. */}
          {loaded && loaded.equipment.length > 0 && (
            <InfoList title="Equipment" rows={loaded.equipment.map(item => ({ icon: equipmentIcon(item), text: item }))} />
          )}

          <form className="room-booking" onSubmit={continueToBooking} noValidate>
            <section className="room-availability" id="availability" aria-labelledby="availability-title">
              <h2 className="room-availability-title" id="availability-title">Availability</h2>

              {/* After a refused Continue the dropdowns keep what was sent, such as a past date, next to its message. */}
              <Field id="date" label="Date" kind="select" icon="calendar" value={shown.date} error={errors.date}
                onChange={value => change('date', value)}
                options={refusal && !shown.date ? withBlank(dateOptions(options, null)) : dateOptions(options, shown.date)} />
              <div className="field-row">
                <Field id="start" label="Start" kind="select" value={shown.start} error={errors.start}
                  onChange={value => change('start', value)}
                  options={timeOptions(options, options.startTimes, refusal ? shown.start : undefined)} />
                <Field id="end" label="End" kind="select" value={shown.end} error={errors.end}
                  onChange={value => change('end', value)}
                  options={timeOptions(options, options.endTimes, refusal ? shown.end : undefined)} />
              </div>

              {/* The chosen day from 08:00 to 22:00 with this room's blocks. */}
              {loaded && (
                <TimelineGrid hours={options} columnCount={1} dividers={false} columns={[{
                  label: columnLabel(loaded.name, shown.date),
                  blocks: gridBlocks(options, loaded.blocks, shown.date, selection),
                }]} />
              )}
            </section>

            {/* "Sign in to book room" for a guest: the same checks run, then Sign in opens with the form as its return. */}
            <button type="submit" className="btn btn-primary w-full">{continueLabel(isSignedIn)}</button>
            {note && <p className="reserve-note">{note}</p>}
            {cancel && <Link className="btn btn-text" to={cancel}>Cancel</Link>}
          </form>
        </div>
      </div>
    </>
  )
}
