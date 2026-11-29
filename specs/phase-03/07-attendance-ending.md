# Spec 07: Attendance and ending

Owners:

* @Bhavan — [S07T01](#s07t01)
* @Tammzz — [S07T02](#s07t02)

Status: Implemented

Branches: `feature/api-attendance` (@Bhavan) supplied the check-in, check-out and End booking endpoints and the attendance card ([S07T01](#s07t01)). The client pages ([S07T02](#s07t02)) were built on `feature/client` (@Tammzz)

Integration: The check-in, check-out and End booking endpoints and the attendance card merged to `main` through PR #52 at `7b231f2`, and the client pages through PR #56

Outstanding: None in this spec

## Scope

Check-in, check-out, organiser handover, rejoining and End booking in Subapp 2. Planned, not optional. The rules are Subapp 1's, in [Phase 02 spec 05](../phase-02/05-participation-attendance.md). The release job comes over with the backend in [S01T01](01-foundation.md#s01t01).

Only if time runs short and this spec is left out, Subapp 2 must not apply the attendance deadline. Otherwise every booking is released 15 minutes after it starts, because nobody can check in. Set `AttendanceRulesApply` to false after each booking is created, with `ExecuteUpdate` as `DBInit` does for the sample bookings. Leaving the release job out is not enough, because the services also run the release.

## Requirements and contracts

### Attendance endpoints (S07T01)

- `POST /api/bookings/{id}/check-in`, `/check-out` and `/end` through `AttendanceService`. Check-out takes the attendance record the page showed, so an old page cannot close a later check-in. End is refused before the start, and the page offers Cancel instead.
- The booking response includes the attendance card: its state, the student's open attendance record, how many members are checked in, the deadline and what checking out would do.

### Attendance card (S07T02)

The attendance card on the booking page's Overview with every state, check-in, the check-out dialog with handover or ending, rejoining and the End booking dialog, as in Subapp 1. Edit booking switches between Primary and Secondary depending on the card.

### What the attendance card does

- **The card** sits at the top of the Overview, under the attendance toast and any banner. Its title and sentence are Subapp 1's for each of the eight states, in campus time, built from the API's `attendance` (`attendanceDisplay.ts`). Bookings without attendance rules, such as the sample bookings, leave out the deadline: "Check-in opens at 13:45." while upcoming, then "Check in when you’re in the room. The booking ends at 16:00." Right after a check-out that handed the booking over, the checked-out card starts with "Jonas Larsen is now the organiser." once.
- **Overview buttons.** Check in and Rejoin are Primary, and Check out is Secondary. The organiser gets Edit booking until the booking ends, Cancel booking before the start, and End booking in its place from the start until the end. Edit booking is Primary only while the card has no action, so the page has one Primary button. A member gets the back button only while the card has no action.
- **Addresses.** The dialogs have their own addresses, as Cancel booking does, so Back closes them: `/bookings/checkout/{id}?attendanceId={n}` and `/bookings/end/{id}`, keeping `from`. The check-out dialog reads the booking again first, so it describes who is checked in now. If check-in n is no longer open, the Overview opens without the dialog. End booking's address opens the Overview without the dialog before the start or after the end, and Access denied for anyone but the organiser.
- **Check out?** shows the booking lines and "Jonas Larsen becomes the organiser. You can rejoin while the booking is active." for the organiser, or the second sentence alone for a member, with Check out and Stay checked in. When fewer than 2 would stay checked in, it is "Check out and end the booking?" with no booking lines and Check out and end. **End booking?** shows the booking lines and "Everyone still here is checked out and the room is freed for others. Pending invitations expire.", with End booking and Keep booking.
- **After an action** the booking is read again, so the card shows where the student is now. A success shows "You checked in", "You checked out", "You rejoined" or "Booking ended" above the card, and focus moves to the card's title, because its button has changed or gone. A refusal shows Subapp 1's banner above the card, which takes focus: "Check-in opens at 13:45.", "You can’t check in yet. A-204 is still in use. Try again when the room is free.", "This page was out of date, so nothing changed.", "The room is full. The last available seat has been taken.", "You have another joined booking at this time. Check out of it first, then rejoin." or "This booking hasn’t started yet, so you can’t end it. Cancel it instead.", where "Cancel it" opens the cancel dialog. A booking that ended or was released meanwhile shows its card with no banner, and a repeated press only reads the booking again. Stay checked in, Keep booking and Escape return focus to the button that opened the dialog.

Decisions taken for S07T02:

- **Refusal banners use the booking as it is now.** The booking is read again before the banner is built, so "Check-in opens at …" names the current opening time, as Subapp 1's does.
- **The new organiser's name** is kept in the page's state for that visit, in place of Subapp 1's TempData, so a reload leaves it out.

## Work

- [X] <a id="s07t01"></a> 🟢 **S07T01** — Add the check-in, check-out and End booking endpoints and the attendance card's state (depends on [S03T02](03-rooms-bookings.md#s03t02))
- [X] <a id="s07t02"></a> 🟢 **S07T02** — Build the attendance card, check-in, check-out, rejoining and End booking (depends on [S03T03](03-rooms-bookings.md#s03t03), [S07T01](#s07t01))

## Checks

- [X] Check-in opens 15 minutes before the start, an occupied room refuses it, and a missed deadline releases the booking at the deadline. Result: on throwaway databases with the same seed and 31 added bookings, the same 43 check-ins, check-outs, rejoins and Ends, sent in the same order, gave the same results and the same attendance card afterwards in both apps, and left the same bookings, members and attendance records. A check-in 10 minutes before the start was accepted, and one an hour before got 409 `TooEarly`. A check-in while the booking before still had someone checked in got 409 `RoomOccupied`. A booking with fewer than 2 members checked in 15 minutes after its start was released at the deadline, also when the release fell due during the request, and its card told only the student whose check-in the release closed that they were checked out automatically. In 285 comparisons for five students, before and after the writes, the attendance card matched Subapp 1's in all eight states, and an ended booking counted nobody as checked in, even a sample booking with a check-in left open. The apps differ only for a student who may not open the booking page: Subapp 1 opens the preview instead, and the API answers 403, as the contract says. The same student checking in twice at the same moment got one check-in in all 3 rounds
- [X] A check-out leaving fewer than two attendees ends the booking, and the organiser's check-out hands over to the earliest-joined attendee. Result: a member's check-out left the others checked in, and a check-out that left one member ended the booking for everyone, whose card then said it had ended early. When the organiser checked out, the booking passed to the member still checked in who joined first, skipping an earlier member who wasn't checked in, and `newOrganiserName` gave the name Subapp 1 shows on the checked-out card. The former organiser's End then got 403. The check-out dialog matched Subapp 1's in 32 comparisons, including when checking out ends the booking and who becomes the organiser, with unknown join times last. Two check-outs at the same moment that left one member ended the booking once in all 3 rounds, and the organiser checking out twice at once handed the booking over once
- [X] An old page's check-out and a second End are refused. Result: a check-out naming the check-in from before the student rejoined got 409 `NoOpenAttendance`, and the newer check-in stayed open. A check-out after the student had already checked out got 409 `NotMember`. Subapp 1 shows "This page was out of date, so nothing changed." for both. A check-out naming another student's check-in got 409 `NoOpenAttendance`, and both students stayed checked in. A second End got 409 `AlreadyEnded`, End before the start 409 `NotStarted`, and End by a member 403. Two Ends at the same moment gave one 204 and one 409 `AlreadyEnded` in all 3 rounds, and an End and a check-out at the same moment always left the booking ended with nobody checked in
- [X] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom. Result (headless Edge, against a throwaway API with booking times and `AttendanceRulesApply` set in its database): 48 scripted checks passed. They cover the card's text in every state, with and without attendance rules, Check in, the checked-in counts, Check out with a handover, Rejoin, a check-out that ends the booking, End booking, the released card with and without the automatic check-out, the Overview's buttons in each state, and the six refusal banners, including an old dialog, a closed check-in's address, End before the start with its Cancel it link, and End booking's address for a member. Tab reaches Check in with a visible focus ring, Enter checks in, and Space on Check out opens its dialog. Focus moves to the card after a success and to the banner after a refusal, and returns to Check out or End booking after Stay checked in, Keep booking and Escape. The check-in, checked-in, checked-out and released cards and both dialogs were captured at 390, 768, 1440 and 320px, and none scrolls sideways at 320px (200% zoom). Compared with Figma by eye: `Attend / checkin-open` at 1440px and `checkout-confirm` at 390px. Not tested yet: a screen reader, and the Figma comparison at every width. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] Independent owner review, testing and debugging. Result: @Tammzz reviewed, tested and debugged the client task and @Bhavan the API task, by hand
