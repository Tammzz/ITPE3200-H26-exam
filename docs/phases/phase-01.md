# Phase 01 — Subapp 1: basic MVC

Last updated: September 29, 2026

Shared delivery plan. Keep personal progress in `my-phase-01.md`; record task details and check evidence in tracked specs.

## Scope

Build an ASP.NET Core 10 MVC application with server-rendered Razor views and exactly two entities: Room and Booking. Equipment is Room data. Use the professor's relevant lab patterns.

Cover room exploration, room details, booking form, confirmation, booking list and booking details, including edit, delete confirmation, empty, validation/conflict and success states. Use the [Subapp 1 canvas](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=0-1) and [walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=211-4918). Website typography is DM Sans; Lato remains in the wireframes.

No authentication or User entity. The demo student is presentation data only. Joining, invitations, attendance, chat, notifications and management features belong to later scope.

## Team allocation

| Owner | Responsibility |
| --- | --- |
| @Tammzz | GitHub/MVC foundation, views, forms and server-side field/date-time validation |
| @Bhavan2001 | Room/Booking entities, mapping, database CRUD, record existence and database-dependent checks such as booking overlaps |
| @Tara99 | Server-side error handling and logging; assessed contract and requirements analysis documents |

Each member and their AI assistance must stay within their allocation. Agree changes that cross ownership boundaries with the team.

### Ownership at integration

| Area | Owner and responsibility |
| --- | --- |
| Controllers and routing | @Tammzz: routes, view rendering and input validation. @Bhavan2001: connect actions to database operations and handle successful saves/redirects. Agree who edits shared controllers during integration. |
| View models and entity mapping | @Tammzz: input/display models needed by the views. @Bhavan2001: mapping between those models and database entities. Agree the fields together. |
| Database setup | @Bhavan2001: database configuration, migrations if using EF Core, sample/seed records and setup instructions. |
| Error presentation | @Tammzz: validation messages, conflict states and error-page markup. @Tara99: server exception handling and logging. @Bhavan2001 supplies expected database errors for the views to display. |
| Integration and final checks | Everyone tests their contribution. The team still needs to nominate a coordinator for the integrated flow, setup from a fresh clone and final hand-in checklist. |

Forms work owned by @Tammzz includes antiforgery protection and retaining submitted values when validation fails.

## Confirmed progress

- GitHub/MVC foundation: completed and committed by @Tammzz.
    - Historical checks and remaining verification are in the [foundation spec](../../specs/01-mvc-foundation-tammzz.md).
- Next frontend milestone: agree the interface contract and task spec before building the product views/forms.
- Other members' implementation progress: not yet confirmed. (each owner should report their status.)
- Whole-phase integration and acceptance: not yet confirmed.

## Agreements needed before integration

The frontend and backend members should agree routes, view-model fields, form destinations, field/model-level error conventions and date/time display versus UTC conversion responsibilities. Record the agreement in a tracked task spec so both members can work from it.

The frontend provides typed input/view models, shared Razor partials, clearly labelled preview data, Data Annotations/ModelState validation, antiforgery protection and retained input on errors. The backend connects entities and persistence, with database checks and safe check-and-save behaviour. The error-handling member handles unexpected failures and logging.

Views and backend work can proceed in parallel once the interfaces are agreed. Connect one booking flow early, then complete the remaining states. Preview success must never be described as a verified database save.

## Quality gate

Before the team accepts this phase, record evidence in the relevant specs or a tracked handover:

- Restore/build succeeds and run instructions work with the integrated application's required setup.
- Required screens and booking CRUD work end to end with real persistence, including edit and delete.
- Invalid field/date-time submissions are rejected server-side with client validation bypassed; entered values and useful errors remain visible. Antiforgery protection is checked.
- Database-dependent checks and expected conflict responses work; unexpected failures and logging are checked by their owner.
- Required states work at mobile and desktop widths, with usable labels, keyboard navigation and visible focus. Font fallback is verified or explicitly recorded as outstanding.
- Each member independently reads, tests and debugs their contribution without AI, then reports their checks and remaining issues.
- Assessed documentation is reviewed by its owner; the team checks the actual course brief for any additional submission requirements.
- Outstanding defects and integration work have named owners. The team explicitly records acceptance; untested requirements remain visible.

Gate status: **awaiting implementation/integration evidence and team review**. Do not mark human QA or acceptance complete on someone else's behalf.

## Handover and next phase

Use tracked specs or handover notes for routes/contracts, sample-data locations, implemented validation, check results, outstanding connections and the next owner. Private `my-*` files do not reach teammates through Git.

Each member reviews and commits their own work. AI must not stage, commit or push.

After this gate is accepted, confirm the Subapp 2 brief and team allocation before creating its plan. Later requirements remain provisional; keep Phase 01 evidence intact.

## References

- [Foundation spec and checks](../../specs/01-mvc-foundation-tammzz.md)
- [AI workflow guide](../ai-workflow-guide.md)
- [Product context](../PRODUCT.md) and [design decisions](../DESIGN.md)
