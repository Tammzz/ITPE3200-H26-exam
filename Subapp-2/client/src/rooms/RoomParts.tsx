import { Link } from 'react-router-dom'
import Icon from '../shared/Icon'
import { equipmentIcon } from './roomDisplay'

/* The smaller pieces of Book a room, as Subapp 1's partials of the same names, with the same classes. */

/* The room's own equipment, each with its icon and name. The CSS draws the dot between items.
   role="list" keeps the list semantics in Safari with VoiceOver, which drops them once the list style is reset. */
export function EquipmentList({ equipment }: { equipment: string[] }) {
  if (equipment.length === 0) return null
  return (
    <ul className="equipment-list" role="list" aria-label="Equipment">
      {equipment.map(item => (
        <li className="equipment-item" key={item}>
          <Icon name={equipmentIcon(item)} />
          <span>{item}</span>
        </li>
      ))}
    </ul>
  )
}

/* A segmented control's button (Figma Navigation / Date stepper and Room pager): a link while there is somewhere to
   go, otherwise a disabled button. The next arrow is the library's one chevron (Icon / Back) turned around. */
function Segment({ to, id, label, next = false }: { to: string | null; id: string; label: string; next?: boolean }) {
  const className = `segment${next ? ' icon-flip' : ''}`
  return to ? (
    <Link className={className} to={to} id={id} aria-label={label}><Icon name="back" /></Link>
  ) : (
    <button type="button" className={className} disabled id={id} aria-label={label}><Icon name="back" /></button>
  )
}

// Date stepper, desktop toolbar: previous day, the chosen date, next day. Previous is disabled on today's date.
export function DateStepper({ dateText, previous, next }: { dateText: string; previous: string | null; next: string }) {
  return (
    <div className="segmented date-stepper">
      <Segment to={previous} id="date-previous" label="Previous day" />
      <p className="segment segment-text">
        <Icon name="calendar" />
        <span><span className="sr-only">Date: </span>{dateText}</span>
      </p>
      <Segment to={next} id="date-next" label="Next day" next />
    </div>
  )
}

// Room pager, desktop toolbar: the previous and next page of room columns. A side with no more rooms is disabled.
export function RoomPager({ previous, next }: { previous: string | null; next: string | null }) {
  return (
    <div className="segmented room-pager">
      <Segment to={previous} id="rooms-previous" label="Previous rooms" />
      <Segment to={next} id="rooms-next" label="Next rooms" next />
    </div>
  )
}

/* Selection bar (Figma Booking / Selection bar), desktop only: the selected room with the date and time, and
   Continue to booking. It is fixed to the bottom of the window, next to the timeline. Nothing is saved here.
   The note only shows while a booking is edited. */
export function SelectionBar({ text, note, to, state, label }:
  { text: string; note: string | null; to: string; state?: unknown; label: string }) {
  return (
    <section className="selection-bar max-desktop:hidden" aria-label="Your selection">
      <div className="selection-bar-text">
        <p>{text}</p>
        {note && <p className="reserve-note">{note}</p>}
      </div>
      <Link className="btn btn-primary" to={to} state={state}>{label}</Link>
    </section>
  )
}

const weekdays = [['Mon', 'Monday'], ['Tue', 'Tuesday'], ['Wed', 'Wednesday'], ['Thu', 'Thursday'],
  ['Fri', 'Friday'], ['Sat', 'Saturday'], ['Sun', 'Sunday']]

const monthTitle = new Intl.DateTimeFormat('en-US', { month: 'long', year: 'numeric', timeZone: 'UTC' })
const dayLabel = new Intl.DateTimeFormat('en-GB', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric', timeZone: 'UTC' })

/* Month calendar (Figma Calendar / Month and Calendar / Day), desktop sidebar, Monday first. Every day that can
   still be booked links to Book a room on that day. Days that have passed are plain text. The arrows turn the
   month without changing the chosen date. A real table, so screen readers hear the weekday with each day.
   month is "yyyy-MM"; dayHref and monthHref build the links. */
export function MonthCalendar({ month, selected, today, dayHref, monthHref }: {
  month: string; selected: string; today: string
  dayHref: (date: string) => string; monthHref: (month: string) => string
}) {
  const [year, monthNumber] = month.split('-').map(Number)
  const first = new Date(Date.UTC(year, monthNumber - 1, 1))
  const daysInMonth = new Date(Date.UTC(year, monthNumber, 0)).getUTCDate()
  const leadingBlanks = (first.getUTCDay() + 6) % 7 // getUTCDay counts from Sunday, the calendar from Monday
  const shift = (months: number) => new Date(Date.UTC(year, monthNumber - 1 + months, 1)).toISOString().slice(0, 7)

  const cells: (string | null)[] = Array(leadingBlanks).fill(null)
  for (let day = 1; day <= daysInMonth; day++) cells.push(`${month}-${String(day).padStart(2, '0')}`)
  while (cells.length % 7 !== 0) cells.push(null)
  const weeks = Array.from({ length: cells.length / 7 }, (_, i) => cells.slice(i * 7, i * 7 + 7))

  return (
    <div className="calendar">
      <div className="calendar-nav">
        {month > today.slice(0, 7) ? (
          <Link className="calendar-nav-button" to={monthHref(shift(-1))} id="calendar-previous-month" aria-label="Previous month">
            <Icon name="back" />
          </Link>
        ) : (
          // The current month: earlier months have no day to choose.
          <button type="button" className="calendar-nav-button" disabled id="calendar-previous-month" aria-label="Previous month">
            <Icon name="back" />
          </button>
        )}
        <p className="calendar-title" id="calendar-title">{monthTitle.format(first)}</p>
        <Link className="calendar-nav-button icon-flip" to={monthHref(shift(1))} id="calendar-next-month" aria-label="Next month">
          <Icon name="back" />
        </Link>
      </div>

      <table className="calendar-grid" aria-labelledby="calendar-title">
        <thead>
          <tr>
            {weekdays.map(([shortName, fullName]) => (
              <th scope="col" key={shortName}><span aria-hidden="true">{shortName}</span><span className="sr-only">{fullName}</span></th>
            ))}
          </tr>
        </thead>
        <tbody>
          {weeks.map(week => (
            <tr key={week.find(Boolean)}>
              {week.map((date, i) => {
                if (!date) return <td key={i}></td>
                const day = Number(date.slice(8))
                const label = dayLabel.format(new Date(`${date}T00:00:00Z`)).replace(',', '')
                return (
                  <td key={date}>
                    {date >= today ? (
                      <Link id={`calendar-day-${day}`} className="calendar-day" to={dayHref(date)} aria-label={label}
                        aria-current={date === selected ? 'date' : undefined}>{day}</Link>
                    ) : (
                      <span className="calendar-day" aria-disabled="true">
                        <span className="sr-only">{label}, not available</span><span aria-hidden="true">{day}</span>
                      </span>
                    )}
                  </td>
                )
              })}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
