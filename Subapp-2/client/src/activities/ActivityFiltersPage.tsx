import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import type { ActivityOptionsResponse, LocationOptionsResponse, RoomOptionsResponse } from '../api/types'
import { RoomFilterFields, type FilterValues } from '../rooms/RoomFilters'
import { getActivityOptions, getLocations, getRoomOptions } from '../rooms/roomService'
import BackLink from '../shared/BackLink'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import { activityHref, readActivitySearch, withoutActivityFilters, type ActivitySearch } from './activitySearch'

/* Filter activities (Figma Join a room / filters and filters-selected, mobile and tablet), as Subapp 1's
   Activities/Filters. Apply filters goes back to Join a room with the chosen filters and the date and times this
   page was opened with. */
export default function ActivityFiltersPage() {
  usePageTitle('Filter activities')
  const [params] = useSearchParams()
  const [lists, setLists] = useState<{
    rooms: RoomOptionsResponse; activities: ActivityOptionsResponse; locations: LocationOptionsResponse
  } | null>(null)
  const [failure, setFailure] = useState<unknown>(null)

  useEffect(() => {
    Promise.all([getRoomOptions(), getActivityOptions(), getLocations()])
      .then(([rooms, activities, locations]) => setLists({ rooms, activities, locations }))
      .catch(setFailure)
  }, [])

  if (failure) return <ApiErrorPage error={failure} />
  const search = lists ? readActivitySearch(params, lists.rooms, lists.activities, lists.locations) : null

  return (
    <>
      <BackLink label="Join a room" to={search ? activityHref('/activities', search) : '/activities'} />
      <div className="page-content">
        <div className="room-filters-page">
          <div className="page-heading">
            <h1>Filter activities</h1>
            <p className="page-lead">Choose room features and the activity’s programme and course.</p>
          </div>
          {search && lists && <FiltersForm search={search} lists={lists} />}
        </div>
      </div>
    </>
  )
}

function FiltersForm({ search, lists }: {
  search: ActivitySearch
  lists: { rooms: RoomOptionsResponse; activities: ActivityOptionsResponse; locations: LocationOptionsResponse }
}) {
  const navigate = useNavigate()
  const [filters, setFilters] = useState<FilterValues>(search)

  // Back or Clear filters on this page shows the address's filters again. Reset while rendering, so focus stays put.
  const appliedKey = activityHref('', search)
  const [applied, setApplied] = useState(appliedKey)
  if (applied !== appliedKey) {
    setApplied(appliedKey)
    setFilters(search)
  }

  function submit(event: FormEvent) {
    event.preventDefault()
    const { campus, building, floor, minSeats, equipment, programme, course } = filters
    navigate(activityHref('/activities', { ...search, campus, building, floor, minSeats, equipment, programme, course }))
  }

  return (
    <form className="room-filters" onSubmit={submit}>
      <RoomFilterFields values={filters} options={lists.rooms} locations={lists.locations}
        programmes={lists.activities.programmes} onChange={setFilters} />
      <div className="filter-actions">
        <button id="activity-apply-filters" type="submit" className="btn btn-primary w-full">Apply filters</button>
        <Link id="activity-clear-filters" className="btn-text" to={activityHref('/activities', withoutActivityFilters(search))}>Clear filters</Link>
      </div>
    </form>
  )
}
