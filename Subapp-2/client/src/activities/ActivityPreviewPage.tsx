import { useCallback, useEffect, useRef, useState } from 'react'
import { Link, Navigate, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { ApiError } from '../api/client'
import type { ActivityPreviewResponse, ProgrammeOption } from '../api/types'
import { courseText } from '../bookings/bookingDisplay'
import { getActivityOptions } from '../rooms/roomService'
import BackLink from '../shared/BackLink'
import Banner from '../shared/Banner'
import { dateText, timeRangeText } from '../shared/campusTime'
import InfoList, { type InfoRow } from '../shared/InfoList'
import { usePageTitle } from '../shared/Layout'
import { AccessDeniedPage, ApiErrorPage } from '../shared/StatusPages'
import { seatsAvailableText } from './activitySearch'
import { getActivity, joinBooking } from './activityService'
import { ActivityClosedPage, ActivityNotFoundPage } from './ActivityStatusPage'

// The banners after a refused join, as Subapp 1 words them.
const refusals: Record<string, string> = {
  Full: 'This activity is full. The last available seat has been taken.',
  Conflict: 'You have another joined booking at this time. Choose a different activity.',
}

/* The activity preview (Figma Join a room / preview, full, conflict and joining), as Subapp 1's Activities/Preview:
   what the activity is, with no members, chat or description, and Join activity. A full activity shows a disabled
   "Activity full" instead. The address keeps the search, so the back link and Back to activities return to the same
   results. Students who already have a place go elsewhere, as in Subapp 1:
   - a member, former member or the organiser to the booking page;
   - a student with an invitation to the invitation preview;
   - an ended or released booking shows its closed page, whatever the student's place.
   The booking page sends a student who isn't a member here as well. */
export default function ActivityPreviewPage() {
  const { id } = useParams()
  const bookingId = /^\d+$/.test(id ?? '') ? Number(id) : null
  const [params] = useSearchParams()
  const navigate = useNavigate()

  const [preview, setPreview] = useState<ActivityPreviewResponse | null>(null)
  const [programmes, setProgrammes] = useState<ProgrammeOption[]>([])
  const [failure, setFailure] = useState<{ error: unknown; mayHaveSaved: boolean } | null>(null)
  const [banner, setBanner] = useState<string | null>(null)
  const [joining, setJoining] = useState(false)
  const bannerRef = useRef<HTMLDivElement>(null)
  usePageTitle('Activity preview')

  const load = useCallback((id: number) => Promise.all([getActivity(id), getActivityOptions()])
    .then(([loaded, options]) => {
      setPreview(loaded)
      setProgrammes(options.programmes)
    }), [])

  useEffect(() => {
    if (bookingId === null) return
    load(bookingId).catch(error => setFailure({ error, mayHaveSaved: false }))
  }, [bookingId, load])

  // A refused join: focus moves to the banner, because Activity full replaces the button that had focus.
  useEffect(() => {
    if (banner) bannerRef.current?.focus()
  }, [banner])

  if (bookingId === null) return <ActivityNotFoundPage />
  if (failure) {
    const error = failure.error
    return error instanceof ApiError && error.status === 404
      ? <ActivityNotFoundPage />
      : <ApiErrorPage error={error} changeMayHaveSaved={failure.mayHaveSaved} />
  }
  if (!preview) return null

  if (preview.status !== 'Open') return <ActivityClosedPage released={preview.status === 'Released'} />
  if (preview.studentStatus === 'Joined' || preview.studentStatus === 'CheckedOut') {
    return <Navigate replace to={`/bookings/details/${preview.bookingId}?from=activities`} />
  }
  //TODO: S06T02 opens the invitation preview here. Until then an invited student gets Access denied, as before.
  if (preview.studentStatus === 'Invited') return <AccessDeniedPage />

  const searchQuery = params.toString()
  const searchHref = searchQuery ? `/activities?${searchQuery}` : '/activities'

  // Room, location, date and time, the programme and course when the activity has them, and the free seats.
  const rows: InfoRow[] = [
    { icon: 'room', text: `Room ${preview.roomName}` },
    { icon: 'campus-and-area', text: `${preview.campus} · ${preview.building} · Floor ${preview.floor}` },
    { icon: 'date-and-time', text: `${dateText(preview.startUtc)} · ${timeRangeText(preview.startUtc, preview.endUtc)}` },
  ]
  if (preview.activityProgramme) rows.push({ icon: 'status-information', text: preview.activityProgramme })
  if (preview.courseCode) rows.push({ icon: 'status-information', text: courseText(programmes, preview.courseCode) })
  rows.push({ icon: 'seat', text: seatsAvailableText(preview.seatsReserved, preview.capacity) })

  /* Join activity. The API checks the seat, an overlapping booking and the state again in one transaction.
     A join opens the booking page with "You joined …". A full or overlapping activity reads the preview again and
     says why; an ended one then shows its closed page. While the join is sent, the button says "Joining…" and
     ignores another press. It keeps focus, so it is marked aria-disabled rather than disabled. */
  async function join() {
    if (joining || !preview) return
    setJoining(true)
    try {
      const { result } = await joinBooking(preview.bookingId)
      const notice = result === 'Joined' ? `You joined ${preview.title}.`
        : result === 'Rejoined' ? `You rejoined ${preview.title}.`
          : 'You have already joined this activity.'
      navigate(`/bookings/details/${preview.bookingId}?from=activities`, { state: { notice } })
    } catch (error) {
      if (!(error instanceof ApiError) || error.status === 0 || error.status >= 500) {
        setFailure({ error, mayHaveSaved: true })
      } else if (error.status === 409) {
        // Full, Conflict, BookingClosed, or AlreadyInvited (the invitation preview, see the TODO above).
        await load(preview.bookingId).catch(loadError => setFailure({ error: loadError, mayHaveSaved: false }))
        setBanner(refusals[error.result ?? ''] ?? null)
      } else if (error.status !== 401) {
        setFailure({ error, mayHaveSaved: false })
      }
    } finally {
      setJoining(false)
    }
  }

  return (
    <>
      <BackLink label="Join a room" to={searchHref} />
      <div className="page-content activity-preview">
        <div className="page-heading">
          <h1>Activity preview</h1>
          <p className="page-lead">Review the activity before joining.</p>
        </div>

        <div className="activity-preview-body">
          {banner && <div ref={bannerRef} tabIndex={-1}><Banner type="error" message={banner} /></div>}

          <section className="activity-preview-card">
            <InfoList title={preview.title} rows={rows} />
          </section>

          <p className="activity-preview-note">Participant details and chat are available after you join.</p>

          <div className="activity-preview-actions">
            {preview.isFull ? (
              <button type="button" className="btn btn-primary w-full" disabled>Activity full</button>
            ) : (
              <button type="button" className="btn btn-primary w-full" onClick={join} aria-disabled={joining || undefined}>
                {joining ? 'Joining…' : 'Join activity'}
              </button>
            )}
            <Link className="btn btn-secondary w-full" to={searchHref}>Back to activities</Link>
          </div>
        </div>
      </div>
    </>
  )
}
