# Phase 02 — Subapp 1 · full app

Status: **In progress.** The basic app is complete. Full-app design and backend implementation are underway.

## Delivery and ownership

Deliver the full MVC app with Razor views, persisted features and final verification. [Phase 01](phase-01.md) supplied the basic app reviewed by the TAs.

[Phase 03](phase-03.md) uses React and a separate .NET API for the same features, behaviour and design. Older records call the basic app V1 and the full MVC app V2.

The allocation follows the [meeting notes](../meetings/2026-10-22.md) and later team decisions.

The course brief requires three domain entities with CRUD (Identity excluded), a many-to-many relationship, a complex server-side rule, conditional rendering, multi-parameter filtering, async repositories/DAL, validation, authentication/authorisation and logging. MVC uses view models and at least 12 backend unit tests: six positive and six negative. Subapp 2 uses DTOs and a client API service layer. The report follows the supplied template and covers both apps.

## Task allocation

Each row is a project area. Task IDs link to the Work items in each spec. The [spec overview](../../specs/phase-02/README.md) shows progress and dependencies; specs hold branches, commits and check results. Work without a spec stays labelled (spec needed).

### @Tammzz

| Area | Responsibility | Spec tasks |
| --- | --- | --- |
| Design foundations and workspace | Reusable components, tokens and Figma organisation | [S01T01](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t01), [S01T05](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t05) |
| Authentication wireframes | Responsive registration and sign-in journeys | [S01T02](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t02) |
| Profile wireframes | Profile viewing/editing and password changes | [S01T03](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t03) |
| Guest-booking wireframes | Basic-app room browsing with sign-in after selecting a room | [S01T04](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t04) |
| Booking and joining wireframes | Booking creation/confirmation, public activities, My bookings and invitations | [S01T06](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t06), [S01T07](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t07), [S01T08](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t08) |
| Chat and attendance wireframes | Messaging, check-in/out and session ending | [S01T09](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t09), [S01T10](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t10) |
| Account deletion wireframes | Deletion journey and its effects on shared records | [S01T11](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t11) |
| Flows and design handoff | Sitemap, user flows, device walkthroughs and MVC handoff | [S01T12](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t12), [S01T14](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t14) |
| Data diagrams | Full-app ERD; backend owners supply model details | [S01T13](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t13) |
| Student creation for registration | Create Student records and validate profile fields for registration | [S06T02](../../specs/phase-02/06-student-profile-backend-tara.md#s06t02) |
| Account operations and security | Registration, sign-in, password changes, sessions and demo account/profile seeding | [S05T01](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t01), [S05T02](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t02), [S05T03](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t03), [S05T04](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t04) |
| Authentication MVC and integration | Forms/controllers, signed-in identity, permission results and auth verification | [S05T05](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t05), [S05T06](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t06), [S05T07](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t07) |
| Activity discovery and invitation MVC | Search/previews, joining and invitation-response views/controllers | [S07T05](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05) |
| Feature MVC | Remaining feature views/controllers, forms and backend integration | (spec needed) |

### @Bhavan

| Area | Responsibility | Spec tasks |
| --- | --- | --- |
| Database migrations | EF tooling, initial schema, startup migrations and seeding | [S02T01](../../specs/phase-02/02-database-migrations-bhavan.md#s02t01), [S02T02](../../specs/phase-02/02-database-migrations-bhavan.md#s02t02), [S02T03](../../specs/phase-02/02-database-migrations-bhavan.md#s02t03) |
| Booking service | Create/Update rules, controller integration and transactions | [S03T01](../../specs/phase-02/03-booking-service-bhavan.md#s03t01), [S03T02](../../specs/phase-02/03-booking-service-bhavan.md#s03t02), [S03T03](../../specs/phase-02/03-booking-service-bhavan.md#s03t03) |
| Domain models and database links | Message/participation models, keys, deletion relationships, migration and sample booking owners | [S04T01](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t01), [S04T02](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t02), [S04T03](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t03) |
| Participant data access | Participant repository and coordinated booking/participant transactions | [S07T02](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t02) |
| Activity discovery and joining | Activity fields, search/filtering, previews, joining, invitations, capacity and conflicts | [S07T01](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t01), [S07T03](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t03), [S07T04](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t04) |
| Chat operations | Message persistence, member/author permissions and read-only history | (spec needed) |

### @Tara

| Area | Responsibility | Spec tasks |
| --- | --- | --- |
| Student/Identity storage | Contributed the Student model, account link and storage migration | [S06T01](../../specs/phase-02/06-student-profile-backend-tara.md#s06t01) |
| Attendance and session ending | Check-in/out, two-member deadline, automatic release and organiser ending | (spec needed) |
| Backend unit tests | At least 12 tests: six positive and six negative | (spec needed) |

### Shared work - @Bhavan / @Tammzz

| Area | Responsibility | Spec tasks |
| --- | --- | --- |
| Profile reads/updates and deletion | Load/edit own profiles and delete profiles while keeping shared history. Individual owners still needed | [S06T03](../../specs/phase-02/06-student-profile-backend-tara.md#s06t03), [S06T04](../../specs/phase-02/06-student-profile-backend-tara.md#s06t04) |
| Activity feature verification | Search, joining and invitation journeys, including failure cases | [S07T06](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t06) |

### Still to allocate

| Area | Responsibility | Spec tasks |
| --- | --- | --- |
| Report and delivery coordination | Assessed report and final evidence for both subapps | (spec needed) |

## Access boundary and MVP limitation

Guests browse rooms and availability without activity/student details. Activity discovery requires sign-in, and booking actions require permission. Preserve selected room/date/time through auth without reserving a booking.

The MVP has no email confirmation or email-based recovery and cannot verify student eligibility. Record this limitation in the assessed report. Auth remains planned. See [spec 05](../../specs/phase-02/05-authentication-authorisation-tammzz.md#requirements-and-contracts) for destinations, session limits and recovery rules.

## Agreed full-app scope

- Student registration and sign-in; own profile viewing/editing and account/profile deletion. No admin role or room-management interface; rooms remain campus data.
- Room discovery and booking creation, review, confirmation, editing and deletion; public/private bookings and invitations.
- Public booking search with course/programme and location filters, a limited preview, joining/leaving and a detailed member overview.
- Member chat before and during a booking. Authors can edit/delete their own messages until the booking ends; afterwards the conversation is read-only.
- Early check-in subject to availability, check-out after check-in, two-member check-in within 15 minutes of the scheduled start, automatic release and organiser-only manual ending. Check-out by the second-last attendee ends the session automatically. Ending fills missing check-out times for attendees. Timing edge cases still need agreement.
- Confirmation dialogs where actions have consequences; these are part of the frontend owner's design work.

Branding and dark mode are deferred while the wireframes and behaviour are settled. Waitlists, notifications, public student profiles, contact sharing, statistics and Book again remain deferred product ideas. Keep DM Sans and existing wireframe tokens. Legacy screens do not add requirements.

## Remaining feature decisions

Student/account rules and deletion relationships live in specs 04–06. The feature details below still need to be covered by the relevant specs.

The [decision register](../reviews/README.md#phase-02-decisions) links proposals and unanswered questions. [D02, D03 and D13](../reviews/invitations-joining-review.md) define invitation and joining rules. [Spec 07](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md) covers their planned implementation. Questions marked Needs proposal get a review once there is a proposal for the team.

| Area                       | Direction and remaining decisions                                                                                                                                                                                                                                                                                                                                                                                                                        |
| -------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Attendance | Joining records membership. Check-in/out record arrival/departure. [D06](../reviews/README.md#p02-d06): early arrival/extra occupancy, late arrivals, re-entry and whether two recorded arrivals or two members present together satisfy the rule. Deadline: scheduled start plus 15 minutes. |
| Early ending and release | Only the organiser can end manually. End automatically when a check-out leaves one attendee. Fill missing attendee check-outs in the same transaction. Keep history. When a booking ends early, use its actual end for availability, timelines, lists and chat. [D07](../reviews/README.md#p02-d07): fields, reasons, initial-window behaviour and displayed check-out times. |
| Server enforcement | Use signed-in identity and server UTC. Release overdue bookings without an open page, including delayed/restarted processing ([D07](../reviews/README.md#p02-d07)). A background worker is only an option. Coordinate concurrent joins, check-ins and endings to keep state consistent. |

The backend must reject chat writes after any session ending. Only the organiser may manually end a session, correcting the broader wording in the original meeting notes.

Migrations and the Create/Update service are merged. Message/participant drafts remain unmerged. The Student storage contribution includes a nullable organiser link. Owner mapping, joining, attendance, ending and the participant repository remain unfinished. See [spec 04's comparison](../../specs/phase-02/04-message-and-participants-bhavan.md#comparison-with-post-meeting-decisions).

## Delivery sequence

The [spec overview](../../specs/phase-02/README.md) links tasks and dependencies. Registration/sign-in, profile and guest booking (S01T04) are adopted, with separate mobile, tablet and desktop prototype pages. Other journeys continue under spec 01. New views follow their design work. Design and backend work can progress in parallel.

The gates below cover the complete MVC delivery. Phase 03 has its own plan for React/API implementation.

## Design gate

- [ ] Every agreed journey and required recovery state is approved at all three widths.
- [ ] Masters, variables and styles are reused; changed components have library documentation.
- [ ] Contrast is measured, layout/prototype checks are recorded, and accessibility behaviour is specified.
- [ ] Attendance, invitation, filtering and deletion contracts are settled with their owners.
- [ ] Proposed sample data is reconciled with the agreed seed before adoption.
- [ ] The full-app ERD agrees with the account, Student, participation, Booking and Message contracts. Authorship and read permissions are distinguished.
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
- [ ] Joining, attendance and ending checks cover repeated requests, simultaneous writes, check-out before check-in, automatic ending when one attendee remains, automatic check-out times, the check-in deadline, released availability and read-only chat after ending. Automatic release is checked without an open browser page.
- [ ] Responsive layouts, keyboard access, focus, screen-reader feedback, contrast and 200% zoom are checked in the running MVC app.
- [ ] The team reviews the full MVC app against the course brief, records open findings and completes the required report and delivery checks.

The Phase 01 gate covers the basic app only. Phase 03 needs its own plan, allocation and implementation approval.
