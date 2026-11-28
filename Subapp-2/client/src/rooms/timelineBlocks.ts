import type { RoomOptionsResponse, TimelineBlock } from '../api/types'
import { campusValues, dateValueText, minutesOf } from '../shared/campusTime'

/* Where each block goes on the day's timeline from 08:00 to 22:00. The API sends each room's blocks for the campus day
   in UTC. The client places them on the grid and adds the chosen time as the Selected block. */

export type BlockKind = 'Booked' | 'Unavailable' | 'Selected'

export interface GridBlock {
  kind: BlockKind
  label: string // "Booked" for a student booking, the title of a campus block, or "Selected"
  timeText: string // The block's own campus times, "09:00–10:30"
  offsetHours: number // Hours after 08:00
  lengthHours: number // Hours it covers on the grid
}

export interface GridColumn {
  label: string // What screen readers call the column's list: "A-204, Thu, 1 Oct 2026"
  blocks: GridBlock[]
}

export type Hours = Pick<RoomOptionsResponse, 'startTimes' | 'endTimes'>
export const openingOf = (hours: Hours) => minutesOf(hours.startTimes[0])!
export const closingOf = (hours: Hours) => minutesOf(hours.endTimes[hours.endTimes.length - 1])!

/* One block on the grid of the given day. A row that starts earlier, ends later or runs past midnight is drawn for
   its part on the grid, with its real times as text. A block with no part on the grid is left out. */
function toBlock(hours: Hours, kind: BlockKind, label: string, timeText: string, startMinutes: number, endMinutes: number): GridBlock | null {
  const opening = openingOf(hours)
  const drawnStart = Math.max(startMinutes, opening)
  const drawnEnd = Math.min(endMinutes, closingOf(hours))
  if (drawnEnd <= drawnStart) return null
  return { kind, label, timeText, offsetHours: (drawnStart - opening) / 60, lengthHours: (drawnEnd - drawnStart) / 60 }
}

// Minutes after the chosen day's midnight, so a time on another day falls before or after the grid.
function minutesOnDay(utc: string, date: string): number {
  const campus = campusValues(utc)
  const dayOffset = (Date.parse(`${campus.date}T00:00:00Z`) - Date.parse(`${date}T00:00:00Z`)) / 86_400_000
  return dayOffset * 24 * 60 + campus.minutes
}

/* A room's blocks for one campus day, in time order, with the chosen time as the Selected block when selection is
   set. Every student booking reads "Booked", so no one's booking is revealed. */
export function gridBlocks(hours: Hours, blocks: TimelineBlock[], date: string, selection: { start: string; end: string } | null): GridBlock[] {
  const result: GridBlock[] = []
  for (const block of blocks) {
    const start = campusValues(block.startUtc)
    const end = campusValues(block.endUtc)
    const drawn = toBlock(hours, block.kind, block.kind === 'Booked' ? 'Booked' : block.title ?? 'Unavailable',
      `${start.time}–${end.time}`, minutesOnDay(block.startUtc, date), minutesOnDay(block.endUtc, date))
    if (drawn) result.push(drawn)
  }
  if (selection) {
    const drawn = toBlock(hours, 'Selected', 'Selected', `${selection.start}–${selection.end}`,
      minutesOf(selection.start)!, minutesOf(selection.end)!)
    if (drawn) result.push(drawn)
  }
  return result.sort((a, b) => a.offsetHours - b.offsetHours)
}

// The name of a room's column of blocks: "A-204, Thu, 1 Oct 2026".
export const columnLabel = (roomName: string, date: string) => `${roomName}, ${dateValueText(date)}`
