import type { CSSProperties } from 'react'
import { closingOf, openingOf, type BlockKind, type GridBlock, type GridColumn, type Hours } from './timelineBlocks'

/* The day's timeline from 08:00 to 22:00 (Figma Full day / 08:00–22:00 and Timeline / Event), as Subapp 1's
   _TimelineGrid, _TimelineEvent and _TimelineLegend. timelineBlocks places the blocks. */

const kindClass: Record<BlockKind, string> = { Booked: '', Unavailable: ' hatch', Selected: ' timeline-event-selected' }

/* One block. The style attribute is Subapp 1's one agreed inline-style exception: it only passes the two numbers,
   and the CSS turns them into top and height. A 30-minute block shows its title only, so its time is kept for
   screen readers. */
function TimelineEvent({ block }: { block: GridBlock }) {
  const style = { '--event-start': block.offsetHours, '--event-length': block.lengthHours } as CSSProperties
  return (
    <li className={`timeline-event${kindClass[block.kind]}`} style={style}>
      <span className="timeline-event-title">{block.label}</span>
      <span className={block.lengthHours > 0.5 ? undefined : 'sr-only'}>{block.timeText}</span>
    </li>
  )
}

/* The hour labels and lines, then one column of blocks per room. The hours are a visual scale, hidden from screen
   readers, because every block states its own time. Columns after the last room stay empty with their lines.
   dividers is off on the room page, where the one column has no neighbour. */
export function TimelineGrid({ hours, columns, columnCount, dividers = true }:
  { hours: Hours; columns: GridColumn[]; columnCount: number; dividers?: boolean }) {
  const hourMarks: string[] = []
  for (let minutes = openingOf(hours); minutes <= closingOf(hours); minutes += 60) {
    hourMarks.push(`${String(minutes / 60).padStart(2, '0')}:00`)
  }

  return (
    <div className={`timeline-grid${dividers ? '' : ' timeline-grid-plain'}`}>
      <div className="timeline-hours" aria-hidden="true">
        {hourMarks.map(hour => (
          <div className="timeline-hour" key={hour}>
            <span className="timeline-hour-label">{hour}</span>
            <span className="timeline-hour-line"></span>
          </div>
        ))}
      </div>

      {columns.map(column => (
        <div className="timeline-column" key={column.label}>
          {column.blocks.length > 0 && (
            <ul className="timeline-events" role="list" aria-label={column.label}>
              {column.blocks.map(block => <TimelineEvent key={`${block.kind}-${block.offsetHours}`} block={block} />)}
            </ul>
          )}
        </div>
      ))}

      {Array.from({ length: Math.max(columnCount - columns.length, 0) }, (_, i) => (
        <div className="timeline-column" aria-hidden="true" key={`empty-${i}`}></div>
      ))}
    </div>
  )
}

/* Timeline legend (Figma Timeline / Legend): what the empty grid and the two grey block styles mean.
   The swatches are decorative. The Unavailable one carries the same hatch as its blocks. */
export function TimelineLegend() {
  return (
    <ul className="timeline-legend" role="list" aria-label="Timeline legend">
      <li className="legend-item"><span className="legend-swatch" aria-hidden="true"></span>Available</li>
      <li className="legend-item"><span className="legend-swatch legend-swatch-taken" aria-hidden="true"></span>Booked</li>
      <li className="legend-item"><span className="legend-swatch legend-swatch-taken hatch" aria-hidden="true"></span>Unavailable</li>
    </ul>
  )
}
