# Phase 02 — Subapp 1 · full app

Status: **In progress.** The basic app is complete. Full-app design and backend implementation are underway.

## Delivery and ownership

Deliver the full MVC app with Razor views, persisted features and final verification. [Phase 01](phase-01.md) supplied the basic app reviewed by the TAs.

[Phase 03](phase-03.md) uses React and a separate .NET API for the same features, behaviour and design. Older records call the basic app V1 and the full MVC app V2.

The allocation follows the [meeting notes](../meetings/2026-10-22.md) and later team decisions.

The course brief requires three domain entities with CRUD (Identity excluded), a many-to-many relationship, a complex server-side rule, conditional rendering, multi-parameter filtering, async repositories/DAL, validation, authentication/authorisation and logging. MVC uses view models and at least 12 backend unit tests: six positive and six negative. Subapp 2 uses DTOs and a client API service layer. The report follows the supplied template and covers both apps.

## Task allocation

Each row is a project area. Task IDs link to the Work items in each spec. The [spec overview](../../specs/phase-02/README.md) shows area status and cross-spec handovers; specs hold branches, commits and check results. Work without a spec stays labelled (spec needed).

### @Tammzz

| Area                                  | Responsibility                                                                             | Spec tasks                                                                                                                                                                                                                                                 |
| ------------------------------------- | ------------------------------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Design foundations and workspace      | Reusable components, tokens and Figma organisation                                         | [S01T01](../../specs/phase-02/01-shared-design.md#s01t01), [S01T05](../../specs/phase-02/01-shared-design.md#s01t05)                                                                                                                                       |
| Authentication wireframes             | Responsive registration and sign-in journeys                                               | [S01T02](../../specs/phase-02/01-shared-design.md#s01t02)                                                                                                                                                                                                  |
| Profile wireframes                    | Profile viewing/editing and password changes                                               | [S01T03](../../specs/phase-02/01-shared-design.md#s01t03)                                                                                                                                                                                                  |
| Guest-booking wireframes              | Basic-app room browsing with sign-in after selecting a room                                | [S01T04](../../specs/phase-02/01-shared-design.md#s01t04)                                                                                                                                                                                                  |
| Booking and joining wireframes        | Booking creation/confirmation, public activities, My bookings and invitations              | [S01T06](../../specs/phase-02/01-shared-design.md#s01t06), [S01T07](../../specs/phase-02/01-shared-design.md#s01t07), [S01T08](../../specs/phase-02/01-shared-design.md#s01t08)                                                                            |
| Chat and attendance wireframes        | Messaging, check-in/out and session ending                                                 | [S01T09](../../specs/phase-02/01-shared-design.md#s01t09), [S01T10](../../specs/phase-02/01-shared-design.md#s01t10)                                                                                                                                       |
| Account deletion wireframes           | Deletion journey and its effects on shared records                                         | [S01T11](../../specs/phase-02/01-shared-design.md#s01t11)                                                                                                                                                                                                  |
| Flows and design handoff              | Sitemap, user flows, device walkthroughs and MVC handoff                                   | [S01T12](../../specs/phase-02/01-shared-design.md#s01t12), [S01T14](../../specs/phase-02/01-shared-design.md#s01t14)                                                                                                                                       |
| Data diagrams                         | Full-app ERD; backend owners supply model details                                          | [S01T13](../../specs/phase-02/01-shared-design.md#s01t13)                                                                                                                                                                                                  |
| Student creation for registration     | Create Student records and validate profile fields for registration                        | [S03T03](../../specs/phase-02/03-accounts-profiles.md#s03t03)                                                                                                                                                                                              |
| Account operations and security       | Registration, sign-in, password changes, sessions and demo account/profile seeding         | [S03T02](../../specs/phase-02/03-accounts-profiles.md#s03t02), [S03T04](../../specs/phase-02/03-accounts-profiles.md#s03t04), [S03T05](../../specs/phase-02/03-accounts-profiles.md#s03t05), [S03T06](../../specs/phase-02/03-accounts-profiles.md#s03t06) |
| Profile reads and updates             | Load and edit own profiles with the shared profile validation                              | [S03T07](../../specs/phase-02/03-accounts-profiles.md#s03t07)                                                                                                                                                                                              |
| Account/profile MVC and integration   | Forms/controllers, signed-in identity, permission results and account/profile verification | [S03T08](../../specs/phase-02/03-accounts-profiles.md#s03t08), [S03T10](../../specs/phase-02/03-accounts-profiles.md#s03t10), [S03T11](../../specs/phase-02/03-accounts-profiles.md#s03t11)                                                                |
| Activity discovery and invitation MVC | Search/previews, joining and invitation-response views/controllers                         | [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)                                                                                                                                                                                       |
| Attendance and ending MVC             | Check-in/out, handover and ending views/controllers                                        | [S05T09](../../specs/phase-02/05-participation-attendance.md#s05t09), [S05T11](../../specs/phase-02/05-participation-attendance.md#s05t11)                                                                                                                 |
| Booking management MVC                | Creation/editing, My bookings, Dashboard and cancellation                                  | [S04T07](../../specs/phase-02/04-booking-management.md#s04t07), [S04T08](../../specs/phase-02/04-booking-management.md#s04t08)                                                                                                                             |
| Chat MVC                              | Message forms, history and member/read-only states                                         | [S06T03](../../specs/phase-02/06-booking-chat.md#s06t03), [S06T04](../../specs/phase-02/06-booking-chat.md#s06t04)                                                                                                                                         |

### @Bhavan

| Area                                   | Responsibility                                                                                                 | Spec tasks                                                                                                                                                                                                                                                     |
| -------------------------------------- | -------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Database migrations                    | EF tooling, initial schema, startup migrations and seeding                                                     | [S02T01](../../specs/phase-02/02-data-foundation.md#s02t01), [S02T02](../../specs/phase-02/02-data-foundation.md#s02t02), [S02T03](../../specs/phase-02/02-data-foundation.md#s02t03)                                                                          |
| Booking service                        | Create/Update rules, controller integration, transactions and the organiser's participant row (part of S04T04) | [S04T01](../../specs/phase-02/04-booking-management.md#s04t01), [S04T02](../../specs/phase-02/04-booking-management.md#s04t02), [S04T03](../../specs/phase-02/04-booking-management.md#s04t03), [S04T04](../../specs/phase-02/04-booking-management.md#s04t04) |
| Booking lists                          | My bookings and Dashboard data for the signed-in student                                                       | [S04T06](../../specs/phase-02/04-booking-management.md#s04t06)                                                                                                                                                                                                 |
| Domain models and database links       | Message/participation models, keys, deletion relationships, migration and sample booking owners                | [S02T04](../../specs/phase-02/02-data-foundation.md#s02t04), [S02T05](../../specs/phase-02/02-data-foundation.md#s02t05), [S02T06](../../specs/phase-02/02-data-foundation.md#s02t06)                                                                          |
| Participant and attendance data access | Repository methods for participants and attendance visits, with transactions that save their changes together  | [S05T03](../../specs/phase-02/05-participation-attendance.md#s05t03)                                                                                                                                                                                           |
| Activity discovery and joining         | Activity fields, search/filtering, previews, joining, invitations, capacity and conflicts                      | [S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01), [S05T04](../../specs/phase-02/05-participation-attendance.md#s05t04), [S05T05](../../specs/phase-02/05-participation-attendance.md#s05t05)                                               |
| Chat operations                        | Message persistence, validation, permissions and read-only history                                             | [S06T01](../../specs/phase-02/06-booking-chat.md#s06t01), [S06T02](../../specs/phase-02/06-booking-chat.md#s06t02), [S06T04](../../specs/phase-02/06-booking-chat.md#s06t04)                                                                                   |

### @Tara

| Area                          | Responsibility                                                                                            | Spec tasks                                                                                                                                                                                                                                                                             |
| ----------------------------- | --------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Student/Identity storage      | Contributed the Student model, account link and storage migration                                         | [S03T01](../../specs/phase-02/03-accounts-profiles.md#s03t01)                                                                                                                                                                                                                          |
| Attendance and session ending | Attendance and membership models/migration, check-in/out, organiser handover, deadline and ending/release | [S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02), [S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06), [S05T07](../../specs/phase-02/05-participation-attendance.md#s05t07), [S05T11](../../specs/phase-02/05-participation-attendance.md#s05t11) |
| Backend unit tests            | At least 12 tests: six positive and six negative                                                          | (spec needed)                                                                                                                                                                                                                                                                          |

### Shared work - @Bhavan / @Tammzz

| Area                          | Responsibility                                                                             | Spec tasks                                                           |
| ----------------------------- | ------------------------------------------------------------------------------------------ | -------------------------------------------------------------------- |
| Profile deletion              | Delete profiles while keeping shared history. The individual backend owner is still needed | [S03T09](../../specs/phase-02/03-accounts-profiles.md#s03t09)        |
| Activity feature verification | Search, joining and invitation journeys, including failure cases                           | [S05T10](../../specs/phase-02/05-participation-attendance.md#s05t10) |

### Still to allocate

| Area                             | Responsibility                                                                                                                                     | Spec tasks                                                                                                                                                                                                                                                     |
| -------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Booking-management backend       | Remaining full-app saves and cancellation. Backend owner unassigned; @Bhavan supplied organiser-membership creation                                | [S04T04](../../specs/phase-02/04-booking-management.md#s04t04), [S04T05](../../specs/phase-02/04-booking-management.md#s04t05), [S04T08](../../specs/phase-02/04-booking-management.md#s04t08)                                                                 |
| Report and delivery coordination | Assessed report and final evidence for both subapps                                                                                                | (spec needed)                                                                                                                                                                                                                                                  |

## Access boundary and MVP limitation

Guests browse rooms and availability without activity/student details. Activity discovery requires sign-in, and booking actions require permission. Preserve selected room/date/time through auth without reserving a booking.

The MVP has no email confirmation or email-based recovery and cannot verify student eligibility. Record this limitation in the assessed report. Account operations and sessions are in `main`; the MVC forms wait for signed-in booking data. See [spec 03](../../specs/phase-02/03-accounts-profiles.md#requirements-and-contracts) for destinations, session limits and recovery rules.

## Agreed full-app scope

- Student registration and sign-in; own profile viewing/editing and account/profile deletion. No admin role or room-management interface; rooms remain campus data.
- Room discovery and booking creation, review, confirmation, editing and cancellation; public/private bookings and invitations.
- Public booking search with course/programme and location filters, a limited preview, joining, check-out and a detailed member overview. Use Check out for both participants and organisers, with automatic organiser handover if the booking continues.
- Member chat before and during a booking. Authors can edit/delete their own messages until the booking ends; afterwards the conversation is read-only.
- Early check-in subject to availability, check-out after check-in, two-member check-in within 15 minutes of the scheduled start, automatic release and organiser-only manual ending. A check-out leaving fewer than two attendees ends the session immediately. Ending fills missing check-out times for attendees.
- Confirmation dialogs where actions have consequences; these are part of the frontend owner's design work.

Branding and dark mode are deferred while the wireframes and behaviour are settled. Waitlists, notifications, public student profiles, contact sharing, statistics and Book again remain deferred product ideas. Keep DM Sans and existing wireframe tokens. Legacy screens do not add requirements.

## Remaining feature decisions

The specs own current contracts. D01–D07, D09, D10, D12, D13 and D15–D17 are approved; the [decision register](../reviews/README.md#phase-02-decisions) links their outcomes/tasks. These choices remain unresolved:

| Decision                                                                          | Affected work                                                                                            | Response needed                                                    |
| --------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------ |
| [D08: Edits after joining](../reviews/README.md#p02-d08)                          | [Booking management](../../specs/phase-02/04-booking-management.md#open-decisions)                       | Backend owner and @Tammzz/@Bhavan                                  |
| [D11: Uncertain save feedback](../reviews/README.md#p02-d11)                      | Booking error/recovery copy, reused by other features                                                    | @Tammzz and backend owner                                          |
| [D14: Message validation](../reviews/README.md#p02-d14)                           | [Chat](../../specs/phase-02/06-booking-chat.md#open-decisions): blank content and maximum length         | @Bhavan/@Tammzz                                                    |
| [D18: Backend implementation details](../reviews/backend-contracts-review.md#d18) | Fields, operation results, queries, migrations and shared transactions behind the existing feature rules | @Bhavan, @Tara and @Tammzz; unassigned backend owners still needed |

The booking-management backend owner is still unassigned. Storage and the service foundation are merged; their evidence remains in specs 02–04. Feature operations are not completed by those foundations.

The feature rules and Spec 05's membership fields/join-order reset are defined. D18's remaining technical proposals still need review; it does not reopen the approved product decisions.
## Delivery sequence

The [spec overview](../../specs/phase-02/README.md) links tasks and dependencies. Registration/sign-in, profile and guest booking (S01T04) are adopted, with separate mobile, tablet and desktop prototype pages. S01T07 discovery/joining has a proposed exploration at all three widths, including tabbed booking details, separate Joined and Invitations groups and proportional floor plans linked to the room-highlight master. Separate filter pages are limited to mobile/tablet. Desktop search groups its controls in the left sidebar and shows results in two columns. Its sources and prototypes remain on Explorations. Other journeys continue under spec 01. New views follow their design work. Design and backend work can progress in parallel.

The gates below cover the complete MVC delivery. Phase 03 has its own plan for React/API implementation.

## Design gate

- [ ] Every agreed journey and required recovery state is approved at all three widths.
- [ ] Masters, variables and styles are reused; changed components have library documentation.
- [ ] Contrast is measured, layout/prototype checks are recorded, and accessibility behaviour is specified.
- [x] Attendance, invitation, filtering and deletion rules are defined in the specs, following the [decision register](../reviews/README.md#phase-02-decisions).
- [ ] Proposed sample data is reconciled with the agreed seed before adoption.
- [ ] The full-app ERD matches the account, Student, participation, attendance-visit, Booking and Message contracts. Authorship and read permissions are distinguished.
- [ ] Design-to-code differences and remaining work are explicit in the handoff.

## Final MVC delivery gate

- [ ] The agreed full-app journeys are implemented end to end with persisted data and required recovery states.
- [ ] The recorded course criteria are covered, including three domain entities with CRUD (Identity excluded), a many-to-many relationship and a complex server-side domain rule.
- [ ] Repositories/DAL use async database access. Validation, authentication/authorisation, error handling and logging are implemented and checked.
- [ ] At least 12 backend unit tests cover the required six positive and six negative cases.
- [ ] Integrated checks cover persistence, ownership/permissions, conflicts and the agreed attendance and deletion rules.
- [ ] Account/Student creation and sign-in/out work through the agreed MVC journeys. Protected operations reject unauthenticated users and users without permission.
- [ ] Guest room browsing exposes no activity or student details. Activity discovery requires sign-in. Both authentication paths preserve the selected room/date/time without reserving it, and confirmation rechecks availability.
- [ ] Product documentation and the assessed report state that the MVP verifies neither email ownership nor university-student status and has no email-based password recovery.
- [ ] Joining, attendance and ending checks cover repeated requests, simultaneous writes, check-out before check-in, automatic ending when fewer than two attendees remain, automatic check-out times, the check-in deadline, released availability and read-only chat after ending. Automatic release is checked without an open browser page.
- [ ] Responsive layouts, keyboard access, focus, screen-reader feedback, contrast and 200% zoom are checked in the running MVC app.
- [ ] The team reviews the full MVC app against the course brief, records open findings and completes the required report and delivery checks.

The Phase 01 gate covers the basic app only. Phase 03 needs its own plan, allocation and implementation approval.
