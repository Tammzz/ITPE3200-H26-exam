# Booking edits after others join

Status: Approved

Specs: [04: Booking management](../../specs/phase-02/04-booking-management.md), [01: Shared design](../../specs/phase-02/01-shared-design.md)

Decision: [P02-D08](README.md#p02-d08)

Proposed by @Bhavan, with additions from @Tammzz. Cut down for the MVP.

<a id="d08"></a>

## D08 · Edits after others join

Concerns: @Bhavan, @Tammzz

### Current behaviour

`IBookingService.TryUpdateBooking` saves an edit in one transaction after checking the time range, that the booking and room exist, and room clashes. It does not check the start time, check-ins, capacity or members' other bookings.

### Rules

- Before the booking starts, and while nobody has checked in, the current organiser can change the room, date and times ([S04T04](../../specs/phase-02/04-booking-management.md#s04t04), [S04T07](../../specs/phase-02/04-booking-management.md#s04t07)). The change saves only if:
  - The new start is in the future, and the times are on :00 or :30.
  - The room is free at the new time.
  - The room fits everyone holding a seat: joined members and unexpired invitations, with the organiser counted once.
  - The organiser and every joined member are free at the new time, using the [D03](invitations-joining-review.md#d03) overlap rule.
- If any check fails, refuse the change with one general message. Nobody is removed and no invitation is cancelled.
- Once the booking starts or anyone checks in, the room, date and times are locked. End booking is the only way to finish early. Extending the end is not part of the MVP.
- Title, description and the other text fields stay editable until the booking ends.
- Visibility also stays editable until the booking ends. Changing it removes nobody and cancels no invitation. Making a booking Private only hides it from discovery.
- There are no automatic notifications. The organiser tells members in the chat. Invitations sent before the start expire at the new start, because expiry follows `StartUtc`. Pending invitees see the new time on their invitation.

### Backend work

[S04T04](../../specs/phase-02/04-booking-management.md#s04t04) implements these service changes.

- No new fields or migrations.
- Inside the existing transaction, `TryUpdateBooking` loads the stored booking with its participants and attendance records. A room or time change is refused when `StartUtc <= nowUtc` or an attendance record exists. Otherwise the service recounts seats against the new room and checks the organiser's and joined members' overlapping memberships before saving. Text-only edits skip these checks.
- The controller passes the server's UTC time, as the comment in `TryUpdateBooking` already plans.
- Add one result for a refused room or time change. `Clash` and `InvalidTimeRange` stay as they are.
- Running every check in the same transaction stops a join or an acceptance at the same moment from overfilling a smaller room.

The room and time rules are implemented in the backend. The edit form does not show the locked fields or the message yet.

### Design

The edit form shows the room, date and times as read-only once they are locked, with a short note that End booking finishes the booking early. A refused change shows the general message and keeps what was entered ([S01T08](../../specs/phase-02/01-shared-design.md#s01t08), [S04T07](../../specs/phase-02/04-booking-management.md#s04t07)). The message reads “We couldn't change the room or time. Check that the room is free and fits everyone, then try again.”
