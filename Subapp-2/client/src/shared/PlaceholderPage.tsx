import { usePageTitle } from './Layout'

/* //TODO: S03T03, S03T04 and S04T02 replace these with Book a room, My bookings and Join a room.
   Until then the header links and the page after sign-out open the page shell with its heading only. */
export default function PlaceholderPage({ title }: { title: string }) {
  usePageTitle(title)
  return (
    <div className="page-content">
      <div className="page-heading">
        <h1>{title}</h1>
      </div>
    </div>
  )
}
