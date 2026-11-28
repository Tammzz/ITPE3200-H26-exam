import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import type { BookingListItem } from '../api/types'
import BackLink from '../shared/BackLink'
import Icon from '../shared/Icon'
import { usePageTitle } from '../shared/Layout'
import MessagePanel from '../shared/MessagePanel'
import { ApiErrorPage } from '../shared/StatusPages'
import Toast from '../shared/Toast'
import { useOneOffNotice } from '../shared/useOneOffNotice'
import BookingCard from './BookingCard'
import { getBookings } from './bookingService'

type Tab = 'Upcoming' | 'Past'

// A My bookings address. Defaults are left out, so a plain list is just /bookings.
function listHref(tab: Tab, search: string | null) {
  const params = new URLSearchParams()
  if (tab === 'Past') params.append('tab', 'past')
  if (search) params.append('search', search)
  const query = params.toString()
  return query ? `/bookings?${query}` : '/bookings'
}

/* My bookings (Figma Join a room / my-bookings and my-bookings-past, and Manage / cancelled), as Subapp 1's
   Bookings/Index: the title and the search, the Upcoming and Past tabs, then the booking cards or an empty state.
   On desktop the search sits to the right of the title. The tab and the search live in the address, so each list
   has its own address and Back works. Upcoming lists the bookings that haven't ended, soonest first, and Past the
   ended ones, most recent first. The search matches the title, the room name or the course code.
   //TODO: S06T02 adds the Invitations tab. */
export default function MyBookingsPage() {
  usePageTitle('My bookings')
  const [params] = useSearchParams()
  const navigate = useNavigate()
  const tab: Tab = params.get('tab')?.toLowerCase() === 'past' ? 'Past' : 'Upcoming'
  const search = params.get('search')?.trim() || null

  const [list, setList] = useState<{ key: string; bookings: BookingListItem[] } | null>(null)
  const [failure, setFailure] = useState<unknown>(null)
  const [typed, setTyped] = useState(search ?? '')
  const searchRef = useRef<HTMLInputElement>(null)
  // "Booking cancelled" after Cancel booking.
  const [toast, dismissToast] = useOneOffNotice('toast')

  // A new address (a tab, Clear search, Back) shows its own search text in the field.
  const [shownSearch, setShownSearch] = useState(search)
  if (shownSearch !== search) {
    setShownSearch(search)
    setTyped(search ?? '')
  }

  const listKey = `${tab} ${search ?? ''}`
  useEffect(() => {
    let current = true
    getBookings(tab, search)
      .then(response => { if (current) setList({ key: listKey, bookings: response.bookings }) })
      .catch(error => { if (current) setFailure(error) })
    return () => { current = false }
  }, [tab, search, listKey])

  if (failure) return <ApiErrorPage error={failure} />
  const bookings = list?.key === listKey ? list.bookings : null

  // Enter in the search field sends the search. The tab stays.
  function submit(event: FormEvent) {
    event.preventDefault()
    navigate(listHref(tab, typed.trim() || null))
  }

  // Clear search goes away with the search, so focus moves to the search field, ready for the next one.
  const focusSearch = () => window.requestAnimationFrame(() => searchRef.current?.focus())

  // "3 bookings" or "1 booking matches “exam”", for screen readers only: the design shows no count line.
  const count = bookings?.length ?? 0
  const countText = `${count} ${count === 1 ? 'booking' : 'bookings'}${search ? ` ${count === 1 ? 'matches' : 'match'} “${search}”` : ''}`
  const tabs: { tab: Tab; id: string; icon: string }[] = [
    { tab: 'Upcoming', id: 'bookings-upcoming', icon: 'calendar' },
    { tab: 'Past', id: 'bookings-past', icon: 'clock' },
  ]

  return (
    <>
      <BackLink label="Dashboard" to="/" />
      <div className="page-content bookings-top">
        {toast && <Toast message={toast} onDismiss={dismissToast} />}
        <div className="bookings-heading">
          <h1>My bookings</h1>

          <form className="booking-controls" role="search" onSubmit={submit}>
            {/* Search field (Figma Input / Booking search). The label wraps the field, so a click on the icon focuses it. */}
            <label className="booking-search">
              <Icon name="search" />
              <span className="sr-only">Search bookings</span>
              <input id="booking-search" type="search" name="search" value={typed} ref={searchRef}
                onChange={event => setTyped(event.target.value)} placeholder="Search bookings" autoComplete="off" />
            </label>

            <div className="search-summary search-summary-row">
              {bookings && <p className="sr-only">{countText}</p>}
              {bookings && count > 0 && search && (
                <span className="search-summary-links">
                  <Link id="booking-clear-search" className="btn-text" to={listHref(tab, null)} onClick={focusSearch}>Clear search</Link>
                </span>
              )}
            </div>
          </form>
        </div>
      </div>

      {/* Upcoming and Past (Figma Tabs / Icon): links, so each has its own address. The icons are decorative. */}
      <nav className="tabs" aria-label="Bookings">
        {tabs.map(item => (
          <Link key={item.tab} id={item.id} className="tab" to={listHref(item.tab, search)}
            aria-current={tab === item.tab ? 'page' : undefined}>
            <Icon name={item.icon} />
            {item.tab}
          </Link>
        ))}
      </nav>

      {/* The tab's bookings, or the panel that says why there are none. */}
      <div className="page-content bookings-results">
        {bookings && (count === 0 ? (
          search ? (
            <MessagePanel type="empty" title={`No bookings match “${search}”`}
              description="Check the spelling, or search by booking title or room."
              actions={<Link className="btn btn-primary w-full" to={listHref(tab, null)} onClick={focusSearch}>Clear search</Link>} />
          ) : (
            <MessagePanel type="empty" title="No bookings to show" description="Book a room for your group."
              actions={<Link className="btn btn-primary w-full" to="/rooms">Book a room</Link>} />
          )
        ) : (
          <ul className="booking-list" role="list" aria-label={tab === 'Past' ? 'Past bookings' : 'Upcoming bookings'}>
            {bookings.map(booking => (
              <li key={booking.bookingId}><BookingCard booking={booking} to={`/bookings/details/${booking.bookingId}`} /></li>
            ))}
          </ul>
        ))}
      </div>
    </>
  )
}
