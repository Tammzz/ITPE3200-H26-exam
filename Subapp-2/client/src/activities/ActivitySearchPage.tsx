import { useEffect, useState, type FormEvent, type ReactNode } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { ApiError } from '../api/client'
import type {
  ActivityOptionsResponse, ActivitySearchResponse, LocationOptionsResponse, RoomOptionsResponse,
} from '../api/types'
import { dateOptions, endAfterStartError, timeOptions } from '../bookings/bookingTime'
import { RoomFilterFields, type FilterValues } from '../rooms/RoomFilters'
import { MonthCalendar } from '../rooms/RoomParts'
import { getActivityOptions, getLocations, getRoomOptions } from '../rooms/roomService'
import BackLink from '../shared/BackLink'
import Banner from '../shared/Banner'
import Field from '../shared/Field'
import Icon from '../shared/Icon'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import Toast from '../shared/Toast'
import { useOneOffNotice } from '../shared/useOneOffNotice'
import ActivityCard from './ActivityCard'
import {
  activityFilterCount, activityHref, readActivitySearch, withoutActivityFilters, type ActivitySearch,
} from './activitySearch'
import { searchActivities } from './activityService'

/* Join a room (Figma Join a room / search, search-member, filtered, no-results and load-error), as Subapp 1's
   Activities/Index. One form for every width:
   - Mobile and tablet: Date, Start and End, Filters and Find activities, then the activity cards in one column.
   - Desktop: a sidebar with the month calendar, Start and End, the filters, Clear filters and Find activities,
     beside two equal columns of cards.
   The search lives in the address, so every search has its own address and Back works. Pieces a width hides stay in
   the form, which keeps the filters on mobile and the date on desktop. desktop:hidden shows a piece on mobile and
   tablet only, max-desktop:hidden on desktop only. */
export default function ActivitySearchPage() {
  usePageTitle('Join a room')
  const [params] = useSearchParams()
  const [toast, dismissToast] = useOneOffNotice('toast') // "Invitation declined", after a decline from a preview opened here
  const navigate = useNavigate()

  const [lists, setLists] = useState<{
    rooms: RoomOptionsResponse; activities: ActivityOptionsResponse; locations: LocationOptionsResponse
  } | null>(null)
  const [results, setResults] = useState<{ query: string; response: ActivitySearchResponse | null } | null>(null)
  const [failure, setFailure] = useState<unknown>(null)
  const [attempt, setAttempt] = useState(0) // Try again sends the same search once more

  // The lists and today's default window follow campus time when the page opens.
  useEffect(() => {
    Promise.all([getRoomOptions(), getActivityOptions(), getLocations()])
      .then(([rooms, activities, locations]) => setLists({ rooms, activities, locations }))
      .catch(setFailure)
  }, [])

  const search = lists ? readActivitySearch(params, lists.rooms, lists.activities, lists.locations) : null
  const endError = search ? endAfterStartError(search.start, search.end) : null

  /* The activities for the search. Nothing is asked for while the end isn't after the start: the form shows why.
     A failed search keeps the page and its filters, with the load-error banner and Try again (null response). */
  const queryKey = search && !endError ? JSON.stringify({ ...search, month: null }) : null
  useEffect(() => {
    if (!queryKey) return
    let current = true
    searchActivities(JSON.parse(queryKey))
      .then(response => { if (current) setResults({ query: queryKey, response }) })
      .catch(error => {
        if (!current) return
        // 401 is already on its way to Sign in. Anything else is the designed load error.
        if (!(error instanceof ApiError && error.status === 401)) setResults({ query: queryKey, response: null })
      })
    return () => { current = false }
  }, [queryKey, attempt])

  if (failure) return <ApiErrorPage error={failure} />
  const heading = (
    <div className="page-heading">
      <h1>Join a room</h1>
      <p className="page-lead">Find a public activity with an available seat.</p>
    </div>
  )
  if (!lists || !search) return <div className="page-content">{heading}</div>

  // While the next search loads, the last results stay on screen, so the cards don't vanish under the control in use.
  const shown = queryKey ? results : null
  const filterCount = activityFilterCount(search)
  const clearHref = activityHref('/activities', withoutActivityFilters(search))

  // Another day keeps the times and filters and shows that day's month. Another month only turns the calendar.
  const dayHref = (date: string) => activityHref('/activities', { ...search, date, month: null })
  const monthHref = (month: string) => activityHref('/activities', { ...search, month: month === search.date.slice(0, 7) ? null : month })

  // A card for the student's own booking opens the booking page. Others open the preview, which keeps the search.
  const cardHref = (bookingId: number, isMember: boolean) => isMember
    ? `/bookings/details/${bookingId}?from=activities`
    : activityHref(`/activities/${bookingId}`, { ...search, month: null })

  return (
    <>
      <BackLink label="Dashboard" to="/" />
      <div className="page-content">
        {toast && <Toast message={toast} onDismiss={dismissToast} />}
        <div className="activity-search">
          {heading}
          <SearchForm search={search} lists={lists} endError={endError} filterCount={filterCount} clearHref={clearHref}
            dayHref={dayHref} monthHref={monthHref}
            onFind={values => navigate(activityHref('/activities', { ...search, ...values }))}
            onFilters={values => navigate(activityHref('/activities/filters', { ...search, ...values }))}
            results={shown && !endError && (
              shown.response === null ? (
                <>
                  {/* Figma Join a room / load-error: the filters stay as they are, and Try again sends the same search. */}
                  <Banner type="error" message="We could not load activities. Try again. Your filters are kept." />
                  <button type="button" className="btn btn-secondary w-full" onClick={() => setAttempt(attempt + 1)}>Try again</button>
                </>
              ) : shown.response.activities.length === 0 ? (
                <div className="activity-empty">
                  {/* Figma Join a room / no-results. Change filters only on mobile and tablet; desktop has the filters beside it. */}
                  <h2 className="activity-empty-title">No activities match your filters</h2>
                  <p>Try another date, time or filter.</p>
                  <div className="activity-empty-actions">
                    <button type="submit" name="filters" className="btn btn-secondary w-full desktop:hidden">
                      <Icon name="filters" />
                      Change filters
                    </button>
                    {filterCount > 0 && <Link className="btn btn-secondary w-full" to={clearHref}>Clear filters</Link>}
                  </div>
                </div>
              ) : (
                <>
                  {/* The result count is for screen readers only (the design shows no count line). */}
                  <p className="sr-only">{shown.response.activities.length === 1 ? '1 activity' : `${shown.response.activities.length} activities`}</p>
                  <ul className="activity-list" role="list" aria-label="Activities">
                    {shown.response.activities.map(activity => (
                      <li key={activity.bookingId}>
                        <ActivityCard activity={activity} programmes={lists.activities.programmes}
                          to={cardHref(activity.bookingId, activity.isMember)} />
                      </li>
                    ))}
                  </ul>
                </>
              )
            )} />
        </div>
      </div>
    </>
  )
}

type SearchValues = Pick<ActivitySearch, 'date' | 'start' | 'end'> & FilterValues

/* The search form with the results inside it, as Subapp 1's one GET form, so Change filters in the empty state can
   submit it to Filter activities. Find activities applies the date, times and filters together. Filters and
   Change filters take the values typed so far along to Filter activities. */
function SearchForm({ search, lists, endError, filterCount, clearHref, dayHref, monthHref, onFind, onFilters, results }: {
  search: ActivitySearch
  lists: { rooms: RoomOptionsResponse; activities: ActivityOptionsResponse; locations: LocationOptionsResponse }
  endError: string | null
  filterCount: number
  clearHref: string
  dayHref: (date: string) => string
  monthHref: (month: string) => string
  onFind: (values: SearchValues) => void
  onFilters: (values: SearchValues) => void
  results: ReactNode
}) {
  const pick = (from: ActivitySearch): SearchValues => ({
    date: from.date, start: from.start, end: from.end, campus: from.campus, building: from.building, floor: from.floor,
    minSeats: from.minSeats, equipment: from.equipment, programme: from.programme, course: from.course,
  })
  const [values, setValues] = useState(pick(search))

  // A new search in the address (another day, Clear filters, Back) shows its values. Reset while rendering, so focus stays put.
  const appliedKey = JSON.stringify(pick(search))
  const [applied, setApplied] = useState(appliedKey)
  if (applied !== appliedKey) {
    setApplied(appliedKey)
    setValues(pick(search))
  }

  // The submit button that was pressed decides: Filters and Change filters open Filter activities.
  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const submitter = (event.nativeEvent as SubmitEvent).submitter as HTMLButtonElement | null
    if (submitter?.name === 'filters') onFilters(values)
    else onFind(values)
  }

  const shownMonth = search.month ?? search.date.slice(0, 7)

  return (
    <form className="activity-layout" onSubmit={submit} noValidate>
      <div className="activity-sidebar">
        <div className="max-desktop:hidden">
          <MonthCalendar month={shownMonth} selected={search.date} today={lists.rooms.today} dayHref={dayHref} monthHref={monthHref} />
        </div>
        <div className="desktop:hidden">
          <Field id="date" label="Date" kind="select" icon="calendar" value={values.date}
            onChange={date => setValues({ ...values, date })} options={dateOptions(lists.rooms, values.date)} />
        </div>
        <div className="field-row">
          <Field id="start" label="Start" kind="select" value={values.start} onChange={start => setValues({ ...values, start })}
            options={timeOptions(lists.rooms, lists.rooms.startTimes)} />
          <Field id="end" label="End" kind="select" value={values.end} onChange={end => setValues({ ...values, end })}
            options={timeOptions(lists.rooms, lists.rooms.endTimes)} error={endError ?? undefined} />
        </div>

        {/* Desktop: the filters with Clear filters and Find activities. On mobile and tablet they have their own page. */}
        <div className="room-filters max-desktop:hidden">
          <RoomFilterFields values={values} options={lists.rooms} locations={lists.locations}
            programmes={lists.activities.programmes} onChange={setValues} />
          <div className="filter-actions filter-actions-clear-first">
            <Link id="activity-clear-filters" className="btn-text" to={clearHref}>Clear filters</Link>
            <button id="activity-find" type="submit" className="btn btn-primary w-full">Find activities</button>
          </div>
        </div>

        {/* Filters opens Filter activities with a date or time changed just before. The number counts the chosen filters. */}
        <button id="activity-filters-button" type="submit" name="filters" className="btn btn-secondary w-full desktop:hidden">
          <Icon name="filters" />
          {filterCount > 0 ? `Filters (${filterCount})` : 'Filters'}
        </button>
        <button id="activity-find-compact" type="submit" className="btn btn-primary w-full desktop:hidden">Find activities</button>
      </div>

      {/* Results. With an end time that isn't after the start, the form shows the message and nothing is listed. */}
      <div className="activity-results">{results}</div>
    </form>
  )
}
