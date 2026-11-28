import { Link } from 'react-router-dom'
import { organiserText } from '../bookings/bookingDisplay'
import { dateText, timeRangeText } from '../shared/campusTime'
import MessagePanel from '../shared/MessagePanel'
import Modal from '../shared/Modal'

/* "Decline invitation?" (Figma Join a room / decline-confirm, dashboard-decline-confirm and
   invitations-decline-confirm), as Subapp 1's InvitationDisplay.DeclineDialog: the booking in two lines, what declining
   does, then Decline invitation and Keep invitation. Each page shows it over itself at its own address, so Back closes
   it. Keep invitation and Escape go to keepTo, with focus back on the Decline button that opened it (focusId). */
export default function DeclineDialog({ invitation, keepTo, focusId, onDecline, onKeep }: {
  invitation: { title: string; roomName: string; startUtc: string; endUtc: string; organiserName: string | null }
  keepTo: string
  focusId: string
  onDecline: () => void
  onKeep: () => void
}) {
  return (
    <Modal titleId="decline-dialog-title" onClose={onKeep}>
      <MessagePanel type="dialog" title="Decline invitation?" titleId="decline-dialog-title" focusTitle
        details={[
          `${invitation.title} · ${invitation.roomName}`,
          `${dateText(invitation.startUtc)} · ${timeRangeText(invitation.startUtc, invitation.endUtc)}`,
        ]}
        description={`This releases your reserved seat. ${organiserText(invitation.organiserName)} can invite you again.`}
        actions={
          <>
            <button type="button" className="btn btn-primary w-full" onClick={onDecline}>Decline invitation</button>
            <Link className="btn btn-secondary w-full" to={keepTo} state={{ focus: focusId }}>Keep invitation</Link>
          </>
        } />
    </Modal>
  )
}
