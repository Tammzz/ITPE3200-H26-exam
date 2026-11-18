# Spec 04: Booking management

Owners:

* @Bhavan — [S04T01](#s04t01)–[S04T04](#s04t04), [S04T06](#s04t06), [S04T09](#s04t09)
* @Tammzz — [S04T05](#s04t05), [S04T07](#s04t07)
* @Tara — [S04T08](#s04t08)

Status: In progress

Branches: `backend-booking-service-layer` supplied the service. `feature/booking-cancellation` supplied cancellation (S04T05). `feature/participant-data-access` supplied organiser-membership creation. `feature/student-booking-lists` supplied the My bookings and Dashboard data. `feature/booking-saves` supplied the full-app creation and editing. `feature/booking-pages` supplied the booking pages (S04T07). `feature/organiser-busy-check` supplied the organiser-busy check (S04T09). All seven are merged. `fix/organiser-busy-message` supplied the organiser-busy result on the booking steps (S04T07), merged through `feature/mvc-pages`. S04T08 has no branch yet

Integration: Booking service merged through PR #8 (`bc212e1`); organiser-membership creation through PR #11 (`4bfbb77`); My bookings and Dashboard data through PR #14 (`4ff8f40`); full-app creation and editing through PR #25 (`250fb3e`); cancellation through PR #32 (`bd63c1e`); the booking pages through PR #36; the organiser-busy check through PR #37 (`fd1045e`); the organiser-busy result on the booking steps through PR #38 (`3829862`)

Outstanding: [S04T08](#s04t08)

## Scope

Complete booking creation/editing, cancellation, My bookings and Dashboard for [Phase 02 MVC](../../docs/planning/phase-02.md#task-allocation). The basic app already saves bookings. Add the signed-in organiser, activity details and public/private visibility to these journeys.

| Part    | Work                                                                                                                                           | Owner   |
| ------- | ---------------------------------------------------------------------------------------------------------------------------------------------- | ------- |
| Backend | Save the organiser and activity fields with each booking, check room availability, and load bookings/invitations for My bookings and Dashboard | @Bhavan |
| Backend | Cancel before start                                                                                                                            | @Tammzz |
| Backend | Check the booking journeys                                                                                                                     | @Tara   |
| MVC     | Reuse the basic-app layouts, process forms, convert campus times to UTC, check access and show results/errors                                  | @Tammzz |

[Spec 01](01-shared-design.md) holds the designs and [spec 03](03-accounts-profiles.md) handles accounts. Activity fields, joining, invitations, attendance and ending belong to [spec 05](05-participation-attendance.md). Use its membership and ending rules when loading bookings or checking availability. Chat belongs to [spec 06](06-booking-chat.md).

## Requirements and contracts

### Existing booking service

| Call                                               | Behaviour                                                                                                                                                                                                                                                                                                                                                   |
| -------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `TryCreateBooking(booking, nowUtc, inviteeEmails)` | Check the times and activity labels, start a transaction, load the room and overlapping bookings, and reject a missing room or clash. A booking covering `nowUtc` is also a clash while someone has checked in early in that room. Then check any invitee emails and save the booking, the organiser's Joined row and one Invited row per invitee together. |
| `CheckInvitees(organiserStudentId, inviteeEmails)` | Saves nothing. Returns each problem email by its position in the list: not registered, repeated, or the organiser's own.                                                                                                                                                                                                                                    |
| `TryUpdateBooking(booking, nowUtc)`                | Also check that the booking exists and exclude its BookingId from the clash check. A room or time change also follows [Edits after others join](#edits-after-others-join). Then save and commit.                                                                                                                                                            |
| `TryCancelBooking(bookingId, studentId, nowUtc)`   | Start a transaction, then load the booking. Refuse a missing booking or campus block, a student who is not the current organiser, and a time at or after the scheduled start. Then delete the booking and commit. See [Cancellation and failure feedback](#cancellation-and-failure-feedback).                                                              |
| Repository `Create` / `Update`                     | Write to the database. Call the service first so its booking checks run. `Update` also copies visibility and the activity labels.                                                                                                                                                                                                                           |
| Repository `Delete`                                | Return `false` if the booking is missing. The database deletes the booking's messages, participants and attendance records with it. Call it through `TryCancelBooking`.                                                                                                                                                                                     |

The save methods return `Success`, `Clash`, `NotFoundRoom`, `BookingNotFound`, `InvalidTimeRange`, `InvalidActivity`, `RoomOrTimeChangeRefused`, `InvalidInvitees` or `TooManyInvitees`. `TryCreateBooking` can also return `OrganiserBusy`. `TryCancelBooking` returns `Cancelled`, `BookingNotFound`, `AccessDenied` or `AlreadyStarted`. The controller shows the existing messages and redirects. Unexpected database errors go to the app's central error handler. A transaction saves all changes together or rolls them back if the operation fails.

How the booking pages ([S04T07](#s04t07)) show each result:

- `InvalidInvitees` and `TooManyInvitees` reopen Add booking details. The message sits beside the student it is about, or under the email field. `InvalidActivity` marks the Course field
- `Clash` on Confirm booking opens [Selection no longer valid](#booking-pages-s04t07). `NotFoundRoom` is 404
- `OrganiserBusy` reopens Add booking details with the error banner “You're already in another booking at this time. Choose another time.”, the Date & time fields open and every entry kept (D20, Figma `Book / organiser-busy`). The room is still free, so it does not use Selection no longer valid. Review booking calls `IsOrganiserBusy` once the rest of the form is valid, so the same page shows before Check your booking
- `RoomOrTimeChangeRefused` reopens Edit booking with the refused-change banner and the entries kept
- The edit post sends the form's own visibility and labels
- Add and Check your booking call `CheckInvitees`, so a problem shows before Confirm. `TryCreateBooking` checks the emails again when it saves, and checks seats only then, through `TooManyInvitees`

Service inputs use UTC. End must be after start. Both times must be on :00 or :30, with seconds and milliseconds zero. Two bookings clash when `a.StartUtc < b.EndUtc && a.EndUtc > b.StartUtc`. Booking creation must also respect someone already occupying the room after an early check-in ([S04T04](#s04t04), [D18](../../docs/reviews/backend-contracts-review.md#attendance-records-the-deadline-and-automatic-check-out)). One booking may start exactly when another ends.

### Create, edit and read bookings

- Reuse the basic-app room selection, details form, review and confirmation layouts. Add visibility and optional programme/course fields from spec 05. Keep the selected room/date/time through sign-in
- Save through `IBookingService`. Controllers validate form input and convert campus times to UTC. The service rechecks that the room exists, the times are valid and the slot is free before saving. Reviewing a booking does not reserve the room
- Carry visibility, programme and course through the input model, the protected BookingDraft, service validation and repository Update. Editing other fields preserves organiser, participation, attendance record and ending data
- Save the Booking, the organiser's Joined participant and initial invitations in one transaction. Validate invitee emails, duplicates and capacity first. An invalid invitation blocks confirmation with field errors instead of being silently dropped. Spec 05 lists the [operation results](05-participation-attendance.md#operations-and-results)
- Use the signed-in Student to identify the organiser. Do not trust a Student ID or organiser name sent in a form. [Edits after others join](#edits-after-others-join) limits room and time changes
- Refuse a new booking when its organiser is an active member of another booking at that time ([D20](../../docs/reviews/booking-overlap-review.md#d20), [S04T09](#s04t09)). `TryCreateBooking` checks this inside its transaction, after the room checks, with D03's overlap rule (joined memberships only, actual ends, ended bookings ignored), and returns `OrganiserBusy`. Invitees are checked when they accept, as before. `IsOrganiserBusy` gives the booking form the same answer before Confirm and saves nothing. Existing overlapping bookings stay
- My bookings includes the student's current and past bookings, including private bookings they checked out of and may rejoin. Keep history and apply spec 03's access rules when opening details
- Dashboard shows saved bookings and invitations. Hide an empty section only after its data loads successfully. Show loading failures as errors. Keep Book a room and Join a room available
- My bookings search matches the booking title, room name or course code, never the description ([D10](../../docs/reviews/booking-search-review.md#d10)). The cards show the course code once the booking pages add the activity labels. Use spec 05's actual ending time in availability, timelines and booking lists
- Load My bookings and Dashboard by StudentId, through participant rows. Any row except a pending invitation counts. `GetActiveInvitations` loads invitations for the Invitations tab and Dashboard once their views exist, leaving out expired ones. Create sets the organiser from the current student. The booking pages require sign-in, and access follows [spec 03's booking page permissions](03-accounts-profiles.md#booking-page-permissions-s03t10)

### Edits after others join

Before the booking starts, and while nobody has checked in, the current organiser can change the room, date and times ([D08](../../docs/reviews/booking-edits-review.md#d08)). The change saves only if all of these hold ([S04T04](#s04t04)):

- The new start is in the future and the times are on :00 or :30
- The room is free at the new time
- The room fits everyone holding a seat: joined members and unexpired invitations, with the organiser counted once
- The organiser and every joined member are free at the new time, using the [D03](../../docs/reviews/invitations-joining-review.md#d03) overlap rule

`TryUpdateBooking` runs these checks inside its existing transaction, after loading the stored booking with its participants and attendance records. This stops a simultaneous join or acceptance from overfilling a smaller room. Text-only edits skip them. The controller passes the server's UTC time. A failed check returns `RoomOrTimeChangeRefused`. `Clash` and `InvalidTimeRange` stay as they are. No fields or migrations are added.

A refused change removes nobody and cancels no invitation. The form keeps what was entered and shows “We couldn't change the room or time. Check that the room is free and fits everyone, then try again.” ([S04T07](#s04t07)).

Once the booking starts or anyone checks in, the room, date and times are locked. The edit form shows them read-only, with a short note that End booking finishes the booking early ([S01T08](01-shared-design.md#s01t08), [S04T07](#s04t07)). Extending the end is not part of the MVP. Title, description, the other text fields and visibility stay editable until the booking ends. Changing visibility removes nobody; making a booking Private only hides it from discovery. There are no automatic notifications. Invitations sent before the start expire at the new start, because expiry follows `StartUtc`.

### Cancellation and failure feedback

Only the organiser can use **Cancel booking**, and only before scheduled start, including after an early check-in ([D09](../../docs/reviews/booking-deletion-review.md#d09)). Delete the booking, its messages, participants and their attendance records together. This frees the room while keeping Room and Student records. Remove it from everyone's My bookings and invitation lists. Reject cancellation at or after start, including requests from an old confirmation page. Check the organiser and scheduled start inside the delete transaction, not before it. There is no separate Delete booking or personal-history removal action.

A booking that ended before its start can still be cancelled. This happens when a check-out after an early check-in leaves fewer than two attendees ([spec 05](05-participation-attendance.md#organiser-handover-and-ending)). Cancelling it deletes its attendance records too, because a booking that never started should not stay in anyone's history.

The Cancel booking post (`POST /Bookings/Delete/{id}`) calls `TryCancelBooking` with the current student:

- `Cancelled` opens My bookings with the "Booking cancelled" toast
- `BookingNotFound` returns 404
- `AccessDenied` shows the Access denied page (403)
- `AlreadyStarted` happens when the booking started while the dialog was open. The Overview opens again with 409, without Cancel booking, under the error banner "This booking has started, so it can't be cancelled." Figma has no design for this state.

Show whether a save or cancellation succeeded, failed validation, clashed with another booking, targeted a missing booking, was denied or failed to save. Keep non-sensitive form entries when the student can correct or retry them. Show success only after saving is confirmed.

An unexpected failure shows the Something went wrong page in every feature. There are no inline save-failure states. After a failed form post the page says “We couldn't confirm whether your change was saved. Check before you try again.”, because the failure may have come after the save, for example while redirecting to the next page. Other failures, including refused posts, say “We couldn't finish your request. Try again in a moment.” and make no claim about saving ([D11](../../docs/reviews/README.md#p02-d11)). Retrying is safe: a repeated booking clashes with itself and repeated joins, acceptances and check-ins add nothing.

Use typed view/input models, antiforgery protection and the responsive designs. The cancellation dialog must explain that the booking and chat are removed for everyone. Hide Cancel booking once the booking starts and enforce the same time limit on the server.

### Booking pages (S04T07)

The pages follow the Figma masters listed in the [MVC handoff](mvc-handoff.md#screens-and-routes). Where the old code and Figma differed, the code now follows Figma.

**Booking steps**

- **Step counter:** signed-in students see "Step N of 3" on Book a room, the room page, Add booking details and Check your booking. Guests and a room change for an existing booking have none.
- **Sign-in banner:** Sign in and Create your account name the kept room and time when the return address is Add booking details: "Sign in to continue with A-204, Thu, 1 Oct 2026 14:00–16:00. Nothing is reserved yet."
- **Who can join, Programme and Course:** Course lists only the chosen programme's courses and is disabled until a programme is chosen. Without JavaScript it lists every course under its programme, and the server refuses a course from another programme.
- **Invite students:** Add and Remove post the whole form to `POST /Bookings/Invitees`, which shows the form again with the list changed. The added emails travel as hidden fields. With JavaScript, Enter in the email field presses Add. An email left in the field when Review booking is pressed is added, so it is never dropped. The suggestion menu follows in [S05T13](05-participation-attendance.md#s05t13), with the student search from [S05T12](05-participation-attendance.md#s05t12).
- **Kept entries:** the protected draft keeps who can join, the labels and the invited students through Change room and the Back link from Check your booking.
- **Check your booking:** adds the rows Who can join, Activity (only with labels) and Invited (only with invited students).
- **Already in another booking (D20):** see [how the pages show each result](#existing-booking-service). On mobile and tablet the open Date & time card offers Cancel, which closes it again with the same times.
- **Cancel under the date and time fields** is a text link lined up with the fields, on Add booking details and Edit booking.

**Selection no longer valid** (Figma `booking-unavailable` and `booking-stale`)

- These are a Book a room page with an error banner and Room, Date and Time fields. Find available rooms (`GET /Bookings/FindRooms`) opens Book a room with the chosen values.
- A clash on Confirm booking shows "A-204 is no longer available at 14:00–16:00. Nothing was reserved." The typed details travel as a protected draft, so Continue to booking brings them back.
- A lost or expired draft for a new booking shows "Your selected date or time is no longer valid. Choose a new slot. Nothing was reserved.", with the room chosen when it is known. A lost draft from Edit booking keeps its own page, which leads back to the booking.

**Booking page**

- **Layout:** the title, then the programme, course, date and time, and room rows. The Overview and Members tabs follow (`?tab=members`).
- **Overview:** About this booking (only with a description), Room information and Directions, with the heading above the card. Under them come Edit booking (until the booking ends) and Cancel booking (until it starts).
- **Members tab:** the seats taken, the joined members with the organiser first, and the invitations that still hold a seat, then a back button. A student's own row says "Organiser · You" or "You". Checked-out members, expired invitations and deleted accounts are not listed.
- **Where it was opened from:** a link from the Dashboard adds `from=dashboard`. The back link and the highlighted header item then follow the Dashboard; otherwise they follow My bookings.

**Edit booking**

- Same field set as Add booking details, without Invite students.
- The Date & time card opens in place on mobile and tablet. Without JavaScript it is shown open.
- Save changes, then Discard changes, under the note "Your current booking stays reserved until changes are saved."
- **After the start or any check-in:** an information banner says "The booking has started, so the room and time can't change. To finish early, use End booking." Change room and the date fields are replaced by a read-only Date & time card. The saved room and times are used whatever the request sends.

**My bookings and Dashboard**

- My bookings has the search and the Upcoming and Past tabs. The filter button, This week and the `range` parameter are gone.
- Card times are regular weight.
- The Dashboard's Next booking opens the booking page with `from=dashboard`.

**Left for other tasks**

- The Invitations tab on My bookings and the Dashboard's Invitations section moved to [S05T08](05-participation-attendance.md#s05t08), because their cards open the invitation preview. S05T08 built them.
- The organiser's Invite students block on the Members tab was also S05T08, and is built.
- Booking / Attendance status on the Overview is [S05T09](05-participation-attendance.md#s05t09), and the Chat tab is [S06T03](06-booking-chat.md#s06t03).

**Copy and data not in Figma**

- Wording for states with no design:
  - "Public · students can find and join" (the Who can join row on Check your booking)
  - "Choose who can join."
  - "Choose a programme from the list."
  - "Choose a course from the selected programme."
  - "Select programme", "Select course", "Select room", "Select date" and "Select time" as empty choices
  - The screen-reader messages "Sara Adams added." and "Sara Adams removed."
- Figma shows "Room A-204 · Group room". Rooms have no type in the data, so the page shows "Room A-204".
- Figma's booking cards show no course code, so the cards leave it out. Search still matches it ([D10](../../docs/reviews/booking-search-review.md#d10)).

## Work

- [X] <a id="s04t01"></a> 🟢 **S04T01** — Implement the booking service and repository methods
- [X] <a id="s04t02"></a> 🟢 **S04T02** — Connect booking creation and editing to the service (depends on [S04T01](#s04t01))
- [X] <a id="s04t03"></a> 🟢 **S04T03** — Handle booking saves within transactions (depends on [S04T01](#s04t01))
- [X] <a id="s04t04"></a> 🟢 **S04T04** — Update booking creation and editing for the full app (depends on [S04T01](04-booking-management.md#s04t01), [S02T05](02-data-foundation.md#s02t05) · decisions [D08](../../docs/reviews/README.md#p02-d08), [D15](../../docs/reviews/README.md#p02-d15), [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s04t05"></a> 🟢 **S04T05** — Implement booking cancellation (depends on [S02T05](02-data-foundation.md#s02t05) · decision [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s04t06"></a> 🟢 **S04T06** — Load data for My bookings and Dashboard (depends on [S02T05](02-data-foundation.md#s02t05), the participant data access in [S05T03](05-participation-attendance.md#s05t03) · decision [D10](../../docs/reviews/README.md#p02-d10))
- [X] <a id="s04t07"></a> 🟢 **S04T07** — Build booking pages, forms and controllers (depends on [S01T06](01-shared-design.md#s01t06), [S01T08](01-shared-design.md#s01t08), [S03T04](03-accounts-profiles.md#s03t04), [S03T05](03-accounts-profiles.md#s03t05) · decisions [D08](../../docs/reviews/README.md#p02-d08), [D11](../../docs/reviews/README.md#p02-d11), [D18](../../docs/reviews/README.md#p02-d18))
- [ ] <a id="s04t08"></a> 🟢 **S04T08** — Check booking journeys and error handling (depends on [S04T04](#s04t04), [S04T05](#s04t05), [S04T06](#s04t06), [S04T07](#s04t07))
- [X] <a id="s04t09"></a> 🟢 **S04T09** — Refuse a new booking when the organiser is already in an overlapping booking (depends on [S04T04](#s04t04) · decision [D20](../../docs/reviews/README.md#p02-d20))

## Checks

- [X] Creating/editing saves valid entries for the selected room/time. Invalid entries, clashes and missing records show the correct error without losing usable form entries. Result: on throwaway databases, an edit saved visibility, programme and course with the title and left the organiser, participants and attendance records unchanged. An invalid label pair returned InvalidActivity and saved nothing. A booking created with two invitees saved the organiser's Joined row and two Invited rows. An unknown, repeated or own email returned InvalidInvitees, more people than seats returned TooManyInvitees, and neither saved anything. A new booking covering the current time was refused as a clash while someone had checked in early for the next booking. Through the running app (S04T07, 96 HTTP checks on a throwaway database), each invite problem, the seat limit, an unknown programme or visibility and a course from another programme showed its message on the form with the typed entries kept. A clash on Confirm booking opened Selection no longer valid with the room and time chosen, and Continue to booking brought the typed title and invited students back. An unknown room returned 404
- [X] Room, date and time edits follow D08. They are refused after the start or any check-in, or when the room, seats or joined members' times don't fit. A refusal removes nobody, keeps the entries and shows the general message. Text and visibility edits save until the booking ends. Result: on a throwaway database, room and time changes were refused after the start, after an early check-in, for a start that had passed, for a room too small for everyone holding a seat, and when the organiser or a joined member was busy. Each refusal removed nobody and saved nothing. Text-only edits saved after the start and after a check-in, and a move with everyone free and enough seats saved. Through the running app, moving a booking with five seat holders into B-101 (4 seats) showed the refused-change banner with the typed title kept, and saved and removed nothing. After a check-in the edit form showed the locked banner without Change room or date fields, and a post with another room and time saved only the new title
- [X] Use the signed-in Student for access checks. Changing form IDs must not grant extra permissions. Result: through the running app on a throwaway database, Edit, Delete, `Navigate` and Book a room in edit mode refused another student's BookingId with 403 (a member) or 404 (hidden), and changed nothing. Create saved the signed-in student as organiser. See [S03T10 checks](03-accounts-profiles.md#s03t10-checks)
- [X] A new booking is refused while its organiser is in an overlapping booking (D20, S04T09). Result: the build passed with 0 warnings and 0 errors (CSS regeneration skipped). On a throwaway database, a joined member and the organiser of a 12:00–14:00 booking got OrganiserBusy for 13:00–15:00 and for 11:00–16:00, and nothing was saved, including a sent invitation. 14:00–15:00 and 11:00–12:00 succeeded. A booking that had ended early, a checked-out membership and a pending invitation did not count, and a booking still running did. A busy invitee did not block the creation, a booking without an organiser skipped the check, and a booking in the organiser's other room returned Clash first. IsOrganiserBusy agreed with Confirm in every case. In five races between two creations by the same organiser in different rooms at overlapping times, exactly one succeeded and the other returned OrganiserBusy. The earlier creation checks with invitations all passed again. The booking pages did not show the result yet. Through the running app (S04T07, 21 HTTP checks on a throwaway database), Review booking at 13:00–15:00 and at 11:00–16:00 next to the organiser's 12:00–14:00 booking reopened Add booking details with the D20 banner (`role="alert"`), the Date & time fields open, no field messages and the title, description, Who can join, programme, course and invited student kept. 14:00–15:00 and 10:00–12:00 went to Check your booking, a missing title showed only its own banner, and a pending invitee was not busy. Confirm booking while busy returned the same page, saved nothing and logged `OrganiserBusy`; back to back it saved. Edit booking and a plain Add booking details do not offer Cancel on load
- [X] Cancellation before start removes only that booking, its messages, participants and attendance records. Keep Room, Student and unrelated bookings. Reject at/after start or for another student, including from an old confirmation page. Result: the build passed with 0 warnings and 0 errors (CSS regeneration skipped). On a throwaway database built by the migrations, the organiser's cancellation before the start deleted the booking, its 3 participants (including a pending invitation), its attendance record and its 2 messages. Rooms, students and an unrelated booking with its rows stayed. A second cancel returned BookingNotFound. Cancelling exactly at the start or after it returned AlreadyStarted and deleted nothing, and one tick before the start succeeded. A joined member, an invited student, a former organiser whose name was still on the booking, and a booking with no organiser all got AccessDenied. A missing BookingId and a campus block returned BookingNotFound. Cancellation after two early check-ins succeeded and deleted the open attendance records. A booking that a check-out had ended before its start was cancelled with its attendance history. PRAGMA foreign_key_check found nothing left behind. Through the running app on a separate throwaway database, the Delete post returned 302 to My bookings for a future booking and 404 on a second press, and the booking's details page then returned 404. Two started bookings returned 409 and the page "We couldn't finish your request. Try again in a moment.", and their details still loaded. A post without the antiforgery token returned 400. With the S04T07 pages, the "Cancel booking?" dialog showed the agreed text, and cancelling opened My bookings with "Booking cancelled". A booking that started while the dialog was open returned 409 with the "This booking has started" banner and no Cancel booking. A joined member's cancel post returned 403. Cancel booking was hidden after the start, and both actions after the end
- [ ] Simultaneous saves/cancellations cannot double-book a room or save only part of a change. D11 errors do not claim success when the outcome is unknown. Result so far: in five races on a throwaway database between moving a booking into a smaller room and inviting one more student, exactly one won each time, in both orders, and the room never held more seats than it has. In five races between two cancellations of the same booking, exactly one returned Cancelled and the other BookingNotFound. In five races between a cancellation and an early check-in, the cancellation always succeeded, the check-in returned Success or BookingNotFound, and no rows were left. A simulated database failure during the delete reached the caller as an exception and left every row in place. Still to check: two saves of the same slot and the D11 error page after a failed form post
- [ ] Dashboard, My bookings and timelines show current/past membership, organiser handover and actual ending. Empty results and loading failures look different
- [X] Per-student lists load the right data. Result: on throwaway databases, all five demo students got exactly their own bookings. Pending invitations were left out and checked-out rows stayed. Dashboard, My bookings and Create worked through the real pages as a visitor. A simulated signed-in student got their own list. A real sign-in still needs the account pages. An older booking with no owner leaves My bookings but keeps its slot
- [ ] Pages show validation and success states at mobile/tablet/desktop widths, with keyboard access, visible focus, screen-reader announcements and 200% zoom. Result so far (S04T07): headless Chrome screenshots of the running app compared side by side with the Figma masters for 18 states at 390, 768 and 1440px (booking steps, sign-in banners, booking page, Members, Edit with its date, refused and locked states, cancel dialog, cancelled, My bookings, Selection no longer valid). The differences found were fixed; the rest are the planned gaps listed under [Booking pages](#booking-pages-s04t07). In headless Chrome, Enter in the student email field added the student, focus came back to the field and the status line read "Sara Adams added."; Course followed Programme. The D20 state was then compared with `Book / organiser-busy` at the three widths. The only difference was Cancel: the app indented it 13px from the fields and gave it a 44px button height. It now matches Figma, which also fixes `date-edit` and `edit-date`. In headless Chrome at 390px the busy page opened with Cancel shown. Cancel closed the card with the times kept, and Edit opened it again. Still to check by hand: keyboard order, screen reader and 200% zoom
- [ ] Each contributor independently reviews, tests and debugs their work

<details>
<summary>Earlier service checks</summary>

Earlier inspection and build:

- [X] Inspect the service, repository signatures, dependency registration and two controller save calls against `bc212e1` and current `main`
- [X] Build of the inspected `main` at `f87c668`: `dotnet build Subapp-1/RoomBooking.csproj --no-restore -p:TailwindCli=` passed with 0 warnings and 0 errors during the branch update. CSS regeneration was skipped

Remaining checks, using a separate test database:

- [ ] Create, edit and delete through the existing pages. Reload to check the database changes, and check messages and redirects
- [ ] Check each service result, including missing RoomId/BookingId and invalid time ranges
- [ ] Check a clash, bookings that start when another ends, and editing a booking without changing its time
- [ ] Send two saves for the same slot at once. Only one should succeed, with no partial changes from the rejected save. The code uses a transaction, but simultaneous requests have not been tested
- [ ] Trigger a database failure and confirm rollback, the error page and logging
- [ ] @Bhavan's independent review, testing and debugging

</details>

## Open decisions

None.

