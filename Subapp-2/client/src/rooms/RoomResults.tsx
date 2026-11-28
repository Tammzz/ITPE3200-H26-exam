import { Link } from 'react-router-dom'
import type { RoomOptionsResponse, RoomResponse } from '../api/types'
import Icon from '../shared/Icon'
import { InfoRowItem } from '../shared/InfoList'
import { equipmentIcon, seatsText } from './roomDisplay'
import { TimelineGrid } from './Timeline'
import type { GridColumn } from './timelineBlocks'

/* The room's equipment as icon tiles (owner request in the colour palette work): each icon alone in its tile, with
   the name as a tooltip and as visually hidden text, because the labels are gone. */
function EquipmentTiles({ equipment }: { equipment: string[] }) {
  if (equipment.length === 0) return null
  return (
    <ul className="equipment-tiles" role="list" aria-label="Equipment">
      {equipment.map(item => (
        <li className="equipment-tile" title={item} key={item}>
          <Icon name={equipmentIcon(item)} />
          <span className="sr-only">{item}</span>
        </li>
      ))}
    </ul>
  )
}

/* Room result (Figma Room / Compact result), mobile and tablet, as Subapp 1's _RoomResult: the room name, building
   and floor, seats, the room's own equipment as icon tiles, then View room. The icons are decorative. */
export function RoomResult({ room, to }: { room: RoomResponse; to: string }) {
  // Ties View room to this room's name, so screen readers can tell the results' links apart.
  const titleId = `room-${room.roomId}-title`
  return (
    <article className="room-result">
      <div className="room-result-details">
        <h2 className="room-result-title" id={titleId}>{room.name}</h2>
        <p className="icon-text"><Icon name="building-and-floor" /><span>{room.building} · Floor {room.floor}</span></p>
        <p className="icon-text"><Icon name="seat" /><span>{seatsText(room.capacity)}</span></p>
        <EquipmentTiles equipment={room.equipment} />
      </div>
      <div className="room-result-action">
        <Link className="btn btn-secondary" to={to} aria-describedby={titleId}>
          View room
          <Icon name="forward" />
        </Link>
      </div>
    </article>
  )
}

export interface RoomColumn {
  room: RoomResponse
  state: 'Available' | 'Selected' | 'Unavailable'
  selectHref: string
  column: GridColumn
}

/* Room columns (Figma Room comparison and hourly availability), desktop, as Subapp 1's _RoomTimeline: a row of room
   headers, then the day's grid. Each header (Figma Room / Timeline header) has the name, building and floor, seats,
   the equipment as icon tiles, then Select room in Pine while the room is free, or the Selected label on the chosen room.
   There are always five columns: with fewer rooms the rest stay empty, with their divider lines. */
export function RoomColumns({ rooms, hours, columnCount }: {
  rooms: RoomColumn[]; hours: Pick<RoomOptionsResponse, 'startTimes' | 'endTimes'>; columnCount: number
}) {
  return (
    <div className="timeline">
      <div className="timeline-headers">
        <div className="timeline-gutter"></div>
        {rooms.map(({ room, state, selectHref }) => {
          const titleId = `room-header-${room.roomId}`
          return (
            <section className="room-header" aria-labelledby={titleId} key={room.roomId}>
              <h2 className="room-header-title" id={titleId}>{room.name}</h2>
              <div className="room-header-details info-list-compact">
                <InfoRowItem icon="building-and-floor" text={`${room.building} · Floor ${room.floor}`} />
                <InfoRowItem icon="seat" text={seatsText(room.capacity)} />
                <EquipmentTiles equipment={room.equipment} />
              </div>
              {state === 'Available' && (
                <Link id={`select-room-${room.roomId}`} className="btn btn-primary btn-select btn-compact" to={selectHref}
                  aria-describedby={titleId}>Select room</Link>
              )}
              {/* A status label in the shape of the compact secondary button. It is not a link. */}
              {state === 'Selected' && (
                <p id={`select-room-${room.roomId}`} className="btn btn-secondary btn-compact btn-static">Selected</p>
              )}
            </section>
          )
        })}
        {/* Empty columns up to a full page. They hold nothing, so screen readers skip them. */}
        {Array.from({ length: Math.max(columnCount - rooms.length, 0) }, (_, i) => (
          <div className="room-header-empty" aria-hidden="true" key={i}></div>
        ))}
      </div>

      <TimelineGrid hours={hours} columns={rooms.map(room => room.column)} columnCount={columnCount} />
    </div>
  )
}
