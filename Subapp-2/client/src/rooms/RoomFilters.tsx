import { useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import type { LocationOptionsResponse, RoomOptionsResponse } from '../api/types'
import Field from '../shared/Field'
import Icon from '../shared/Icon'
import { equipmentIcon } from './roomDisplay'
import type { RoomSearch } from './roomSearch'

export type RoomFilterValues = Pick<RoomSearch, 'campus' | 'building' | 'floor' | 'minSeats' | 'equipment'>

/* Room filters (Figma Room / Mobile filters), as Subapp 1's _RoomFilters: Campus, Building, Floor, Minimum seats,
   Equipment, then Apply filters and Clear filters. The desktop sidebar and the Filter rooms page both use it.
   Building and Floor depend on their parent: each stays disabled until its parent is chosen, and changing a parent
   clears what was chosen below it. Nothing applies until Apply filters. */
export default function RoomFilters({ initial, options, locations, onApply, clearHref }: {
  initial: RoomFilterValues
  options: RoomOptionsResponse
  locations: LocationOptionsResponse
  onApply: (filters: RoomFilterValues) => void
  clearHref: string
}) {
  const pick = ({ campus, building, floor, minSeats, equipment }: RoomFilterValues) => ({ campus, building, floor, minSeats, equipment })
  const [filters, setFilters] = useState(pick(initial))

  /* When the applied filters change (Apply filters, Clear filters, Back), the fields show them again. Done while
     rendering instead of remounting, so focus stays on the control the student used, as after Subapp 1's reload. */
  const appliedKey = JSON.stringify(pick(initial))
  const [applied, setApplied] = useState(appliedKey)
  if (applied !== appliedKey) {
    setApplied(appliedKey)
    setFilters(pick(initial))
  }

  const campus = locations.campuses.find(option => option.name === filters.campus)
  const building = campus?.buildings.find(option => option.name === filters.building)

  function submit(event: FormEvent) {
    event.preventDefault()
    onApply(filters)
  }

  function toggle(item: string, checked: boolean) {
    // Kept in the fixed order of the list, as the address writes them.
    const chosen = checked ? [...filters.equipment, item] : filters.equipment.filter(other => other !== item)
    setFilters({ ...filters, equipment: options.equipment.filter(option => chosen.includes(option)) })
  }

  return (
    <form className="room-filters" onSubmit={submit}>
      <Field id="campus" label="Campus" kind="select" value={filters.campus ?? ''}
        onChange={value => setFilters({ ...filters, campus: value || null, building: null, floor: null })}
        options={[{ value: '', label: 'Choose a campus' }, ...locations.campuses.map(option => ({ value: option.name, label: option.name }))]} />
      <Field id="building" label="Building" kind="select" value={filters.building ?? ''} disabled={!campus}
        onChange={value => setFilters({ ...filters, building: value || null, floor: null })}
        options={[{ value: '', label: 'Choose a building' }, ...(campus?.buildings ?? []).map(option => ({ value: option.name, label: option.name }))]} />
      <Field id="floor" label="Floor" kind="select" value={filters.floor?.toString() ?? ''} disabled={!building}
        onChange={value => setFilters({ ...filters, floor: value ? Number(value) : null })}
        options={[{ value: '', label: 'Choose a floor' }, ...(building?.floors ?? []).map(floor => ({ value: String(floor), label: `Floor ${floor}` }))]} />
      <Field id="minSeats" label="Minimum seats" kind="select" value={filters.minSeats?.toString() ?? ''}
        onChange={value => setFilters({ ...filters, minSeats: value ? Number(value) : null })}
        options={[{ value: '', label: 'Choose minimum seats' }, ...options.minimumSeats.map(seats => ({ value: String(seats), label: `${seats} or more` }))]} />

      {/* Equipment (Figma Filter / Checkbox row): the room must have every ticked item. The icons are decorative. */}
      <div className="filter-group" role="group" aria-labelledby="equipment-title">
        <h2 id="equipment-title">Equipment</h2>
        <div className="checkbox-grid">
          {options.equipment.map(item => {
            const id = `equipment-${equipmentIcon(item)}`
            return (
              <label className="checkbox-row" htmlFor={id} key={item}>
                <span className="checkbox">
                  <input type="checkbox" id={id} name="equipment" value={item} checked={filters.equipment.includes(item)}
                    onChange={event => toggle(item, event.target.checked)} />
                  <Icon name="checkbox-check" />
                </span>
                <Icon name={equipmentIcon(item)} />
                <span>{item}</span>
              </label>
            )
          })}
        </div>
      </div>

      <div className="filter-actions">
        <button id="room-apply-filters" type="submit" className="btn btn-primary w-full">Apply filters</button>
        <Link id="room-clear-filters" className="btn-text" to={clearHref}>Clear filters</Link>
      </div>
    </form>
  )
}
