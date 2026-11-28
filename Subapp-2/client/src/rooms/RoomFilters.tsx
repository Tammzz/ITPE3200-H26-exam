import { useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import type { LocationOptionsResponse, ProgrammeOption, RoomOptionsResponse } from '../api/types'
import Field from '../shared/Field'
import Icon from '../shared/Icon'
import { equipmentIcon } from './roomDisplay'
import type { RoomSearch } from './roomSearch'

export type RoomFilterValues = Pick<RoomSearch, 'campus' | 'building' | 'floor' | 'minSeats' | 'equipment'>

// Join a room adds the activity's programme and course to the room filters.
export interface FilterValues extends RoomFilterValues {
  programme?: string | null
  course?: string | null
}

/* Room filters (Figma Room / Mobile filters), as Subapp 1's _RoomFilters: Book a room's form with Apply filters and
   Clear filters, used in the desktop sidebar and on the Filter rooms page. The fields are RoomFilterFields below.
   Nothing applies until Apply filters. */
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

  function submit(event: FormEvent) {
    event.preventDefault()
    onApply(filters)
  }

  return (
    <form className="room-filters" onSubmit={submit}>
      <RoomFilterFields values={filters} options={options} locations={locations} onChange={setFilters} />
      <div className="filter-actions">
        <button id="room-apply-filters" type="submit" className="btn btn-primary w-full">Apply filters</button>
        <Link id="room-clear-filters" className="btn-text" to={clearHref}>Clear filters</Link>
      </div>
    </form>
  )
}

/* The filter fields without a form or actions: Campus, Building, Floor, Minimum seats, then for Join a room Activity
   programme and Activity course, then Equipment. The page that uses them holds the values.
   Building and Floor depend on their parent: each stays disabled until its parent is chosen, and changing a parent
   clears what was chosen below it. Activity course lists every course under its programme while Any programme is
   chosen, and only the chosen programme's courses otherwise. */
export function RoomFilterFields<T extends FilterValues>({ values, options, locations, programmes, onChange }: {
  values: T
  options: RoomOptionsResponse
  locations: LocationOptionsResponse
  programmes?: ProgrammeOption[] // Join a room only: shows Activity programme and Activity course
  onChange: (values: T) => void
}) {
  const campus = locations.campuses.find(option => option.name === values.campus)
  const building = campus?.buildings.find(option => option.name === values.building)
  const shownProgrammes = programmes?.filter(option => !values.programme || option.value === values.programme) ?? []

  function toggle(item: string, checked: boolean) {
    // Kept in the fixed order of the list, as the address writes them.
    const chosen = checked ? [...values.equipment, item] : values.equipment.filter(other => other !== item)
    onChange({ ...values, equipment: options.equipment.filter(option => chosen.includes(option)) })
  }

  // A new programme keeps the course only when it belongs to that programme.
  function chooseProgramme(value: string) {
    const courses = programmes?.find(option => option.value === value)?.courses ?? []
    const keepCourse = !value || courses.some(course => course.code === values.course)
    onChange({ ...values, programme: value || null, course: keepCourse ? values.course : null })
  }

  return (
    <>
      <Field id="campus" label="Campus" kind="select" value={values.campus ?? ''}
        onChange={value => onChange({ ...values, campus: value || null, building: null, floor: null })}
        options={[{ value: '', label: 'Choose a campus' }, ...locations.campuses.map(option => ({ value: option.name, label: option.name }))]} />
      <Field id="building" label="Building" kind="select" value={values.building ?? ''} disabled={!campus}
        onChange={value => onChange({ ...values, building: value || null, floor: null })}
        options={[{ value: '', label: 'Choose a building' }, ...(campus?.buildings ?? []).map(option => ({ value: option.name, label: option.name }))]} />
      <Field id="floor" label="Floor" kind="select" value={values.floor?.toString() ?? ''} disabled={!building}
        onChange={value => onChange({ ...values, floor: value ? Number(value) : null })}
        options={[{ value: '', label: 'Choose a floor' }, ...(building?.floors ?? []).map(floor => ({ value: String(floor), label: `Floor ${floor}` }))]} />
      <Field id="minSeats" label="Minimum seats" kind="select" value={values.minSeats?.toString() ?? ''}
        onChange={value => onChange({ ...values, minSeats: value ? Number(value) : null })}
        options={[{ value: '', label: 'Choose minimum seats' }, ...options.minimumSeats.map(seats => ({ value: String(seats), label: `${seats} or more` }))]} />

      {programmes && (
        <div className="room-filters-labels">
          <Field id="programme" label="Activity programme" kind="select" value={values.programme ?? ''} onChange={chooseProgramme}
            options={[{ value: '', label: 'Any programme' }, ...programmes.map(option => ({ value: option.value, label: option.value }))]} />
          <Field id="course" label="Activity course" kind="select" value={values.course ?? ''}
            onChange={value => onChange({ ...values, course: value || null })}
            options={[{ value: '', label: 'Any course' }, ...shownProgrammes.flatMap(option => option.courses.map(course =>
              ({ value: course.code, label: `${course.code} · ${course.name}`, group: option.value })))]} />
        </div>
      )}

      {/* Equipment (Figma Filter / Checkbox row): the room must have every ticked item. The icons are decorative. */}
      <div className="filter-group" role="group" aria-labelledby="equipment-title">
        <h2 id="equipment-title">Equipment</h2>
        <div className="checkbox-grid">
          {options.equipment.map(item => {
            const id = `equipment-${equipmentIcon(item)}`
            return (
              <label className="checkbox-row" htmlFor={id} key={item}>
                <span className="checkbox">
                  <input type="checkbox" id={id} name="equipment" value={item} checked={values.equipment.includes(item)}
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
    </>
  )
}
