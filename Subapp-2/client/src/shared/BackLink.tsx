import { Link } from 'react-router-dom'
import Icon from './Icon'

/* Back navigation (Figma Navigation / Back row and Back link), as Subapp 1's _BackLink: a full-width row with a
   divider on mobile and tablet, a plain link above the page title on desktop. Place it before the page content.
   The label on screen is the destination's name. Screen readers also hear that it goes back. */
export default function BackLink({ label, to }: { label: string; to: string }) {
  return (
    <div className="back-row">
      <Link className="back-link" to={to}>
        <Icon name="back" />
        <span><span className="sr-only">Back to </span>{label}</span>
      </Link>
    </div>
  )
}
