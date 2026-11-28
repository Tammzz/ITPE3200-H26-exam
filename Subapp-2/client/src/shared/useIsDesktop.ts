import { useEffect, useState } from 'react'

/* Whether the window is at the desktop width (the --breakpoint-desktop token, 1024px). Book a room uses it where
   Subapp 1's script does: on desktop a changed Start, End or Vacant only applies straight away, while mobile and
   tablet wait for Find available rooms. */
function query() {
  const breakpoint = getComputedStyle(document.documentElement).getPropertyValue('--breakpoint-desktop').trim()
  return window.matchMedia(`(min-width: ${breakpoint})`)
}

export function useIsDesktop(): boolean {
  const [desktop, setDesktop] = useState(() => query().matches)
  useEffect(() => {
    const media = query()
    const update = () => setDesktop(media.matches)
    media.addEventListener('change', update)
    return () => media.removeEventListener('change', update)
  }, [])
  return desktop
}
