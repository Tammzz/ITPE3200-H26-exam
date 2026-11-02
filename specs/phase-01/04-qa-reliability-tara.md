# Task 04 — QA & Reliability

Owner: @Tara

Status: Implemented.

Branches: `error-handling-logging`.

Integration: Merged to `main` through PR #2.

Outstanding: External user testing and real Safari/iPhone checks are deferred. The client-validation and error-copy follow-ups are recorded below and in the [full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md).

## Goal and scope

Verify unexpected-failure handling and logging for Phase 01 — Subapp 1 · basic app. Run integrated QA, record evidence and assign defects to their owners for the early progress delivery.

The results below cover that milestone. Phase 02's final MVC app and Phase 03's React/API app need their own tests and delivery gates.

- Use Serilog via `ILogger<T>`, with central exception logging (exception, method, original path), structured status logs, console/file sinks and filtering. Expected validation, clashes and not-found results remain normal flow.
- Production exceptions should show the generic 500 page; status responses retain their code, with 404 showing Page not found. Development retains developer exception details.
- Check the “nothing was saved” error-page claim against failures after persistence; report evidence to @Tammzz for the copy decision. Do not change their views.
- Server-side booking validation is present (Data Annotations, `ModelState`, custom date/time rules and antiforgery). Create/Edit forms use `novalidate` and do not load client-validation scripts, so the recommended combination of client- and server-side validation is not met. Record this as a view-owner follow-up; do not implement it here.
- Per-CRUD repository logging, SQL-query logging and alerting are not treated as phase requirements.

## Boundaries

- Unit/integration tests were outside Phase 01's requirements. The final MVC app has its own test requirements in Phase 02. Assessed contract and requirements documents for the early milestone were handled separately.
- Safari/iPhone checks were deferred from Phase 01. They remain open in the full-app checklist and must not be reported as passed.
- Use disposable databases for destructive/fault-injection checks, never modify the developer's `BookingRoom.db`.

## Completed checks and hand-offs

- Restore/build/run and first-run setup checked with disposable data.
- Production exception and repository-failure paths checked for generic HTTP 500 and central exception logs; Development diagnostics retained.
- Unknown routes/IDs, antiforgery-rejected POST, representative 5xx status and failed-POST re-execution checked.
- Structured status logs, query omission, log levels, console/file sinks, rolling and retention checked.
- Create, edit and delete journeys and the post-save error-copy risk checked; any copy decision is handed to @Tammzz.
- Integrated booking journeys, real persistence, empty/validation/conflict/success/error states, JavaScript-disabled validation and retained values checked.
- Responsive layouts, labels, keyboard access, focus and contrast checked. The client-side validation gap is recorded for @Tammzz, it's outside this task.
- Team acceptance remains a team decision. External user testing and Safari/iPhone checks are deferred, not passed.

## References

- [Phase 01](../../docs/planning/phase-01.md) · [Design](../../docs/design/DESIGN.md)
- [Spec 03 Error hand-off](03-views-and-forms-tammzz.md#error-hand-off-tara)
