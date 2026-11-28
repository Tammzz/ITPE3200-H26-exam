import { useRef, useState } from 'react'
import type { FieldErrors } from '../api/client'
import type { BookingVisibility, ProgrammeOption, RoomOptionsResponse } from '../api/types'
import { seatsText } from '../rooms/roomDisplay'
import { EquipmentList } from '../rooms/RoomParts'
import { dateValueText } from '../shared/campusTime'
import Field from '../shared/Field'
import Icon from '../shared/Icon'
import type { BookingFormValues } from './draft'
import { dateOptions, timeOptions, withBlank } from './bookingTime'

/* The pieces Add booking details and Edit booking share, as Subapp 1's _RoomSummary, _BookingActivityFields and
   _DateTimeSection. */

export interface SummaryRoom {
  name: string
  capacity: number
  equipment: string[]
  campus: string
  building: string
  floor: number
}

/* Selected room summary (Figma Booking / Room summary, Layout=Plain): the room name, then icon rows. The icons are
   decorative, so a row that needs it has a label for screen readers. The section heading and Change room belong to
   the page. */
export function RoomSummary({ room }: { room: SummaryRoom }) {
  return (
    <div className="room-summary">
      <h3 className="room-summary-title">Room {room.name}</h3>
      <p className="icon-text"><Icon name="seat" /><span>{seatsText(room.capacity)}</span></p>
      <EquipmentList equipment={room.equipment} />
      <p className="icon-text"><Icon name="campus-and-area" /><span><span className="sr-only">Campus: </span>{room.campus}</span></p>
      <p className="icon-text"><Icon name="building-and-floor" /><span>{room.building} · Floor {room.floor}</span></p>
    </div>
  )
}

type Change = (change: Partial<BookingFormValues>) => void

/* Who can join, Programme and Course (Figma Book / create-form and Manage / edit-form). The radio buttons are a
   fieldset, so screen readers hear "Who can join" with each choice. Course lists the chosen programme's courses
   only, and stays disabled until a programme is chosen. A new programme clears a course from another one. */
export function ActivityFields({ values, errors, programmes, onChange }:
  { values: BookingFormValues; errors: FieldErrors; programmes: ProgrammeOption[]; onChange: Change }) {
  const programme = programmes.find(option => option.value === values.activityProgramme)
  const choices: { value: BookingVisibility; label: string; hint: string }[] = [
    { value: 'Private', label: 'Private', hint: 'Only students you invite can join.' },
    { value: 'Public', label: 'Public', hint: 'Students can find this booking and join.' },
  ]

  function chooseProgramme(value: string) {
    const courses = programmes.find(option => option.value === value)?.courses ?? []
    onChange({
      activityProgramme: value,
      courseCode: courses.some(course => course.code === values.courseCode) ? values.courseCode : '',
    })
  }

  return (
    <>
      <fieldset className="booking-form-section" aria-describedby={errors.visibility ? 'visibility-error' : undefined}>
        <legend className="booking-form-section-title">Who can join</legend>
        {choices.map(choice => (
          <label className="choice" key={choice.value}>
            <span className="choice-control">
              <input type="radio" className="radio" name="visibility" id={`visibility-${choice.value.toLowerCase()}`}
                value={choice.value} checked={values.visibility === choice.value}
                aria-describedby={`visibility-${choice.value.toLowerCase()}-hint`}
                onChange={() => onChange({ visibility: choice.value })} />
            </span>
            <span className="choice-text">
              <span>{choice.label}</span>
              <span className="choice-hint" id={`visibility-${choice.value.toLowerCase()}-hint`}>{choice.hint}</span>
            </span>
          </label>
        ))}
        {errors.visibility && <span className="field-error field-validation-error" id="visibility-error">{errors.visibility}</span>}
      </fieldset>

      <div className="booking-form-section">
        <Field id="activityProgramme" label="Programme (optional)" kind="select" value={values.activityProgramme}
          error={errors.activityProgramme} onChange={chooseProgramme}
          options={[{ value: '', label: 'Select programme' }, ...programmes.map(option => ({ value: option.value, label: option.value }))]} />
        <Field id="courseCode" label="Course (optional)" kind="select" value={values.courseCode} error={errors.courseCode}
          disabled={!programme} onChange={value => onChange({ courseCode: value })}
          options={[{ value: '', label: 'Select course' }, ...(programme?.courses ?? []).map(course => ({ value: course.code, label: `${course.code} · ${course.name}` }))]} />
      </div>
    </>
  )
}

/* Date & time (Figma Book / date-edit and Manage / edit-date). Mobile and tablet: a card with the date and time and
   Edit, which opens the fields in place. Cancel then puts back the values from before Edit, never the title or
   description. Desktop: the fields at the bottom of the form card, always open (the CSS). The card opens by itself
   when the times need correcting (open), and offers Cancel when valid times were refused (refused). */
export function DateTimeSection({ values, errors, options, open, refused, isEdit, onChange, onOpen }: {
  values: BookingFormValues; errors: FieldErrors; options: RoomOptionsResponse
  open: boolean; refused: boolean; isEdit: boolean
  onChange: Change; onOpen: (open: boolean) => void
}) {
  const [snapshot, setSnapshot] = useState<Pick<BookingFormValues, 'date' | 'start' | 'end'> | null>(
    refused ? { date: values.date, start: values.start, end: values.end } : null)
  const editRef = useRef<HTMLButtonElement>(null)

  function edit() {
    setSnapshot({ date: values.date, start: values.start, end: values.end })
    onOpen(true)
    window.requestAnimationFrame(() => document.getElementById('date')?.focus())
  }

  function cancel() {
    if (snapshot) onChange(snapshot)
    setSnapshot(null)
    onOpen(false)
    window.requestAnimationFrame(() => editRef.current?.focus())
  }

  const validDate = values.date !== ''
  return (
    <section className={`booking-time booking-panel${open ? ' is-editing' : ''}${isEdit ? ' booking-time-edit' : ''}`}
      aria-labelledby="booking-time-heading">
      <h2 id="booking-time-heading" className="desktop:hidden">Date &amp; time</h2>
      <div className="booking-time-read">
        <div className="booking-time-summary">
          <p className="icon-text"><Icon name="calendar" /><span>{validDate ? dateValueText(values.date) : ''}</span></p>
          <p className="icon-text"><Icon name="clock" /><span>{values.start && values.end ? `${values.start}–${values.end}` : ''}</span></p>
        </div>
        <button type="button" className="btn btn-secondary w-full" ref={editRef} onClick={edit}
          aria-expanded={open} aria-controls="booking-time-fields">Edit</button>
      </div>
      <div id="booking-time-fields" className="booking-time-fields">
        <Field id="date" label="Date" kind="select" icon="calendar" value={values.date} error={errors.date}
          onChange={value => onChange({ date: value })}
          options={validDate ? dateOptions(options, values.date) : withBlank(dateOptions(options, null))} />
        <div className="field-row">
          <Field id="start" label="Start" kind="select" value={values.start} error={errors.start}
            onChange={value => onChange({ start: value })} options={timeOptions(options, options.startTimes, values.start)} />
          <Field id="end" label="End" kind="select" value={values.end} error={errors.end}
            onChange={value => onChange({ end: value })} options={timeOptions(options, options.endTimes, values.end)} />
        </div>
        {/* Cancel only after Edit, or when the times were refused. While the times need correcting it stays hidden. */}
        <button type="button" className="btn btn-text booking-time-cancel desktop:hidden" hidden={!open || !snapshot}
          onClick={cancel}>Cancel</button>
      </div>
    </section>
  )
}
