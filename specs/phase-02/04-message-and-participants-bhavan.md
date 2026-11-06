# Spec 04: Message and participant models

Owner: @Bhavan

Status: In progress

Branches: `participants-students-message`.

Integration: Merged to `main` through PR #9.

Outstanding: Linking each sample booking to the student who owns it. This waits until @Tammzz has added the demo accounts and Student profiles ([seeding demo accounts](05-authentication-authorisation-tammzz.md#s05t04)). Until then, existing databases also keep the old "Group study" titles. Agreeing the message validation rules, such as whether blank messages are allowed and the maximum length ([open decision](#open-decisions)). Checking joining, invitations, chat and attendance once those features are built. See [Steps and evidence](#work) and [Checks](#checks).

## Scope

Prepare models for booking chat and the Student–Booking many-to-many relationship, including invitation status, attendance times, organiser links and sample-owner mapping after @Tara's foundation handover.

Evidence: [commit `27cfdc1`](https://github.com/Tammzz/ITPE3200-H26-exam/commit/27cfdc1625a27ba22ba036eaf222837fcf1991e2), inspected for @Bhavan's review. These drafts do not implement chat, joining, invitations or attendance.

The [allocation](../../docs/planning/phase-02.md#task-allocation) separates both models under this spec. The participant repository, discovery, joining and invitation operations belong to [spec 07](07-activity-discovery-joining-invitations-bhavan-tammzz.md). Chat and attendance still need specs.

The [invitation and joining review](../../docs/reviews/invitations-joining-review.md) defines seat counting, invitation removal, expiry and joining rules.

## Requirements and contracts

| Model                  | Fields present                                                                       | Pending integration                                                               |
| ---------------------- | ------------------------------------------------------------------------------------ | --------------------------------------------------------------------------------- |
| `Message`            | MessageId, BookingId, Content, SentUtc, nullable EditedUtc and a Booking navigation. | Nullable sender StudentId and Student navigation, validation and EF registration. |
| `BookingParticipant` | BookingId, StudentId, Status, nullable CheckedInUtc and CheckedOutUtc.               | BookingParticipantId, nullable Student link, unique Booking/Student index and EF registration. |
| `ParticipantStatus`  | Invited, Joined, Declined in the inspected model branch. | Keep Invited/Joined. Remove Declined; delete pending invitation rows when declined or expired. |

`Booking` has commented-out message and participant collections. `RoomBookingDbContext` has a commented-out Message DbSet. There is no new migration or active relationship from the existing EF model to these classes. The branch adds no controllers, repositories or views for them.

### Implementation contract

Build on the Student/Identity foundation merged at `4e5db12`:

- `BookingParticipantId`: generated integer primary key identifying each participation row.
- `BookingParticipant.BookingId`: required. `StudentId`: nullable integer, cleared on Student deletion. A unique index on `(BookingId, StudentId)` prevents duplicate memberships for an existing student.
- `Message.StudentId` and `Booking.OrganiserStudentId`: nullable integer foreign keys, cleared on Student deletion. Retain Message/participation links to Booking.
- Configure Student links with `DeleteBehavior.SetNull`. Keep the existing `CheckedInUtc`/`CheckedOutUtc` names. No Student deletion may cascade through shared history.
- `Invited` reserves a seat and changes to `Joined` on acceptance without consuming another. Decline or expiry removes only the pending invitation row, freeing its seat and allowing a later invitation. Keep joined membership/attendance history. The planned enum has no `Declined` value.
- Store the invitation timing needed by [spec 07](07-activity-discovery-joining-invitations-bhavan-tammzz.md#participant-operations) to apply both expiry rules. Coordinate its fields with the participant mapping/migration
- Invitations sent before the scheduled start expire at that start. Invitations sent at or after the start expire when the booking ends or is released ([D13](../../docs/reviews/invitations-joining-review.md#d13)). New invitations do not extend the check-in deadline. Count only current `Invited`/`Joined` rows for capacity, including the organiser once. Expiry applies to capacity and response checks even if cleanup is delayed. Do not add a per-invitation 15-minute timer.

The separate primary key preserves attendance rows after StudentId is cleared. SQLite permits multiple cleared links under the unique index. See [SQLite's unique-index rules](https://www.sqlite.org/lang_createindex.html). The earlier composite primary-key proposal is superseded. The [spec overview](README.md) shows migration and seed-mapping dependencies.

The Student storage change in `4e5db12` adds nullable `OrganiserStudentId` to Booking. Seed code still uses the demo name; owner mapping and preserving history on deletion remain unfinished. A waitlist comment in the enum does not add waitlists to the scope.

### Comparison with post-meeting decisions

Code inspection covers fetched `origin/main` at `f87c668` and the model branch at `27cfdc1`. The [meeting follow-up](../../docs/meetings/2026-10-22.md#post-meeting-clarifications--2326-october) records the intended behaviour.

This comparison predates the Student storage change in `4e5db12`. It records those inspected refs, not the current integration status.

| Discussed work | Pushed implementation |
| --- | --- |
| Move booking rules into a service | Implemented in `bc212e1`, merged through PR #8. The service handles Create/Update time-range, existence and overlap checks, plus transactions. It has no join, check-in, check-out or ending methods. |
| Draft Message while waiting for Student | Matches the progress report. Message fields exist, while sender fields/navigation, EF registration and migration remain unfinished. |
| Track attendance on participation | BookingId, StudentId, Status and nullable check-in/out fields exist as a class. It is not mapped as a persisted junction table. Navigations and key mapping remain unfinished. |
| Separate participant repository | Agreed direction, not implemented. There is no participant repository or interface on either inspected ref. |
| Distinguish organiser from participant | Not implemented. Booking still uses the demo organiser name, with a comment to replace it. There is no active organiser Student foreign key. |
| End early without deleting history | Not implemented. `EndedUtc` appears only in a comment on the model branch. There is no ending operation, migration or effective-end availability query. |
| Require check-in before check-out | Recognised in a field comment, but no operation enforces it. A nullable timestamp alone does not enforce the rule. |
| End when the second-last attendee checks out | Not implemented. There is no check-out/counting/ending operation. |
| Fill missing check-out times at ending | Not implemented. There is no coordinated booking/attendance write. |

The migration change merged on 26 October, the service on 27 October, and the later model work remains on its own branch. This matches the proposed integration order. The migration commit itself was authored before the meeting. Git commit and merge dates do not establish the exact push times.

@Tara owns attendance/ending and @Tammzz owns MVC integration. Runtime and concurrency checks remain open.

The initial organiser proposal used `CheckedInAtUtc`/`CheckedOutAtUtc`; integration keeps the draft's `CheckedInUtc`/`CheckedOutUtc` names. Optional membership timestamps and early-start fields from that proposal are not implemented or accepted requirements merely because they were discussed. The later check-out decisions supersede its earlier suggestions to leave missing check-out times empty and avoid automatic ending after departure.

## Work

During S04T03, use the six replacement titles in [D05 · Sample booking titles](../../docs/reviews/sample-booking-titles-review.md#d05) alongside the Student owner mapping. Keep the existing booking slots and campus-block labels.

- [X] <a id="s04t01"></a> **S04T01** — Draft the Message and BookingParticipant models
- [ ] <a id="s04t02"></a> **S04T02** — Implement domain relationships, keys and deletion behaviour (depends on [S04T01](#s04t01), [S06T01](06-student-profile-backend-tara.md#s06t01) · Message validation [D14](../../docs/reviews/README.md#p02-d14))
- [ ] <a id="s04t03"></a> **S04T03** — Add the domain migration and map sample booking owners (depends on [S04T02](#s04t02) · owner mapping also needs [S05T04](05-authentication-authorisation-tammzz.md#s05t04))

The implementation contract replaces the original key proposal. Implementation remains pending. Message validation is [D14](#open-decisions); the commented 500-character example is not a requirement.

## Checks

- [X] Inspect the five changed files at `27cfdc1` and confirm the draft classes are not registered through the DbContext or Booking navigations at that commit
- [X] Check Git ancestry: the branch includes the migrations and booking service changes. Its model commit is not in the inspected `main` at `f87c668`
- [X] Compare both fetched refs with the post-meeting ending, check-out and repository decisions. Record scaffolded fields separately from working operations
- [X] Build the model branch and record the result. The earlier build of `main` does not cover these files. Result: the build passed with 0 warnings and 0 errors after each change (`dotnet build Subapp-1/RoomBooking.csproj --no-restore -p:TailwindCli=`)
- [X] After EF integration, apply the migration to a disposable database and check keys, relationships and the deletion rules above. Result: the new migration (`AddMessagesAndParticipants`) worked on a new, empty database and on an older database that already had bookings, which kept all their values. Deleting a student clears their links (`SET NULL`). Deleting a booking removes its participants and messages (`CASCADE`). A student can only appear once per booking. Starting the app on a test database applied all the migrations and created the normal sample data (5 rooms, 12 bookings)
- [X] Reject duplicate Booking/Student pairs. Delete two test Students from the same booking and confirm both history rows remain with distinct BookingParticipantIds and empty Student links. Result: a second row for the same student and booking was rejected. After two test students were deleted, both of their participant rows stayed, each with its own ID and no student. Their message and booking also stayed, without a sender or organiser. Deleting the booking then removed its participants and messages
- [ ] Verify invitation, membership, message and attendance operations when their implementations exist
- [X] @Bhavan's independent review, testing and debugging: Result: reviewed the diff against the implementation contract, repeated the duplicate and deletion checks by hand on a copy of the database, and created, edited and deleted bookings in the app.




All database checks used throwaway test databases, never the development database (`BookingRoom.db`). They were run with `dotnet ef database update --connection` and checked with Python's sqlite3 module, with foreign keys switched on as in the app.

## Open decisions

| Decision | Team response needed | Blocks |
| --- | --- | --- |
| [D14 · Message validation](../../docs/reviews/README.md#p02-d14) — Needs proposal | @Bhavan / @Tammzz | Whether blank messages are allowed, the maximum message length and form errors |

## References

- [Phase 02](../../docs/planning/phase-02.md) and [full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md).
- [Database migrations](02-database-migrations-bhavan.md) and [booking service](03-booking-service-bhavan.md).
