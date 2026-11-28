import { useEffect, useRef, useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import Icon from './Icon'
import Logo from './Logo'

// The sections in nav order, shared by the desktop nav and the menu. "match" is the start of each section's addresses.
const memberItems = [
  { label: 'Dashboard', icon: 'dashboard', to: '/', match: '/' },
  { label: 'Book a room', icon: 'calendar', to: '/rooms', match: '/rooms' },
  { label: 'Join a room', icon: 'student', to: '/activities', match: '/activities' },
  { label: 'My bookings', icon: 'calendar-check', to: '/bookings', match: '/bookings' },
  { label: 'My profile', icon: 'student', to: '/profile', match: '/profile' },
]

/* Signed-out visitors (Figma Header / Desktop, Access=Guest): the open pages, then Sign in and Register where
   members have My profile. The landing page at / is reached from the brand, so it has no link of its own. */
const guestItems = [
  { label: 'Book a room', icon: 'calendar', to: '/rooms', match: '/rooms' },
  { label: 'Join a room', icon: 'student', to: '/activities', match: '/activities' },
  { label: 'Sign in', icon: 'lock', to: '/login', match: '/login' },
  { label: 'Register', icon: 'student', to: '/register', match: '/register' },
]

/* The section a page belongs to, as Subapp 1's ActiveNav. Mostly the start of its address, with these exceptions:
   - The booking steps (Add booking details, Check your booking, Room reserved) belong to Book a room.
   - The booking page opened from the Dashboard or Join a room (?from=) belongs to that section.
   - The invitation preview belongs to where it was opened: the Dashboard, Join a room, or My bookings otherwise. */
function sectionOf(pathname: string, search: string) {
  if (/^\/bookings\/(create|review|confirmation)(\/|$)/.test(pathname)) return '/rooms'
  if (/^\/bookings\/(details|delete|checkout|end)\//.test(pathname)) {
    const from = new URLSearchParams(search).get('from')
    if (from === 'dashboard') return '/'
    if (from === 'activities') return '/activities'
  }
  if (pathname.startsWith('/invitations/')) {
    const from = new URLSearchParams(search).get('from')
    return from === 'dashboard' ? '/' : from === 'activities' ? '/activities' : '/bookings'
  }
  return pathname
}

function isCurrent(match: string, pathname: string) {
  return match === '/' ? pathname === '/' : pathname === match || pathname.startsWith(`${match}/`)
}

/* Website header (Figma Header / mobile / guest and member, and Header / Desktop), as Subapp 1's _Header.
   Everyone gets the desktop top nav, or on mobile and tablet the menu button, which opens the menu panel (Figma
   Account / menu, and Account / guest-menu for visitors) in place of the page content. Members see their five
   sections and Sign out. Visitors see Book a room, Join a room, Sign in and Register.
   The menu works like Subapp 1's: focus moves into the panel when it opens and back to the button when it
   closes, Escape closes it, and widening to desktop closes it so the page content isn't left hidden. */
export default function Header({ inert }: { inert: boolean }) {
  const { isSignedIn, signOut } = useAuth()
  const { pathname, search } = useLocation()
  const section = sectionOf(pathname, search)
  const items = isSignedIn ? memberItems : guestItems
  const [menuOpen, setMenuOpen] = useState(false)
  const toggleRef = useRef<HTMLButtonElement>(null)
  const menuRef = useRef<HTMLElement>(null)

  // The .menu-open class on <html> drives the shared CSS: it shows the panel and hides the page content.
  useEffect(() => {
    document.documentElement.classList.toggle('menu-open', menuOpen)
  }, [menuOpen])

  // Moving to another page closes the menu, as a page load does in Subapp 1.
  const [menuPath, setMenuPath] = useState(pathname)
  if (menuPath !== pathname) {
    setMenuPath(pathname)
    setMenuOpen(false)
  }

  useEffect(() => {
    if (!menuOpen) return
    const breakpoint = getComputedStyle(document.documentElement).getPropertyValue('--breakpoint-desktop').trim()
    const desktop = window.matchMedia(`(min-width: ${breakpoint})`)
    const closeOnDesktop = (event: MediaQueryListEvent) => {
      if (event.matches) setMenuOpen(false)
    }
    const closeOnEscape = (event: KeyboardEvent) => {
      if (event.key !== 'Escape') return
      setMenuOpen(false)
      toggleRef.current?.focus()
    }
    desktop.addEventListener('change', closeOnDesktop)
    document.addEventListener('keydown', closeOnEscape)
    return () => {
      desktop.removeEventListener('change', closeOnDesktop)
      document.removeEventListener('keydown', closeOnEscape)
    }
  }, [menuOpen])

  function openMenu() {
    setMenuOpen(true)
    // The panel is shown by the class above, so focus it once React has rendered.
    window.requestAnimationFrame(() => menuRef.current?.focus())
  }

  function closeMenu(returnFocus: boolean) {
    setMenuOpen(false)
    if (returnFocus) toggleRef.current?.focus()
  }

  return (
    <header className="site-header" inert={inert}>
      <div className="site-header-bar">
        <Logo />

        {/* Desktop top nav. The current section is bold with an underline and marked with aria-current. */}
        <nav className="site-nav" aria-label="Main">
          {items.map(item => (
            <Link key={item.to} className="nav-link" to={item.to}
              aria-current={isCurrent(item.match, section) ? 'page' : undefined}>
              <Icon name={item.icon} />
              {item.label}
            </Link>
          ))}
        </nav>

        <button type="button" className="menu-button" ref={toggleRef} aria-label="Menu" aria-controls="site-menu"
          aria-expanded={menuOpen} onClick={() => (menuOpen ? closeMenu(true) : openMenu())}>
          <span className="menu-button-open"><Icon name="menu" /></span>
          <span className="menu-button-close"><Icon name="close" /></span>
        </button>
      </div>

      {/* Menu panel: the section buttons, then Sign out for members, and Close menu. */}
      <nav className="site-menu" id="site-menu" aria-labelledby="site-menu-title" tabIndex={-1} ref={menuRef}>
        <h1 id="site-menu-title">Navigation</h1>
        <div className="site-menu-links">
          {items.map(item => (
            <Link key={item.to} className="btn btn-secondary" to={item.to}
              aria-current={isCurrent(item.match, section) ? 'page' : undefined}>
              {item.label}
            </Link>
          ))}
          {isSignedIn && <button type="button" className="btn-text self-start" onClick={signOut}>Sign out</button>}
          <button type="button" className="btn-text self-start" onClick={() => closeMenu(true)}>Close menu</button>
        </div>
      </nav>
    </header>
  )
}
