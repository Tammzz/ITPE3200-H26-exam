import { useEffect, useRef, useState } from 'react'
import { Link, Navigate, useLocation, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { ApiError } from '../api/client'
import type { ActivityPreviewResponse, ProgrammeOption } from '../api/types'
import { previewRows } from '../activities/activitySearch'
import { getActivity } from '../activities/activityService'
import { ActivityClosedPage, ActivityNotFoundPage } from '../activities/ActivityStatusPage'
import { stateText } from '../auth/returnPath'
import { getActivityOptions } from '../rooms/roomService'
import BackLink from '../shared/BackLink'
import Banner from '../shared/Banner'
import InfoList from '../shared/InfoList'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { sendDecline } from './decline'
import DeclineDialog from './DeclineDialog'
import {
  acceptedHref, invitationHref, invitationMessages, invitationOrigin, readInvitationFrom,
} from './invitationOrigin'
import { acceptInvitation } from './invitationService'

// The preview with the programme and course lists for its labels.
const loadPreview = (bookingId: number) => Promise.all([getActivity(bookingId), getActivityOptions()])

/* The invitation preview (Figma Join a room / invitation-preview, invited, invite-overlap, invite-expired and
   decline-confirm), as Subapp 1's Invitations/Preview: the activity as on the activity preview, with "Your seat is
   reserved …", Accept invitation, Decline invitation and the back button. ?from= says where it was opened (see
   invitationOrigin), and ?decline=true shows "Decline invitation?" over it, so Back closes the dialog.
   Students without a pending invitation go elsewhere, as in Subapp 1:
   - a member, former member or the organiser to the booking page;
   - anyone else to the activity preview, which shows a Public booking or Page not found;
   - an ended or released booking shows its closed page, and a hidden one Page not found.
   The booking page sends a student who may see the booking but isn't a member here first, so an invitee keeps the
   back link for where they came from.
   - Accept: opens the booking page with "You accepted the invitation to …". An overlapping booking keeps the preview
     with Subapp 1's banner, which takes focus. An invitation that ran out shows the expired warning with only the
     back button.
   - Decline: returns to where the preview was opened, with "Invitation declined" where that page shows it. */
export default function InvitationPreviewPage() {
  const { id } = useParams()
  const bookingId = /^\d+$/.test(id ?? '') ? Number(id) : null
  const [params] = useSearchParams()
  const location = useLocation()
  const navigate = useNavigate()
  const from = readInvitationFrom(params.get('from'))
  const origin = invitationOrigin(from)
  const declining = params.get('decline') === 'true'

  const [preview, setPreview] = useState<ActivityPreviewResponse | null>(null)
  const [programmes, setProgrammes] = useState<ProgrammeOption[]>([])
  const [failure, setFailure] = useState<{ error: unknown; mayHaveSaved: boolean } | null>(null)
  const [refusal, setRefusal] = useState(0) // Counts refused accepts, so each banner takes focus and is read again
  const [expired, setExpired] = useState<ActivityPreviewResponse | null>(null)
  const [busy, setBusy] = useState(false) // An accept or decline is on its way, so a second press does nothing
  const bannerRef = useRef<HTMLDivElement>(null)
  const invited = preview?.status === 'Open' && preview.studentStatus === 'Invited' && !expired
  usePageTitle(declining && invited ? 'Decline invitation?' : 'Invitation preview')

  useEffect(() => {
    if (bookingId === null) return
    loadPreview(bookingId)
      .then(([loaded, options]) => {
        setPreview(loaded)
        setProgrammes(options.programmes)
      })
      .catch(error => setFailure({ error, mayHaveSaved: false }))
  }, [bookingId])

  // A refused accept or the expired warning: focus moves to the banner, which says what happened.
  useEffect(() => {
    if (refusal > 0 || expired) bannerRef.current?.focus()
  }, [refusal, expired])

  // Keep invitation and Escape: focus returns to Decline invitation once the page behind is no longer inert.
  const returnFocus = stateText(location.state, 'focus')
  useEffect(() => {
    if (!preview || !returnFocus) return
    const timer = window.setTimeout(() => document.getElementById(returnFocus)?.focus(), 0)
    return () => window.clearTimeout(timer)
  }, [preview, returnFocus, location.key])

  const back = { label: origin.label, to: origin.to }
  const button = { label: origin.button, to: origin.to }
  if (bookingId === null) return <ActivityNotFoundPage back={back} button={button} />
  if (failure) {
    const { error } = failure
    return error instanceof ApiError && error.status === 404
      ? <ActivityNotFoundPage back={back} button={button} />
      : <ApiErrorPage error={error} changeMayHaveSaved={failure.mayHaveSaved} />
  }
  if (!preview) return null

  /* The expired warning names the start and the organiser from the preview the page showed. The invitation is gone,
     so a Private booking is hidden now: the seats are read again only when the booking is still visible (Public). */
  async function showExpired(shown: ActivityPreviewResponse) {
    const current = await getActivity(shown.bookingId).catch(() => null)
    setExpired(current ? { ...shown, seatsReserved: current.seatsReserved, capacity: current.capacity } : shown)
  }

  // Reads the preview again, which then shows the closed page, Page not found or the student's new place.
  const reload = (id: number) => getActivity(id)
    .then(setPreview)
    .catch(error => setFailure({ error, mayHaveSaved: false }))

  if (!expired) {
    if (preview.status !== 'Open') return <ActivityClosedPage released={preview.status === 'Released'} back={back} button={button} />
    if (preview.studentStatus === 'Joined' || preview.studentStatus === 'CheckedOut') {
      return <Navigate replace to={acceptedHref(preview.bookingId, from)} />
    }
    if (preview.studentStatus !== 'Invited') return <Navigate replace to={`/activities/${preview.bookingId}`} />
  }

  /* Accept invitation. The API checks the invitation, its expiry, the ending and an overlapping booking in one
     transaction. While it is sent the button says "Accepting…" and ignores another press. It keeps focus, so it is
     marked aria-disabled rather than disabled. */
  async function accept() {
    if (busy || !preview) return
    setBusy(true)
    try {
      const { result } = await acceptInvitation(preview.bookingId)
      const notice = result === 'Accepted' ? invitationMessages.accepted(preview.title) : invitationMessages.alreadyJoined
      navigate(acceptedHref(preview.bookingId, from), { replace: true, state: { notice } })
    } catch (error) {
      if (!(error instanceof ApiError) || error.status === 0 || error.status >= 500) {
        setFailure({ error, mayHaveSaved: true })
      } else if (error.result === 'Conflict') {
        await reload(preview.bookingId)
        setRefusal(count => count + 1)
      } else if (error.result === 'InvitationExpired') {
        await showExpired(preview)
      } else if (error.result === 'BookingClosed') {
        setPreview({ ...preview, status: error.body.bookingStatus === 'Released' ? 'Released' : 'Ended' })
      } else if (error.status !== 401) {
        setFailure({ error, mayHaveSaved: false })
      }
    } finally {
      setBusy(false)
    }
  }

  // Decline invitation in the dialog. The preview's address without the dialog replaces it whenever the page stays.
  async function decline() {
    if (busy || !preview) return
    setBusy(true)
    const outcome = await sendDecline(preview.bookingId)
    setBusy(false)
    const previewHref = invitationHref(preview.bookingId, from)
    if (outcome === 'declined') navigate(origin.to, { replace: true, state: { toast: invitationMessages.declined } })
    else if (outcome === 'member') navigate(acceptedHref(preview.bookingId, from), { replace: true })
    else if (outcome === 'expired') {
      navigate(previewHref, { replace: true })
      await showExpired(preview)
    } else if (outcome === 'gone') {
      navigate(previewHref, { replace: true })
      await reload(preview.bookingId)
    } else if (outcome !== 'signedOut') setFailure(outcome)
  }

  const keep = () => navigate(invitationHref(preview.bookingId, from), { state: { focus: 'decline-invitation' } })
  const shown = expired ?? preview

  return (
    <>
      <BackLink label={origin.label} to={origin.to} />
      <div className="page-content activity-preview">
        <div className="page-heading">
          <h1>Invitation preview</h1>
          <p className="page-lead">Review the activity before joining.</p>
        </div>

        <div className="activity-preview-body">
          <div ref={bannerRef} tabIndex={-1}>
            {expired ? <Banner type="warning" message={invitationMessages.expired(expired.startUtc, expired.organiserName)} />
              : refusal > 0 ? <Banner key={refusal} type="error" message={invitationMessages.conflict} />
                : <Banner type="information" message={invitationMessages.seatReserved} />}
          </div>

          <section className="activity-preview-card">
            <InfoList title={shown.title} rows={previewRows(shown, programmes)} />
          </section>

          {!expired && <p className="activity-preview-note">Participant details and chat are available after you join.</p>}

          <div className="activity-preview-actions">
            {!expired && (
              <>
                <button type="button" className="btn btn-primary w-full" onClick={accept} aria-disabled={busy || undefined}>
                  {busy && !declining ? 'Accepting…' : 'Accept invitation'}
                </button>
                <Link className="btn btn-secondary w-full" id="decline-invitation" to={invitationHref(preview.bookingId, from, true)}>
                  Decline invitation
                </Link>
              </>
            )}
            <Link className="btn btn-secondary w-full" to={origin.to}>{origin.button}</Link>
          </div>
        </div>
      </div>

      {declining && invited && (
        <DeclineDialog invitation={preview} keepTo={invitationHref(preview.bookingId, from)} focusId="decline-invitation"
          onDecline={decline} onKeep={keep} />
      )}
    </>
  )
}
