# Phase 01 — Subapp 1 · basic app

The early MVC progress delivery for TA review and feedback on direction. It established the foundation for Subapp 1, with a deliberately smaller feature set than the final app. Older records call this version V1.

Specs 01–04 in `specs/phase-01/` record this milestone. [Phase 02](phase-02.md) completes Subapp 1 · full app in MVC. [Phase 03](phase-03.md) delivers the same full product through React and a .NET API. Carried-over work is in the [full project checklist](FULL_PROJECT_CHECKLIST.md).

## Scope

An ASP.NET Core 10 MVC application with server-rendered Razor views and exactly two entities: Room and Booking. Equipment is Room data. It follows the professor's lab patterns and the [Subapp 1 canvas](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=0-1) and [walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=211-4918) in Figma.

No authentication and no User entity. A demo student stands in for the signed-in user.

### Delivery requirements

The basic app required:

- [X] GitHub setup.
- [X] Database operation with entities, including views and CRUD. Entities: Room and Booking. Views: room search, room selection, booking form, booking confirmation, my bookings and view booking.
- [X] Forms and input validation, server-side.
- [X] Error handling and logging, server-side.
- [X] The contract and requirements analysis documents.

Client-side validation, authentication and unit/integration tests were outside this early milestone. The final MVC app has its own requirements in Phase 02.

## Team allocation

| Owner   | Responsibility                                                                                                                                                                 |
| ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| @Tammzz | GitHub and the MVC foundation; all views and forms; server-side validation; controllers, routes, view models and the connection from the views to the repositories.            |
| @Bhavan | Room and Booking entities, database setup and sample data, repository CRUD, and database checks such as booking overlaps.                                                      |
| @Tara   | QA & Reliability: server-side error handling and logging, a debugging pass and integrated QA across the whole codebase. Also the contract and requirements analysis documents. |

Each member must stay within their allocation.

Where the areas meet:

- **Errors:** @Tammzz builds the messages, conflict states and error pages. @Tara handles unexpected failures and logging. @Bhavan's repositories report expected database results for the views to show.
- **Forms** include antiforgery protection and keeping the submitted values when validation fails.
- **Final checks:** everyone tests their own work before merging to `main`. @Tara coordinates the integrated check.

## Confirmed progress

- [X] MVC foundation ([spec 01](../../specs/phase-01/01-mvc-foundation-tammzz.md)), by @Tammzz.
- [X] Backend ([spec 02](../../specs/phase-01/02-backend-bhavan-tammzz.md)): the data layer by @Bhavan, then its alignment with the ERD and prototypes by @Tammzz.
- [X] Views and forms ([spec 03](../../specs/phase-01/03-views-and-forms-tammzz.md)), by @Tammzz.
- [X] QA & Reliability ([spec 04](../../specs/phase-01/04-qa-reliability-tara.md)), by @Tara: error handling, logging and integrated QA.

The client-side validation follow-up is assigned to @Tammzz for the full project; this delivery requires server-side validation only.

## Quality gate

Owner: @Tara.

Each member first checked their own work and recorded the results in their spec. @Tara then ran the integrated checks ([spec 04](../../specs/phase-01/04-qa-reliability-tara.md)), and the team reviewed the result together. Unit and integration tests were not required for Phase 01.

The gate passes when:

- [X] **It runs.** The project restores, builds and starts by following the README.
- [X] **Booking works end-to-end.** Every required screen opens, and a booking can be created, viewed, edited and deleted, with the changes saved in the database.
- [X] **Bad input is stopped on the server.** A wrong or missing value shows a clear message and keeps what was typed, also with the browser's scripts off. A form sent without its antiforgery token is refused.
- [X] **Problems are handled.** A double booking shows a message and saves nothing. An unexpected failure shows the error page and is written to the log.
- [X] **It works on every screen size.** Mobile, tablet and desktop, with labels, keyboard use and visible focus.
- [X] **Everyone has checked their own part.** Each member read, tested and debugged their own work without AI and recorded the checks in their spec. The documents to hand in were reviewed by their owner and checked against the course brief.
- [X] **Nothing is hidden.** What was not tested or not finished is written down with an owner, and the team has recorded its acceptance.

Gate status: **Complete. The team reviewed the integrated codebase and accepted the basic app for the early hand-in.** The final MVC app remains the Phase 02 delivery.

- [ ] Safari/iPhone checks were not run. They are deferred and listed in the [full project checklist](FULL_PROJECT_CHECKLIST.md).

## Handover and next phase

Each member reviews and commits their own work. AI must not commit or push.

Phase 02 — Subapp 1 · full app is now in progress. Its scope includes design, backend development, MVC views, integration and final verification. Phase 03 — Subapp 2 · full app follows with React and a .NET API. Their delivery scope is agreed. Confirm remaining task allocation and detailed contracts before implementation, and keep this milestone's evidence intact.

## References

- [Documentation guide](../README.md), [product context](../product/PRODUCT.md) and [design decisions](../design/DESIGN.md)
- [Specs](../../specs/README.md)
