# Phase 01 — Subapp 1: basic MVC

Shared delivery plan. Keep personal progress in `my-phase-01.md`; record task details and check evidence in tracked specs.

## Scope

Build an ASP.NET Core 10 MVC application with server-rendered Razor views and exactly two entities: Room and Booking. Equipment is Room data. Use the professor's relevant lab patterns.

Cover room exploration, room details, booking form, confirmation, booking list and booking details, including edit, delete confirmation, empty, validation/conflict and success states. Use the [Subapp 1 canvas](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=0-1) and [walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=211-4918). The app's typeface is DM Sans.

No authentication or User entity. The demo student is presentation data only. Joining, invitations, attendance, chat, notifications and management features belong to later scope.

## Team allocation

| Owner | Responsibility |
| --- | --- |
| @Tammzz | GitHub/MVC foundation, all views, forms, server-side validation and connecting the views to the backend through controllers and repositories |
| @Bhavan2001 | Room/Booking entities, database mapping, repository CRUD, record existence and database-dependent checks such as booking overlaps |
| Tara | **QA & Reliability:** server-side error handling and logging; a debugging pass and internal integrated QA across the whole codebase. Also the assessed contract and requirements analysis documents |

Each member and their AI assistance must stay within their allocation. @Tammzz owns the complete view-to-backend integration.

### Ownership at integration

| Area | Owner and responsibility |
| --- | --- |
| Controllers and routing | @Tammzz: routes, view rendering, input validation, repository calls, result handling and successful-save redirects. |
| View models and entity mapping | @Tammzz: input/display models, form and navigation contracts, mapping to/from entities and campus-time/UTC conversion. @Bhavan2001 owns entity/database mapping. |
| Database setup | @Bhavan2001: database configuration, migrations if using EF Core, sample/seed records and setup instructions. |
| Error presentation | @Tammzz: validation messages, conflict states and error-page markup. Tara: server exception handling and logging. @Bhavan2001 supplies expected database errors for the views to display. |
| Integration and final checks | Everyone tests and debugs their own contribution before merging to `main`. Tara coordinates the integrated flow, the fresh-clone setup check and the final hand-in checklist. |

Forms work owned by @Tammzz includes antiforgery protection and retaining submitted values when validation fails.

## Confirmed progress

- MVC foundation ([spec 01](../../specs/01-mvc-foundation-tammzz.md)): complete and committed by @Tammzz.
- Backend alignment ([spec 02](../../specs/02-backend-alignment-tammzz.md)) by @Tammzz: Room.Campus, Booking.Type, sample data, repository queries and fixes. Complete and merged to `main`. Builds cleanly and the spec's checks pass with the current seed.
- Views and forms ([spec 03](../../specs/03-views-and-forms-tammzz.md)) by @Tammzz: complete and merged to `main`. Tara's error wiring and internal QA are complete; Safari/iPhone checks are deferred (see [spec 04](../../specs/04-qa-reliability-tara.md)).
- QA & Reliability ([spec 04](../../specs/04-qa-reliability-tara.md)): completed by Tara; client-side validation follow-up is assigned to @Tammzz. Safari/iPhone checks are deferred.
- Other members' progress and team acceptance: not yet confirmed; each owner reports their own status.

## View-to-backend integration

@Tammzz defines and implements routes, view-model fields, form destinations, navigation contracts, field/model-level error presentation and campus-time/UTC conversion as part of the views work. Record these contracts in spec 03.

@Tammzz provides typed input/view models, shared Razor partials, Data Annotations/ModelState validation, antiforgery protection and retained input on errors, and connects the controllers to the backend for real persistence. @Bhavan2001 owns repository internals, database checks and safe check-and-save behaviour. Tara handles unexpected failures, logging and internal integrated QA.

Connect one booking flow early, then complete the remaining states using the existing repository contracts. Report missing backend capabilities as concrete implementation issues. Preview success must never be described as a verified database save.

## Quality gate

Owner: Tara. Each member first checks their own work and records their results in their spec. Tara has completed the agreed internal integrated checks for error handling/logging, booking journeys, setup, validation, accessibility and responsive layouts; see [QA & Reliability spec](../../specs/04-qa-reliability-tara.md). Unit and integration tests are not required for Subapp 1. The team still reviews the integrated result and records acceptance.

The gate passes when:

- Restore/build succeeds and run instructions work with the integrated application's required setup.
- Required screens and booking CRUD work end to end with real persistence, including edit and delete.
- Invalid field/date-time submissions are rejected server-side with client validation bypassed; entered values and useful errors remain visible. Antiforgery protection is checked.
- Database-dependent checks and expected conflict responses work; unexpected failures and logging are checked by their owner.
- Any checks required for this phase are recorded; unit and integration tests are not required.
- Required states work at mobile, tablet and desktop widths, with usable labels, keyboard navigation and visible focus. Font fallback is verified or explicitly recorded as outstanding.
- Each member independently reads, tests and debugs their contribution without AI, then reports their checks and remaining issues.
- Assessed documentation is reviewed by its owner; the team checks the actual course brief for any additional submission requirements.
- Outstanding defects and integration work have named owners. The team explicitly records acceptance; untested requirements remain visible.

Gate status: **Tara's in-scope QA complete; awaiting remaining owner reports and explicit team acceptance**. External user testing and Safari/iPhone checks are deferred. Do not mark team acceptance complete on someone else's behalf.

## Handover and next phase

Use tracked specs or handover notes for routes/contracts, sample-data locations, implemented validation, check results, outstanding connections and the next owner. Private `my-*` files do not reach teammates through Git.

Each member reviews and commits their own work. AI must not commit or push.

After this gate is accepted, confirm the Subapp 2 brief and team allocation before creating its plan. Later requirements remain provisional; keep Phase 01 evidence intact.

## References

- [Foundation spec and checks](../../specs/01-mvc-foundation-tammzz.md)
- [Product context](../PRODUCT.md) and [design decisions](../DESIGN.md)
