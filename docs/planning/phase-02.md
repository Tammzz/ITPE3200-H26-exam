# Phase 02 — Subapp 1 · full app

Status: **In progress.** Basic app complete. Full-app design and backend work started. Auth review V2 is ready for team review.

Planning documents use `docs/phase-02-planning`. Design, backend and auth implementation use their own task branches, recorded in the relevant specs.

## Delivery and ownership

Deliver the full MVC app with Razor views, persisted features and final verification. [Phase 01](phase-01.md) supplied the basic app reviewed by the TAs.

[Phase 03](phase-03.md) uses React and a separate .NET API for the same features, behaviour and design. Older records call the basic app V1 and the full MVC app V2.

The allocation follows the [meeting notes](../meetings/2026-10-22.md) and later decisions. @Tammzz owns design, views and controllers. @Tara builds the account/Student backend, with MVC integration by @Tammzz.

Figma work ends with approved designs and an MVC handoff. Backend/MVC work also needs agreed specs and checks.

The course brief requires three domain entities with CRUD (Identity excluded), a many-to-many relationship, a complex server-side rule, conditional rendering, multi-parameter filtering, async repositories/DAL, validation, authentication/authorisation and logging. MVC uses view models and at least 12 backend unit tests: six positive and six negative. Subapp 2 uses DTOs and a client API service layer. The report follows the supplied template and covers both apps.

## Task allocation

Each row is one task, with its boundary and evidence. Related tasks may share a spec or commit. Use written spec numbers only and label unwritten work (spec needed).

Record actual source branches and commits, retaining retired names as evidence. Add known SHAs with the task's normal documentation update.

### @Tammzz

| Task / spec                                                                                       | Boundary                                                                                                                                                                                          | State       | Source branch / commit        |
| ------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------- | ----------------------------- |
| [Spec 01 · Full-app Figma design](../../specs/phase-02/01-full-project-figma-tammzz.md) | Responsive journeys, states, masters, tokens and prototypes. ERD is separate. | In progress | Branch not created / No task commit |
| [Spec 01 · Full-app ERD](../../specs/phase-02/01-full-project-figma-tammzz.md#steps-and-evidence) | Entities, keys and relationships agreed with backend owners. Diagram only, not EF implementation. | Planned | Branch not created / No task commit |
| [Spec 05 · Authentication views and controllers](../../specs/phase-02/05-authentication-authorisation-tara-tammzz.md) | Registration, sign-in/out and password-change forms/controllers, input models, validation, redirects, booking continuation and signed-in identity. Includes accessibility and own checks. | Planned | Branch not created / No task commit |
| Feature MVC views and controllers (spec needed) | Other journey views/controllers, forms, routes, validation, mapping, feature calls and permission results. Excludes auth above. Includes accessibility and own checks. | Planned | Branch not created / No task commit |

### @Bhavan

| Task / spec                                                                                                                               | Boundary                                                                                                                                                      | State                             | Source branch / commit                                                                                                                              |
| ----------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------- |
| [Spec 02 · Database migrations](../../specs/phase-02/02-database-migrations-bhavan.md) | Replace EnsureCreated with migrations, initial schema, EF tool setup and startup seeding. | Implemented, merged. Checks open. | `switch-to-migrations` (retired) / [01015cd](https://github.com/Tammzz/ITPE3200-H26-exam/commit/01015cd6c6604d21b93a0f74bc6c27e121a8c5b7) |
| [Spec 03 · Booking-service extraction](../../specs/phase-02/03-booking-service-bhavan.md) | Extract Create/Update time-range, existence and clash checks, with transactions. Wire existing controller saves. | Implemented, merged. Checks open. | `backend-booking-service-layer` (retired) / [bc212e1](https://github.com/Tammzz/ITPE3200-H26-exam/commit/bc212e1c5ecc581560ee5ddfd41888324f63ed62) |
| [Spec 04 · Message model and EF integration](../../specs/phase-02/04-message-and-participants-bhavan.md#what-is-on-the-branch) | Message fields, sender/Booking links, validation and migration. Student integration pending. Chat operations are separate. | In progress. Draft only. | `participants-students-message` / [27cfdc1](https://github.com/Tammzz/ITPE3200-H26-exam/commit/27cfdc1625a27ba22ba036eaf222837fcf1991e2) |
| [Spec 04 · BookingParticipant model and EF integration](../../specs/phase-02/04-message-and-participants-bhavan.md#what-is-on-the-branch) | Membership/status, attendance fields, composite key, navigations and migration. Repository and attendance operations are separate. | In progress. Draft only. | `participants-students-message` / [27cfdc1](https://github.com/Tammzz/ITPE3200-H26-exam/commit/27cfdc1625a27ba22ba036eaf222837fcf1991e2) |
| Participant repository (spec needed) | Separate participant data access and coordinated Booking/participant transactions. Attendance rules belong to Tara. | Planned | Branch not created / No task commit |
| Booking discovery and joining backend (spec needed) | Public discovery, course/programme/location filters, previews, membership/invitations, capacity and duplicate/concurrent-join checks. | Planned | Branch not created / No task commit |
| Chat backend operations (spec needed) | Message reads/writes, membership/authorship checks, own-message edits/deletes and read-only ending. Reuses Message. | Planned | Branch not created / No task commit |

### @Tara

| Task / spec                                                       | Boundary                                                                                                                                                           | State   | Source branch / commit        |
| ----------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------- | ----------------------------- |
| Student profile backend (spec needed) | Student model, account link, profile persistence and deletion relationships. Identity infrastructure is below. | Planned | Branch not created / No task commit |
| [Spec 05 · Account and authentication foundation](../../specs/phase-02/05-authentication-authorisation-tara-tammzz.md) | Identity storage/configuration, migrations, account operations and session controls. Agree Student integration, registration results and startup with Tammzz. | Planned | Branch not created / No task commit |
| Check-in and attendance-deadline release (spec needed) | Membership/time checks, early occupancy, two-member deadline and server-side release, including delayed/restarted processing. | Planned | Branch not created / No task commit |
| Check-out and session ending (spec needed) | Check-out after check-in, organiser-only ending, automatic ending at one attendee, filled check-out times and effective availability. | Planned | Branch not created / No task commit |
| Backend unit-test suite (spec needed) | At least 12 backend unit tests: six positive, six negative. Separate from individual implementation checks. | Planned | Branch not created / No task commit |

### Work still to allocate

| Task                                              | Boundary                                                                                              | State          | Branch / commit               |
| ------------------------------------------------- | ----------------------------------------------------------------------------------------------------- | -------------- | ----------------------------- |
| Report and final-delivery coordination (spec needed) | Assessed report and final evidence for both subapps. Detailed allocation still needed. | Owner to agree | Branch not created / No task commit |

`27cfdc1` contains two model drafts. It does not implement the participant repository or chat operations.

### Authentication collaboration

- **@Tara:** IdentityUser/cookie setup, persistence, account operations and the required unique Student link. Identity handles credentials.
- **@Tammzz:** Razor forms/controllers, input validation, result messages and redirects. Resolve the acting Student from the signed-in account.
- **Feature owners:** enforce membership, organiser and author permissions in joining, attendance and chat operations. @Tammzz handles their results in MVC. Hidden buttons do not enforce permissions.
- **Together:** agree operation inputs/results and deletion links, then plan DI registration and middleware order before editing `Program.cs`. Follow the settled fields, security policies and destinations in spec 05.

Use [spec 05](../../specs/phase-02/05-authentication-authorisation-tara-tammzz.md) for implementation and the [auth review](../reviews/authentication-review.md) for team feedback, five demo profiles and the booking-ownership worksheet. Assign the nine student bookings after Figma, before implementing ownership. Registration depends on the Student model/account link, whose backend task still needs a spec. Approve the auth journey before building its views.

### Access boundary and MVP limitation

Guests browse rooms and availability without activity/student details. Signed-in students discover public bookings. Private bookings stay out of discovery. The server checks permissions for booking actions and member access.

Keep room/date/time selections through sign-in or registration and return to the form. Save only at confirmation, after rechecking availability.

Login/registration opens Dashboard unless continuing a booking. Logout opens Book a room. Login lasts at most eight hours, with no inactivity timeout. A landing page and expiry dialog remain optional.

The MVP has no email confirmation or email-based recovery and cannot verify student eligibility. Record this limitation in the product brief and assessed report. Auth is not implemented yet.

## Agreed full-app scope

- Student registration and sign-in; own profile viewing/editing and account/profile deletion. No admin role or room-management interface; rooms remain campus data.
- Room discovery and booking creation, review, confirmation, editing and deletion; public/private bookings and invitations.
- Public booking search with course/programme and location filters, a limited preview, joining/leaving and a detailed member overview.
- Member chat before and during a booking. Authors can edit/delete their own messages until the booking ends; afterwards the conversation is read-only.
- Early check-in subject to availability, check-out after check-in, two-member check-in within 15 minutes of the scheduled start, automatic release and organiser-only manual ending. Check-out by the second-last attendee ends the session automatically. Ending fills missing check-out times for attendees. Timing edge cases still need agreement.
- Confirmation dialogs where actions have consequences; these are part of the frontend owner's design work.

Branding and dark mode are deferred while the wireframes and behaviour are settled. Waitlists, notifications, public student profiles, contact sharing, statistics and Book again remain deferred product ideas. Keep DM Sans and existing wireframe tokens. Legacy screens do not add requirements.

## Model and feature contracts

Resolve the open details below in task specs before coding or approving the ERD/screens.

| Area                       | Direction and remaining decisions                                                                                                                                                                                                                                                                                                                                                                                                                        |
| -------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Student and account | IdentityUser owns credentials/email. Student has StudentId, a required unique UserId, name, programme and optional graduation year. Follow spec 05 for fields/options, read-only email and transactional registration. Assign seed owners after Figma, before ownership implementation. |
| Participation and messages | Student–Booking is many-to-many through participation. Each Message belongs to one Booking and author. Read access needs no second junction table. Use a separate participant repository coordinated by the service. Agree keys, nullable authors and deletion links. Read scheduled times from Booking. |
| Account deletion | Check out and resolve future/ongoing organised bookings first. Delete account/profile, invalidate sessions and retain shared booking/chat/attendance history as “Deleted user”. Agree retained foreign keys and future membership/invitation effects. |
| Joining | Discover public bookings, show a permitted preview, then save membership before full access. Course/programme describes the activity. Agree input/filter rules, capacity, duplicate requests, schedule conflicts and invitation transitions. Keep booking discovery distinct from room availability queries. |
| Attendance | Joining records membership. Check-in/out record arrival/departure. Agree early arrival/extra occupancy, late arrivals, re-entry and whether two recorded arrivals or two members present together satisfy the rule. Deadline: scheduled start plus 15 minutes. |
| Early ending and release | Only the organiser can end manually. End automatically when a check-out leaves one attendee. Fill missing attendee check-outs in the same transaction. Preserve history and use the effective interval for availability, timelines, lists and chat. Agree fields, reasons and initial-window behaviour. |
| Server enforcement | Use signed-in identity and server UTC. Release overdue bookings without an open page, including delayed/restarted processing. A background worker is only an option. Coordinate concurrent joins, check-ins and endings to keep state consistent. |

The backend must reject chat writes after any session ending. Only the organiser may manually end a session, correcting the broader wording in the original meeting notes.

Migrations and the Create/Update service are merged. Message/participant drafts remain unmerged. Joining, attendance, ending, organiser Student links and the participant repository are not implemented. See [spec 04's comparison](../../specs/phase-02/04-message-and-participants-bhavan.md#comparison-with-post-meeting-decisions).

## Current tasks and delivery sequence

Design decisions and evidence live in [spec 01](../../specs/phase-02/01-full-project-figma-tammzz.md).

The initial audit and access/profile exploration are recorded. Layouts and prototype destinations were inspected; owner review and adoption are pending.

1. Settle the auth contracts, prepare Tara's Student task, approve the access journey, then build and verify the Student/account foundation and auth MVC work on dedicated branches. This can precede the remaining full-app design. Write joining/chat, attendance and testing specs with their owners.
2. Design and approve each journey using the shared library: access/profile, booking, joining, management/invitations, chat, attendance and account deletion. Check linked instances at 390, 768 and 1440px.
3. Complete the sitemap, flows and MVC handoff. Design approval comes before implementing each new journey's views.
4. Implement the agreed entities, migrations, services and repository contracts in focused backend tasks. Existing contributions stay subject to their recorded checks.
5. Build the MVC views and controller integration against approved contracts. Add the required validation, authentication/authorisation and feedback states.
6. Run the required backend tests and integrated runtime checks. Resolve findings and complete the report and final-delivery checks.

Design and backend work may overlap once behaviour and checks are agreed. Subapp 2 migration and API service-layer work belong to Phase 03.

## Design gate

- [ ] Every agreed journey and required recovery state is approved at all three widths.
- [ ] Masters, variables and styles are reused; changed components have library documentation.
- [ ] Contrast is measured, layout/prototype checks are recorded, and accessibility behaviour is specified.
- [ ] Attendance, invitation, filtering and deletion contracts are settled with their owners.
- [ ] Proposed sample data is reconciled with the agreed seed before adoption.
- [ ] The full-app ERD agrees with the account, Student, participation, Booking and Message contracts. Authorship and read permissions are distinguished.
- [ ] Design-to-code differences and remaining work are explicit in the handoff.
- [ ] @Tammzz has completed independent review; AI must not tick this item.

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
- [ ] Owners complete their independent review, testing and debugging. AI must not mark these checks passed.
- [ ] The team reviews the full MVC app against the course brief, records open findings and completes the required report and delivery checks.

The Phase 01 gate covers the basic app only. Phase 03 needs its own plan, allocation and implementation approval.
