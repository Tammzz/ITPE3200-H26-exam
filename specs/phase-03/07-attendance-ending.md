# Spec 07: Attendance and ending

Owners:

* @Bhavan — [S07T01](#s07t01)
* @Tammzz — [S07T02](#s07t02)

Status: Planned

Branches: Not created. Planned: `feature/api` (@Bhavan) and `feature/client` (@Tammzz)

Integration: Not merged to `main`

## Scope

Check-in, check-out, organiser handover, rejoining and End booking in Subapp 2. Planned, not optional. The rules are Subapp 1's, in [Phase 02 spec 05](../phase-02/05-participation-attendance.md). The release job comes over with the backend in [S01T01](01-foundation.md#s01t01).

Only if time runs short and this spec is left out, Subapp 2 must not apply the attendance deadline. Otherwise every booking is released 15 minutes after it starts, because nobody can check in. Set `AttendanceRulesApply` to false after each booking is created, with `ExecuteUpdate` as `DBInit` does for the sample bookings. Leaving the release job out is not enough, because the services also run the release.

## Requirements and contracts

### Attendance endpoints (S07T01)

- `POST /api/bookings/{id}/check-in`, `/check-out` and `/end` through `AttendanceService`. Check-out takes the attendance record the page showed, so an old page cannot close a later check-in. End is refused before the start, and the page offers Cancel instead.
- The booking response includes the attendance card's state: the student's open attendance record, who is checked in and the deadline.

### Attendance card (S07T02)

The attendance card on the booking page's Overview with every state, check-in, the check-out dialog with handover or ending, rejoining and the End booking dialog, as in Subapp 1. Edit booking switches between Primary and Secondary depending on the card.

## Work

- [ ] <a id="s07t01"></a> 🟠 **S07T01** — Add the check-in, check-out and End booking endpoints and the attendance card's state (depends on [S03T02](03-rooms-bookings.md#s03t02))
- [ ] <a id="s07t02"></a> 🟠 **S07T02** — Build the attendance card, check-in, check-out, rejoining and End booking (depends on [S03T03](03-rooms-bookings.md#s03t03), [S07T01](#s07t01))

## Checks

- [ ] Check-in opens 15 minutes before the start, an occupied room refuses it, and a missed deadline releases the booking at the deadline
- [ ] A check-out leaving fewer than two attendees ends the booking, and the organiser's check-out hands over to the earliest-joined attendee
- [ ] An old page's check-out and a second End are refused
- [ ] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom
- [ ] Independent owner review, testing and debugging
