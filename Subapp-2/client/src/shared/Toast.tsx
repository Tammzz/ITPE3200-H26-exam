import { useEffect, useState } from 'react'
import Icon from './Icon'

/* Success toast (Figma Feedback / Success toast), as Subapp 1's _Toast. Place it at the top of the page content.
   A live region (role="status") is only announced when it changes after it appears, so shortly after the toast
   appears its message is added once more as hidden text, then taken out again so it isn't read twice later.
   Dismiss removes the toast and moves focus to the page content, so focus isn't left on a removed button. */
export default function Toast({ message, onDismiss }: { message: string; onDismiss: () => void }) {
  const [announce, setAnnounce] = useState(false)

  useEffect(() => {
    const show = window.setTimeout(() => setAnnounce(true), 500)
    const hide = window.setTimeout(() => setAnnounce(false), 5500)
    return () => {
      window.clearTimeout(show)
      window.clearTimeout(hide)
    }
  }, [])

  function dismiss() {
    onDismiss()
    const main = document.querySelector('main')
    main?.setAttribute('tabindex', '-1')
    main?.focus()
  }

  return (
    <div className="toast" role="status">
      <Icon name="success" />
      <p className="toast-message">{message}</p>
      <button type="button" className="toast-dismiss" aria-label="Dismiss message" onClick={dismiss}>
        <Icon name="close" />
      </button>
      {announce && <span className="sr-only">{message}</span>}
    </div>
  )
}
