# Spec 05: Participation and attendance

Owners:

* @Bhavan — [S05T01](#s05t01), [S05T03](#s05t03), [S05T04](#s05t04), [S05T05](#s05t05), [S05T10](#s05t10)
* @Tammzz — [S05T08](#s05t08), [S05T09](#s05t09), [S05T11](#s05t11)
* @Tara — [S05T02](#s05t02), [S05T06](#s05t06), [S05T07](#s05t07)

Status: Implemented

Branches: `feature/participant-data-access` supplied participant data access, Student lookup and invitation operations through `fb46de7`. `feature/student-booking-lists` added the active-invitation list. `feature/attendance-membership-models` supplied the attendance and membership storage. `feature/attendance-data-access` supplied the attendance data access. `feature/activity-search` supplied the activity fields, search and previews. `fix/room-occupied-ending` made room occupancy ignore bookings past their end time. `feature/joining` supplied joining and rejoining. `feature/check-in-rules-release` supplied check-in, check-out, handover, ending and release. `fix/attendance-ending` corrects scheduled endings, stale check-outs, early check-in during other bookings, ending before the start and the sample bookings. `feature/after-ending-updates` finished the invitation work against the stored endings. `feature/mvc-pages` supplied the discovery, joining and invitation pages (S05T08) and the attendance and ending pages (S05T09). `feature/student-suggestions` supplied the student search for invite suggestions (S05T10). Other implementation branches are not assigned

Integration: Partly merged to `main` through PR #11 at `4bfbb77`, PR #14 at `4ff8f40`, PR #15 at `89a626f`, PR #20 at `ba6ff81`, PR #21 at `052a8c6`, PR #22 at `9b100b4`, PR #23 at `ed03f27`, PR #30 at `e3778f7`, `fix/attendance-ending` at `5a2dd4f` (merged without a pull request) and PR #31 at `eb5522d`. The discovery, joining and invitation pages (S05T08) and the attendance and ending pages (S05T09) merged through PR #39. The student search for invite suggestions (S05T10) merged through PR #40 at `9c0442c`. The student suggestion menu (S05T11) is on `feature/mvc-pages`

Outstanding: None. Checks left unticked below were not run before Phase 02 closed

## Scope

Implement activity discovery and the participation lifecycle for Phase 02 MVC: invitation/join → check-in → check-out/re-entry or ending. The data foundation supplies existing relationships. Accounts supplies identity. Booking management owns cancellation and chat owns messages.

## Requirements and contracts

### Activity data and discovery

- Programme/course describes the activity, independently of its organiser's studies. Use the [D04 course table](../../docs/reviews/activity-search-review.md#course-options) and account programme options
- Reuse Book a room's date/time, campus, building, floor, capacity and equipment filters, adding programme/course. Vacant only stays on room search
- Signed-in students discover public bookings. Preview title, room, time, programme/course and reserved seats, such as “4/8 seats reserved”. Hide private bookings from discovery and participant/chat details from previews
- Store `BookingVisibility` (Private or Public) and the optional strings `ActivityProgramme` and `CourseCode` on Booking. Share the programme and D04 course options, and store course codes
- Default new bookings to Private. Programme and course are optional, including for public bookings. Choose Programme before enabling Course, and list only its D04 courses. Changing or clearing Programme clears Course. Validate the pair on the server
- Migrate existing bookings to Private. Apply the [sample-booking labels and visibility](../../docs/reviews/student-profile-review.md#sample-bookings) to recognised samples, leave other existing bookings unlabelled and preserve their other values. Campus blocks have no labels and stay out of activity discovery
- Selected programme/course filters exclude unlabelled bookings; Any includes them. Hide empty labels. New bookings use the organiser's choices
- Match public activities that overlap the selected window, including ongoing sessions. Use `effectiveEndUtc = EarlyEndedUtc ?? EndUtc`, `StartUtc < filterEndUtc && effectiveEndUtc > filterStartUtc`, and `effectiveEndUtc > nowUtc`. Exclude released bookings before cleanup. For a 14:00–16:00 search, 13:30–15:30 matches; ending at 14:00 or starting at 16:00 does not
- Describe results as activities during the selected time and show full booking times. Matching does not guarantee a seat: recheck capacity and conflicts when joining. Convert campus-time filters to UTC on the server
- `ActivityOptions` holds the D04 courses. The booking service refuses invalid visibility or labels with `InvalidActivity`. `IActivityDiscoveryService.SearchActivities` finds Public activities, and `GetActivityPreview` returns one preview, or nothing when the booking is hidden from that student. The preview's student status tells the page whether to offer Join, Accept, Rejoin or details. Both run the due-release check first and use the actual ending time (`EarlyEndedUtc ?? EndUtc`)

### Participant operations

| State                                  | Seat     | Access                                                   |
| -------------------------------------- | -------- | -------------------------------------------------------- |
| Unexpired Invited                      | Reserved | Limited accept/decline preview                           |
| Active Joined, before or after arrival | Reserved | Member details. Chat subject to writing rules            |
| CheckedOut/history                     | Free     | Booking details/read-only chat and eligibility to rejoin |

Capacity is Room.Capacity. Count unexpired invitations and active Joined members, with the organiser once. Public joins are first come for free seats. Invite/accept/join/rejoin must check capacity and save atomically so only one request wins the last seat.

Only the organiser invites registered students by email. Find the invitee with `StudentRepository.FindStudentByEmail`, which uses Identity's email normaliser. Reject a student who already has a participant row for the booking: Joined, Invited or CheckedOut. A former member rejoins instead. Only the invitee responds: acceptance changes Invited to Joined without consuming another seat. Decline/expiry deletes the pending row, freeing it and allowing a later invite. All Joined members can see pending invitees' names/status in a separate Members group.

While the organiser types an email under Invite students, a menu suggests students ([D21](../../docs/reviews/student-suggestions-review.md#d21)). `IParticipationService.SuggestInvitees` matches registered students whose email starts with the typed text, ignoring letter case, from 3 characters after trimming, and returns at most 5 names and emails sorted by email. It leaves out the signed-in student and, on Add booking details, the emails already on the list. For a booking it works only for its organiser while the booking has not ended, and also leaves out joined and checked-out members and unexpired invitations. It only reads. Choosing a suggestion only fills in the email: Add and Invite check the student again.

Invitations sent before scheduled start expire at that start. Those sent at/after start expire at ending/release. Expired rows cannot hold seats or be accepted before cleanup. Invitations do not extend the attendance deadline or gain a separate 15-minute timer.

Invite, Accept and Decline run the due-release check first. On a booking that has ended or is due for release they return BookingClosed, after saving any due release, which removes pending invitations. Decline after the end therefore returns BookingClosed rather than InvitationExpired.

Join/accept/rejoin rejects overlap with another active membership. Checked-out history does not conflict. Repeated Join for an active member opens details. An Invited student sees the invitation preview. Repeated requests never add duplicate participation or another seat. A former private member needs no new invitation but must pass the same capacity/conflict/active-booking checks before restoring membership.

`IParticipationService.TryJoinBooking` joins a Public booking, or rejoins a former member on the same row, and returns Joined or Rejoined. Otherwise it returns AlreadyMember, AlreadyInvited, Full, Conflict, BookingClosed or BookingNotFound. It runs [the ending work's](#s05t07) due-release check before the membership checks and uses the actual ending time, so a booking that should already be released returns BookingClosed.

### Attendance and membership

- Check-in needs active membership and opens 15 minutes before start only if the room is available and empty. Two different members must have recorded arrival and be present together by scheduled start plus 15 minutes
- Early arrival never starts the timer. Someone arriving at 13:45 for a 14:00 booking counts from 14:00 without checking in again. The second attendee is due by 14:15
- Other attendees may check in late while active. Check-out requires a previous check-in, ends active membership and frees the seat/overlap restriction while retaining history, details and read-only chat. Both roles use Check out, with no separate Leave booking action
- Re-entry can restore a free seat and chat writing while active, including private bookings. Never erase previous attendance records or create a duplicate participation
- Use the membership fields below for active/history state and join order. Derive actor/time from signed-in identity and server UTC. Coordinate participant/attendance writes, ending and simultaneous re-entry in one transaction

### Membership storage

Keep one BookingParticipant per student and booking. Add these changes under [S05T02](#s05t02):

| Field     | Type and use                                                                                                                                                |
| --------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Status    | ParticipantStatus: Invited, Joined or CheckedOut. Preserve the existing Invited/Joined enum values when adding CheckedOut                                   |
| JoinedUtc | Nullable DateTime in UTC. Set when the organiser's membership is created, someone joins or an invitation is accepted. Pending invitations have no join time |

Check-out changes Joined to CheckedOut and closes the current attendance record in the same transaction, freeing the seat and overlap restriction. Rejoining changes that same participant back to Joined and resets JoinedUtc to the new server time, putting them at the back of the handover order. Repeated Join requests for a current member leave JoinedUtc unchanged.

Rejoining does not create an attendance record. The next check-in creates a new attendance record without changing previous attendance records. If two members have the same JoinedUtc, the lower BookingParticipantId comes first. Participants created before the [S05T02](#s05t02) migration have no recorded join time, so their JoinedUtc stays null. They come after members with a join time, then by BookingParticipantId. The same migration changes Joined to CheckedOut where a departure is recorded. `HasJoinedOverlappingBooking` takes the target BookingId and the current time, and skips that booking, CheckedOut rows and ended or released bookings ([S05T04](#s05t04), [S05T05](#s05t05)). [S05T02](#s05t02) implemented the fields and the migration. These rules come from [D18](../../docs/reviews/backend-contracts-review.md#remaining-membership-details).

### Attendance storage

Keep the unique BookingId/StudentId relationship on `BookingParticipant`. Store attendance records in a separate `BookingAttendance` table, with many records linked to one participant ([D17](../../docs/reviews/attendance-review.md#d17)):

| Field                   | Meaning                                                                             |
| ----------------------- | ----------------------------------------------------------------------------------- |
| BookingAttendanceId     | Generated primary key                                                               |
| BookingParticipantId    | Required link to the participation record                                           |
| CheckedInUtc            | Arrival time in server UTC                                                          |
| CheckedOutUtc           | Departure time in server UTC, null while checked in                                 |
| CheckedOutAutomatically | True for an automatic check-out, false for a manual one, null while open or unknown |

Each check-in creates an attendance record. A unique index on BookingParticipantId, filtered to records where CheckedOutUtc is null, allows only one open record per participant. Check-out requests name the record by BookingAttendanceId, so an old request cannot close a later one. Check-out closes only the open attendance record. Rejoining restores membership on the same participant row; the next check-in starts another attendance record. Keep earlier attendance records unchanged. Repeated check-in requests while already checked in must leave one open attendance record, not add another.

For the attendance deadline, check past attendance records for two different students present together between StartUtc and StartUtc + 15 minutes. Early arrivals count from StartUtc. Use the recorded times even if processing runs late. Later arrivals cannot fix a missed deadline. Two attendance records for one student cannot satisfy the two-person requirement. Before allowing early check-in, check other bookings and open attendance records for the room ([D18](../../docs/reviews/backend-contracts-review.md#attendance-records-the-deadline-and-automatic-check-out)).

The S05T02 migrations copied the old CheckedInUtc/CheckedOutUtc values on BookingParticipant into attendance records, then removed the old columns. Tara owns the models and migration. Bhavan writes the participant and attendance data-access methods, including saving membership changes and attendance records together. Tara's check-in/out logic uses those methods. Keep one EF migration author at a time.

`IAttendanceRepository` provides `FindOpenAttendance`, `GetAttendanceForBooking`, `IsRoomOccupied`, `StartAttendance`, `CheckOutMember` and `CloseOpenAttendanceForBooking`. `IBookingRepository.ChangeOrganiser` saves a handover. `GetParticipantsForBooking` returns members in handover order. Callers start the transaction first with `IParticipantRepository.StartTransaction`.

Student deletion keeps attendance through the retained participant record with its Student link cleared. Booking cancellation deletes attendance along with the booking's participants. The table and migrations are in `main` through PR #15 (`89a626f`).

Rolling the migrations back to the old schema keeps only each participant's latest attendance record, because the old columns hold one check-in and one check-out. Earlier records and the automatic check-out marker are lost.

### Organiser handover and ending

If the organiser checks out and the booking continues, transfer the role to the Joined member still checked in with the earliest JoinedUtc. Rejoining resets that time rather than retaining the earlier position. If a check-out leaves fewer than two attendees, including nobody, end immediately. This also applies during the initial 15 minutes, and to a check-out after an early check-in before the start. Rejoining is allowed only while the booking remains active; it cannot reopen an ended booking.

Only the current organiser uses End booking, once the booking has started. Before the start, the organiser cancels instead ([spec 04](04-booking-management.md)). Manual ending, automatic release and scheduled ending close attendance records still open and expire pending invitations. Memberships stay as they are, so Joined members of an ended booking remain Joined as history. Preserve earlier departures and label generated departures “Checked out automatically”.

Keep scheduled StartUtc/EndUtc unchanged. Set nullable EarlyEndedUtc for manual early endings, a check-out that leaves fewer than two attendees and automatic release. A booking that runs to its scheduled end keeps EarlyEndedUtc null. A missed attendance deadline uses that deadline as the ending time, even if processed later. For a 14:00 booking processed at 14:18, save 14:15, not 14:18. Use the ending time for attendance records automatically checked out; scheduled ending uses EndUtc.

Allow zero or one attendee while waiting during the initial 15 minutes, until a check-out ends the booking or the attendance deadline is missed. Run automatic release on the server without an open browser. Recheck deadlines and ending inside membership transactions, so delayed processing cannot allow late joining, inviting or acceptance. Save ending, invitation expiry and automatic check-outs together. Search, room availability and chat use the same ending decision before cleanup.

Put due-release checks in an attendance service. Feature operations call it, and a BackgroundService runs it at startup and every 30 seconds with a fresh DbContext for each run. A due release is saved before an operation returns an ended result. Add `bool AttendanceRulesApply` to Booking: true for new and current bookings, false for bookings that had already ended when the migration ran and for the sample bookings seeded on a new database. The samples have no check-ins, so they follow their scheduled times only. The release job skips bookings where it is false, so it never rewrites old bookings that have no attendance records. The column's database default is true, so EF Core does not send false when a booking is added. The seed sets it with `ExecuteUpdate`. The job only reads bookings that may still need a change, so a booking that ended with nothing left open is not read again.

Each operation uses one DbContext and one transaction to save ending, open attendance records, invitation expiry and organiser changes together. Start the transaction before reading capacity or conflicts, so two requests cannot both pass the same check. `BeginTransactionAsync` already takes the SQLite write lock at the start, and SQLite waits up to 30 seconds for it. Do not add a retry. A lock error that still gets through goes to the central error page ([D18](../../docs/reviews/backend-contracts-review.md#ending-and-simultaneous-writes)).

### Operations and results

Each user action takes the signed-in Student and server UTC time. Repository methods use the service's DbContext and transaction.

| Operation               | Additional input                                 | Saved together                                                               |
| ----------------------- | ------------------------------------------------ | ---------------------------------------------------------------------------- |
| Create booking          | Validated booking fields and invitee emails      | Booking, organiser membership, initial invitations                           |
| Join/Rejoin/Accept      | BookingId                                        | Participant state and join time                                              |
| Invite/Decline          | BookingId and target email for Invite            | Pending participant addition/removal                                         |
| CheckIn                 | BookingId                                        | New attendance record after membership/room checks                           |
| CheckOut                | BookingId and current BookingAttendanceId        | Attendance-record departure, membership, handover or ending                  |
| Process due release/End | BookingId; signed-in Student only for manual End | EarlyEndedUtc where applicable, open attendance records, pending invitations |
| Cancel                  | BookingId                                        | Booking deletion and child cascades                                          |

Return saved IDs/data, field errors or a clear result: full, conflict, expired, ended, missing or denied. Once an invitation row is deleted, report it as unavailable. Unexpected database failures use central error handling. Hidden records return 404. Forbidden actions on visible records return 403 ([D18](../../docs/reviews/backend-contracts-review.md#operation-results-and-chat)).

`IAttendanceService` gives the attendance pages these results:

- `TryCheckIn(bookingId, studentId, nowUtc)`: Success, BookingNotFound, NotMember, BookingClosed, TooEarly, RoomOccupied or AlreadyCheckedIn
- `TryCheckOut(bookingId, studentId, bookingAttendanceId, nowUtc)`: Success, BookingNotFound, NotMember, BookingClosed or NoOpenAttendance. The page sends the attendance record it showed. NoOpenAttendance also covers an old page whose record is already closed
- `TryEndBooking(bookingId, studentId, nowUtc)`: Ended, AlreadyEnded, BookingClosed, NotStarted, AccessDenied or BookingNotFound

### MVC integration

Use the approved search/member/attendance designs, typed models, server validation and antiforgery. Pending invitees retain a limited preview. Former members retain details/read-only chat and Rejoin. Show empty, full, overlap, expired-invite, ended/released, access-denied and load-failure states. An unexpected save failure shows the Something went wrong page, as in [spec 04](04-booking-management.md#cancellation-and-failure-feedback). Retain filters/non-sensitive inputs on recoverable errors. Display server UTC in campus time.

Operations take a booking, signed-in Student and server time, plus target email for Invite or filter selections for search. Check missing records, active membership/permissions, expiry and ending on every write. An old page cannot bypass ending or checkout. Repeated requests must not duplicate attendance records, invitations or handovers.

The booking pages ([S04T07](04-booking-management.md#s04t07)) left these to [S05T08](#s05t08), because they open the invitation preview or need its operations:

- The Invitations tab on My bookings and the Dashboard's Invitations section, loaded with `GetActiveInvitations`. Built in S05T08
- The organiser's Invite students block on the Members tab (`TryInviteStudent`). Built in S05T08
- The student suggestions under the Invite students field. Not built in S05T08, because no search by part of an email existed. They were added later by [S05T10](#s05t10) and [S05T11](#s05t11)

They also left Booking / Attendance status on the Overview to [S05T09](#s05t09), built with the [attendance and ending pages](#attendance-and-ending-pages-s05t09).

### Discovery, joining and invitation pages (S05T08)

Join a room, the activity and invitation previews, and the invitation parts of the Dashboard, My bookings and the Members tab. Every page needs sign-in. The discovery and participation services decide what a student may see and check every write again, so the controllers only turn their results into pages. Campus times in the address are converted to UTC in the controller.

| Address                                 | What it does                                                                                                                                                                |
| --------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `GET /Activities`                       | Join a room: the search and the activity cards. The search lives in the address: `date`, `start`, `end`, the room filters, `programme`, `course` and the calendar's `month` |
| `GET /Activities/Filters`               | Filter activities (mobile and tablet). Apply filters goes back to Join a room with the same date and times                                                                  |
| `GET /Activities/{id}`                  | The activity preview. Members, former members and the organiser go to the booking page, and a student with an invitation goes to the invitation preview                     |
| `POST /Activities/Join/{id}`            | Join activity (`TryJoinBooking`). Opens the booking page with `from=activities`                                                                                             |
| `GET /Invitations/{bookingId}`          | The invitation preview. `from` is `dashboard`, `activities` or empty (My bookings). `decline=true` shows the "Decline invitation?" dialog over it                           |
| `POST /Invitations/Accept/{bookingId}`  | Accept invitation (`TryAcceptInvitation`). Opens the booking page                                                                                                           |
| `POST /Invitations/Decline/{bookingId}` | Decline invitation (`TryDeclineInvitation`). Goes back to where the dialog was opened, with the "Invitation declined" toast                                                 |
| `GET /Bookings?tab=invitations`         | The My bookings Invitations tab. `decline={bookingId}` shows the dialog over it                                                                                             |
| `GET /?decline={bookingId}`             | The dialog over the Dashboard, whose Invitations (n) section shows the soonest invitation                                                                                   |
| `POST /Bookings/{id}/Invitations`       | Invite students on the Members tab (`TryInviteStudent`), for the organiser while the booking has not ended                                                                  |

- **Results:** Joined, Rejoined and AlreadyMember open the booking page with an information banner ("You joined …", "You rejoined …", "You have already joined this activity."). Accepted opens it with "You accepted the invitation to …". Full, Conflict and InvitationExpired show the preview again with their banner and status 409. BookingClosed shows the Ended or Released page (409 after a post). BookingNotFound and InvitationNotFound show Page not found (404). Every refused post saves nothing.
- **Invite students:** an empty email gets "Enter the student’s email address." and a badly formed one the account pages' "Enter a valid email address.", before the service runs. Invited opens the Members tab with "Invitation sent" and the new Pending row. AlreadyMember and AlreadyInvited show "This student is already in this booking.", StudentNotFound "No student uses this email." and Full "The room is full.", with the email kept and focused. A member or a Public non-member gets 403, and a student who cannot see the booking 404.
- **Booking page for non-members:** a pending invitee's Overview opens the invitation preview, and anyone else on a Public booking gets the activity preview. Their Members and Chat tabs stay 403.
- **Back links:** the booking page and the invitation preview follow `from`: Dashboard ("Back to dashboard"), Join a room ("Back to activities") or My bookings ("Back to My bookings"), and the header highlights the same page. A member's Overview now ends with that button, as in Figma `joined` and `invite-accepted`. The organiser has Edit booking and Cancel booking there instead.
- **Load error:** only the search is caught. If it fails, Join a room shows "We could not load activities. Try again. Your filters are kept." with Try again (500). Joins and invitation answers are not caught, so a failed write shows Something went wrong.
- **Joining…:** site.js disables Join activity and Accept invitation while they are sent and shows "Joining…" or "Accepting…". A repeated join or accept is refused by the service anyway.

Decisions taken for S05T08:

- **Guests** get the "Sign in to join a room" page, whose Sign in comes back to the same address. Its back link goes to Book a room, because guests have no Dashboard.
- **Default search time:** today from the current half hour (14:10 gives 14:00, so a running session is found) until 22:00, or 08:00–22:00 on another day.
- **Decline dialog:** each page shows it over itself through its own address (above), and the post always goes to `POST /Invitations/Decline/{bookingId}`. The handoff had proposed one `GET /Invitations/Decline/{bookingId}` page.
- **Organiser on invitation cards:** `ParticipantRepository.GetInvitationsForStudent` also loads the booking's organiser, for "From Sara Adams".
- **Student suggestions** were left out, because no student search by part of an email existed. [S05T11](#s05t11) added the menu later.

**Copy and differences from Figma**

- Join a room's back link goes to the Dashboard. Figma's back link reads Join a room, which would point at the page itself.
- No results shows Clear filters only when a filter is chosen. On desktop Change filters is left out, because the filters are beside the results.
- Not in Figma: "You rejoined …", the two invite field messages above, "This booking has ended, so you can’t invite anyone." (a banner on the Members tab, 409) and "No invitations match “…”" for a search on the Invitations tab.
- `Join a room / access-denied` has no page of its own: no join or invitation result returns AccessDenied, and the Members and Chat tabs use the general Access denied page.
- The pages follow the masters in three places where the earlier code differed: the desktop header has five 160px links 8 apart, the tabs row starts 8 in on mobile and tablet (`layout/tabs-inset`), and the full-width pages (Book a room and Join a room) have 32px side margins on desktop. Between 1024 and about 1180px the five header links narrow to fit, which Figma does not draw.

### Attendance and ending pages (S05T09)

The attendance card on the booking Overview, check-in, check-out, rejoining and End booking. The attendance service and `TryJoinBooking` check membership, the time, the room, handover and the ending again in one transaction, so the controller only turns their results into pages. Every post has the antiforgery token and keeps `from`. A success goes back to the Overview with a toast above the card (Post/Redirect/Get).

| Address                                         | What it does                                                                                                                          |
| ----------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------- |
| `POST /Bookings/CheckIn/{id}`                   | Check in from the card (`TryCheckIn`). "You checked in"                                                                               |
| `GET /Bookings/CheckOut/{id}?attendanceId={n}`  | The Overview with the check-out dialog. If record `n` is no longer open, the Overview opens without it                                |
| `POST /Bookings/CheckOut/{id}?attendanceId={n}` | Check out (`TryCheckOut`) with the attendance record the page showed, so an old page cannot close a later check-in. "You checked out" |
| `POST /Bookings/Rejoin/{id}`                    | Rejoin from the checked-out card (`TryJoinBooking`, which returns Rejoined). "You rejoined"                                           |
| `GET /Bookings/End/{id}`                        | The Overview with the "End booking?" dialog. Organiser only, from the start until the booking ends                                    |
| `POST /Bookings/End/{id}`                       | End booking (`TryEndBooking`). "Booking ended"                                                                                        |

The Overview runs the due-release check before it loads, so a missed deadline shows the released card without waiting for the background job.

**The card** (Figma Booking / Attendance status) shows the signed-in student's state, in campus time:

| State                                                 | Title and sentence                                                                                                                                                               | Action                |
| ----------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------- |
| More than 15 minutes before the start                 | "Your booking is upcoming" / "2 members must check in by 14:15 to keep the room."                                                                                                | None                  |
| Check-in open, before the deadline                    | "Check-in is open" / "2 members must check in by 14:15 …", or "1 more member must check in …" when one is already there                                                          | Check in (Primary)    |
| Not checked in after the deadline, or after rejoining | "You’re not checked in" / "Check in when you’re in the room. The booking ends at 16:00."                                                                                         | Check in (Primary)    |
| Checked in, fewer than 2 there before the deadline    | "You’re checked in" / "1 more member must check in by 14:15 to keep the room."                                                                                                   | Check out (Secondary) |
| Checked in otherwise                                  | "You’re checked in" / "3 members are checked in. The room is yours until 16:00."                                                                                                 | Check out (Secondary) |
| Checked out, booking active                           | "You checked out at 15:10" / "You can rejoin while the booking is active." After a handover it starts with "Jonas Larsen is now the organiser."                                  | Rejoin (Primary)      |
| Released                                              | "The room was released" / "Fewer than 2 members checked in by 14:15, so the booking ended.", plus "You were checked out automatically." when the release checked the student out | None                  |
| Ended                                                 | "This booking has ended" / "It ended early, so the room is free for others. Anyone still checked in was checked out."                                                            | None                  |

**Dialogs**, each from its own address like Cancel booking:

- **Check out?** with the booking lines and "Jonas Larsen becomes the organiser. You can rejoin while the booking is active." for the organiser, or the second sentence alone for a member. Buttons: Check out and Stay checked in.
- **Check out and end the booking?** when fewer than 2 would stay checked in: "Checking out leaves fewer than 2 members checked in, so it ends the booking for everyone and frees the room." Buttons: Check out and end and Stay checked in.
- **End booking?** with the booking lines and "Everyone still here is checked out and the room is freed for others. Pending invitations expire." Buttons: End booking and Keep booking.

The dialog's text is a preview from the records the page read. The service decides the handover and the ending again when the post arrives.

**Organiser actions:** Edit booking and Cancel booking before the start, Edit booking and End booking from the start, nothing once the booking has ended. Edit booking is Secondary while the card has an action and Primary when it has none, as in Figma `organiser-overview`.

**Results:**

- RoomOccupied shows the Overview again (409) with "You can’t check in yet. A-204 is still in use. Try again when the room is free."
- BookingClosed, AlreadyEnded and a Rejoin after the end show the Overview (409) with the ended or released card and no banner.
- A repeated Check in (AlreadyCheckedIn) or Rejoin (AlreadyMember) opens the Overview without a toast.
- A rejoin refused as Full or Conflict shows "The room is full. The last available seat has been taken." or "You have another joined booking at this time. Check out of it first, then rejoin." (409).
- End booking from a former organiser (after a handover) gets 403. Hidden bookings get 404, and anyone else who can see the booking gets 403.

Decisions taken for S05T09:

- **Back button for members:** a member's Overview ends with the back button only while the card has no action. That matches `Join a room / joined` and the Attend masters, which have none beside Check in, Check out or Rejoin.
- **Sample bookings** (`AttendanceRulesApply` false) are never released, so their cards leave out the deadline: "Check-in opens at 13:45." while upcoming, then "Check in when you’re in the room. The booking ends at 16:00."
- **Results without a design:** TooEarly shows "Check-in opens at 13:45." (409). NoOpenAttendance, and NotMember from someone who has already checked out, show "This page was out of date, so nothing changed." (409) rather than Access denied, because a second press gets there. NotStarted on End booking shows "This booking hasn’t started yet, so you can’t end it. Cancel it instead." with "Cancel it" opening the cancel dialog (409).
- **Scheduled end:** a booking that ran to its end says "It ended at 16:00. Anyone still checked in was checked out." instead of "It ended early".
- **Check-out by a member** who is not the organiser and leaves 2 or more checked in: "Check out?" with the booking lines and "You can rejoin while the booking is active."
- **Check-out that ends the booking:** the toast is "You checked out", with the ended card under it.

**Copy and differences from Figma:** the decisions above cover states Figma does not draw. The toasts sit in the tab above the card, as in the Attend masters, while "Changes saved" stays above the title as in `edit-saved`.

## Work

- [X] <a id="s05t01"></a> 🟢 **S05T01** — Implement activity fields, search filters and previews (depends on [S02T03](02-data-foundation.md#s02t03) · decisions [D15](../../docs/reviews/README.md#p02-d15), [D16](../../docs/reviews/README.md#p02-d16), [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s05t02"></a> 🟢 **S05T02** — Implement attendance records and membership storage (depends on [S02T05](02-data-foundation.md#s02t05) · decision [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s05t03"></a> 🟢 **S05T03** — Implement participant and attendance data access with shared transactions (depends on [S02T05](02-data-foundation.md#s02t05) · decision [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s05t04"></a> 🟢 **S05T04** — Implement joining, re-entry, capacity and conflict checks (depends on [S05T01](#s05t01), [S05T03](#s05t03))
- [X] <a id="s05t05"></a> 🟢 **S05T05** — Implement invitations, responses and expiry (depends on [S05T03](#s05t03) · decision [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s05t06"></a> 🟢 **S05T06** — Implement check-in, check-out and automatic organiser handover (depends on [S05T02](#s05t02), [S05T03](05-participation-attendance.md#s05t03) · decision [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s05t07"></a> 🟢 **S05T07** — Implement session ending and automatic release (depends on [S05T06](#s05t06) · decisions [D07](../../docs/reviews/README.md#p02-d07), [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s05t08"></a> 🟢 **S05T08** — Build discovery, joining and invitation views/controllers (depends on [S01T06](01-shared-design.md#s01t06), [S01T07](01-shared-design.md#s01t07), [S01T08](01-shared-design.md#s01t08), [S03T04](03-accounts-profiles.md#s03t04), [S03T05](03-accounts-profiles.md#s03t05))
- [X] <a id="s05t09"></a> 🟢 **S05T09** — Build attendance and ending views/controllers (depends on [S01T10](01-shared-design.md#s01t10), [S03T04](03-accounts-profiles.md#s03t04), [S03T05](03-accounts-profiles.md#s03t05))
- [X] <a id="s05t10"></a> 🟢 **S05T10** — Implement the student search for invite suggestions (depends on [S05T03](#s05t03), [S05T05](#s05t05) · decision [D21](../../docs/reviews/README.md#p02-d21))
- [X] <a id="s05t11"></a> 🟢 **S05T11** — Build the student suggestion menu under Invite students (depends on [S05T10](#s05t10), [S05T08](#s05t08), [S04T07](04-booking-management.md#s04t07) · decision [D21](../../docs/reviews/README.md#p02-d21))

## Checks

- [X] Review PR #11 at `fb46de7`: build and 25 service/database checks passed, including expiry, capacity/conflicts, simultaneous requests and rollback when organiser membership fails to save. Attendance data access remains unfinished
- [X] Only a real invitation can be accepted, and a checked-out student cannot be invited into a second row. Result: using a row with the future checked-out value on throwaway databases, the earlier code crashed on invite and let accept overfill a 3-seat room. The fixed code returns AlreadyMember and keeps 3 of 3 seats. All 45 invitation checks pass
- [X] S05T02 storage on fresh and upgraded throwaway databases. Result: the build at `c1f816a` passed with 0 warnings and errors (CSS regeneration skipped). An old-schema database with one student checked in and out, one still checked in and a pending invitation upgraded to one closed record with status CheckedOut, one open record still Joined and an unchanged invitation. Existing rows kept JoinedUtc empty. A fresh database applied all five migrations and gave each seeded organiser a JoinedUtc; a restart added no rows. The index rejected a second open record but allowed closed ones. Foreign-key and integrity checks passed, and Dashboard and My bookings loaded on both databases. Rollback migrations, Student deletion and booking cancellation were not run
- [X] Participant and attendance data access on throwaway databases. Result: members sort by join time, with a rejoined member at the back and unknown times last. The overlap check skips the target booking. A repeated or simultaneous check-in leaves one open record. Check-out closes the record and sets CheckedOut in one save, and an old request changes nothing. Ending closes only open records, marked automatic. Check-out with handover saves together or rolls back
- [ ] Activity fields persist with Private defaults and optional labels. Programme/Course controls clear invalid combinations; server validation rejects them. Migration applies the sample labels and preserves other bookings. Result so far: on fresh and upgraded throwaway databases, bookings default to Private, the five samples get their labels and other bookings are unchanged. The service refuses invalid pairs and visibility values. Still to check: the form's Programme/Course controls, once the booking pages add them
- [ ] Search uses overlapping time windows, includes active ongoing sessions, excludes ended/released bookings before cleanup and hides private/member-only details. Result so far: search matches overlapping windows and running sessions and leaves out ended bookings, Private bookings and campus blocks. Previews show no members, chat or description, and Private previews only reach the organiser, members, former members and valid invitees. Through the Join a room pages (S05T08, HTTP checks on a throwaway database): a 13:00–14:00 search found a 13:30–15:30 activity and a 15:30–16:00 search did not. Private bookings, campus blocks and an ended activity were not listed. Programme and course filters narrowed the list, and a course from another programme was dropped. The preview showed no description or members, a Private booking without a row gave 404, and a booking set to a released or ended state in the database showed the Released or Ended page. Still to verify: deadline-triggered cleanup without editing the database
- [X] Join/invite/accept/rejoin preserve one participation, count the organiser once and cannot overfill under concurrent requests. Result: on a throwaway database, a repeated or simultaneous Join kept one row, and an expired invitation was replaced by one Joined row. The organiser counted once, two students racing for the last seat got one Joined and one Full, and a full room refused a rejoin. Invitations passed the same checks earlier (45 checks)
- [X] Both invitation expiry rules apply before cleanup; only the organiser invites and the invitee responds. Result: on a throwaway database, an invitation sent before the start held its seat until the start, then could not be accepted and no longer blocked a new invitation. One sent at the start still held its seat afterwards. A member who was not the organiser was refused, a student with no link got not-found, and students could only accept or decline their own invitation. With `fix/attendance-ending`, a pending invitation was removed when a missed deadline released the booking and when the booking reached its scheduled end. A manual End also removed it, and a later Accept found no invitation. An invitation sent after the start stopped holding its seat at an early ending. On a booking that had missed its deadline without being processed, Invite, Accept and Decline saved the release first and returned BookingClosed. The 45 earlier invitation checks still pass. Through the pages (S05T08): an expired invitation was left out of My bookings, and accepting it showed the expired banner with the start time and the organiser (409) and removed the row. Another student's invitation gave 404, a member's invite post 403 and an outsider's 404
- [ ] Early arrival/late arrival and the fixed two-member deadline behave as above. An occupied room rejects early check-in; two separate arrivals without two people together do not retain it. Result so far: with `fix/attendance-ending` on a throwaway database, two students checked in at the start kept the booking past the deadline, and a third checked in late while it was active. A lone check-in did not keep it. Early check-in was refused while a Teaching block used the room and allowed once the block ended. Through the pages (S05T09, on a throwaway database): Check in 10 minutes before the start succeeded, Check in an hour before it showed "Check-in opens at …" (409), a late check-in after the deadline succeeded, and a check-in while a sample booking still used A-204 showed the room-in-use banner (409) and saved nothing. A second Check in left one open record. Still to check: the exact 15-minute boundary, an early arrival counting from the start, and two separate arrivals that never overlap
- [ ] Checkout frees one seat/conflict restriction and retains details/read-only chat. Re-entry preserves earlier attendance records and private eligibility; repeated requests do not duplicate state. Result so far: a checked-out seat was free for another student, and checked-out history did not block joining an overlapping booking. Rejoining kept earlier attendance records unchanged, and a former Private member rejoined without a new invitation. Through the pages (S05T09): after Check out the Overview still opened with the checked-out card and Rejoin, Rejoin put the student back on the same row as Joined with no new attendance record, and a second Rejoin changed nothing. Still to check: read-only chat after a check-out made through the pages
- [X] Check-out saves CheckedOut and the current attendance record's departure together. Rejoining restores Joined on the same participant and resets JoinedUtc without creating an attendance record; repeated Join while already Joined leaves that time unchanged. Result: check-out saving CheckedOut and the departure together passed with the attendance data access. Rejoining kept the same row and BookingParticipantId, reset JoinedUtc and added no attendance record. A repeated Join afterwards left the time unchanged
- [ ] Two check-ins by the same student keep one participant and two attendance records with separate times. Only the current attendance record closes on check-out; repeated requests cannot create two open attendance records or count one student twice
- [ ] The migration preserves existing check-in/out values before removing the participant fields. Student deletion retains attendance history; booking cancellation removes that booking's attendance records. Result so far: @Tara checked on a throwaway SQLite database that departures become CheckedOut, only one open record is allowed per participant and rolling back keeps the latest attendance record. Through Cancel booking ([S04T05](04-booking-management.md#s04t05)), on a throwaway database, cancelling before the start deleted that booking's attendance records, both closed and open after an early check-in, and left another booking's records in place. Student deletion is not checked yet
- [X] Organiser handover picks the earliest-joined attendee still present. A departure leaving one or nobody ends immediately, including during the first 15 minutes. Result: with `fix/attendance-ending` on a throwaway database, the organiser checking out of a three-person session handed over to the member who joined first. A check-out leaving one attendee ended the booking at that time, at 10:05 and at 10:30 for a 10:00 start. The student who left became CheckedOut and the other stayed Joined
- [ ] Manual early ending and automatic release set EarlyEndedUtc without changing scheduled times. They preserve earlier departures, close attendees/invitations, release availability and reject further membership/attendance/chat writes, including without an open browser. Result so far: with `fix/attendance-ending` on a throwaway database, End booking before the start returned NotStarted. After the start it saved the ending time, kept the scheduled times, closed both attendance records as automatic and kept the members Joined. Check-in, joining and a second End were refused afterwards. The background release job started on a fresh database and ran without errors. The releases above went through the same `ProcessDueRelease` call it makes. Through the pages (S05T09): End booking kept the scheduled times, saved the ending time and closed the two open records as automatic, while a member’s own earlier check-out stayed manual. Afterwards Check in, Check out, Rejoin and a second End were refused (409). Opening the Overview of a booking with one check-in released it at the start plus 15 minutes, and a booking past its scheduled end with two still checked in showed "It ended at …" with EarlyEndedUtc empty. Still to check: room availability after a release and chat writes after an ending
- [X] Delayed release saves the missed deadline and uses it for automatic check-outs. Scheduled ending uses EndUtc. Only open attendance records close, earlier departures remain unchanged and generated departures are labelled automatic. Result: with `fix/attendance-ending` on a throwaway database, a 10:00 booking with one check-in, processed at 12:00, was released at 10:15 and its attendee was checked out automatically at 10:15. A booking with two attendees reached its scheduled end: open records closed at EndUtc as automatic, an earlier manual departure kept its time, EarlyEndedUtc stayed null and the job did not pick the booking again. A fresh database seeded all 12 samples with AttendanceRulesApply false and left them unchanged
- [ ] Fresh/upgrade migrations preserve existing bookings/history. Responsive MVC journeys have clear focus, keyboard access, announcements and recoverable failures. Result so far (S05T08): the build passed with 0 warnings and 0 errors, with the CSS regenerated. 256 HTTP checks passed on a fresh throwaway database, covering guests, the Dashboard, the search and its filters, previews, joining (conflict, full, repeated, rejoin), the booking page for non-members, accepting, declining from each page, expiry, ended and released bookings, Invite students and the earlier pages. A post without the antiforgery token gave 400. 40 headless Chrome checks passed: Course follows Programme, "Joining…", the decline dialog's focus, inert page and Escape with focus back on Decline, focus on a refused invite email, and no horizontal scroll at 390, 768, 1024 and 1440px on the new pages. 16 states were compared with the Figma masters at 390, 768 and 1440px and match, apart from the differences listed under [Discovery, joining and invitation pages](#discovery-joining-and-invitation-pages-s05t08). Still to check: screen reader, 200% zoom and a manual keyboard pass. Result so far (S05T09): the build passed with 0 warnings and 0 errors, with the CSS regenerated. 184 HTTP checks passed on a fresh throwaway database, covering every card state, check-in, check-out with and without a handover, a check-out that ends the booking, rejoining (full and conflict included), End booking before and after the start, old pages and second presses, samples without attendance rules, access (403 and 404) and a post without the antiforgery token (400). 27 headless Chrome checks passed: the check-out and End dialogs take focus on their title, make the page inert, and Escape or Stay checked in or Keep booking bring focus back to the button that opened them. The card comes before Edit booking and End booking in tab order, the card is white on desktop and grey below it, and there is no horizontal scroll at 390, 768, 1024 and 1440px. 13 states were compared with the Figma Attend masters and `Join a room / joined` at 390, 768 and 1440px and match, apart from the example data and the decisions listed under [Attendance and ending pages](#attendance-and-ending-pages-s05t09). Still to check for S05T09: screen reader, 200% zoom and a manual keyboard pass
- [X] Student suggestions start at 3 characters, match only the start of the email and return at most 5 names and emails. They leave out the signed-in student, the emails already on the list and, on the Members tab, the students an invitation would refuse. For a booking, only its organiser gets them, while it has not ended. A signed-out request gets 401, more than 30 searches a minute open no menu, and the typed text is never logged. Result so far (S05T10): the build passed with 0 warnings and 0 errors (CSS regeneration skipped). On a throwaway database with the five demo accounts, `SuggestInvitees` gave nothing for fewer than 3 characters after trimming. `stu` gave the four other demo students in email order with their names and emails, and `  STU  ` the same. `student-05` gave only Sara, and `sar` nothing, because names are not searched. Emails already on the list were left out, whatever their case or spaces. With 10 matching accounts it returned 5, sorted by email. The SQL read only the name and email and applied the limit in the database. `stu_` and `stu%` matched only emails with those characters, and `___` and `%%%` matched nothing. On the Members tab, joined and checked-out members and pending invitations were left out, a student whose invitation had expired was suggested again, and a deleted account's row was ignored. Someone else's booking, an ended or early-ended booking, a campus block and a missing ID gave nothing, and nothing was saved. The 45 invitation checks, the 20 checks for invitees on a new booking and the 19 organiser-busy checks still pass. Result (S05T11): the build passed with 0 warnings and 0 errors, with the CSS regenerated. On a fresh throwaway database, a signed-out request got 401. Signed in as Miya, 2 characters gave nothing, `student-0` gave the four other demo students with the typed start in bold, and `STUDENT-0` with two emails already on the list gave the other two. On the Members tab, Project planning left out its pending invitees and Exam preparation its member and invitee, an ended booking gave nothing, a hidden Private booking gave 404 and someone else's Public booking 403. The 31st search in a minute got 429. The log showed only the path and the number of students found, never the typed text. Sign-in still allowed three posts a minute after the rate limiter moved after authentication. In headless Chrome, on Add booking details and the Members tab, the menu opened 8 under the field at its width with 56px rows, the arrow keys highlighted a student while focus stayed in the field, Enter filled in the email without submitting, and Escape closed the menu. On desktop the menu opens over the date fields. Not checked: a screen reader and 200% zoom
- [ ] Each contributor independently reviews, tests and debugs their work
