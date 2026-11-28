import { useEffect, useRef, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import type { InvitationCard } from '../api/types'
import { sendDecline } from './decline'
import { acceptedHref, invitationHref, invitationMessages, type InvitationFrom } from './invitationOrigin'

/* Decline invitation from a list (the Dashboard or the My bookings Invitations tab), with the dialog over the list at
   listHref plus decline={bookingId}. After the answer the list is read again and the dialog's address is replaced:
   - declined: the list with "Invitation declined", and focus on declinedFocusId (the card is gone);
   - expired: the list with the expired warning, which takes focus. Subapp 1 opens the expired preview instead, but
     here a Private booking is hidden once its invitation is removed, so the warning stays on the list;
   - member: the booking page; gone: the invitation preview, which shows the closed page or Page not found. */
export function useListDecline({ from, listHref, reload, declinedFocusId, onFailure }: {
  from: InvitationFrom
  listHref: string
  reload: () => Promise<void>
  declinedFocusId: string
  onFailure: (failure: { error: unknown; mayHaveSaved: boolean }) => void
}) {
  const navigate = useNavigate()
  const [busy, setBusy] = useState(false)
  const [expiredNotice, setExpiredNotice] = useState<string | null>(null)
  const pendingFocus = useRef<string | null>(null)

  /* Focus moves once the element is on screen and the dialog has closed. It waits a moment, so the page behind the
     dialog is no longer inert. */
  useEffect(() => {
    const id = pendingFocus.current
    const target = id ? document.getElementById(id) : null
    if (!target) return
    pendingFocus.current = null
    if (!target.matches('a[href], button, input, [tabindex]')) target.setAttribute('tabindex', '-1')
    window.setTimeout(() => target.focus(), 0)
  })

  async function decline(invitation: InvitationCard) {
    if (busy) return
    setBusy(true)
    const outcome = await sendDecline(invitation.bookingId)
    if (outcome === 'declined' || outcome === 'expired') {
      // A failed read here leaves the old list: the answer itself is already known.
      await reload().catch(() => {})
      setExpiredNotice(outcome === 'expired' ? invitationMessages.expired(invitation.startUtc, invitation.organiserName) : null)
      pendingFocus.current = outcome === 'expired' ? 'invitation-expired' : declinedFocusId
      navigate(listHref, { replace: true, state: outcome === 'declined' ? { toast: invitationMessages.declined } : undefined })
    } else if (outcome === 'member') {
      navigate(acceptedHref(invitation.bookingId, from), { replace: true })
    } else if (outcome === 'gone') {
      navigate(invitationHref(invitation.bookingId, from), { replace: true })
    } else if (outcome !== 'signedOut') {
      onFailure(outcome)
    }
    setBusy(false)
  }

  return { decline, expiredNotice }
}
