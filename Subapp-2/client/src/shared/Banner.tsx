import { Link } from 'react-router-dom'
import Icon from './Icon'

export type BannerType = 'error' | 'warning' | 'information'

export interface BannerContent {
  type: BannerType
  message: string
  // A link inside the sentence, such as "My bookings". Its text must appear in the message.
  link?: { text: string; to: string }
}

/* Inline feedback banner (Figma Feedback / Banner): a status icon and one sentence, as Subapp 1's _Banner.
   Only an error gets role="alert", so screen readers announce it as soon as it appears.
   Warnings and information are read in the normal page order. */
export default function Banner({ type, message, link }: BannerContent) {
  const linkAt = link ? message.indexOf(link.text) : -1

  return (
    <div className={`banner banner-${type}`} role={type === 'error' ? 'alert' : undefined}>
      <Icon name={`status-${type}`} />
      {link && linkAt >= 0 ? (
        <p className="banner-message">
          {message.slice(0, linkAt)}
          <Link className="banner-link" to={link.to}>{link.text}</Link>
          {message.slice(linkAt + link.text.length)}
        </p>
      ) : (
        <p className="banner-message">{message}</p>
      )}
    </div>
  )
}
