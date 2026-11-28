import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import type { RoomOptionsResponse, RoomResponse } from '../api/types'
import { getRoomOptions, searchRooms } from '../rooms/roomService'
import { searchHref } from '../rooms/roomSearch'
import Banner from '../shared/Banner'
import { minutesOf } from '../shared/campusTime'
import Field from '../shared/Field'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { dateOptions } from './bookingTime'

interface SelectionProps {
  lead: string
  banner: string
  roomId?: number | null
  date?: string | null
  start?: string | null
  end?: string | null
  withDraft?: boolean // The booking form's draft waits for the new room or time
}

/* The chosen room and time can't be booked any more (Figma Account / booking-unavailable: someone else took it, and
   booking-stale: the selection is no longer valid), as Subapp 1's SelectionUnavailable. Nothing was reserved.
   Room, Date and Time fill in Book a room's search, which checks them like any other address. After a clash the
   draft waits, so Continue to booking brings the typed details back. */
export function SelectionUnavailablePage({ lead, banner, roomId = null, date = null, start = null, end = null, withDraft = false }: SelectionProps) {
  usePageTitle('Book a room')
  const navigate = useNavigate()
  const [options, setOptions] = useState<RoomOptionsResponse | null>(null)
  const [rooms, setRooms] = useState<RoomResponse[] | null>(null)
  const [failure, setFailure] = useState<unknown>(null)
  const [chosenRoom, setChosenRoom] = useState(roomId?.toString() ?? '')
  const [chosenDate, setChosenDate] = useState(date ?? '')
  const [chosenTime, setChosenTime] = useState(start && end ? `${start}-${end}` : '')

  // Every room, in name order: a search without filters lists them all.
  useEffect(() => {
    getRoomOptions()
      .then(loaded => {
        setOptions(loaded)
        return searchRooms(loaded.defaultSelection)
      })
      .then(response => setRooms([...response.rooms].sort((a, b) => a.name.localeCompare(b.name))))
      .catch(setFailure)
  }, [])

  if (failure) return <ApiErrorPage error={failure} />

  // The time ranges keep the length of the lost selection, two hours when it isn't known, in half-hour steps.
  const length = (minutesOf(end) ?? 0) - (minutesOf(start) ?? 0) > 0 ? minutesOf(end)! - minutesOf(start)! : 120
  const ranges = (options?.startTimes ?? [])
    .map(rangeStart => ({ start: rangeStart, end: options!.endTimes.find(time => minutesOf(time)! - minutesOf(rangeStart)! === length) }))
    .filter((range): range is { start: string; end: string } => range.end !== undefined)

  function submit(event: FormEvent) {
    event.preventDefault()
    const [rangeStart, rangeEnd] = chosenTime ? chosenTime.split('-') : [null, null]
    navigate(searchHref('/rooms', {
      roomId: chosenRoom ? Number(chosenRoom) : null,
      date: chosenDate || undefined,
      start: rangeStart ?? undefined,
      end: rangeEnd ?? undefined,
      draftReturn: withDraft ? 'selection' : null,
    }))
  }

  return (
    <div className="page-content account-page">
      <div className="page-heading">
        <h1>Book a room</h1>
        <p className="page-lead">{lead}</p>
      </div>

      <form className="account-content" onSubmit={submit} noValidate>
        <Banner type="error" message={banner} />
        <Field id="roomId" label="Room" kind="select" value={chosenRoom} onChange={setChosenRoom}
          options={[{ value: '', label: 'Select room' }, ...(rooms ?? []).map(room => ({ value: String(room.roomId), label: room.name }))]} />
        <Field id="date" label="Date" kind="select" icon="calendar" value={chosenDate} onChange={setChosenDate}
          options={[{ value: '', label: 'Select date' }, ...(options ? dateOptions(options, chosenDate || null) : [])]} />
        <Field id="time" label="Time" kind="select" value={chosenTime} onChange={setChosenTime}
          options={[{ value: '', label: 'Select time' }, ...ranges.map(range => ({ value: `${range.start}-${range.end}`, label: `${range.start}–${range.end}` }))]} />
        <button type="submit" className="btn btn-primary w-full">Find available rooms</button>
      </form>
    </div>
  )
}

// The booking form's draft is gone (a reload) on the way to a new booking: Subapp 1's booking-stale state.
export function StaleSelectionPage({ roomId = null }: { roomId?: number | null }) {
  return (
    <SelectionUnavailablePage lead="Choose a new date and time." roomId={roomId}
      banner="Your selected date or time is no longer valid. Choose a new slot. Nothing was reserved." />
  )
}

/* The draft of an edit is gone. The saved booking hasn't changed, so the page leads back to it, as Subapp 1's
   Booking draft unavailable page. No empty form is shown as if the typed values were recovered. */
export function DraftUnavailablePage({ bookingId }: { bookingId: number }) {
  usePageTitle('Booking draft unavailable')
  return (
    <div className="page-content booking-page">
      <h1>Booking draft unavailable</h1>
      <p>Your unsaved changes are unavailable or have expired. Your booking has not changed.</p>
      <Link className="btn btn-primary" to={`/bookings/details/${bookingId}`}>Booking details</Link>
    </div>
  )
}
