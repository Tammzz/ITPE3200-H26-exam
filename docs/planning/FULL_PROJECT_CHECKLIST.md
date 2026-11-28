# Full project checklist

Work carried over from Phase 01 — Subapp 1 · basic app, plus open decisions and deferred ideas. Phase 01 was the early MVC progress delivery for TA feedback.

[Phase 02](phase-02.md) covers the full MVC app and task ownership. [Phase 03](phase-03.md) delivers the same product through React/.NET API.

Tick items after implementation and required checks. Deferred ideas need approval before becoming requirements.

Use the [documentation guide](../README.md) for phase boundaries and link picked-up work to its spec.

## Course topics carried over from the basic app

- **Accounts and profiles:** [spec 03](../../specs/phase-02/03-accounts-profiles.md) tracks implementation. [D01](../reviews/authentication-review.md#d01) defines duplicate-email feedback.
- [ ] **Client-side validation** on the booking forms. Owner: @Tammzz. The script files are already in `wwwroot/lib`. Two things to solve when it is added: the back buttons on Add booking details sit outside the form, so the validator would block them on an empty title; and the field template's message id is the same id the validator creates. Source: [spec 04](../../specs/phase-01/04-qa-reliability-tara.md), [phase 01, Delivery requirements](phase-01.md#delivery-requirements).
- [ ] **Tests.** @Tara owns at least 12 backend unit tests: six positive, six negative. Task specs define integration checks. `BookingTimeValidator`, `RoomSearchBuilder` and `ReturnAddress` accept "now" for testing. Controller tests need `Url`, `TempData` and clock setup. Tests were outside Phase 01 only.

## Product features carried forward from the basic app

Implementation progress stays in the source specs:

- [Data foundation](../../specs/phase-02/02-data-foundation.md): clearing the copied sample names
- [Accounts and profiles](../../specs/phase-02/03-accounts-profiles.md): account operations, profile persistence/deletion and guest access
- [Booking management](../../specs/phase-02/04-booking-management.md): saves, My bookings/Dashboard pages and before-start cancellation
- [Participation and attendance](../../specs/phase-02/05-participation-attendance.md): discovery, invitations, joining/re-entry, check-out, handover and ending/release
- [Booking chat](../../specs/phase-02/06-booking-chat.md): message operations, validation and history access

Rejected: admin/room-management features are outside the [student-only scope](../product/PRODUCT.md#purpose-and-users). Rooms remain campus data.

Deferred: waitlists, notifications, public profiles, contact sharing, statistics and Book again. The expiry dialog remains in the [auth review](../reviews/authentication-review.md#deferred-ideas), to revisit after core journeys. The guest landing page from that review is now [Phase 03 spec 10](../../specs/phase-03/10-landing-page.md).
## Design

- Deferred: reservation limits seen in legacy Figma examples. Revisit only after the core booking and attendance rules are implemented. They are not current requirements
- [X] **Branding pass:** [Phase 03 spec 09](../../specs/phase-03/09-colour-palette.md) puts Pine, Lime and Catkin with the neutral greys on the Figma masters and in the Subapp 2 client. Subapp 1 keeps the grayscale colours, to show the before and after. Type stays DM Sans.
- [ ] **Landing page for visitors:** [Phase 03 spec 10](../../specs/phase-03/10-landing-page.md) adds a page at `/` for signed-out visitors and the guest links in the header, in both apps. Figma and the client are done (PR #57). Subapp 1 still needs it. Owner: @Tammzz.
- [ ] **Dark mode.** Explore after light-mode branding. Needs dark colour tokens, measured text/control/status/focus contrast, dark floor plans in `wwwroot/maps`, and a toggle with agreed placement and saved preference. Owner: @Tammzz.

## Checks that were not run

- [ ] Real Safari on a Mac and an iPhone: keyboard focus, form submission, the dialog, sticky room headers, the selection bar, input zoom. Source: [spec 03, Error hand-off](../../specs/phase-01/03-views-and-forms-tammzz.md#error-hand-off-tara).
- [ ] **Page left open across a time boundary:** a booking's start, midnight, the end of the week, a clock change or a draft's expiry. Source: [spec 03, Checks](../../specs/phase-01/03-views-and-forms-tammzz.md#checks).
- [ ] **Simultaneous saves or deletes:** two for the same slot at the same moment. Source: [spec 02, Checks](../../specs/phase-01/02-backend-bhavan-tammzz.md#checks-tammzz) and [spec 03, Checks](../../specs/phase-01/03-views-and-forms-tammzz.md#checks).

## Open questions and known limits

Open questions use the IDs in the [decision guide](../reviews/README.md). Prepare proposals there before changing the affected requirements.

The [backend contract review](../reviews/backend-contracts-review.md#d18) covers fields, operations and transactions for the Phase 02 rules. It is approved, and the feature specs hold the contracts.

- **MVP identity limitation:** no real email delivery, email confirmation or email-based password recovery. Registration does not verify email ownership or university-student status. The account journeys still need implementation.
- [ ] Include the identity limitation in the assessed report and verify that the implemented account journey matches the [auth spec](../../specs/phase-02/03-accounts-profiles.md).

- [X] [P02-D10](../reviews/README.md#p02-d10): My bookings search matches the title and room name, not the description. Approved and built in [S04T06](../../specs/phase-02/04-booking-management.md#s04t06). Source: [spec 02, Open questions](../../specs/phase-01/02-backend-bhavan-tammzz.md#open-questions-for-the-team)
- [ ] Search ignores case for A to Z only, so `Øving` does not match `øving` (SQLite `LIKE`). Source: spec 02.
- [X] [P02-D11](../reviews/README.md#p02-d11): The Something went wrong page said "nothing was saved", which was false when a failure came after a save (found by @Tara). The page no longer claims this. After a failed form post it asks the student to check before trying again. Source: [spec 04](../../specs/phase-01/04-qa-reliability-tara.md)

## Implementation follow-ups

- [X] **Repository error handling.** Reviewed: repositories log unexpected failures with the IDs involved and rethrow them, so an open transaction rolls back and the central exception handler shows the error page. Services return expected outcomes as results. A specific database error with a known meaning, such as a duplicate registration, is caught and turned into a result. Each failure is logged twice, by the repository with its IDs and by the central handler with the stack trace, which is accepted. Source: [spec 02, Goal and boundary](../../specs/phase-01/02-backend-bhavan-tammzz.md#scope). Owner: @Bhavan.
- **Database migrations:** implemented through [Phase 02 spec 02](../../specs/phase-02/02-data-foundation.md). Checks stay in that spec.
- **Booking service:** implemented. Remaining checks stay in [Phase 02 spec 04](../../specs/phase-02/04-booking-management.md#checks).
- [ ] **Unused client files.** Bootstrap is no longer used but its files are still in `wwwroot/lib`. jQuery is loaded on every page and is only needed by the validation scripts, which no page loads yet. Remove them or put them to use.
- [ ] **Log folder.** `Logs/` is created in the folder the app is started from, which is the project folder with the README's run command.
