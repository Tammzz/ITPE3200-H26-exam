import { Link } from 'react-router-dom'
import { tabHref, type BookingTab } from './bookingTab'

/* Overview, Members and Chat on the booking page (Figma Join a room / members and chat), as in Subapp 1's Details
   view. They are links with their own addresses, so Back returns to the last tab. The open one is marked with
   aria-current. Placed between the heading and the tab content, outside the content column, so the lines run edge to
   edge on mobile and tablet. Changing tab keeps focus on the tab that was chosen. */
export default function BookingTabs({ bookingId, tab, from }: { bookingId: number; tab: BookingTab; from: string | null }) {
  const tabs: { tab: BookingTab; label: string }[] = [
    { tab: 'overview', label: 'Overview' },
    { tab: 'members', label: 'Members' },
    { tab: 'chat', label: 'Chat' },
  ]
  return (
    <nav className="booking-tabs" aria-label="Booking">
      <div className="booking-tabs-row">
        {tabs.map(item => (
          <Link key={item.tab} className="booking-tab" to={tabHref(bookingId, item.tab, from)}
            aria-current={item.tab === tab ? 'page' : undefined}>
            <span>{item.label}</span>
          </Link>
        ))}
      </div>
    </nav>
  )
}
