# Full project checklist

Work carried over from Phase 01 — Subapp 1 · basic app, plus open decisions and deferred ideas. Phase 01 was the early MVC progress delivery for TA feedback.

[Phase 02](phase-02.md) covers the full MVC app and task ownership. [Phase 03](phase-03.md) delivers the same product through React/.NET API.

Tick items after implementation and required checks. Deferred ideas need approval before becoming requirements.

Use the [documentation guide](../README.md) for phase boundaries and link picked-up work to its spec.

## Course topics carried over from the basic app

- [ ] **Authentication and authorisation.** @Tammzz owns auth views/controllers under spec 05, separately from general feature MVC work, which still needs a spec. Use Identity with cookies. Replace the demo student in `Helpers/DemoStudent.cs` and the ownership check in `BookingsController.FindOwnBooking` with signed-in identity and resource permissions. Feature owners enforce permissions in their backend operations. Source: [auth spec](../../specs/phase-02/05-authentication-authorisation-tara-tammzz.md).
- [ ] **Student and account backend.** @Tara owns the model, relationships, persistence configuration and migrations. Bookings then relate to a student/account rather than a display name. Agree the account-operation contract with @Tammzz before integration. Source: [Phase 02 authentication collaboration](phase-02.md#authentication-collaboration).
- [ ] Implement the [auth baseline](../reviews/authentication-review.md). Choose the password list, settle account-operation/deletion links and assign the nine student seed bookings after Figma, before ownership implementation. The fields, destinations, request limits and deletion policy are agreed. Runtime checks and owner review remain pending.
- [ ] **Client-side validation** on the booking forms. Owner: @Tammzz. The script files are already in `wwwroot/lib`. Two things to solve when it is added: the back buttons on Add booking details sit outside the form, so the validator would block them on an empty title; and the field template's message id is the same id the validator creates. Source: [spec 04](../../specs/phase-01/04-qa-reliability-tara.md), [phase 01, Delivery requirements](phase-01.md#delivery-requirements).
- [ ] **Tests.** @Tara owns at least 12 backend unit tests: six positive, six negative. Task specs define integration checks. `BookingTimeValidator`, `RoomSearchBuilder` and `ReturnAddress` accept "now" for testing. Controller tests need `Url`, `TempData` and clock setup. Tests were outside Phase 01 only.

## Product features carried forward from the basic app

- [ ] Joining, invitations, attendance and chat: see the [design spec](../../specs/phase-02/01-full-project-figma-tammzz.md). [Model drafts](../../specs/phase-02/04-message-and-participants-bhavan.md) await Student integration. The features are not implemented. Notifications remain deferred.
- [ ] Attendance/ending backend: @Tara implements check-out after check-in, automatic ending when the second-last attendee checks out, and automatic check-out times at session end. Coordinate these writes with the separate participant repository and booking persistence. Define the initial check-in-window edge cases first. The existing draft fields do not implement these rules.
- Deferred: management features are excluded from the agreed student-only design. Rooms remain campus data.
- [ ] Shared full-app Figma design: started. Structural audit recorded in the [Phase 02 spec](../../specs/phase-02/01-full-project-figma-tammzz.md). Screen redesign and approval remain outstanding.
- [ ] Full-app ERD: @Tammzz updates the diagrams after agreeing account, Student, participation, Booking and Message relationships with the backend owners.
- [ ] Own profile and account/profile deletion: in design scope. Check-out first and retained “Deleted user” history are agreed. Retained database links, future membership/invitation effects and Student CRUD coverage need backend confirmation.
- [ ] Guest room browsing and signed-in activity discovery: enforce the [agreed access boundary](../../specs/phase-02/05-authentication-authorisation-tara-tammzz.md#agreed-behaviour). Preserve room/date/time selections through authentication without reserving a booking, then recheck availability at confirmation.
- Deferred: waitlists, public profiles, contact sharing, statistics and Book again.
- Proposals only: a guest landing page and login-expiry dialog. Login lasts eight hours without an inactivity timeout. Login/registration opens Dashboard unless continuing a booking; logout opens Book a room.

## Design

- [ ] **Branding pass:** final colours and type. The basic app uses grayscale wireframe colours, currently reused in the full-app design. Branding remains deferred while behaviour is settled. Source: [DESIGN.md](../design/DESIGN.md).
- [ ] **Dark mode.** Explore after light-mode branding. Needs dark colour tokens, measured text/control/status/focus contrast, dark floor plans in `wwwroot/maps`, and a toggle with agreed placement and saved preference. Owner: @Tammzz.

## Checks that were not run

- [ ] Real Safari on a Mac and an iPhone: keyboard focus, form submission, the dialog, sticky room headers, the selection bar, input zoom. Source: [spec 03, Error hand-off](../../specs/phase-01/03-views-and-forms-tammzz.md#error-hand-off-tara).
- [ ] **Page left open across a time boundary:** a booking's start, midnight, the end of the week, a clock change or a draft's expiry. Source: [spec 03, Checks](../../specs/phase-01/03-views-and-forms-tammzz.md#checks).
- [ ] **Simultaneous saves or deletes:** two for the same slot at the same moment. Source: [spec 02, Checks](../../specs/phase-01/02-backend-bhavan-tammzz.md#checks-tammzz) and [spec 03, Checks](../../specs/phase-01/03-views-and-forms-tammzz.md#checks).

## Open questions and known limits

- **MVP identity limitation:** no real email delivery, email confirmation or email-based password recovery. Registration does not verify email ownership or university-student status. This scope decision is agreed, not an implementation result.
- [ ] Include the identity limitation in the assessed report and verify that the implemented account journey matches the [auth spec](../../specs/phase-02/05-authentication-authorisation-tara-tammzz.md).

- [ ] Should the My bookings search also match the description? It matches the title and the room name. Source: [spec 02, Open questions](../../specs/phase-01/02-backend-bhavan-tammzz.md#open-questions-for-the-team).
- [ ] Search ignores case for A to Z only, so `Øving` does not match `øving` (SQLite `LIKE`). Source: spec 02.
- [ ] The Something went wrong page says "nothing was saved". @Tara checked the case of a failure after a save; the wording decision is with @Tammzz. Source: [spec 04](../../specs/phase-01/04-qa-reliability-tara.md).

## Implementation follow-ups

- [ ] **Repository error handling.** Repositories already log and rethrow unexpected failures; BookingService returns expected outcomes. Review duplicate logs/missing context while preserving the central exception handler. Source: [spec 02, Goal and boundary](../../specs/phase-01/02-backend-bhavan-tammzz.md#goal-and-boundary). Owner: @Bhavan.
- [x] **Database changes.** Replaced `EnsureCreated` with EF Core migrations, applied at startup. Implementation is merged; runtime checks and owner review are listed in [Phase 02 spec 02](../../specs/phase-02/02-database-migrations-bhavan.md).
- [ ] **Booking service verification.** The service now handles existence, time-range and overlap checks for Create/Update. Implementation is merged; booking journeys, failure paths and simultaneous saves still need recorded checks in [Phase 02 spec 03](../../specs/phase-02/03-booking-service-bhavan.md). Owner: @Bhavan.
- [ ] **Unused client files.** Bootstrap is no longer used but its files are still in `wwwroot/lib`. jQuery is loaded on every page and is only needed by the validation scripts, which no page loads yet. Remove them or put them to use.
- [ ] **Log folder.** `Logs/` is created in the folder the app is started from, which is the project folder with the README's run command.
