# Phase 02 spec overview

Six areas cover the full MVC app. Each spec owns its Work checkboxes, requirements and checks. The [phase allocation](../../docs/planning/phase-02.md#task-allocation) names contributors and links individual tasks. Reviews hold proposals and decision outcomes.

Colour-coded dots show a task's readiness:

🟢 Ready to start

🟠 Waiting for an unfinished prerequisite or an unsettled decision/proposal

🔴 Rejected or deferred

The checkboxes record when a task is completed.

Update dots when dependencies, decisions or task dispositions change.

**Task progress:** 53/58 completed

**Available tasks:** 5

Available tasks are unchecked tasks marked 🟢. Update both counts after completing a session or task, or after adding a spec or spec task.

| Spec                                                               | Status      | Current boundary                                                                                                                                                                                                                                                                                                                                                                                                   |
| ------------------------------------------------------------------ | ----------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| [01: Shared design](01-shared-design.md)                           | Implemented | All journeys adopted, ERD approved and MVC handoff written                                                                                                                                                                                                                                                                                                                                                         |
| [02: Data foundation](02-data-foundation.md)                       | Implemented | Migrations, model links, sample-owner mapping and the sample members, invitations and messages (S02T07, PR #34) merged                                                                                                                                                                                                                                                                                             |
| [03: Accounts and profiles](03-accounts-profiles.md)               | In progress | Account backend (S03T01–S03T07), profile deletion (S03T09) and the account and profile pages (S03T08, PR #33) merged. Booking page permissions (S03T10) and the S03T08 Figma fixes merged (PR #35)                                                                                                                                                                                                                 |
| [04: Booking management](04-booking-management.md)                 | In progress | Service, organiser-membership creation, My bookings/Dashboard data and full-app saves merged. Cancellation merged (PR #32). Booking pages merged (PR #36) and the organiser-busy check merged (PR #37). The organiser-busy result on the booking steps merged (PR #38). S04T08 pending                                                                                                                             |
| [05: Participation and attendance](05-participation-attendance.md) | In progress | Participant data access, Student lookup, invitations, attendance storage and data access, activity fields, search and previews, joining, check-in/out, handover, ending and release merged, with the ending fixes. Discovery, joining and invitation pages and the attendance and ending pages merged (PR #39). The student search (S05T12) merged (PR #40). The suggestion menu (S05T13) and verification pending |
| [06: Booking chat](06-booking-chat.md)                             | Implemented | Message validation, data access and chat operations merged. Chat pages merged (PR #38). Chat and historical access verified (S06T04). The team-wide review check remains                                                                                                                                                                                                                                           |

## Connections between specs

Work lists keep task-level prerequisites. These are the cross-area handovers; contracts can be developed in parallel before final integration.

| Handover                          | Connection                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| --------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Schema and accounts               | [S02T03](02-data-foundation.md#s02t03)'s migration startup precedes [S03T01](03-accounts-profiles.md#s03t01)'s Student/Identity foundation. Both are implemented                                                                                                                                                                                                                                                                                                    |
| Demo accounts and booking owners  | [S03T06](03-accounts-profiles.md#s03t06) seeds accounts/profiles before [S02T06](02-data-foundation.md#s02t06) maps existing sample owners/titles. Both steps run when rooms already exist                                                                                                                                                                                                                                                                          |
| Participation storage             | [S02T05](02-data-foundation.md#s02t05) supplies existing relationships. [S05T02](05-participation-attendance.md#s05t02) added CheckedOut/JoinedUtc and moved existing check-in times into BookingAttendance records. [S05T03](05-participation-attendance.md#s05t03) provides participant and attendance data access, saving their changes together                                                                                                                 |
| Identity and feature MVC          | Account operations [S03T04](03-accounts-profiles.md#s03t04)/[S03T05](03-accounts-profiles.md#s03t05) supply sign-in/sessions. [S03T10](03-accounts-profiles.md#s03t10) connects feature permissions; each feature enforces its own actions. The account pages ([S03T08](03-accounts-profiles.md#s03t08)) use [S02T06](02-data-foundation.md#s02t06)'s merged sample owners and [S04T06](04-booking-management.md#s04t06)'s per-student booking queries, both merged |
| Attendance and booking/chat state | [S05T06](05-participation-attendance.md#s05t06)/[S05T07](05-participation-attendance.md#s05t07) supply checkout, current organiser and ending to booking queries, re-entry, account deletion and chat                                                                                                                                                                                                                                                               |
| Designs and implementation        | Spec 01 supplies approved journeys. Feature MVC tasks can progress against backend contracts; final checks need both. Model contracts can feed the ERD before code is complete                                                                                                                                                                                                                                                                                      |

One author changes the EF model/snapshot at a time. Unresolved decisions stay under each spec's Open decisions; missing owners stay in the phase allocation. Backend unit-test and report/delivery work still need specs.

[D18: Backend implementation details](../../docs/reviews/backend-contracts-review.md#d18) is approved. Its storage, operation and transaction rules are recorded in specs 03–06.
