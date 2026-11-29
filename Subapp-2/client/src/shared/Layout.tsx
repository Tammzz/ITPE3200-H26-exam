import { createContext, useContext, useEffect, useLayoutEffect, useRef, useState } from 'react'
import { Outlet, useLocation, useMatches } from 'react-router-dom'
import { AuthProvider } from '../auth/AuthContext'
import { BookingDraftProvider } from '../bookings/BookingDraftContext'
import Header from './Header'

/* The page shell, as Subapp 1's _Layout: the header, then the page in <main>.
   - Page width: wide (1040px on desktop) unless the route's handle says "narrow" (680px) or "full".
   - A page with an open dialog marks the header and main inert, so they can't be clicked, focused or read by a
     screen reader, and the page behind doesn't scroll.
   - After moving to another page, focus goes to the new page's heading once it shows, as a page load would start at the top.
     A page that moves focus itself (to a dialog or back to a button) is left alone. */

export type PageWidth = 'wide' | 'narrow' | 'full'
export interface RouteHandle {
  width?: PageWidth
}

const pageClass: Record<PageWidth, string> = { wide: 'page', narrow: 'page page-narrow', full: 'page page-full' }

const ModalContext = createContext<(open: boolean) => void>(() => {})
const PageWidthContext = createContext<(width: PageWidth | null) => void>(() => {})

export default function Layout() {
  const matches = useMatches()
  const location = useLocation()
  const [modalOpen, setModalOpen] = useState(false)
  const [widthOverride, setWidthOverride] = useState<PageWidth | null>(null) // Set by a page through usePageWidth
  const shownPath = useRef(location.pathname) // The page whose heading last had focus, or the first page loaded

  // The deepest route that names a width decides it, unless the page shown asks for its own.
  const widths = matches.map(match => (match.handle as RouteHandle | undefined)?.width)
  const width = widthOverride ?? widths.reverse().find(Boolean) ?? 'wide'

  useEffect(() => {
    document.body.classList.toggle('modal-open', modalOpen)
  }, [modalOpen])

  // Button-shaped links also accept Space, as in Subapp 1. Text links and real buttons keep their own keys.
  useEffect(() => {
    function pressLinkButton(event: KeyboardEvent) {
      const link = (event.target as Element | null)?.closest?.('a.btn[href]:not(.btn-text)') as HTMLAnchorElement | null
      if (event.defaultPrevented || event.key !== ' ' || !link || event.ctrlKey || event.metaKey || event.altKey) return
      event.preventDefault()
      if (!event.repeat) link.click()
    }
    document.addEventListener('keydown', pressLinkButton)
    return () => document.removeEventListener('keydown', pressLinkButton)
  }, [])

  useEffect(() => {
    if (shownPath.current === location.pathname) return

    let focused: HTMLElement | null = null // The heading this effect focused
    let handled = false // Focus went to the heading, or the page had already moved it

    /* Focuses the heading, unless something else already has focus. The header's link that led here counts as free
       only on arrival (fromHeader). Returns false while the page has no heading yet, such as a page that shows its
       title once its data has loaded. */
    function focusHeading(fromHeader: boolean) {
      const active = document.activeElement
      const free = !active || active === document.body || (fromHeader && active.closest('.site-header'))
      if (!free) return true
      const heading = document.querySelector<HTMLElement>('main h1')
      if (!heading) return false
      heading.setAttribute('tabindex', '-1')
      heading.focus()
      focused = heading
      return true
    }

    /* Waits a moment, so a page that just closed a dialog is no longer inert, and the page's own focus comes first.
       Then it watches the page for a few seconds:
       - a heading that appears later still gets focus when it does;
       - a page that swaps its loading view for the full page replaces the heading, and focus falls to the body,
         so the new heading takes it. Book a room and Join a room do this. */
    let observer: MutationObserver | null = null
    let giveUp = 0
    const timer = window.setTimeout(() => {
      shownPath.current = location.pathname
      handled = focusHeading(true)
      const main = document.querySelector('main')
      if (!main) return
      observer = new MutationObserver(() => {
        if (!handled) handled = focusHeading(true)
        else if (focused && !focused.isConnected) focusHeading(false)
      })
      observer.observe(main, { childList: true, subtree: true })
      giveUp = window.setTimeout(() => observer?.disconnect(), 5000)
    }, 0)
    return () => {
      window.clearTimeout(timer)
      window.clearTimeout(giveUp)
      observer?.disconnect()
    }
  }, [location.pathname])

  return (
    <AuthProvider>
      <BookingDraftProvider>
        <ModalContext.Provider value={setModalOpen}>
          <PageWidthContext.Provider value={setWidthOverride}>
            <Header inert={modalOpen} />
            <main className={pageClass[width]} inert={modalOpen}>
              <Outlet />
            </main>
          </PageWidthContext.Provider>
        </ModalContext.Provider>
      </BookingDraftProvider>
    </AuthProvider>
  )
}

/* A page shows a dialog: the header and the page behind it become inert while it is open. A layout effect, so
   closing the dialog lifts inert in the same commit, before the page moves focus back to the control behind it. */
// eslint-disable-next-line react-refresh/only-export-components -- the hook belongs with the layout it controls
export function useModalOpen(open: boolean) {
  const setModalOpen = useContext(ModalContext)
  useLayoutEffect(() => {
    setModalOpen(open)
    return () => setModalOpen(false)
  }, [open, setModalOpen])
}

/* A page that can appear at another page's address asks for its own width, as a Subapp 1 view sets PageWidth.
   For example "Sign in to join a room" shows at /activities, which is full width for the search. A layout effect, so
   the width changes before the page is painted, and it goes back to the route's width when the page goes. */
// eslint-disable-next-line react-refresh/only-export-components -- the hook belongs with the layout it controls
export function usePageWidth(width: PageWidth) {
  const setWidth = useContext(PageWidthContext)
  useLayoutEffect(() => {
    setWidth(width)
    return () => setWidth(null)
  }, [width, setWidth])
}

// The browser tab's title: "My profile – Alderwick Study Spaces", as in Subapp 1.
// eslint-disable-next-line react-refresh/only-export-components -- a small hook every page uses
export function usePageTitle(title: string) {
  useEffect(() => {
    document.title = `${title} – Alderwick Study Spaces`
  }, [title])
}
