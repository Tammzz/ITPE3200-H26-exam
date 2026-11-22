# Specs

A spec records scope, owners, implementation and checks. Related tasks may share a spec, with each contribution listed separately in the phase allocation.

Number shared specs consecutively within each phase. Personal plans stay outside this index and numbering.

Use spec numbers in the allocation and task IDs for individual Work items. Label unwritten work (spec needed). Follow the [document authority rules](../docs/README.md#which-document-owns-each-fact).

A checked Work item means its deliverable exists. Checks record verification separately; checking Work does not pass them. A spec can be Implemented while checks remain outstanding. Phase acceptance comes from its delivery gate.

## Task numbering

- Work items use `S03T02`: spec 03, task 02. Keep the checkbox beside the ID.
- Put a readiness dot immediately before each task ID: 🟢 can start now, 🟠 waits for an unfinished prerequisite or an unsettled decision/proposal, and 🔴 is rejected or deferred. The dot describes readiness, while the checkbox describes completion.
- Reassess the dot whenever a prerequisite, decision or task disposition changes. A completed task normally remains 🟢; rejected or deferred work remains 🔴 even if its prerequisites are complete.
- After completing a session or task, or after adding a spec or spec task, update the completed/total task count and available-task count in the relevant phase spec overview. Available tasks are unchecked tasks marked 🟢.
- Use one task per deliverable, such as auth wireframes or profile persistence. Revisions, corrections and implementation details belong inside that task, not in new checklist items.
- Omit the final full stop on task checkboxes. Keep punctuation between sentences.
- Spec numbers restart per phase. Use `P02-S03T02` when referring across phases.
- Number tasks consecutively within each spec, starting at T01, in the Work checklist's execution order
- After adding, removing, splitting, combining or reordering tasks, renumber the list and update every affected ID, anchor and reference in the same commit
- In Work, add linked prerequisites in brackets, such as `(depends on S03T03)`. Include unresolved decision IDs where relevant. Tasks can progress in parallel; the overview table explains later integration dependencies.
- Each task has an anchor such as `#s03t02`. The phase allocation links individual tasks; the overview summarises areas and cross-spec handovers.
- Keep checkbox states only in the source spec. Checks stay under Checks; they do not receive a second set of task IDs.
- The phase allocation groups project areas by owner and links their task IDs, separated by commas. Keep detailed status and branch/commit evidence in specs rather than repeating them in the allocation.
- Historical specs without a Work checklist retain their recorded structure. Local plans stay outside this numbering.

## Spec format

Start from [TEMPLATE.md](TEMPLATE.md). Keep the intro fields in this order. Planned specs omit Outstanding:

```text
Owner: @handle

Status: Implemented

Branches: `task-branch`

Integration: Merged to `main`

Outstanding: Runtime checks. See [Checks](#checks).
```

- **Owner / Owners:** list each person's task IDs, linked to the Work items, for example `@handle — SNNT01, SNNT02`. Use a range such as `SNNT01–SNNT04` for three or more consecutive tasks. Give each task one owner, so no task appears on two lines. Write `Unassigned` for a missing owner, such as `Unassigned — SNNT06`, and leave that line out when every task has an owner. Use Owners, one line per person, when several people own tasks.
- **Status:** use `Planned`, `In progress` or `Implemented` for code, design and QA. Implemented means built. Checks and acceptance remain separate.
- **Branches:** list the task's source branches, including branches already merged. Use the [branch naming convention](../docs/README.md#naming-and-reusing-branches) for new branches and record an actual rename here. A later documentation update on another branch does not change the source branch. If it is unknown, write `Not recorded`.
- **Integration:** say `Merged to main`, `Partly merged to main` or `Not merged to main`, with `main` in backticks. For a partial merge, identify what remains on the source branch. Include PR numbers when known. Record phase acceptance in the shared phase plan.
- **Outstanding:** omit while Planned. Add once In progress to summarise remaining work and link to its checklist. For Implemented specs, keep pending/deferred checks visible or write `None` when nothing remains.

Keep build results, commits and checklists in the body. Intro edits do not mark checks as passed. Preserve Phase 01's historical scope and results.

## Body sections

Use the same core headings, in this order:

| Section                    | What belongs here                                                                                                                                                                   |
| -------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Scope                      | Outcome, phase, owner boundaries and exclusions that matter. Link the allocation.                                                                                                   |
| Requirements and contracts | Behaviour and the code changes needed: stored fields, service inputs/results, queries, transactions, migrations and failure cases. Use task-specific subheadings only where useful. |
| Work                       | Implementation steps and progress, with source commits or design evidence. Keep checks below.                                                                                       |
| Checks                     | Acceptance criteria, recorded results, limitations and independent owner review.                                                                                                    |

Keep contributor review/testing reminders in the spec's Checks section. Do not repeat them in ownership, Scope, Outstanding, phase gates or branch tables.

Add **Open decisions** only for unresolved questions. Use the IDs and review links in the [decision guide](../docs/reviews/README.md), naming who needs to respond and what work is blocked. Develop proposals in reviews rather than repeating them across specs. Add **References** only for useful sources not already linked in the text. Small completed specs may omit Work when Requirements and contracts already records the implementation. Keep historical ownership and evidence sections where merging them would obscure contributions.

Give each fact one home. Link shared rules rather than repeating them in the scope, checklist and status. Checks must still state what to verify. Keep completed milestone evidence, exact contracts and quoted UI messages intact. Avoid sections that merely restate the title or recap the document.

For backend work, name the affected classes and fields, types/nullability, keys and defaults. Describe which service owns each operation, what it reads/writes, what saves together and what the caller receives on failure. Cover existing data, simultaneous/repeated requests and any server job needed without an open page. Link each change to an existing Work task and owner. Omit unaffected areas.

Product approval does not settle missing storage or cross-owner interfaces. Keep those choices as proposals in a linked review until resolved. Private helper names and routine implementation details do not need separate decisions. The approved [backend contract review](../docs/reviews/backend-contracts-review.md) records the reasons behind the Phase 02 backend contracts.
## Phase 01: Subapp 1 · basic app

Four specs, in the [phase-01](phase-01/) folder, record the early MVC progress delivery for TA feedback. The phase's plan is [docs/planning/phase-01.md](../docs/planning/phase-01.md).

| Spec                                        | Task                                                           | Owner             |
| ------------------------------------------- | -------------------------------------------------------------- | ----------------- |
| [01](phase-01/01-mvc-foundation-tammzz.md)  | MVC foundation                                                 | @Tammzz           |
| [02](phase-01/02-backend-bhavan-tammzz.md)  | Backend: data layer, and alignment with the ERD and prototypes | @Bhavan · @Tammzz |
| [03](phase-01/03-views-and-forms-tammzz.md) | Views and forms                                                | @Tammzz           |
| [04](phase-01/04-qa-reliability-tara.md)    | QA and reliability                                             | @Tara             |

V1 in older records means this basic-app milestone.

## Phase 02: Subapp 1 · full app

Use the [overview](phase-02/README.md) for area status and handovers, the [phase allocation](../docs/planning/phase-02.md#task-allocation) for owners/tasks, and each spec's Work for progress. Completed contributions retain their original authors, branches, commits and checks.

| Spec                                          | Area                         | Owners                                                                                                                                     |
| --------------------------------------------- | ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------ |
| [01](phase-02/01-shared-design.md)            | Shared design                | @Tammzz                                                                                                                                    |
| [02](phase-02/02-data-foundation.md)          | Data foundation              | @Bhavan                                                                                                                                    |
| [03](phase-02/03-accounts-profiles.md)        | Accounts and profiles        | @Tara: storage contribution. @Tammzz: accounts/registration/MVC. @Bhavan: profile deletion                                                 |
| [04](phase-02/04-booking-management.md)       | Booking management           | @Bhavan: service, saves and list queries. @Tara: booking journey checks. @Tammzz: cancellation and MVC                                     |
| [05](phase-02/05-participation-attendance.md) | Participation and attendance | @Bhavan: discovery/joining/invitations and participant/attendance data access. @Tara: models/migration and attendance/ending. @Tammzz: MVC |
| [06](phase-02/06-booking-chat.md)             | Booking chat                 | @Bhavan: backend. @Tammzz: MVC                                                                                                             |
## Phase 03: Subapp 2 · full app

Use the [overview](phase-03/README.md) for area status and handovers, the [phase allocation](../docs/planning/phase-03.md#task-allocation) for owners/tasks, and each spec's Work for progress. The [Phase 03 plan](../docs/planning/phase-03.md) holds the decisions and the build order.

| Spec                                         | Area                        | Owners                                                                    |
| -------------------------------------------- | --------------------------- | ------------------------------------------------------------------------- |
| [01](phase-03/01-foundation.md)              | Foundation and API contract | @Bhavan: API project and contract. @Tammzz: client project                |
| [02](phase-03/02-accounts-authentication.md) | Accounts and authentication | @Bhavan: JWT and account endpoints. @Tammzz: thin slice and account pages |
| [03](phase-03/03-rooms-bookings.md)          | Rooms and bookings          | @Bhavan: endpoints. @Tammzz: pages                                        |
| [04](phase-03/04-activities-joining.md)      | Activities and joining      | @Bhavan: endpoints. @Tammzz: pages                                        |
| [05](phase-03/05-chat.md)                    | Booking chat                | @Bhavan: endpoints. @Tammzz: Chat tab                                     |
| [06](phase-03/06-invitations.md)             | Invitations                 | @Bhavan: endpoints. @Tammzz: pages                                        |
| [07](phase-03/07-attendance-ending.md)       | Attendance and ending       | @Bhavan: endpoints. @Tammzz: attendance card                              |
| [08](phase-03/08-subapp1-unit-tests.md)      | Subapp 1 backend unit tests | @Tara                                                                     |
| [09](phase-03/09-colour-palette.md)          | Colour palette              | @Tammzz                                                                   |

The [full project checklist](../docs/planning/FULL_PROJECT_CHECKLIST.md) tracks work carried over from the basic app and ideas still deferred.
