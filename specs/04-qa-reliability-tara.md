# Task 04 — QA & Reliability

Owner: Tara  
Status: **Completed (5 Oct 2026).** Tara confirms the in-scope error-handling, logging and integrated QA checks below have been run; findings and deferred checks are recorded here and in [spec 03](03-views-and-forms-tammzz.md#error-hand-off-tara).

## Goal and scope

Verify Subapp 1's unexpected-failure handling and logging, then perform internal integrated QA, record evidence, and assign defects to their owners.

- Use Serilog via `ILogger<T>`, with central exception logging (exception, method, original path), structured status logs, console/file sinks and filtering. Expected validation, clashes and not-found results remain normal flow.
- Production exceptions should show the generic 500 page; status responses retain their code, with 404 showing Page not found. Development retains developer exception details.
- Check the “nothing was saved” error-page claim against failures after persistence; report evidence to @Tammzz for the copy decision. Do not change their views.
- Server-side booking validation is present (Data Annotations, `ModelState`, custom date/time rules and antiforgery). Create/Edit forms use `novalidate` and do not load client-validation scripts, so the recommended combination of client- and server-side validation is not met. Record this as a view-owner follow-up; do not implement it here.
- Per-CRUD repository logging, SQL-query logging and alerting are not treated as phase requirements.

## Boundaries

- Unit/integration tests are not required for Subapp 1. Assessed contract and requirements documents are complete and handled separately.
- External user testing and Safari/iPhone manual checks are deferred until the full project; record them as not required.
- Do not take over other members' implementation. Reproduce issues, document evidence and assign each to its owner.
- Use disposable databases for destructive/fault-injection checks; never modify the developer's `BookingRoom.db`.

## Completed checks and hand-offs

- Restore/build/run and first-run setup checked with disposable data.
- Production exception and repository-failure paths checked for generic HTTP 500 and central exception logs; Development diagnostics retained.
- Unknown routes/IDs, antiforgery-rejected POST, representative 5xx status and failed-POST re-execution checked.
- Structured status logs, query omission, log levels, console/file sinks, rolling and retention checked.
- Create, edit and delete journeys and the post-save error-copy risk checked; any copy decision is handed to @Tammzz.
- Integrated booking journeys, real persistence, empty/validation/conflict/success/error states, JavaScript-disabled validation and retained values checked.
- Responsive layouts, labels, keyboard access, focus and contrast checked. The client-side validation gap is recorded for @Tammzz; it is outside this task.
- Team acceptance remains a team decision. External user testing and Safari/iPhone checks are deferred, not passed.

## References

- [Phase 01](../docs/phases/phase-01.md) · [My Phase 01](../docs/phases/my-phase-01.md) · [Design](../docs/DESIGN.md)
- [Spec 03 Error hand-off](03-views-and-forms-tammzz.md#error-hand-off-tara)
