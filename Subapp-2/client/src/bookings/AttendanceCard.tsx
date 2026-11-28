import { Link } from 'react-router-dom'
import type { CardView } from './attendanceDisplay'

/* Attendance card (Figma Booking / Attendance status), as Subapp 1's _AttendanceStatus: the title, one sentence and at
   most one action. Check in and Rejoin are the Overview's only Primary button and act straight away. Check out is
   Secondary and opens its dialog at checkOutTo, and closing the dialog brings focus back to it. The title can take
   focus, so a finished action can move focus here when its button is gone. busy marks a press on its way, so a
   second one does nothing. The button keeps focus, so it is aria-disabled rather than disabled. */
export default function AttendanceCard({ view, checkOutTo, busy, onCheckIn, onRejoin }: {
  view: CardView
  checkOutTo: string | null
  busy: boolean
  onCheckIn: () => void
  onRejoin: () => void
}) {
  return (
    <section className="attendance-card" aria-labelledby="attendance-title">
      <div className="attendance-text">
        <h2 id="attendance-title" className="attendance-title" tabIndex={-1}>{view.title}</h2>
        <p>{view.description}</p>
      </div>
      {view.action === 'checkIn' && (
        <button type="button" id="check-in" className="btn btn-primary w-full" onClick={onCheckIn} aria-disabled={busy || undefined}>
          Check in
        </button>
      )}
      {view.action === 'rejoin' && (
        <button type="button" id="rejoin" className="btn btn-primary w-full" onClick={onRejoin} aria-disabled={busy || undefined}>
          Rejoin
        </button>
      )}
      {view.action === 'checkOut' && checkOutTo && (
        <Link id="check-out" className="btn btn-secondary w-full" to={checkOutTo}>Check out</Link>
      )}
    </section>
  )
}
