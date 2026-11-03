# Specs

A spec records scope, owners, implementation and checks. Related tasks may share a spec, with each contribution listed separately in the phase allocation.

Number shared specs consecutively within each phase. Personal plans stay outside this index and numbering.

Use spec numbers in the allocation. Label unwritten work (spec needed), without separate task IDs. A task is finished only when its required checks and owner review are complete.

## Spec format

Start from [TEMPLATE.md](TEMPLATE.md). Keep these five intro fields in order:

```text
Owner: @handle

Status: Implemented

Branches: `task-branch`

Integration: Merged to `main`

Outstanding: Runtime checks and independent owner review. See [Checks](#checks).
```

- **Owner:** use the same label for one or more owners. Name each person's part when the task is shared.
- **Status:** use `Planned`, `In progress` or `Implemented` for code, design and QA. Implemented means built. Checks and acceptance remain separate.
- **Branches:** list the task's source branches, including branches already merged. Use the [branch naming convention](../docs/README.md#naming-new-branches) for new branches and record an actual rename here. A later documentation update on another branch does not change the source branch. If it is unknown, write `Not recorded`.
- **Integration:** say `Merged to main`, `Partly merged to main` or `Not merged to main`, with `main` in backticks. For a partial merge, identify what remains on the source branch. Include PR numbers when known. Record phase acceptance in the shared phase plan.
- **Outstanding:** name remaining work and link to its checklist. Write `None` only when nothing remains. Keep deferred work visible after phase acceptance.

Keep build results, commits and checklists in the body. Intro edits never mark checks or independent review as passed. Preserve Phase 01's historical scope and results.

## Body sections

Use the same core headings, in this order:

| Section | What belongs here |
| --- | --- |
| Scope | Outcome, phase, owner boundaries and exclusions that matter. Link the allocation. |
| Requirements and contracts | Agreed behaviour, inputs/results, dependencies and failure cases. Use task-specific subheadings only where useful. |
| Work | Implementation steps and progress, with source commits or design evidence. Keep checks below. |
| Checks | Acceptance criteria, recorded results, limitations and independent owner review. |

Add **Open decisions** only for unresolved questions, with an owner and the work they block. Add **References** only for useful sources not already linked in the text. Small completed specs may omit Work when Requirements and contracts already records the implementation. Keep historical ownership and evidence sections where merging them would obscure contributions.

Give each fact one home. Link shared rules rather than repeating them in the scope, checklist and status. Checks must still state what to verify. Keep completed milestone evidence, exact contracts and quoted UI messages intact. Avoid sections that merely restate the title or recap the document.
## Phase 01: Subapp 1 · basic app

Four specs, in the [phase-01](phase-01/) folder, record the early MVC progress delivery for TA feedback. The phase's plan is [docs/planning/phase-01.md](../docs/planning/phase-01.md).

| Spec                                       | Task                                                           | Owner              |
| ------------------------------------------ | -------------------------------------------------------------- | ------------------ |
| [01](phase-01/01-mvc-foundation-tammzz.md)  | MVC foundation                                                 | @Tammzz            |
| [02](phase-01/02-backend-bhavan-tammzz.md)  | Backend: data layer, and alignment with the ERD and prototypes | @Bhavan · @Tammzz |
| [03](phase-01/03-views-and-forms-tammzz.md) | Views and forms                                                | @Tammzz            |
| [04](phase-01/04-qa-reliability-tara.md)    | QA and reliability                                             | @Tara              |

V1 in older records means this basic-app milestone.

## Phase 02: Subapp 1 · full app

The [Phase 02 allocation](../docs/planning/phase-02.md#task-allocation) records task boundaries, status and branch/commit evidence. Further tasks need specs before implementation.

| Spec                                                | Task                                 | Owner   |
| --------------------------------------------------- | ------------------------------------ | ------- |
| [01](phase-02/01-full-project-figma-tammzz.md)       | Shared full-app Figma design          | @Tammzz |
| [02](phase-02/02-database-migrations-bhavan.md)      | Database migrations                  | @Bhavan |
| [03](phase-02/03-booking-service-bhavan.md)          | Booking service                      | @Bhavan |
| [04](phase-02/04-message-and-participants-bhavan.md) | Draft message and participant models | @Bhavan |
| [05](phase-02/05-authentication-authorisation-tara-tammzz.md) | Authentication and authorisation | @Tara · @Tammzz |

Spec 01 covers the shared full-app design. Specs 02–04 record backend commits, pending runtime checks and @Bhavan's review.

Spec 05 separates the account foundation from auth MVC integration. The [auth review](../docs/reviews/authentication-review.md) holds team feedback and the booking-ownership worksheet. Password-list selection, operation results, ownership mapping and deletion links remain open.

## Phase 03: Subapp 2 · full app

The [Phase 03 outline](../docs/planning/phase-03.md) records the same full product with React and a separate .NET API. No implementation tasks are assigned yet. Use Phase 03 specs for that work once the team approves its plan.

The [full project checklist](../docs/planning/FULL_PROJECT_CHECKLIST.md) tracks work carried over from the basic app and ideas still deferred.
