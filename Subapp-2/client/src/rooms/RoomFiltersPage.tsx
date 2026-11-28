import { useEffect, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import type { LocationOptionsResponse, RoomOptionsResponse } from '../api/types'
import BackLink from '../shared/BackLink'
import { usePageTitle } from '../shared/Layout'
import { ApiErrorPage } from '../shared/StatusPages'
import RoomFilters from './RoomFilters'
import { getLocations, getRoomOptions } from './roomService'
import { readSearch, searchHref, withoutFilters } from './roomSearch'

/* Filter rooms (Figma Room / Mobile filters, mobile and tablet), as Subapp 1's Rooms/Filters. It opens with the
   search from Book a room, and Apply filters goes back there with the filters added to the same date and times. */
export default function RoomFiltersPage() {
  usePageTitle('Filter rooms')
  const [params] = useSearchParams()
  const navigate = useNavigate()
  const [options, setOptions] = useState<RoomOptionsResponse | null>(null)
  const [locations, setLocations] = useState<LocationOptionsResponse | null>(null)
  const [failure, setFailure] = useState<unknown>(null)

  useEffect(() => {
    Promise.all([getRoomOptions(), getLocations()])
      .then(([loadedOptions, loadedLocations]) => {
        setOptions(loadedOptions)
        setLocations(loadedLocations)
      })
      .catch(setFailure)
  }, [])

  if (failure) return <ApiErrorPage error={failure} />
  const search = options && locations ? readSearch(params, options, locations) : null

  return (
    <>
      <BackLink label="Book a room" to={search ? searchHref('/rooms', search) : '/rooms'} />
      <div className="page-content">
        <div className="room-filters-page">
          <h1>Filter rooms</h1>
          {search && options && locations && (
            <RoomFilters initial={search} options={options} locations={locations}
              clearHref={searchHref('/rooms', withoutFilters(search))}
              onApply={filters => navigate(searchHref('/rooms', { ...search, ...filters, page: 1 }))} />
          )}
        </div>
      </div>
    </>
  )
}
