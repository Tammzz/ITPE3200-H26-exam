# Spec 07: Attendance and ending

Owners:

* @Bhavan — [S07T01](#s07t01)
* @Tammzz — [S07T02](#s07t02)

Status: In progress

Branches: `feature/api-attendance` (@Bhavan) supplied the check-in, check-out and End booking endpoints and the attendance card ([S07T01](#s07t01)). The client pages are planned on `feature/client` (@Tammzz)

Integration: The check-in, check-out and End booking endpoints and the attendance card merged to `main` through PR #52 at `7b231f2`

Outstanding: The attendance card, check-in, check-out, rejoining and End booking in the client ([S07T02](#s07t02)). See [Work](#work)

## Scope

Check-in, check-out, organiser handover, rejoining and End booking in Subapp 2. Planned, not optional. The rules are Subapp 1's, in [Phase 02 spec 05](../phase-02/05-participation-attendance.md). The release job comes over with the backend in [S01T01](01-foundation.md#s01t01).

Only if time runs short and this spec is left out, Subapp 2 must not apply the attendance deadline. Otherwise every booking is released 15 minutes after it starts, because nobody can check in. Set `AttendanceRulesApply` to false after each booking is created, with `ExecuteUpdate` as `DBInit` does for the sample bookings. Leaving the release job out is not enough, because the services also run the release.

## Requirements and contracts

### Attendance endpoints (S07T01)

- `POST /api/bookings/{id}/check-in`, `/check-out` and `/end` through `AttendanceService`. Check-out takes the attendance record the page showed, so an old page cannot close a later check-in. End is refused before the start, and the page offers Cancel instead.
- The booking response includes the attendance card: its state, the student's open attendance record, how many members are checked in, the deadline and what checking out would do.

### Attendance card (S07T02)

The attendance card on the booking page's Overview with every state, check-in, the check-out dialog with handover or ending, rejoining and the End booking dialog, as in Subapp 1. Edit booking switches between Primary and Secondary depending on the card.

## Work

- [X] <a id="s07t01"></a> 🟢 **S07T01** — Add the check-in, check-out and End booking endpoints and the attendance card's state (depends on [S03T02](03-rooms-bookings.md#s03t02))
- [ ] <a id="s07t02"></a> 🟠 **S07T02** — Build the attendance card, check-in, check-out, rejoining and End booking (depends on [S03T03](03-rooms-bookings.md#s03t03), [S07T01](#s07t01))

## Checks

- [X] Check-in opens 15 minutes before the start, an occupied room refuses it, and a missed deadline releases the booking at the deadline. Result: on throwaway databases with the same seed and 31 added bookings, the same 43 check-ins, check-outs, rejoins and Ends, sent in the same order, gave the same results and the same attendance card afterwards in both apps, and left the same bookings, members and attendance records. A check-in 10 minutes before the start was accepted, and one an hour before got 409 `TooEarly`. A check-in while the booking before still had someone checked in got 409 `RoomOccupied`. A booking with fewer than 2 members checked in 15 minutes after its start was released at the deadline, also when the release fell due during the request, and its card told only the student whose check-in the release closed that they were checked out automatically. In 285 comparisons for five students, before and after the writes, the attendance card matched Subapp 1's in all eight states, and an ended booking counted nobody as checked in, even a sample booking with a check-in left open. The apps differ only for a student who may not open the booking page: Subapp 1 opens the preview instead, and the API answers 403, as the contract says. The same student checking in twice at the same moment got one check-in in all 3 rounds
- [X] A check-out leaving fewer than two attendees ends the booking, and the organiser's check-out hands over to the earliest-joined attendee. Result: a member's check-out left the others checked in, and a check-out that left one member ended the booking for everyone, whose card then said it had ended early. When the organiser checked out, the booking passed to the member still checked in who joined first, skipping an earlier member who wasn't checked in, and `newOrganiserName` gave the name Subapp 1 shows on the checked-out card. The former organiser's End then got 403. The check-out dialog matched Subapp 1's in 32 comparisons, including when checking out ends the booking and who becomes the organiser, with unknown join times last. Two check-outs at the same moment that left one member ended the booking once in all 3 rounds, and the organiser checking out twice at once handed the booking over once
- [X] An old page's check-out and a second End are refused. Result: a check-out naming the check-in from before the student rejoined got 409 `NoOpenAttendance`, and the newer check-in stayed open. A check-out after the student had already checked out got 409 `NotMember`. Subapp 1 shows "This page was out of date, so nothing changed." for both. A check-out naming another student's check-in got 409 `NoOpenAttendance`, and both students stayed checked in. A second End got 409 `AlreadyEnded`, End before the start 409 `NotStarted`, and End by a member 403. Two Ends at the same moment gave one 204 and one 409 `AlreadyEnded` in all 3 rounds, and an End and a check-out at the same moment always left the booking ended with nobody checked in
- [ ] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom
- [ ] Independent owner review, testing and debugging
