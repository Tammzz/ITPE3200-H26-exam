# Spec 04: Booking management

Owners:

* @Bhavan — built the booking service, organiser-membership creation (part of S04T04) and the data for My bookings and Dashboard
* Not assigned — backend changes for booking creation/editing and cancellation
* @Tammzz — booking pages, forms and controllers

Status: In progress

Branches: `backend-booking-service-layer` supplied the service. `feature/participant-data-access` supplied organiser-membership creation. Both are merged. `feature/student-booking-lists` holds the My bookings and Dashboard data (pull request pending). Remaining branches are not assigned

Integration: Booking service merged through PR #8 (`bc212e1`); organiser-membership creation through PR #11 (`4bfbb77`). Remaining full-app changes are not implemented

Outstanding: [S04T04, S04T05, S04T07 and S04T08](#work) and the [open decisions](#open-decisions)

## Scope

Complete booking creation/editing, cancellation, My bookings and Dashboard for [Phase 02 MVC](../../docs/planning/phase-02.md#task-allocation). The basic app already saves bookings. Add the signed-in organiser, activity details and public/private visibility to these journeys.

| Part    | Work                                                                                                                                                                | Owner        |
| ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------ |
| Backend | Save the organiser and activity fields with each booking, check room availability and cancel before start                                                          | Not assigned |
| Backend | Load bookings and invitations for My bookings and Dashboard                                                                                                         | @Bhavan      |
| MVC     | Reuse the basic-app layouts, process forms, convert campus times to UTC, check access and show results/errors                                                       | @Tammzz      |

[Spec 01](01-shared-design.md) holds the designs and [spec 03](03-accounts-profiles.md) handles accounts. Activity fields, joining, invitations, attendance and ending belong to [spec 05](05-participation-attendance.md). Use its membership and ending rules when loading bookings or checking availability. Chat belongs to [spec 06](06-booking-chat.md).

## Requirements and contracts

### Existing booking service

| Call                           | Behaviour                                                                                                                           |
| ------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------- |
| `TryCreateBooking(booking)`    | Check the times, start a transaction, load the room and overlapping bookings, reject a missing room or clash, then save and commit. |
| `TryUpdateBooking(booking)`    | Also check that the booking exists and exclude its BookingId from the clash check, then save and commit.                            |
| Repository `Create` / `Update` | Write to the database. Call the service first so its booking checks run.                                                            |
| Repository `Delete`            | Return `false` if the booking is missing. The controller currently calls this method directly.                                      |

The service returns `Success`, `Clash`, `NotFoundRoom`, `BookingNotFound` or `InvalidTimeRange`. The controller shows the existing messages and redirects. Unexpected database errors go to the app's central error handler. A transaction saves all changes together or rolls them back if the operation fails.

Service inputs use UTC. End must be after start. Both times must be on :00 or :30, with seconds and milliseconds zero. Two bookings clash when `a.StartUtc < b.EndUtc && a.EndUtc > b.StartUtc`. One booking may start exactly when another ends.

### Create, edit and read bookings

- Reuse the basic-app room selection, details form, review and confirmation layouts. Add visibility and optional programme/course fields from spec 05. Keep the selected room/date/time through sign-in
- Save through `IBookingService`. Controllers validate form input and convert campus times to UTC. The service rechecks that the room exists, the times are valid and the slot is free before saving. Reviewing a booking does not reserve the room
- Use the signed-in Student to identify the organiser. Do not trust a Student ID or organiser name sent in a form. D08 still needs to define which edits are allowed after others join
- My bookings includes the student's current and past bookings, including private bookings they checked out of and may rejoin. Keep history and apply spec 03's access rules when opening details
- Dashboard shows saved bookings and invitations. Hide an empty section only after its data loads successfully. Show loading failures as errors. Keep Book a room and Join a room available
- My bookings search matches the booking title or room name, never the description. Once activity labels appear on cards, it also matches the course code ([D10](../../docs/reviews/booking-search-review.md#d10)). Use spec 05's actual ending time in availability, timelines and booking lists
- Load My bookings and Dashboard by StudentId, through participant rows. Any row except a pending invitation counts. `GetActiveInvitations` loads invitations for the Invitations tab and Dashboard once their views exist, leaving out expired ones. Create sets the organiser from the current student. Until the pages require sign-in, visitors use the demo student

### Cancellation and failure feedback

Only the organiser can use **Cancel booking**, and only before scheduled start, including after an early check-in ([D09](../../docs/reviews/booking-deletion-review.md#d09)). Delete the booking, its messages, participants and their attendance visits together. This frees the room while keeping Room and Student records. Remove it from everyone's My bookings and invitation lists. Reject cancellation at or after start, including requests from an old confirmation page. There is no separate Delete booking or personal-history removal action.

Show whether a save or cancellation succeeded, failed validation, clashed with another booking, targeted a missing booking, was denied or failed to save. Keep non-sensitive form entries when the student can correct or retry them. D11 still needs wording for errors where the database change may have succeeded. Show success only after saving is confirmed.

Use typed view/input models, antiforgery protection and the responsive designs. The cancellation dialog must explain that the booking and chat are removed for everyone. Hide Cancel booking once the booking starts and enforce the same time limit on the server.

## Work

- [X] <a id="s04t01"></a> 🟢 **S04T01** — Implement the booking service and repository methods
- [X] <a id="s04t02"></a> 🟢 **S04T02** — Connect booking creation and editing to the service (depends on [S04T01](#s04t01))
- [X] <a id="s04t03"></a> 🟢 **S04T03** — Handle booking saves within transactions (depends on [S04T01](#s04t01))
- [ ] <a id="s04t04"></a> 🟠 **S04T04** — Update booking creation and editing for the full app (depends on [S04T01](04-booking-management.md#s04t01), [S02T05](02-data-foundation.md#s02t05) · decisions [D08](../../docs/reviews/README.md#p02-d08), [D15](../../docs/reviews/README.md#p02-d15), [D18](../../docs/reviews/README.md#p02-d18))
- [ ] <a id="s04t05"></a> 🟠 **S04T05** — Implement booking cancellation (depends on [S02T05](02-data-foundation.md#s02t05) · decision [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s04t06"></a> 🟢 **S04T06** — Load data for My bookings and Dashboard (depends on [S02T05](02-data-foundation.md#s02t05), the participant data access in [S05T03](05-participation-attendance.md#s05t03) · decision [D10](../../docs/reviews/README.md#p02-d10))
- [ ] <a id="s04t07"></a> 🟠 **S04T07** — Build booking pages, forms and controllers (depends on [S01T06](01-shared-design.md#s01t06), [S01T08](01-shared-design.md#s01t08), [S03T04](03-accounts-profiles.md#s03t04), [S03T05](03-accounts-profiles.md#s03t05) · decisions [D11](../../docs/reviews/README.md#p02-d11), [D18](../../docs/reviews/README.md#p02-d18))
- [ ] <a id="s04t08"></a> 🟠 **S04T08** — Check booking journeys and error handling (depends on [S04T04](#s04t04), [S04T05](#s04t05), [S04T06](#s04t06), [S04T07](#s04t07))

## Checks

- [ ] Creating/editing saves valid entries for the selected room/time. Invalid entries, clashes and missing records show the correct error without losing usable form entries
- [ ] Use the signed-in Student for access checks. Changing form IDs must not grant extra permissions
- [ ] Cancellation before start removes only that booking, its messages, participants and attendance visits. Keep Room, Student and unrelated bookings. Reject at/after start or for another student, including from an old confirmation page
- [ ] Simultaneous saves/cancellations cannot double-book a room or save only part of a change. D11 errors do not claim success when the outcome is unknown
- [ ] Dashboard, My bookings and timelines show current/past membership, organiser handover and actual ending. Empty results and loading failures look different
- [X] Per-student lists load the right data. Result: on throwaway databases, all five demo students got exactly their own bookings. Pending invitations were left out and checked-out rows stayed. Dashboard, My bookings and Create worked through the real pages as a visitor. A simulated signed-in student got their own list. A real sign-in still needs the account pages. An older booking with no owner leaves My bookings but keeps its slot
- [ ] Pages show validation and success states at mobile/tablet/desktop widths, with keyboard access, visible focus, screen-reader announcements and 200% zoom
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

| Decision and review                                                                               | Team response needed               | Blocks                                                                                                               |
| ------------------------------------------------------------------------------------------------- | ---------------------------------- | -------------------------------------------------------------------------------------------------------------------- |
| [D08 · Edits after others join](../../docs/reviews/README.md#p02-d08) — Needs proposal            | Backend owner, @Tammzz and @Bhavan | Which booking fields may change after others join, and what happens to those members in S04T04                       |
| [D11 · Uncertain save feedback](../../docs/reviews/README.md#p02-d11) — Needs proposal            | @Tammzz and backend owner          | What to show when an error occurs but the booking may have saved in S04T07                                           |
| [D18 · Backend implementation details](../../docs/reviews/backend-contracts-review.md#d18) — Open | Backend owner, @Tammzz and @Bhavan | Organiser membership/initial-invitation saves and cancellation transactions in S04T04–S04T05                         |
