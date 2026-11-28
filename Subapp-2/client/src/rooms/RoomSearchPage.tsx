import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import type { LocationOptionsResponse, RoomOptionsResponse, RoomSearchResponse } from '../api/types'
import { useAuth } from '../auth/AuthContext'
import { useBookingDraft } from '../bookings/BookingDraftContext'
import { draftFor } from '../bookings/draft'
import { dateOptions, endAfterStartError, timeOptions } from '../bookings/bookingTime'
import { DraftUnavailablePage, StaleSelectionPage } from '../bookings/SelectionUnavailablePage'
import BackLink from '../shared/BackLink'
import { addDays, dateValueText } from '../shared/campusTime'
import Field from '../shared/Field'
import Icon from '../shared/Icon'
import { usePageTitle } from '../shared/Layout'
import MessagePanel from '../shared/MessagePanel'
import { ApiErrorPage } from '../shared/StatusPages'
import { useIsDesktop } from '../shared/useIsDesktop'
import { bookingFormHref, cancelHref, continueLabel, continueLink, selectionText, stepText } from './bookingLinks'
import RoomFilters, { type RoomFilterValues } from './RoomFilters'
import { DateStepper, MonthCalendar, RoomPager, SelectionBar } from './RoomParts'
import { RoomColumns, RoomResult } from './RoomResults'
import { getLocations, getRoomOptions, searchRooms } from './roomService'
import {
  activeFilterCount, pageOf, readSearch, reserveNote, roomsPerPage, searchHref, withoutFilters, type RoomSearch,
} from './roomSearch'
import { TimelineLegend } from './Timeline'
import { columnLabel, gridBlocks } from './timelineBlocks'

/* Book a room (Figma Book a room, Guest booking and Change room), as Subapp 1's Rooms/Index. One page for every width:
   - Mobile and tablet: Date, Start and End, Filters, Find available rooms, then the rooms that are free.
   - Desktop: a sidebar with the month calendar and the filters, and a card with the toolbar, the legend and the room
     columns with the day's timeline. Once a room is selected, the selection bar shows at the bottom.
   The search lives in the address, so every state has its own address and Back works. Classes ending in "hidden"
   pick the pieces for each width, as in Subapp 1: desktop:hidden on mobile and tablet, max-desktop:hidden on desktop.
   With bookingId (Change room on Edit booking) that booking is left out of the free check and the timeline. */
export default function RoomSearchPage() {
  usePageTitle('Book a room')
  const [params] = useSearchParams()
  const navigate = useNavigate()
  const desktop = useIsDesktop()
  const { isSignedIn } = useAuth()
  const { draft } = useBookingDraft()

  const [options, setOptions] = useState<RoomOptionsResponse | null>(null)
  const [locations, setLocations] = useState<LocationOptionsResponse | null>(null)
  const [results, setResults] = useState<{ query: string; response: RoomSearchResponse } | null>(null)
  const [failure, setFailure] = useState<unknown>(null)

  // The lists and today's default follow campus time when the page opens.
  useEffect(() => {
    Promise.all([getRoomOptions(), getLocations()])
      .then(([loadedOptions, loadedLocations]) => {
        setOptions(loadedOptions)
        setLocations(loadedLocations)
      })
      .catch(setFailure)
  }, [])

  const search = options && locations ? readSearch(params, options, locations) : null
  const endError = search ? endAfterStartError(search.start, search.end) : null

  // The rooms for the search. Nothing is asked for while the end isn't after the start: the form shows why.
  const roomQuery = search && !endError ? {
    date: search.date, start: search.start, end: search.end, campus: search.campus, building: search.building,
    floor: search.floor, minSeats: search.minSeats, equipment: search.equipment, bookingId: search.bookingId,
  } : null
  const queryKey = roomQuery ? JSON.stringify(roomQuery) : null
  useEffect(() => {
    if (!queryKey) return
    let current = true
    searchRooms(JSON.parse(queryKey))
      .then(response => { if (current) setResults({ query: queryKey, response }) })
      .catch(error => { if (current) setFailure(error) })
    return () => { current = false }
  }, [queryKey])

  if (failure) return <ApiErrorPage error={failure} />
  const heading = (
    <div className="page-heading">
      <h1>Book a room</h1>
      <p className="page-lead">Compare availability before choosing a room.</p>
    </div>
  )
  if (!options || !locations || !search) return <div className="page-content">{heading}</div>

  // A draft return without its draft: the form's typed values are gone (a reload), as Subapp 1's expired draft.
  const ownDraft = draftFor(draft, search.bookingId)
  const waitsForDraft = search.draftReturn === 'selection'
  if (waitsForDraft && !ownDraft) {
    return search.bookingId !== null ? <DraftUnavailablePage bookingId={search.bookingId} /> : <StaleSelectionPage />
  }

  /* The rooms for this search. While the next search loads, the last one stays on screen, so the pager and the
     columns don't vanish under the control in use. Nothing is listed while the end isn't after the start. */
  const response = queryKey ? results?.response ?? null : null
  const href = (change: Partial<RoomSearch>) => searchHref('/rooms', { ...search, ...change })
  const go = (change: Partial<RoomSearch>) => navigate(href(change))

  // Free rooms, and the selected room only while it is free at the chosen time.
  const rooms = response?.rooms ?? []
  const free = rooms.filter(room => room.isFree)
  const selected = free.find(room => room.roomId === search.roomId) ?? null
  // The search as links carry it on. Until the rooms have loaded, the selected room stays as the address has it.
  const live = { ...search, roomId: response ? selected?.roomId ?? null : search.roomId }

  // Desktop columns: every matching room, or only the free ones with Vacant only, five per page.
  const columns = endError ? [] : search.vacantOnly ? free : rooms
  const paged = pageOf(columns, search.page)
  const filterCount = activeFilterCount(search)
  const clearFilters = searchHref('/rooms', withoutFilters(live))
  const step = stepText(isSignedIn, search.bookingId, 1)
  const cancel = cancelHref(search.bookingId, ownDraft !== null)
  const roomPageHref = (roomId: number) => searchHref(`/rooms/details/${roomId}`, {
    date: search.date, start: search.start, end: search.end, bookingId: search.bookingId, draftReturn: search.draftReturn,
  })

  // Another day keeps the times, filters and selected room. It starts on the first page and shows that day's month.
  const dayHref = (date: string) => href({ ...live, date, page: 1, month: null })
  const shownMonth = search.month ?? search.date.slice(0, 7)

  const selection = selected && {
    roomId: selected.roomId, date: search.date, start: search.start, end: search.end,
  }
  const continueTo = selection && continueLink(isSignedIn,
    bookingFormHref(search.bookingId, selection, waitsForDraft), selectionText(selected.name, selection))

  return (
    <>
      <BackLink label="Dashboard" to="/" />
      <div className="page-content">
        <div className="room-search">
          <div className="page-heading">
            {step && <p className="caption-caps">{step}</p>}
            <h1>Book a room</h1>
            <p className="page-lead">Compare availability before choosing a room.</p>
            {/* Back to Add booking details or the edit form, as it was. */}
            {cancel && <Link className="btn btn-text" to={cancel}>Cancel</Link>}
          </div>

          <div className="book-layout">
            {/* Desktop sidebar: calendar and filters. On mobile and tablet the filters have their own page. */}
            <div className="book-sidebar">
              <MonthCalendar month={shownMonth} selected={search.date} today={options.today} dayHref={dayHref}
                monthHref={month => href({ ...live, month: month === search.date.slice(0, 7) ? null : month })} />
              <RoomFilters initial={search} options={options} locations={locations}
                clearHref={clearFilters}
                onApply={(filters: RoomFilterValues) => go({ ...live, ...filters, page: 1 })} />
            </div>

            <div className="book-main">
              <Toolbar search={live} options={options} desktop={desktop}
                endError={endError} filterCount={filterCount} pager={paged.items.length === 0 ? null : {
                  previous: paged.page > 1 ? href({ ...live, page: paged.page - 1 }) : null,
                  next: paged.page < paged.pageCount ? href({ ...live, page: paged.page + 1 }) : null,
                }}
                stepper={{
                  previous: search.date > options.today ? dayHref(addDays(search.date, -1)) : null,
                  next: dayHref(addDays(search.date, 1)),
                  today: dayHref(options.today),
                }}
                onApply={go}
                onFilters={change => navigate(searchHref('/rooms/filters', { ...live, ...change, page: 1 }))} />

              {/* Results, once the rooms have loaded. While the end isn't after the start, nothing is listed. */}
              {response && !endError && (
                <>
                  {paged.items.length > 0 && <div className="max-desktop:hidden"><TimelineLegend /></div>}

                  {/* With a filter chosen: the count for screen readers only (the design shows no count line). */}
                  {filterCount > 0 && (
                    <div className="search-summary">
                      <p className="sr-only">
                        <span className="desktop:hidden">{free.length}</span>
                        <span className="max-desktop:hidden">{columns.length}</span> of {response.totalRooms} rooms match your filters.
                      </p>
                      <Link id="room-summary-clear-filters" className="btn-text desktop:hidden" to={clearFilters}>Clear filters</Link>
                    </div>
                  )}

                  {rooms.length === 0 ? (
                    <MessagePanel type="empty" title="No rooms match your filters" description="Try fewer filters." />
                  ) : (
                    <>
                      {/* Mobile and tablet: the free rooms. Desktop shows the none-free state only without columns. */}
                      {free.length > 0 ? (
                        <ul className="room-results desktop:hidden" role="list" aria-label="Available rooms">
                          {free.map(room => <li key={room.roomId}><RoomResult room={room} to={roomPageHref(room.roomId)} /></li>)}
                        </ul>
                      ) : (
                        <div className={paged.items.length > 0 ? 'desktop:hidden' : undefined}>
                          <MessagePanel type="empty" title="No rooms are free at this time" description="Try another time or day." />
                        </div>
                      )}

                      {paged.items.length > 0 && (
                        <div className="max-desktop:hidden">
                          <RoomColumns hours={options} columnCount={roomsPerPage} rooms={paged.items.map(room => ({
                            room,
                            state: room.roomId === selected?.roomId ? 'Selected' : room.isFree ? 'Available' : 'Unavailable',
                            selectHref: href({ ...live, roomId: room.roomId }),
                            column: {
                              label: columnLabel(room.name, search.date),
                              blocks: gridBlocks(options, room.blocks, search.date,
                                room.roomId === selected?.roomId ? { start: search.start, end: search.end } : null),
                            },
                          }))} />
                        </div>
                      )}
                    </>
                  )}
                </>
              )}

              {/* Desktop: the selection bar once a room is selected. It is fixed to the window. */}
              {selected && continueTo && (
                <SelectionBar text={`${selected.name} · ${dateValueText(search.date)} · ${search.start}–${search.end}`}
                  note={reserveNote(search.bookingId)} to={continueTo.to} state={continueTo.state} label={continueLabel(isSignedIn)} />
              )}
            </div>
          </div>
        </div>
      </div>
    </>
  )
}

/* The date and time row. Desktop: day stepper, Today, Start, End, Vacant only and the room pager in one row, where a
   changed Start, End or Vacant only applies straight away. Mobile and tablet: Date, Start and End, then Filters and
   Find available rooms, which applies them. Filters takes a date or time changed just before along to its page. */
function Toolbar({ search, options, desktop, endError, filterCount, pager, stepper, onApply, onFilters }: {
  search: RoomSearch
  options: RoomOptionsResponse
  desktop: boolean
  endError: string | null
  filterCount: number
  pager: { previous: string | null; next: string | null } | null
  stepper: { previous: string | null; next: string; today: string }
  onApply: (change: Partial<RoomSearch>) => void
  onFilters: (change: Partial<RoomSearch>) => void
}) {
  const [date, setDate] = useState(search.date)
  const [start, setStart] = useState(search.start)
  const [end, setEnd] = useState(search.end)

  // A new search in the address (another day, Back) shows its values. Reset while rendering, so focus stays put.
  const appliedKey = `${search.date} ${search.start} ${search.end}`
  const [applied, setApplied] = useState(appliedKey)
  if (applied !== appliedKey) {
    setApplied(appliedKey)
    setDate(search.date)
    setStart(search.start)
    setEnd(search.end)
  }

  function changeTime(field: 'start' | 'end', value: string) {
    if (field === 'start') setStart(value)
    else setEnd(value)
    if (desktop) onApply({ date: search.date, start, end, [field]: value, page: 1 })
  }

  function submit(event: FormEvent) {
    event.preventDefault()
    onApply({ date, start, end, page: 1 })
  }

  return (
    <form className="book-toolbar" onSubmit={submit}>
      <div className="book-toolbar-day max-desktop:hidden">
        <DateStepper dateText={dateValueText(search.date)} previous={stepper.previous} next={stepper.next} />
        <Link id="date-today" className="btn btn-secondary" to={stepper.today}>Today</Link>
      </div>

      <div className="desktop:hidden">
        <Field id="date" label="Date" kind="select" icon="calendar" value={date} onChange={setDate}
          options={dateOptions(options, date)} />
      </div>
      <div className="field-row">
        <Field id="start" label="Start" kind="select" value={start} onChange={value => changeTime('start', value)}
          options={timeOptions(options, options.startTimes)} />
        <Field id="end" label="End" kind="select" value={end} onChange={value => changeTime('end', value)}
          options={timeOptions(options, options.endTimes)} error={endError ?? undefined} />
      </div>

      {/* Vacant only (Figma Filter / Vacant only): a checkbox shown as a switch. Desktop only, because mobile and
          tablet always list the free rooms. */}
      <label className="switch max-desktop:hidden">
        <input id="vacant-only" type="checkbox" role="switch" checked={search.vacantOnly}
          onChange={event => onApply({ vacantOnly: event.target.checked, page: 1 })} />
        <span>Vacant only</span>
      </label>

      {pager && (
        <div className="book-toolbar-pager max-desktop:hidden">
          <RoomPager previous={pager.previous} next={pager.next} />
        </div>
      )}

      <button id="room-filters-button" type="button" className="btn btn-secondary w-full desktop:hidden"
        onClick={() => onFilters({ date, start, end })}>
        <Icon name="filters" />
        {filterCount > 0 ? `Filters (${filterCount})` : 'Filters'}
      </button>
      <button type="submit" className="btn btn-primary w-full desktop:hidden">Find available rooms</button>
    </form>
  )
}
