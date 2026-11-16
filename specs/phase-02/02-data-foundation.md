# Spec 02: Data foundation

Owner: @Bhavan — [S02T01](#s02t01)–[S02T07](#s02t07)

Status: Implemented

Branches: `switch-to-migrations`, `participants-students-message` and `feature/sample-owner-mapping` are merged. `feature/sample-members-seed` (S02T07) is merged

Integration: Migrations merged through PR #7 (`01015cd`). Message/participant mapping through PR #9 (`26f5f60`). Sample-owner mapping through PR #13 (`82b1d0c`). Sample members, invitations and messages through PR #34 (`9448765`)

Outstanding: A relationship recheck after the S05T07 ending migration, which is now merged. See [Checks](#checks)

## Scope

Maintain the shared model relationships, migration foundation and room/booking seed for Phase 02. [Accounts](03-accounts-profiles.md) owns Student/Identity behaviour, [participation](05-participation-attendance.md) owns its lifecycle additions, and [chat](06-booking-chat.md) owns message operations/validation. Feature-specific changes stay with their implementation tasks. Coordinate one migration author at a time.

## Requirements and contracts

### Migration and seed workflow

Use EF migrations and startup `Database.Migrate()`. The [development guide](../../docs/README.md#database-and-migrations) owns commands and recovery instructions. The old `EnsureCreated()` schema has no migration history. No data-preserving conversion from that schema is implemented.

Startup order is migration → room/booking seed → account/profile seed → sample-owner mapping → clearing copied names → sample members, invitations and messages. The last step ([S02T07](#s02t07), [D19](../../docs/reviews/student-profile-review.md#d19)) runs only in the first run that seeded the rooms and bookings. Existing databases get that data after a reset. Only room/booking creation is skipped when rooms already exist. Account/profile and owner-mapping steps must still run. Keep changes to existing records and avoid duplicate seed data. The room/booking seed sets `AttendanceRulesApply` to false on its sample bookings, so they follow their scheduled times and are never released by the attendance deadline ([spec 05](05-participation-attendance.md#organiser-handover-and-ending)).

S02T06 applies owners and titles from the [sample-booking table](../../docs/reviews/student-profile-review.md#sample-bookings). Map Student IDs, preserve unmatched bookings and keep campus blocks ownerless. Recognise a sample by its BookingId, room, old or new title and old copied name. Once the mapping has run, [S03T10](03-accounts-profiles.md#s03t10)'s startup step empties `Booking.Name` on student bookings, because the booking pages now show the organiser's profile name. A sample that is still unowned keeps its name, so it can be mapped once its demo account exists. Campus blocks keep "Campus services". New databases already receive the six renamed titles. Existing samples wait for owner/title mapping after account seeding. S05T01 applies the table's activity labels when adding those fields.

[S02T07](#s02t07) adds the [D19](../../docs/reviews/student-profile-review.md#d19) members, pending invitations and messages, plus the Academic writing practice sample (B-105, day +2, 13:00–14:30, organised by Sara Adams). It runs after the owner mapping and skips, with a warning, a sample whose owner was not mapped or whose demo accounts are missing. It inserts the rows directly, with one save per booking, so the D19 table itself keeps the joining rules: no overlapping memberships and no booking over capacity. Members and invitations get the run time, and invitations to a booking that has already started are left out. Messages are five minutes apart, the last one five minutes before the earlier of the run and the booking's start. It adds no attendance records and needs no migration.

### Implementation contract

| Record/link          | Stored contract                                                                                                                                                            |
| -------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Room and Booking     | Existing generated RoomId/BookingId and required RoomId relationship. Nullable OrganiserStudentId links Booking to its organising Student. Equipment remains Room data     |
| Student account link | Foundation contributed by Tara at `4e5db12`. A required unique UserId links Student to IdentityUser. Account behaviour belongs to the accounts spec                        |
| BookingParticipant   | Generated BookingParticipantId, required BookingId, nullable StudentId, Status, InvitedUtc and JoinedUtc. Unique BookingId/StudentId index                                 |
| BookingAttendance    | Generated BookingAttendanceId, required BookingParticipantId, CheckedInUtc, nullable CheckedOutUtc and CheckedOutAutomatically. One open record per participant            |
| Message              | MessageId, required BookingId, nullable StudentId, Content, SentUtc and nullable EditedUtc. BookingId/SentUtc index                                                        |
| Student deletion     | Set Student links on Booking (OrganiserStudentId), participants and messages to null. Preserve shared history. Identity deletion cascades to Student, not the reverse      |
| Booking cancellation | Cascade Booking deletion to its messages and participants, including pending invitations, and from participants to their attendance records. Keep Room and Student records |

The participant's separate key preserves multiple historical rows after Student links are cleared. SQLite permits multiple nulls under the unique index. Invited, Joined and CheckedOut are the current status values. Declined was removed. Participant DbSets/navigations and `AddMessagesAndParticipants` are active. Current mappings do not implement the feature operations.

[S05T02](05-participation-attendance.md#s05t02) added the [membership fields](05-participation-attendance.md#membership-storage) and moved attendance times into BookingAttendance records under the [attendance storage contract](05-participation-attendance.md#attendance-storage). The table above describes the current stored schema. S06T01 adds message validation under D14.

## Work

- [X] <a id="s02t01"></a> 🟢 **S02T01** — Set up EF migration tooling and usage instructions
- [X] <a id="s02t02"></a> 🟢 **S02T02** — Create the initial database migration (depends on [S02T01](#s02t01))
- [X] <a id="s02t03"></a> 🟢 **S02T03** — Apply migrations and seed sample data at startup (depends on [S02T02](#s02t02))
- [X] <a id="s02t04"></a> 🟢 **S02T04** — Draft the Message and BookingParticipant models
- [X] <a id="s02t05"></a> 🟢 **S02T05** — Implement domain relationships, keys and deletion behaviour (depends on [S02T04](#s02t04), [S03T01](03-accounts-profiles.md#s03t01))
- [X] <a id="s02t06"></a> 🟢 **S02T06** — Add the domain migration and map sample booking owners (depends on [S02T05](#s02t05), [S03T06](03-accounts-profiles.md#s03t06))
- [X] <a id="s02t07"></a> 🟢 **S02T07** — Seed sample members, invitations and messages on new databases (depends on [S02T06](#s02t06) · decision [D19](../../docs/reviews/README.md#p02-d19))

## Checks

| Contribution                | Evidence                                                                                                                                                                                                                                                                     |
| --------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Migration foundation        | `01015cd`, PR #7. Existing inspected-main build at `f87c668` passed with 0 warnings/errors; CSS regeneration skipped                                                                                                                                                         |
| Message/participant mapping | `966f3c3`, seed preparation `94851f0`, merged by PR #9. Head `4ae4b37` and main `26f5f60` have the same file tree                                                                                                                                                            |
| PR #9 verification          | Build: 0 warnings/errors. Sixteen disposable-database checks passed: fresh/repeat seed (5 rooms/12 bookings), snapshot consistency, six titles, upgrade preservation, persistence, duplicate rejection, Student SetNull and Booking cascade, with unrelated records retained |

- [X] Verify the remaining sample-owner/title mapping on fresh and existing seeded databases, including unmatched bookings and campus blocks. Result: 43 checks passed in each of two runs on throwaway databases. The nine samples got the right owner, title and one Joined row, and a restart changed nothing. Campus blocks and a user-created booking stayed ownerless. Edited samples were left alone, and a missing demo profile logged a warning without stopping startup. The existing pages behaved as before
- [X] Seed the sample members, invitations and messages on new databases only (S02T07). Result: the build passed with 0 warnings and 0 errors (CSS regeneration skipped). The app started on a throwaway database at 12:40 on day 0 and created 13 bookings. Every sample got exactly its D19 organiser, members, invitations and messages: 21 participant rows and 12 messages. The Nursing study group invitation was left out because 09:30 had passed, and the Database revision one was kept. Every message was before the run and its booking's start, five minutes apart and valid under D14. No student had overlapping memberships, no booking was over capacity, there were no attendance records, and the campus blocks kept BookingIds 10–12. A restart added nothing. On copies of that database, the seed step run at 08:00, 10:00 and 15:00 on day 0, and after every start, created exactly the invitations whose bookings had not started. A missing demo account skipped only the bookings that need it, with a warning, and a sample without an organiser was skipped. Through the participation service, Miya accepted the Academic writing practice invitation. Miya, Jonas and Sara got Conflict for Nursing reading club, and Idris joined it and then got Conflict accepting Database revision. A database created by `main` gained nothing when the new code started on it
- [ ] Recheck relationships when feature migrations change them; lifecycle/chat verification belongs to their feature specs. Result so far: after the attendance migrations (S05T02), a copy of a fresh database matched every row of the implementation contract: foreign keys, delete actions, the unique participant index, the message index and the one-open-attendance-record index. With foreign keys on, a duplicate membership and a second open attendance record were rejected, deleting a Student or an account kept shared history with the student cleared, and deleting a booking removed only its participants, attendance records and messages. Deleting a room also deletes its bookings. The contract does not cover this, and rooms cannot be deleted in the app. Still to check: after the ending migration (S05T07)
- [X] Independent owner review, testing and debugging. Result: the startup, migration and relationship checks on throwaway databases, recorded here and under Earlier migration checks

<details>
<summary>Earlier migration checks</summary>

Recorded during documentation preparation:

- [X] Inspect the migration, package reference, tool manifest and startup seed path against `01015cd` and current `main`
- [X] Build of the inspected `main` at `f87c668`: `dotnet build Subapp-1/RoomBooking.csproj --no-restore -p:TailwindCli=` passed with 0 warnings and 0 errors during the branch update. CSS regeneration was skipped

Remaining checks, using disposable databases:

- [X] Restore the declared EF tool and confirm the README commands work. Result: from `Subapp-1`, `dotnet tool restore` restored `dotnet-ef` 10.0.14, and `migrations add` and `migrations remove` worked. `remove` was pointed at a throwaway database, so no real one was read. It rewrote six `ToTable` lines in the model snapshot without changing the model. Discard that change after running `remove`. Not checked: the macOS and Linux reset command, and restoring the tool on a machine that does not already have it cached
- [X] Start without a database and confirm the initial migration and sample data are created. Result: `dotnet run` as in the root README, on both the http and https launch profiles, and the throwaway command from the development guide each created a complete database: all six migrations, 5 rooms, 12 bookings (3 of them campus blocks), 9 owners with their Joined rows and 5 accounts. The connection string pointed at throwaway files, so no real database was used
- [X] Restart and confirm migration history and sample rows are not duplicated. Result: the same counts, and the bookings and participant rows were unchanged
- [X] Delete the sample bookings while keeping rooms. Restart and confirm bookings stay deleted. Result: 12 bookings deleted, with their participant rows. After a restart there were no bookings, 5 rooms and 5 accounts, and no errors
- [ ] Confirm the old-database failure and recovery instructions against a copy of an `EnsureCreated()` database. Dropped: since the switch to migrations, every working database has been created by migrations, and a fresh copy of the project has no database. The reset instructions are covered by the fresh-start check
- [X] @Bhavan's independent review, testing and debugging. Result: see the main checks above

</details>

<details>
<summary>Earlier model comparison</summary>

Code inspection covers fetched `origin/main` at `f87c668` and the model branch at `27cfdc1`. The [meeting follow-up](../../docs/meetings/2026-10-22.md#post-meeting-clarifications--2326-october) records the intended behaviour.

This comparison predates the Student storage change in `4e5db12`. It records those inspected refs, not the current integration status.

| Discussed work                               | Pushed implementation                                                                                                                                                                                 |
| -------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Move booking rules into a service            | Implemented in `bc212e1`, merged through PR #8. The service handles Create/Update time-range, existence and overlap checks, plus transactions. It has no join, check-in, check-out or ending methods. |
| Draft Message while waiting for Student      | Matches the progress report. Message fields exist, while sender fields/navigation, EF registration and migration remain unfinished.                                                                   |
| Track attendance on participation            | BookingId, StudentId, Status and nullable check-in/out fields exist as a class. It is not mapped as a persisted junction table. Navigations and key mapping remain unfinished.                        |
| Separate participant repository              | Agreed direction, not implemented. There is no participant repository or interface on either inspected ref.                                                                                           |
| Distinguish organiser from participant       | Not implemented. Booking still uses the demo organiser name, with a comment to replace it. There is no active organiser Student foreign key.                                                          |
| End early without deleting history           | Not implemented. `EndedUtc` appears only in a comment on the model branch. There is no ending operation, migration or effective-end availability query.                                               |
| Require check-in before check-out            | Recognised in a field comment, but no operation enforces it. A nullable timestamp alone does not enforce the rule.                                                                                    |
| End when the second-last attendee checks out | Not implemented. There is no check-out/counting/ending operation.                                                                                                                                     |
| Fill missing check-out times at ending       | Not implemented. There is no coordinated booking/attendance write.                                                                                                                                    |

The migration change merged on 26 October, the service on 27 October, and the later model work remains on its own branch. This matches the proposed integration order. The migration commit itself was authored before the meeting. Git commit and merge dates do not establish the exact push times.

@Tara owns attendance/ending and @Tammzz owns MVC integration. Runtime and concurrency checks remain open.

The initial organiser proposal used `CheckedInAtUtc`/`CheckedOutAtUtc`; integration keeps the draft's `CheckedInUtc`/`CheckedOutUtc` names. Optional membership timestamps and early-start fields from that proposal are not implemented or accepted requirements merely because they were discussed. The later check-out decisions supersede its earlier suggestions to leave missing check-out times empty and avoid automatic ending after departure.

</details>

<details>
<summary>Recorded model checks</summary>

- [X] Inspect the five changed files at `27cfdc1` and confirm the draft classes are not registered through the DbContext or Booking navigations at that commit
- [X] Check Git ancestry: the branch includes the migrations and booking service changes. Its model commit is not in the inspected `main` at `f87c668`
- [X] Compare both fetched refs with the post-meeting ending, check-out and repository decisions. Record scaffolded fields separately from working operations
- [X] Build PR #9 head `4ae4b37`: 0 warnings and 0 errors. CSS regeneration was skipped; no styles changed
- [X] Apply the migration to fresh and previous-schema disposable databases. Existing booking values and ownership are preserved; the model matches its snapshot
- [X] Reject duplicate Booking/Student pairs. Deleting two test Students retains distinct participant rows with cleared Student links, plus their messages/bookings
- [X] Delete a future test booking containing messages and participants. Child records are removed while the room, students, accounts and other bookings remain
- [ ] Verify invitation, membership, message and attendance operations when their implementations exist
- [X] @Bhavan's independent review, testing and debugging, recorded in PR #9: diff review, manual duplicate/deletion checks on a database copy, and creating, editing and deleting bookings in the app

PR #9 head `4ae4b37` was reviewed separately: build passed with 0 warnings/errors and 16 disposable-database checks passed, covering fresh/repeat seeding, snapshot consistency, upgrades, duplicate memberships and deletion relationships. `main` at `26f5f60` has the same file tree. The earlier comparison/checks above retain their original inspected refs.

The source spec merged through PR #9 also reports builds after each change, fresh/upgrade migrations, normal startup seeding (5 rooms, 12 bookings), duplicate rejection and Student SetNull/Booking cascade checks. It records using separate databases with `dotnet ef database update --connection` and Python sqlite3 with foreign keys enabled. These are the contributor's recorded results, not new checks run during this merge resolution.

</details>

## Open decisions

None.
