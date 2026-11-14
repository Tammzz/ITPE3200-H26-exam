# Backend implementation details

Status: Approved

Specs: [01: Shared design](../../specs/phase-02/01-shared-design.md), [02: Data foundation](../../specs/phase-02/02-data-foundation.md), [03: Accounts and profiles](../../specs/phase-02/03-accounts-profiles.md), [04: Booking management](../../specs/phase-02/04-booking-management.md), [05: Participation and attendance](../../specs/phase-02/05-participation-attendance.md), [06: Booking chat](../../specs/phase-02/06-booking-chat.md)

Decision: [P02-D18](README.md#p02-d18)

<a id="d18"></a>

## D18 · Backend changes behind the feature rules

Concerns: @Bhavan, @Tammzz, @Tara

These rules explain the backend work behind the feature rules. All sections are Approved, and the specs record the contracts. Existing implementation is noted below.

The original audit inspected `e06d05e` and participant data access at `3a062a5`. PR #11 (`fb46de7`) is now merged to `main` at `4bfbb77`. It adds Student email lookup, invitation operations and organiser-membership creation. Its build and 25 service/database checks passed; [Spec 05](../../specs/phase-02/05-participation-attendance.md#checks) records the results.

### Membership and join order

Status: Approved

Concerns: @Bhavan, @Tara

Add `CheckedOut` and `JoinedUtc` to the existing participant ([S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02)). Check-out frees the seat and closes the attendance record together ([S05T03](../../specs/phase-02/05-participation-attendance.md#s05t03)). Rejoining resets join order. The next check-in starts a separate attendance record ([S05T04](../../specs/phase-02/05-participation-attendance.md#s05t04), [S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06)). Details are in [Spec 05](../../specs/phase-02/05-participation-attendance.md#membership-storage).

### Remaining membership details

Status: Approved

Concerns: @Bhavan, @Tara

The repository currently sorts by participant ID, so it cannot track acceptance or rejoining order. Rules:

- `JoinedUtc` values determine the `BookingParticipantId` of a new organiser, if the current organiser leaves (according to order of arrival). If two members have the same `JoinedUtc`, the lower `BookingParticipantId` takes over ([S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06))
- A former member may rejoin an existing session after leaving. Keep their old participant row, do not delete their history. Because they still have that row, the organiser cannot invite them again. They use Rejoin while a seat is free ([S05T04](../../specs/phase-02/05-participation-attendance.md#s05t04), [S05T05](../../specs/phase-02/05-participation-attendance.md#s05t05))
- Change `Joined` to `CheckedOut` where a departure is recorded. The same migration copies each participant's existing check-in and check-out times into a `BookingAttendance` record before the old columns are removed ([S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02))
- Participants created before the migration have no recorded join time, so their `JoinedUtc` stays null. Every new join, rejoin or acceptance sets it. Members with a null `JoinedUtc` come after members with a join time, then by `BookingParticipantId` ([S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02), [S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06))
- Call `HasJoinedOverlappingBooking` using the booking ID and current time. Skip: current booking, checked-out rows and ended/released bookings. Accepting a valid invitation uses its reserved seat, even when the room is full ([S05T04](../../specs/phase-02/05-participation-attendance.md#s05t04), [S05T05](../../specs/phase-02/05-participation-attendance.md#s05t05))

Tara handles the model/migration, check-in/out and handover. Bhavan handles data access, joining and invitations ([S05T05](../../specs/phase-02/05-participation-attendance.md#s05t05)). [Spec 05](../../specs/phase-02/05-participation-attendance.md#membership-storage) records the contract.

### Attendance records, the deadline and automatic check-out

Status: Approved

Concerns: @Bhavan, @Tammzz, @Tara

The [D17 attendance record fields](attendance-review.md#d17) do not identify automatic check-outs. Counting people present now also cannot show whether two were together before the deadline.

- Add `bool? CheckedOutAutomatically` to BookingAttendance: true for automatic departures, false for manual ones, null while open or unknown. Use it for the automatic label ([S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02))
- Allow only one open attendance record per participant, enforced by a unique index where `CheckedOutUtc` is null. Repeated check-in reinstates attendance: while a record is still open, a repeated check-in returns that record instead of adding another. Check-out requests identify the attendance record, so an old request cannot close a later attendance record ([S05T03](../../specs/phase-02/05-participation-attendance.md#s05t03), [S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06))
- Check past attendance records for two different participants present together between `StartUtc` and `StartUtc + 15 minutes`. Early arrivals count from `StartUtc`. Use those recorded times even if processing runs late. Later arrivals cannot fix a missed deadline ([S05T07](../../specs/phase-02/05-participation-attendance.md#s05t07))
- Check other bookings and open attendance records before allowing early check-in ([S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06)). Booking creation must also respect someone already occupying the room early ([S04T04](../../specs/phase-02/04-booking-management.md#s04t04))

Tara handles attendance rules. Bhavan supplies attendance record queries/writes. The `BookingAttendance` table, `CheckedOutAutomatically` and the one-open-record index are in `main` through PR #15 (`89a626f`). [Spec 05](../../specs/phase-02/05-participation-attendance.md#attendance-storage) records the contract. Include the fields in the ERD ([S01T13](../../specs/phase-02/01-shared-design.md#s01t13)).

### Ending and simultaneous writes

Status: Approved

Concerns: @Bhavan, @Tara

EarlyEndedUtc and a release job are missing. Room queries, BookingService and the participant branch still use scheduled EndUtc.

- Add `DateTime? EarlyEndedUtc` and keep scheduled times. Use the actual ending time in availability, timelines, booking lists, participation and chat. Treat missed deadlines as ended even before cleanup runs
- Put due-release checks in an attendance service. Call it from feature operations and a BackgroundService running at startup and every 30 seconds. Give each run a fresh DbContext. Save a due release before returning an ended result ([S05T07](../../specs/phase-02/05-participation-attendance.md#s05t07))
- Use one DbContext and transaction to save ending, open attendance records, invitation expiry and organiser changes together. A transaction saves all changes or rolls them back ([S05T03](../../specs/phase-02/05-participation-attendance.md#s05t03))
- Start the SQLite write transaction before reading capacity/conflicts, so two requests cannot both pass the same check. `BeginTransactionAsync` already does this, and SQLite waits up to 30 seconds for the lock. Do not add a retry. A lock error that still gets through goes to the central error page. An in-memory lock cannot cover separate app processes
- Add `bool AttendanceRulesApply`: true for new/current bookings, false for bookings already ended when migrated, including historical seed examples. This stops the release job rewriting old bookings with no attendance records

Tara handles release, Bhavan supports the shared transaction. Bhavan updates availability for booking saves ([S04T04](../../specs/phase-02/04-booking-management.md#s04t04)). Bhavan updates the list queries ([S04T06](../../specs/phase-02/04-booking-management.md#s04t06)). See [SQLite transaction guidance](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/transactions). [Spec 05](../../specs/phase-02/05-participation-attendance.md#organiser-handover-and-ending) records the contract.

### Activity fields and booking saves

Status: Approved

Concerns: @Bhavan, @Tammzz, @Tara

BookingType separates student bookings from campus blocks. Creation saves the Booking with the organiser's participant row and any initial invitations, and repository Update saves visibility and the activity labels. BookingFormInput has no visibility or activity fields yet ([S04T07](../../specs/phase-02/04-booking-management.md#s04t07)).

- Add BookingVisibility (Private/Public), defaulting to Private, plus optional strings ActivityProgramme and CourseCode. Share the programme/D04 course options and store course codes ([S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01))
- Carry those fields through the input model, protected BookingDraft, service validation and repository Update. Preserve organiser, participation, attendance record and ending data when editing other fields ([S04T04](../../specs/phase-02/04-booking-management.md#s04t04))
- Save Booking, the organiser's Joined participant and initial invitations together. Validate emails, duplicates and capacity first. An invalid invitation would block confirmation with field errors instead of being silently dropped
- Move cancellation checks into the delete transaction, including organiser and scheduled start. The current controller/repository split leaves them outside it ([S04T05](../../specs/phase-02/04-booking-management.md#s04t05))

Bhavan handles activity storage and booking saves. Tammzz handles cancellation ([S04T05](../../specs/phase-02/04-booking-management.md#s04t05)), taken over from Tara, and MVC ([S04T07](../../specs/phase-02/04-booking-management.md#s04t07)). [D08](booking-edits-review.md#d08) covers allowed edits after others join.

### Accounts and sessions

Status: Approved

Concerns: @Tammzz

@Tammzz approved these account choices for S03T04/S03T05. They are implemented in `main`, and [Spec 03](../../specs/phase-02/03-accounts-profiles.md#account-operations-and-sessions-s03t04s03t06) holds the details:

- Email is the username. Identity requires unique emails, compares them ignoring case and enforces its unique username index. The server checks email format, so the extra username-character restriction is removed
- The eight-hour limit counts from the original sign-in, even when Identity renews the cookie. Sliding expiration is off. Identity's security stamp is checked on every authenticated request. Logout changes the stamp before clearing the cookie, and a password change signs out rather than refreshing the login
- Sign-in and registration POSTs are limited separately by IP address: three per fixed one-minute window, no queue, HTTP 429 with retry feedback. The limiter runs after routing and before MVC, so invalid forms count

### Identity, profiles and existing samples

Status: Approved

Concerns: @Bhavan, @Tammzz

Registration, password changes, sessions, seeding and profile reads/updates are implemented in `main` ([S03T04–S03T07](../../specs/phase-02/03-accounts-profiles.md#work)). Rules:

- Reuse StudentRepository.FindStudentByEmail for invitations. It already uses Identity's email normaliser and finds the linked Student
- Check deletion blockers, remove invitations, free Joined seats and delete Identity in one transaction using the same DbContext. Roll everything back on failure ([S03T09](../../specs/phase-02/03-accounts-profiles.md#s03t09))

Tammzz handles accounts, security, seeding and profile reads/updates. Bhavan handles profile deletion ([S03T09](../../specs/phase-02/03-accounts-profiles.md#s03t09)). References: [Identity settings](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0), [cookie validation](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/cookie?view=aspnetcore-10.0), [rate limiting](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit?view=aspnetcore-10.0).

### Sample booking owners

Status: Approved

Concerns: @Bhavan

Link each sample to its owner in the [sample-booking table](student-profile-review.md#sample-bookings), finding the Student through the owner's [demo account email](authentication-review.md#student-profiles), and add the organiser's membership ([mapping the sample owners](../../specs/phase-02/02-data-foundation.md#s02t06)). A sample is recognised only when its BookingId, room, old or new title and old copied name all match, it is a student booking and it has no organiser. Leave anything else alone. Keep the copied names until the booking pages use the signed-in student. Keep unknown join times empty and do not invent sample attendance. Implemented in `main` through PR #13 (`82b1d0c`).

### Per-student booking lists

Status: Approved

Concerns: @Bhavan, @Tammzz

Load My bookings and Dashboard by the signed-in StudentId, through the student's participant rows ([loading the lists](../../specs/phase-02/04-booking-management.md#s04t06)). Any row except a pending invitation counts, so checked-out bookings stay in history. Load invitations separately and leave out expired ones. Use EndUtc until early endings are stored, then the actual ending time. Use OrganiserStudent for ownership and display, and stop copying names into Booking.Name when the [booking pages use the signed-in student](../../specs/phase-02/03-accounts-profiles.md#s03t10). Clear known old copies at the same time, so deleting a profile cannot expose its old name.

### Operation results and chat

Status: Approved

Concerns: @Bhavan

Booking saves and participant operations have result enums. Create with initial invitations, Invite, Accept, Decline, Join and Rejoin are implemented. The remaining operations and shared transaction rules:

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

Return saved IDs/data, field errors or a clear result: full, conflict, expired, ended, missing or denied. Once an invitation row is deleted, report it as unavailable. Unexpected database failures use central error handling. Hidden records return 404. Forbidden actions on visible records return 403.

Load chat by BookingId, ordered by SentUtc then MessageId. Edit/delete checks both IDs and the author. Set SentUtc on insert and EditedUtc on edit ([S06T01](../../specs/phase-02/06-booking-chat.md#s06t01)). Use the shared transaction for membership/ending checks and message saves, so a simultaneous check-out or ending cannot allow a message to be saved after access is lost ([S06T02](../../specs/phase-02/06-booking-chat.md#s06t02)). [D14](chat-messages-review.md#d14) covers blank messages and the 500-character limit.

### Related decisions

D08, D11 and D14 were decided separately and are approved: [edits after joining](booking-edits-review.md#d08), uncertain-save feedback ([spec 04](../../specs/phase-02/04-booking-management.md#cancellation-and-failure-feedback)) and [message validation](chat-messages-review.md#d14). D10 is approved and recorded in [spec 04](../../specs/phase-02/04-booking-management.md). The rules above use the existing spec tasks.
