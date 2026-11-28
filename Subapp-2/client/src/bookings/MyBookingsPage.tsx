import { useCallback, useEffect, useRef, useState, type FormEvent } from 'react'
import { Link, useLocation, useNavigate, useSearchParams } from 'react-router-dom'
import type { BookingListItem, InvitationCard as Invitation } from '../api/types'
import { stateText } from '../auth/returnPath'
import DeclineDialog from '../invitations/DeclineDialog'
import InvitationCard from '../invitations/InvitationCard'
import { invitationHref } from '../invitations/invitationOrigin'
import { getInvitations } from '../invitations/invitationService'
import { useListDecline } from '../invitations/useListDecline'
import BackLink from '../shared/BackLink'
import Banner from '../shared/Banner'
import Icon from '../shared/Icon'
import { usePageTitle } from '../shared/Layout'
import MessagePanel from '../shared/MessagePanel'
import { ApiErrorPage } from '../shared/StatusPages'
import Toast from '../shared/Toast'
import { useOneOffNotice } from '../shared/useOneOffNotice'
import BookingCard from './BookingCard'
import { getBookings } from './bookingService'

type Tab = 'Upcoming' | 'Past' | 'Invitations'

// A My bookings address. Defaults are left out, so a plain list is just /bookings.
function listHref(tab: Tab, search: string | null) {
  const params = new URLSearchParams()
  if (tab !== 'Upcoming') params.append('tab', tab.toLowerCase())
  if (search) params.append('search', search)
  const query = params.toString()
  return query ? `/bookings?${query}` : '/bookings'
}

function readTab(value: string | null): Tab {
  const tab = value?.toLowerCase()
  return tab === 'past' ? 'Past' : tab === 'invitations' ? 'Invitations' : 'Upcoming'
}

// "3 bookings" or "1 invitation matches “exam”", for screen readers only: the design shows no count line.
function countText(count: number, search: string | null, one: string, many: string) {
  return `${count} ${count === 1 ? one : many}${search ? ` ${count === 1 ? 'matches' : 'match'} “${search}”` : ''}`
}

type List = { key: string; bookings: BookingListItem[] } | { key: string; invitations: Invitation[] }

/* My bookings (Figma Join a room / my-bookings, my-bookings-past, my-bookings-invitations, invitations-empty,
   invitations-decline-confirm and Manage / cancelled), as Subapp 1's Bookings/Index: the title and the search, the
   Upcoming, Past and Invitations tabs, then the cards or an empty state. On desktop the search sits to the right of
   the title. The tab and the search live in the address, so each list has its own address and Back works.
   - Upcoming lists the bookings that haven't ended, soonest first, and Past the ended ones, most recent first. The
     search matches the title, the room name or the course code.
   - Invitations lists the invitations the student can still answer, soonest first. The search matches the title or
     the room name. Review invitation opens the invitation preview, and Decline opens "Decline invitation?" over the
     tab (decline={bookingId}). After a decline, focus moves to the Invitations tab, as the card is gone. */
export default function MyBookingsPage() {
  const [params] = useSearchParams()
  const location = useLocation()
  const navigate = useNavigate()
  const tab = readTab(params.get('tab'))
  const search = params.get('search')?.trim() || null

  const [list, setList] = useState<List | null>(null)
  const [failure, setFailure] = useState<{ error: unknown; mayHaveSaved: boolean } | null>(null)
  const [typed, setTyped] = useState(search ?? '')
  const searchRef = useRef<HTMLInputElement>(null)
  // "Booking cancelled" after Cancel booking, "Invitation declined" after a decline.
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
    const loaded = tab === 'Invitations'
      ? getInvitations(search).then(response => ({ key: listKey, invitations: response.invitations }))
      : getBookings(tab, search).then(response => ({ key: listKey, bookings: response.bookings }))
    loaded
      .then(result => { if (current) setList(result) })
      .catch(error => { if (current) setFailure({ error, mayHaveSaved: false }) })
    return () => { current = false }
  }, [tab, search, listKey])

  const reloadInvitations = useCallback(
    () => getInvitations(search).then(response => setList({ key: listKey, invitations: response.invitations })),
    [search, listKey])
  const { decline, expiredNotice } = useListDecline({
    from: null, listHref: listHref('Invitations', search), reload: reloadInvitations,
    declinedFocusId: 'bookings-invitations', onFailure: setFailure,
  })

  const shown = list?.key === listKey ? list : null
  const bookings = shown && 'bookings' in shown ? shown.bookings : null
  const invitations = shown && 'invitations' in shown ? shown.invitations : null

  // The dialog only opens for one of the listed invitations. Any other id shows the list without it.
  const declineId = Number(params.get('decline'))
  const declining = invitations?.find(invitation => invitation.bookingId === declineId) ?? null
  usePageTitle(declining ? 'Decline invitation?' : 'My bookings')

  // Keep invitation and Escape: focus returns to Decline once the page behind is no longer inert.
  const returnFocus = stateText(location.state, 'focus')
  useEffect(() => {
    if (!invitations || !returnFocus) return
    const timer = window.setTimeout(() => document.getElementById(returnFocus)?.focus(), 0)
    return () => window.clearTimeout(timer)
  }, [invitations, returnFocus, location.key])

  if (failure) return <ApiErrorPage error={failure.error} changeMayHaveSaved={failure.mayHaveSaved} />

  // Enter in the search field sends the search. The tab stays.
  function submit(event: FormEvent) {
    event.preventDefault()
    navigate(listHref(tab, typed.trim() || null))
  }

  // Clear search goes away with the search, so focus moves to the search field, ready for the next one.
  const focusSearch = () => window.requestAnimationFrame(() => searchRef.current?.focus())

  const count = (bookings ?? invitations)?.length ?? 0
  const loaded = bookings !== null || invitations !== null
  const summary = tab === 'Invitations'
    ? countText(count, search, 'invitation', 'invitations')
    : countText(count, search, 'booking', 'bookings')
  const tabs: { tab: Tab; id: string; icon: string }[] = [
    { tab: 'Upcoming', id: 'bookings-upcoming', icon: 'calendar' },
    { tab: 'Past', id: 'bookings-past', icon: 'clock' },
    { tab: 'Invitations', id: 'bookings-invitations', icon: 'notifications' },
  ]
  const invitationsHref = listHref('Invitations', search) // Always has ?tab=invitations, so the dialog adds &decline=
  const keep = (bookingId: number) => navigate(invitationsHref, { state: { focus: `decline-${bookingId}` } })

  // The empty states, as Subapp 1's BookingListBuilder.EmptyPanel.
  const clearSearch = <Link className="btn btn-primary w-full" to={listHref(tab, null)} onClick={focusSearch}>Clear search</Link>
  const empty = search ? (
    <MessagePanel type="empty" title={tab === 'Invitations' ? `No invitations match “${search}”` : `No bookings match “${search}”`}
      description="Check the spelling, or search by booking title or room." actions={clearSearch} />
  ) : tab === 'Invitations' ? (
    <MessagePanel type="empty" title="No invitations" description="When someone invites you to a booking, it appears here." />
  ) : (
    <MessagePanel type="empty" title="No bookings to show" description="Book a room for your group."
      actions={<Link className="btn btn-primary w-full" to="/rooms">Book a room</Link>} />
  )

  return (
    <>
      <BackLink label="Dashboard" to="/" />
      <div className="page-content bookings-top">
        {toast && !declining && <Toast message={toast} onDismiss={dismissToast} />}
        {/* An invitation that ran out before the decline arrived: the API removed it all the same. */}
        {expiredNotice && !declining && (
          <div id="invitation-expired" tabIndex={-1}><Banner type="warning" message={expiredNotice} /></div>
        )}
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
              {loaded && <p className="sr-only">{summary}</p>}
              {loaded && count > 0 && search && (
                <span className="search-summary-links">
                  <Link id="booking-clear-search" className="btn-text" to={listHref(tab, null)} onClick={focusSearch}>Clear search</Link>
                </span>
              )}
            </div>
          </form>
        </div>
      </div>

      {/* Upcoming, Past and Invitations (Figma Tabs / Icon): links, so each has its own address. The icons are decorative. */}
      <nav className="tabs" aria-label="Bookings">
        {tabs.map(item => (
          <Link key={item.tab} id={item.id} className="tab" to={listHref(item.tab, search)}
            aria-current={tab === item.tab ? 'page' : undefined}>
            <Icon name={item.icon} />
            {item.tab}
          </Link>
        ))}
      </nav>

      {/* The tab's bookings or invitations, or the panel that says why there are none. */}
      <div className="page-content bookings-results">
        {loaded && count === 0 && empty}
        {bookings && count > 0 && (
          <ul className="booking-list" role="list" aria-label={tab === 'Past' ? 'Past bookings' : 'Upcoming bookings'}>
            {bookings.map(booking => (
              <li key={booking.bookingId}><BookingCard booking={booking} to={`/bookings/details/${booking.bookingId}`} /></li>
            ))}
          </ul>
        )}
        {invitations && count > 0 && (
          <ul className="booking-list" role="list" aria-label="Invitations">
            {invitations.map(invitation => (
              <li key={invitation.bookingId}>
                <InvitationCard invitation={invitation} reviewTo={invitationHref(invitation.bookingId, null)}
                  declineTo={`${invitationsHref}&decline=${invitation.bookingId}`} />
              </li>
            ))}
          </ul>
        )}
      </div>

      {declining && (
        <DeclineDialog invitation={declining} keepTo={invitationsHref} focusId={`decline-${declining.bookingId}`}
          onDecline={() => decline(declining)} onKeep={() => keep(declining.bookingId)} />
      )}
    </>
  )
}
