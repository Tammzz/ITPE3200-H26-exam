# Task 04 — Draft message and participant models

Owner: @Bhavan

Status: In progress.

Branches: `participants-students-message`.

Integration: Not merged to `main`.

Outstanding: Student integration, agreed feature contracts, EF mapping/migration, build and runtime checks, independent owner review and merge. See [Steps and evidence](#steps-and-evidence) and [Checks](#checks).

## Goal and boundary

Prepare models for booking chat and the Student–Booking many-to-many relationship, including invitation status and attendance times.

This Phase 02 model work extends the basic app beyond Room and Booking.

Evidence: [commit `27cfdc1`](https://github.com/Tammzz/ITPE3200-H26-exam/commit/27cfdc1625a27ba22ba036eaf222837fcf1991e2), inspected for @Bhavan's review. These drafts do not implement chat, joining, invitations or attendance.

The [allocation](../../docs/planning/phase-02.md#task-allocation) separates both models under this spec. The participant repository and feature operations need their own specs.

## What is on the branch

| Model                  | Fields present                                                                       | Pending integration                                                               |
| ---------------------- | ------------------------------------------------------------------------------------ | --------------------------------------------------------------------------------- |
| `Message`            | MessageId, BookingId, Content, SentUtc, nullable EditedUtc and a Booking navigation. | Nullable sender StudentId and Student navigation, validation and EF registration. |
| `BookingParticipant` | BookingId, StudentId, Status, nullable CheckedInUtc and CheckedOutUtc.               | Booking/Student navigations, composite key and EF registration.                   |
| `ParticipantStatus`  | Invited, Joined, Declined.                                                           | Agreed invitation and membership transitions.                                     |

`Booking` has commented-out message and participant collections. `RoomBookingDbContext` has a commented-out Message DbSet. There is no new migration or active relationship from the existing EF model to these classes. The branch adds no controllers, repositories or views for them.

The existing organiser is still `Booking.Name`. An organiser Student relationship is planned, but its field and mapping are not implemented. A waitlist comment in the enum does not add waitlists to the agreed scope.

## Comparison with post-meeting decisions

Code inspection covers fetched `origin/main` at `f87c668` and the model branch at `27cfdc1`. The [meeting follow-up](../../docs/meetings/2026-10-22.md#post-meeting-clarifications--2326-october) records the intended behaviour.

| Discussed work | Pushed implementation |
| --- | --- |
| Move booking rules into a service | Implemented in `bc212e1`, merged through PR #8. The service handles Create/Update time-range, existence and overlap checks, plus transactions. It has no join, check-in, check-out or ending methods. |
| Draft Message while waiting for Student | Matches the progress report. Message fields exist, while sender fields/navigation, EF registration and migration remain unfinished. |
| Track attendance on participation | BookingId, StudentId, Status and nullable check-in/out fields exist as a class. It is not mapped as a persisted junction table. Navigations and the composite key remain unfinished. |
| Separate participant repository | Agreed direction, not implemented. There is no participant repository or interface on either inspected ref. |
| Distinguish organiser from participant | Not implemented. Booking still uses the demo organiser name, with a comment to replace it. There is no active organiser Student foreign key. |
| End early without deleting history | Not implemented. `EndedUtc` appears only in a comment on the model branch. There is no ending operation, migration or effective-end availability query. |
| Require check-in before check-out | Recognised in a field comment, but no operation enforces it. A nullable timestamp alone does not enforce the rule. |
| End when the second-last attendee checks out | Not implemented. There is no check-out/counting/ending operation. |
| Fill missing check-out times at ending | Not implemented. There is no coordinated booking/attendance write. |

The migration change merged on 26 October, the service on 27 October, and the later model work remains on its own branch. This matches the proposed integration order. The migration commit itself was authored before the meeting. Git commit and merge dates do not establish the exact push times.

This matches Bhavan's reported partial progress. Tara owns attendance/ending; Tammzz owns their MVC integration. Runtime behaviour and concurrency remain to verify.

The initial organiser proposal used `CheckedInAtUtc`/`CheckedOutAtUtc`; the draft model uses `CheckedInUtc`/`CheckedOutUtc`. Agree one naming contract before integration. Optional membership timestamps and early-start fields from that proposal are not implemented or accepted requirements merely because they were discussed. The later check-out decisions supersede its earlier suggestions to leave missing check-out times empty and avoid automatic ending after departure.

## Steps and evidence

- [X] Add the three draft model files in `27cfdc1`.
- [X] Record the pending navigations in Booking and the DbContext as comments.
- [ ] Map the agreed Student fields and unique IdentityUser link with @Tara, following [spec 05](05-authentication-authorisation-tara-tammzz.md). Agree operation inputs/results with @Tammzz.
- [ ] Settle invitation, joining/leaving and attendance rules, plus retained deletion links. Follow spec 05's agreed check-out-first and “Deleted user” history policy.
- [ ] Confirm the proposed `(BookingId, StudentId)` participant key and nullable message sender with `SetNull` on account deletion.
- [ ] Connect the navigations and DbSets, configure relationships and add the migration after Student integration.
- [ ] Agree the service/repository contracts and controller/view integration for each journey.
- [ ] Define the separate participant repository interface with @Tara, including transaction coordination with Booking for attendance and ending.
- [ ] Merge the reviewed work into `main`.

The key and deletion mapping are proposed in the commit notes. Their approval and implementation remain open. Message requiredness and length also need agreement. The commented 500-character example is not a validated limit.

## Checks

- [X] Inspect the five changed files at `27cfdc1` and confirm the draft classes are not registered through the current DbContext or Booking navigations.
- [X] Check Git ancestry: the branch includes the migrations and booking service changes. Its model commit is not in current `main` at `f87c668`.
- [X] Compare both fetched refs with the post-meeting ending, check-out and repository decisions. Record scaffolded fields separately from working operations.
- [ ] Build the model branch and record the result. The earlier build of `main` does not cover these files.
- [ ] After EF integration, apply the migration to a disposable database and check keys, relationships and the agreed deletion behaviour.
- [ ] Verify invitation, membership, message and attendance operations when their implementations exist.
- [ ] @Bhavan's independent review, testing and debugging, without AI.

No runtime or database checks were run for this branch while preparing the spec. The [Figma spec](01-full-project-figma-tammzz.md#decisions-needed-before-the-affected-journey) holds the open product decisions.

## References

- [Phase 02](../../docs/planning/phase-02.md) and [full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md).
- [Database migrations](02-database-migrations-bhavan.md) and [booking service](03-booking-service-bhavan.md).
