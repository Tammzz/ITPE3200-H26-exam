# Full project checklist

Everything Phase 01 — Subapp 1 · basic app left for later, in one place. When another document says "deferred" or "full project", the item is listed here.

This is a list of carried-over items, not a plan. The next phase gets its own plan once its course brief and team allocation are confirmed, and that brief decides which of these apply.

Which document belongs to which phase is in the [documentation guide](../README.md). An item that is picked up moves into the new phase's spec and is ticked here.

## Course topics left out of Phase 01 — Subapp 1 · basic app

- [ ] **Authentication and authorisation.** Login, and create, edit and delete only for a signed-in user. Replaces the demo student in `Helpers/DemoStudent.cs` and the ownership check in `BookingsController.FindOwnBooking`. Source: [phase 01, Scope](phase-01.md#scope).
- [ ] **User entity and accounts.** Bookings then belong to an account, not to a name. Source: [spec 02, Notes for the views task](../../specs/phase-01/02-backend-bhavan-tammzz.md#notes-for-the-views-task).
- [ ] **Client-side validation** on the booking forms. Owner: @Tammzz. The script files are already in `wwwroot/lib`. Two things to solve when it is added: the back buttons on Add booking details sit outside the form, so the validator would block them on an empty title; and the field template's message id is the same id the validator creates. Source: [spec 04](../../specs/phase-01/04-qa-reliability-tara.md), [phase 01, Delivery requirements](phase-01.md#delivery-requirements).
- [ ] **Unit and integration tests.** The helpers that take "now" as a parameter (`BookingTimeValidator`, `RoomSearchBuilder`, `ReturnAddress`) can be tested as they are. The controllers use `Url`, `TempData` and the clock, so their tests need those set up. Source: [spec 04, Boundaries](../../specs/phase-01/04-qa-reliability-tara.md#boundaries).

## Product features outside the basic app

- [ ] Joining a booking, invitations, attendance and check-in, chat, notifications. Source: [PRODUCT.md](../product/PRODUCT.md).
- [ ] Management features. Rooms are sample data today: they can be searched and shown, not created, edited or deleted.
- [ ] The full-project screens in Figma. Treated as context only atm + under construction. Source: [DESIGN_REFERENCES.md](../design/DESIGN_REFERENCES.md).

## Design

- [ ] **Branding pass:** final colours and type. Phase 01 — Subapp 1 · basic app uses grayscale placeholders. Source: [DESIGN.md](../design/DESIGN.md), [spec 03, Goal and boundary](../../specs/phase-01/03-views-and-forms-tammzz.md#goal-and-boundary).
- [ ] **Dark mode with a toggle.** The app has light colours only. To explore once the branding pass has settled the light colours. It needs a dark value for every colour token, with the status colours, focus rings and each text and control pair measured again; dark versions of the floor plans in `wwwroot/maps`, whose greys are fixed in the files; and a toggle, with a decision on where it sits and how the choice is kept. Owner: @Tammzz.

## Checks that were not run

- [ ] Real Safari on a Mac and an iPhone: keyboard focus, form submission, the dialog, sticky room headers, the selection bar, input zoom. Source: [spec 03, Error hand-off](../../specs/phase-01/03-views-and-forms-tammzz.md#error-hand-off-tara).
- [ ] **Page left open across a time boundary:** a booking's start, midnight, the end of the week, a clock change or a draft's expiry. Source: [spec 03, Checks](../../specs/phase-01/03-views-and-forms-tammzz.md#checks).
- [ ] **Simultaneous saves or deletes:** two for the same slot at the same moment. Source: [spec 02, Checks](../../specs/phase-01/02-backend-bhavan-tammzz.md#checks-tammzz) and [spec 03, Checks](../../specs/phase-01/03-views-and-forms-tammzz.md#checks).

## Open questions and known limits

- [ ] Should the My bookings search also match the description? It matches the title and the room name. Source: [spec 02, Open questions](../../specs/phase-01/02-backend-bhavan-tammzz.md#open-questions-for-the-team).
- [ ] Search ignores case for A to Z only, so `Øving` does not match `øving` (SQLite `LIKE`). Source: spec 02.
- [ ] The Something went wrong page says "nothing was saved". @Tara checked the case of a failure after a save; the wording decision is with @Tammzz. Source: [spec 04](../../specs/phase-01/04-qa-reliability-tara.md).

## Noted during the basic app, not yet discussed

- [ ] **Repository error handling.** Each repository method catches an exception and throws it again unchanged. Decide whether repositories should log and return a result. Source: [spec 02, Goal and boundary](../../specs/phase-01/02-backend-bhavan-tammzz.md#goal-and-boundary). Owner: @Bhavan.
- [x] **Database changes.** The database was created once with `EnsureCreated`, so an entity change means deleting the database file. Decided to use EF Core migrations, applied at DBInit. Source: [README, Database](../../README.md#database).
- [ ] **Unused client files.** Bootstrap is no longer used but its files are still in `wwwroot/lib`. jQuery is loaded on every page and is only needed by the validation scripts, which no page loads yet. Remove them or put them to use.
- [ ] **Log folder.** `Logs/` is created in the folder the app is started from, which is the project folder with the README's run command.
