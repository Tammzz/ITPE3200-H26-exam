import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { ApiError } from '../api/client'
import type { ProgrammeOption, RoomResponse } from '../api/types'
import { getActivityOptions, getRoom } from '../rooms/roomService'
import BackLink from '../shared/BackLink'
import { dateValueText } from '../shared/campusTime'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { useBookingDraft } from './BookingDraftContext'
import { draftFor, inviteeErrors, withoutInviteeErrors } from './draft'
import { activityText, receiptTimeText, visibilityText } from './bookingDisplay'
import { bookingMessages, formBanner } from './bookingMessages'
import { createBooking } from './bookingService'
import { BookingOverview } from './Receipt'
import { SelectionUnavailablePage, StaleSelectionPage } from './SelectionUnavailablePage'

/* Check your booking (Figma Book / review, Step 3 of 3), as Subapp 1's Bookings/Review: the draft as a receipt, then
   Confirm booking. Nothing is reserved until then. The API checked the form when Review booking opened this page.
   Confirm booking checks everything again and saves:
   - Saved: Room reserved opens with the saved booking.
   - Field problems or a busy organiser: Add booking details comes back with the messages and the values kept. An
     invited student who can no longer be invited, or a group that no longer fits, is marked there as on Review.
   - Clash: someone booked the room in the meantime. The page offers another room or time, and the draft waits. */
export default function ReviewPage() {
  usePageTitle('Check your booking')
  const navigate = useNavigate()
  const { draft: anyDraft, setDraft } = useBookingDraft()
  const draft = draftFor(anyDraft, null)
  const [room, setRoom] = useState<RoomResponse | null>(null)
  const [programmes, setProgrammes] = useState<ProgrammeOption[] | null>(null)
  const [failure, setFailure] = useState<{ error: unknown; mayHaveSaved: boolean } | null>(null)
  const [clash, setClash] = useState(false)
  const [saving, setSaving] = useState(false)

  const roomId = draft?.values.roomId
  const date = draft?.values.date
  useEffect(() => {
    if (!roomId || !date) return
    Promise.all([getRoom(roomId, { date }), getActivityOptions()])
      .then(([loadedRoom, options]) => {
        setRoom(loadedRoom)
        setProgrammes(options.programmes)
      })
      .catch(error => setFailure({ error, mayHaveSaved: false }))
  }, [roomId, date])

  // The draft is gone after a reload: nothing was reserved, so the student picks the slot again.
  if (!draft) return <StaleSelectionPage />
  if (failure) return <ApiErrorPage error={failure.error} changeMayHaveSaved={failure.mayHaveSaved} />
  const { values } = draft

  if (clash && room) {
    return (
      <SelectionUnavailablePage lead="Choose another time or room." withDraft roomId={room.roomId} date={values.date}
        start={values.start} end={values.end}
        banner={`${room.name} is no longer available at ${values.start}–${values.end}. Nothing was reserved.`} />
    )
  }

  async function confirm() {
    if (saving) return
    setSaving(true)
    try {
      const created = await createBooking({
        roomId: values.roomId, title: values.title, description: values.description || null, date: values.date,
        start: values.start, end: values.end, visibility: values.visibility,
        activityProgramme: values.activityProgramme || null, courseCode: values.courseCode || null,
        invitees: values.invitees.map(invitee => invitee.email),
      })
      setDraft(null)
      navigate(`/bookings/confirmation/${created.bookingId}`, { replace: true })
    } catch (error) {
      if (!(error instanceof ApiError) || error.status === 401) return
      if (error.result === 'Clash') setClash(true)
      else if (error.result === 'OrganiserBusy' || error.status === 400) {
        // Back to Add booking details with everything kept. The times open when the organiser is busy then.
        const busy = error.result === 'OrganiserBusy'
        const others = withoutInviteeErrors(error.fieldErrors)
        setDraft({
          ...draft!,
          refusal: {
            fieldErrors: busy ? {} : { ...others, ...inviteeErrors(error.fieldErrors, null) },
            banner: busy ? bookingMessages.organiserBusy : formBanner(values.title, others, false),
            timeRefused: busy,
          },
        })
        navigate('/bookings/create?draftReturn=restore')
      } else setFailure({ error, mayHaveSaved: error.status === 0 || error.status >= 500 })
    } finally {
      setSaving(false)
    }
  }

  return (
    <>
      <BackLink label="Add booking details" to="/bookings/create?draftReturn=restore" />
      <div className="page-content booking-page">
        <div className="page-heading">
          <p className="caption-caps">Step 3 of 3</p>
          <h1>Check your booking</h1>
          <p className="page-lead">Make sure everything is right. Nothing is reserved until you confirm.</p>
        </div>
        {room && programmes && (
          <>
            <BookingOverview rows={{
              title: values.title,
              description: values.description,
              roomName: room.name,
              dateText: dateValueText(values.date),
              timeText: receiptTimeText(values.start, values.end),
              visibility: visibilityText(values.visibility),
              activity: activityText(programmes, values.activityProgramme || null, values.courseCode || null),
              invited: values.invitees.map(invitee => invitee.name).join(', ') || null,
            }} />
            <div className="booking-review-actions">
              <button type="button" className="btn btn-primary" onClick={confirm}>Confirm booking</button>
            </div>
          </>
        )}
      </div>
    </>
  )
}
