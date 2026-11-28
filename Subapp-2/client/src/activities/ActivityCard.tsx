import { Link } from 'react-router-dom'
import type { ActivityListItem, ProgrammeOption } from '../api/types'
import { activityText } from '../bookings/bookingDisplay'
import { dateText, timeRangeText } from '../shared/campusTime'
import Icon from '../shared/Icon'
import { seatsReservedText } from './activitySearch'

/* Activity card (Figma Join a room / Activity card), as Subapp 1's _ActivityCard: the title, the programme and
   course, room and campus on the left, time and date on the right, the seats reserved, then View activity, or
   View booking for a booking the student is already in. The icons are decorative, so each detail carries a label
   that only screen readers get. */
export default function ActivityCard({ activity, programmes, to }:
  { activity: ActivityListItem; programmes: ProgrammeOption[]; to: string }) {
  // Ties the action to this card's title, so screen readers can tell the cards' links apart.
  const titleId = `activity-${activity.bookingId}-title`
  const labels = activityText(programmes, activity.activityProgramme, activity.courseCode)

  return (
    <article className="activity-card">
      <div className="activity-card-summary">
        <div className="activity-card-heading">
          <h2 className="activity-card-title" id={titleId}>{activity.title}</h2>
          {labels && <p><span className="sr-only">Programme and course: </span>{labels}</p>}
        </div>
        <div className="activity-card-details">
          <div className="activity-card-place">
            <p className="icon-text"><Icon name="room" /><span><span className="sr-only">Room: </span>{activity.roomName}</span></p>
            <p className="icon-text"><Icon name="campus-and-area" /><span><span className="sr-only">Campus: </span>{activity.campus}</span></p>
          </div>
          <div className="activity-card-schedule">
            <p className="icon-text">
              <Icon name="clock" /><span><span className="sr-only">Time: </span>{timeRangeText(activity.startUtc, activity.endUtc)}</span>
            </p>
            <p className="icon-text">
              <Icon name="calendar" /><span><span className="sr-only">Date: </span>{dateText(activity.startUtc)}</span>
            </p>
          </div>
        </div>
        <p className="icon-text"><Icon name="student" /><span>{seatsReservedText(activity.seatsReserved, activity.capacity)}</span></p>
      </div>
      <div className="booking-card-actions">
        <Link className="btn btn-secondary" to={to} aria-describedby={titleId}>
          {activity.isMember ? 'View booking' : 'View activity'}
          <Icon name="forward" />
        </Link>
      </div>
    </article>
  )
}
