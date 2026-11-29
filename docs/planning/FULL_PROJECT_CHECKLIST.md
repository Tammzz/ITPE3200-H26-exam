# Full project checklist

Work carried over from Phase 01 — Subapp 1 · basic app, plus open decisions and deferred ideas. Phase 01 was the early MVC progress delivery for TA feedback.

[Phase 02](phase-02.md) covers the full MVC app and task ownership. [Phase 03](phase-03.md) delivers the same product through React/.NET API.

Tick items after implementation and required checks. Deferred ideas need approval before becoming requirements.

Use the [documentation guide](../README.md) for phase boundaries and link picked-up work to its spec.

## Course topics carried over from the basic app

- **Accounts and profiles:** [spec 03](../../specs/phase-02/03-accounts-profiles.md) tracks implementation. [D01](../reviews/authentication-review.md#d01) defines duplicate-email feedback.
- [ ] **Client-side validation** in Subapp 1, planned in [Phase 03 spec 11](../../specs/phase-03/11-criteria-fixes.md). Owner: @Tammzz. The script files are already in `wwwroot/lib`. Two things to solve when it is added: the back buttons on Add booking details sit outside the form, so the validator would block them on an empty title; and the field template's message id is the same id the validator creates. Source: [spec 04](../../specs/phase-01/04-qa-reliability-tara.md), [phase 01, Delivery requirements](phase-01.md#delivery-requirements).
- [X] **Tests.** @Tara wrote 12 backend unit tests, six positive and six negative, in [Phase 03 spec 08](../../specs/phase-03/08-subapp1-unit-tests.md), merged through PR #58. Task specs define integration checks. `BookingTimeValidator`, `RoomSearchBuilder` and `ReturnAddress` accept "now" for testing. Controller tests need `Url`, `TempData` and clock setup. Tests were outside Phase 01 only.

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
- [X] **Landing page for visitors:** [Phase 03 spec 10](../../specs/phase-03/10-landing-page.md) adds a page at `/` for signed-out visitors and the guest links in the header, in both apps. Figma is adopted, and both apps have it through PR #57. Owner: @Tammzz.
- [ ] **Dark mode.** Light-mode branding is done ([spec 09](../../specs/phase-03/09-colour-palette.md)), so this can be explored next. Needs dark colour tokens, measured text/control/status/focus contrast, dark floor plans in `Subapp-1/wwwroot/maps` and `Subapp-2/client/public/maps`, and a toggle with agreed placement and saved preference. Owner: @Tammzz.

## Checks that were not run

- [ ] Real Safari on a Mac and an iPhone, in both apps: keyboard focus, form submission, the dialog, sticky room headers, the selection bar, input zoom. Source: [spec 03, Error hand-off](../../specs/phase-01/03-views-and-forms-tammzz.md#error-hand-off-tara).
- [ ] **Page left open across a time boundary:** a booking's start, midnight, the end of the week, a clock change or a draft's expiry. Source: [spec 03, Checks](../../specs/phase-01/03-views-and-forms-tammzz.md#checks).
- [ ] **Simultaneous saves or deletes:** two for the same slot at the same moment. Source: [spec 02, Checks](../../specs/phase-01/02-backend-bhavan-tammzz.md#checks-tammzz) and [spec 03, Checks](../../specs/phase-01/03-views-and-forms-tammzz.md#checks).

## Open questions and known limits

Open questions use the IDs in the [decision guide](../reviews/README.md). Prepare proposals there before changing the affected requirements.

The [backend contract review](../reviews/backend-contracts-review.md#d18) covers fields, operations and transactions for the Phase 02 rules. It is approved, and the feature specs hold the contracts.

- **MVP identity limitation:** no real email delivery, email confirmation or email-based password recovery. Registration does not verify email ownership or university-student status. Both apps implement the account journeys ([Phase 02 spec 03](../../specs/phase-02/03-accounts-profiles.md), [Phase 03 spec 02](../../specs/phase-03/02-accounts-authentication.md)).
- [ ] Include the identity limitation in the assessed report. Owner: the whole team. The account journeys match the [auth spec](../../specs/phase-02/03-accounts-profiles.md), checked in both apps.

- [X] [P02-D10](../reviews/README.md#p02-d10): My bookings search matches the title and room name, not the description. Approved and built in [S04T06](../../specs/phase-02/04-booking-management.md#s04t06). Source: [spec 02, Open questions](../../specs/phase-01/02-backend-bhavan-tammzz.md#open-questions-for-the-team)
- [ ] Search ignores case for A to Z only, so `Øving` does not match `øving` (SQLite `LIKE`). Both apps share this. Source: spec 02.
- [X] **Decline toast on Join a room.** Declining from an invitation preview opened through Join a room showed no "declined" toast in either app, while the Dashboard and the Invitations tab did. Both apps now show it. Source: [Phase 03 spec 06](../../specs/phase-03/06-invitations.md).
- [X] **Ticked controls under the pointer.** A ticked checkbox, a chosen radio and a switch that is on took the Lime Hover fill under the pointer, as Figma draws them, where their white tick measured 1.53:1, below the 3:1 for non-text. The client now keeps Catkin Deep there (15.35:1). Figma's masters have the same change. Source: [Phase 03 spec 09](../../specs/phase-03/09-colour-palette.md).
- [X] **Create an account hover.** Create an account, and Select room in the client, now darken under the pointer, a step darker in the same hue: Pine Hover (`#0c3127`) in the client and Ink Hover (`#1e2227`) in Subapp 1. Figma's Button set has the hover state as `Style=Select`. Source: [Phase 03 spec 10](../../specs/phase-03/10-landing-page.md).
- [X] **Filled controls darken under the pointer.** In Subapp 1 the Primary buttons and tiles, a ticked checkbox and a switch that is on turned lighter under the pointer (Neutral 600), while Create an account turned darker. The buttons now take Ink Hover (`#1e2227`), with a white label at 15.99:1, so every filled button darkens, as in the client. Ticked controls keep their ink fill under the pointer, as the client keeps Catkin Deep. Owner decision.
- [X] [P02-D11](../reviews/README.md#p02-d11): The Something went wrong page said "nothing was saved", which was false when a failure came after a save (found by @Tara). The page no longer claims this. After a failed form post it asks the student to check before trying again. Source: [spec 04](../../specs/phase-01/04-qa-reliability-tara.md)

## Implementation follow-ups

- [X] **Repository error handling.** Reviewed: repositories log unexpected failures with the IDs involved and rethrow them, so an open transaction rolls back and the central exception handler shows the error page. Services return expected outcomes as results. A specific database error with a known meaning, such as a duplicate registration, is caught and turned into a result. Each failure is logged twice, by the repository with its IDs and by the central handler with the stack trace, which is accepted. Source: [spec 02, Goal and boundary](../../specs/phase-01/02-backend-bhavan-tammzz.md#scope). Owner: @Bhavan.
- **Database migrations:** implemented through [Phase 02 spec 02](../../specs/phase-02/02-data-foundation.md). Checks stay in that spec.
- **Booking service:** implemented. Remaining checks stay in [Phase 02 spec 04](../../specs/phase-02/04-booking-management.md#checks).
- [ ] **Unused client files (Subapp 1).** Bootstrap's files are removed from `wwwroot/lib`. jQuery is still loaded on every page, and no page uses it yet. It stays, because the client-side validation scripts need it. Load it only on the pages that validate once that is added.
- [ ] **Log folder.** `Logs/` is created in the folder each app is started from: `Subapp-1/Logs/` and `Subapp-2/api/Logs/` with the README's run commands.
