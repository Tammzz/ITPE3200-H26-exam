# Phase 01 — Subapp 1: basic MVC

Shared delivery plan for Subapp 1 V1 only. Its specs are numbers 01 to 04, in `specs/phase-01/`. Work left for the full project is not planned here; it is collected in the [full project checklist](../FULL_PROJECT_CHECKLIST.md).

## Scope

An ASP.NET Core 10 MVC application with server-rendered Razor views and exactly two entities: Room and Booking. Equipment is Room data. It follows the professor's lab patterns and the [Subapp 1 canvas](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=0-1) and [walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=211-4918) in Figma.

No authentication and no User entity. A demo student stands in for the signed-in user.

### Delivery requirements

Subapp 1 V1 is the basic MVC delivery. It must have:

- [x] GitHub setup.
- [x] Database operation with entities, including views and CRUD. Entities: Room and Booking. Views: room search, room selection, booking form, booking confirmation, my bookings and view booking.
- [x] Forms and input validation, server-side.
- [x] Error handling and logging, server-side.
- [x] The contract and requirements analysis documents.

Anything beyond this list belongs to the full project unless the team agrees otherwise. That includes client-side validation, authentication, and unit and integration tests.

## Team allocation

| Owner | Responsibility |
| --- | --- |
| @Tammzz | GitHub and the MVC foundation; all views and forms; server-side validation; controllers, routes, view models and the connection from the views to the repositories. |
| @Bhavan | Room and Booking entities, database setup and sample data, repository CRUD, and database checks such as booking overlaps. |
| @Tara | **QA & Reliability:** server-side error handling and logging, a debugging pass and integrated QA across the whole codebase. Also the contract and requirements analysis documents. |

Each member must stay within their allocation.

Where the areas meet:
- **Errors:** @Tammzz builds the messages, conflict states and error pages. @Tara handles unexpected failures and logging. @Bhavan's repositories report expected database results for the views to show.
- **Forms** include antiforgery protection and keeping the submitted values when validation fails.
- **Final checks:** everyone tests their own work before merging to `main`. @Tara coordinates the integrated check.

## Confirmed progress

- [x] MVC foundation ([spec 01](../../specs/phase-01/01-mvc-foundation-tammzz.md)), by @Tammzz.
- [x] Backend alignment ([spec 02](../../specs/phase-01/02-backend-alignment-tammzz.md)), by @Tammzz: Room.Campus, Booking.Type, sample data, repository queries and fixes.
- [x] Views and forms ([spec 03](../../specs/phase-01/03-views-and-forms-tammzz.md)), by @Tammzz.
- [x] QA & Reliability ([spec 04](../../specs/phase-01/04-qa-reliability-tara.md)), by @Tara: error handling, logging and integrated QA.

The client-side validation follow-up is assigned to @Tammzz for the full project; this delivery requires server-side validation only.

## Quality gate

Owner: @Tara.

Each member first checked their own work and recorded the results in their spec. @Tara then ran the integrated checks ([spec 04](../../specs/phase-01/04-qa-reliability-tara.md)), and the team reviewed the result together. Unit and integration tests are not required for Subapp 1.

The gate passes when:

- [x] **It runs.** The project restores, builds and starts by following the README.
- [x] **Booking works end-to-end.** Every required screen opens, and a booking can be created, viewed, edited and deleted, with the changes saved in the database.
- [x] **Bad input is stopped on the server.** A wrong or missing value shows a clear message and keeps what was typed, also with the browser's scripts off. A form sent without its antiforgery token is refused.
- [x] **Problems are handled.** A double booking shows a message and saves nothing. An unexpected failure shows the error page and is written to the log.
- [x] **It works on every screen size.** Mobile, tablet and desktop, with labels, keyboard use and visible focus.
- [x] **Everyone has checked their own part.** Each member read, tested and debugged their own work without AI and recorded the checks in their spec. The documents to hand in were reviewed by their owner and checked against the course brief.
- [x] **Nothing is hidden.** What was not tested or not finished is written down with an owner, and the team has recorded its acceptance.

Gate status: **Complete. Team reviewed the integrated codebase together and accepted Subapp 1 V1 for hand-in.**

- [ ] Safari/iPhone checks were not run. They are deferred and listed in the [full project checklist](../FULL_PROJECT_CHECKLIST.md).

## Handover and next phase

Each member reviews and commits their own work. AI must not commit or push.

After this gate is accepted, confirm the Subapp 1 V2 and Subapp 2 brief and team allocation before creating its plan. Later requirements remain provisional; keep Phase 01 evidence intact.

## References

- [Documentation guide](../README.md), [product context](../PRODUCT.md) and [design decisions](../DESIGN.md)
- [Specs](../../specs/README.md)
