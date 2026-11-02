# Specs

A spec is a short document for one task. It says what the task is, who owns it, what was built and which checks were run.

Number shared specs consecutively within each phase. Personal plans use descriptive filenames outside this index and do not reserve a number in the shared sequence.

Use those same spec numbers in the phase allocation. Do not add a separate task-number system. Leave work without a written spec unnumbered and label it (spec needed).

We write specs to keep ourselves accountable:

- **Everyone's work is visible:** Each of us can see what the others did and how they did it.
- **Nothing is done until it is checked:** A task counts as finished when the boxes in its checklist are ticked.
- **The delivery is covered:** Together, the specs show that every requirement is met and that the quality gate is passed.

## Spec intro

Use these five fields below the task title, in this order, with a blank line between them:

```text
Owner: @handle

Status: Implemented

Branches: `task-branch`

Integration: Merged to `main`

Outstanding: Runtime checks and independent owner review. See [Checks](#checks).
```

- **Owner:** use the same label for one or more owners. Name each person's part when the task is shared.
- **Status:** use `Planned`, `In progress` or `Implemented`. Implemented means the agreed work is built. Checks, review and acceptance are recorded separately. Use the same wording for code, design and QA tasks.
- **Branches:** list the task's source branches, including branches already merged. Use the [branch naming convention](../docs/README.md#naming-new-branches) for new branches and record an actual rename here. A later documentation update on another branch does not change the source branch. If it is unknown, write `Not recorded`.
- **Integration:** say `Merged to main`, `Partly merged to main` or `Not merged to main`, with `main` in backticks. For a partial merge, identify what remains on the source branch. Include PR numbers when known. Record phase acceptance in the shared phase plan.
- **Outstanding:** name the remaining implementation, checks, decisions, review or integration work and link to its checklist. Write `None` when the task has no remaining work. Keep deferred work explicit, even when the phase has been accepted.

Keep build results, commit evidence and detailed checklists in the body. Updating these fields does not mark a check or independent review as passed. Phase 01 intros use this format while retaining that delivery's recorded scope.

## Phase 01: Subapp 1 · basic app

Four specs, in the [phase-01](phase-01/) folder, record the early MVC progress delivery for TA feedback. The phase's plan is [docs/planning/phase-01.md](../docs/planning/phase-01.md).

| Spec                                       | Task                                                           | Owner              |
| ------------------------------------------ | -------------------------------------------------------------- | ------------------ |
| [01](phase-01/01-mvc-foundation-tammzz.md)  | MVC foundation                                                 | @Tammzz            |
| [02](phase-01/02-backend-bhavan-tammzz.md)  | Backend: data layer, and alignment with the ERD and prototypes | @Bhavan · @Tammzz |
| [03](phase-01/03-views-and-forms-tammzz.md) | Views and forms                                                | @Tammzz            |
| [04](phase-01/04-qa-reliability-tara.md)    | QA and reliability                                             | @Tara              |

These specs preserve the basic app's implementation and checks. The full MVC delivery continues in Phase 02. Older references to V1 mean this basic-app milestone.

The [full project checklist](../docs/planning/FULL_PROJECT_CHECKLIST.md) tracks work carried over from the basic app and ideas still deferred.
