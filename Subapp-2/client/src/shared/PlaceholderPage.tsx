import { usePageTitle } from './Layout'

/* //TODO: S04T02 replaces this with Join a room.
   Until then the header link opens the page shell with its heading only. */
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
