# Specs

A spec records scope, owners, implementation and checks. Related tasks may share a spec, with each contribution listed separately in the phase allocation.

Number shared specs consecutively within each phase. Personal plans stay outside this index and numbering.

Use spec numbers in the allocation and task IDs for individual Work items. Label unwritten work (spec needed). Follow the [document authority rules](../docs/README.md#which-document-owns-each-fact).

A checked Work item means its deliverable exists. Checks record verification separately; checking Work does not pass them. A spec can be Implemented while checks remain outstanding. Phase acceptance comes from its delivery gate.

## Task numbering

- Work items use `S05T01`: spec 05, task 01. Keep the checkbox beside the ID.
- Use one task per deliverable, such as auth wireframes or profile persistence. Revisions, corrections and implementation details belong inside that task, not in new checklist items.
- Omit the final full stop on task checkboxes. Keep punctuation between sentences.
- Spec numbers restart per phase. Use `P02-S05T01` when referring across phases.
- Number tasks consecutively within each spec, starting at T01, in the Work checklist's execution order
- After adding, removing, splitting, combining or reordering tasks, renumber the list and update every affected ID, anchor and reference in the same commit
- In Work, add linked prerequisites in brackets, such as `(depends on S06T02)`. Include unresolved decision IDs where relevant. Tasks can progress in parallel; the overview table explains later integration dependencies.
- Each task has an anchor such as `#s05t01`. The phase overview links to those anchors and summarises cross-spec handovers.
- Update checkbox states in the spec and overview together. Checks stay under Checks; they do not receive a second set of task IDs.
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

- **Owner / Owners:** name each person's part. Shared specs may use Owners with a contribution list.
- **Status:** use `Planned`, `In progress` or `Implemented` for code, design and QA. Implemented means built. Checks and acceptance remain separate.
- **Branches:** list the task's source branches, including branches already merged. Use the [branch naming convention](../docs/README.md#naming-new-branches) for new branches and record an actual rename here. A later documentation update on another branch does not change the source branch. If it is unknown, write `Not recorded`.
- **Integration:** say `Merged to main`, `Partly merged to main` or `Not merged to main`, with `main` in backticks. For a partial merge, identify what remains on the source branch. Include PR numbers when known. Record phase acceptance in the shared phase plan.
- **Outstanding:** omit while Planned. Add once In progress to summarise remaining work and link to its checklist. For Implemented specs, keep pending/deferred checks visible or write `None` when nothing remains.

Keep build results, commits and checklists in the body. Intro edits do not mark checks as passed. Preserve Phase 01's historical scope and results.

## Body sections

Use the same core headings, in this order:

| Section | What belongs here |
| --- | --- |
| Scope | Outcome, phase, owner boundaries and exclusions that matter. Link the allocation. |
| Requirements and contracts | Agreed behaviour, inputs/results, dependencies and failure cases. Use task-specific subheadings only where useful. |
| Work | Implementation steps and progress, with source commits or design evidence. Keep checks below. |
| Checks | Acceptance criteria, recorded results, limitations and independent owner review. |

Keep contributor review/testing reminders in the spec's Checks section. Do not repeat them in ownership, Scope, Outstanding, phase gates or branch tables.

Add **Open decisions** only for unresolved questions. Use the IDs and review links in the [decision guide](../docs/reviews/README.md), naming who needs to respond and what work is blocked. Develop proposals in reviews rather than repeating them across specs. Add **References** only for useful sources not already linked in the text. Small completed specs may omit Work when Requirements and contracts already records the implementation. Keep historical ownership and evidence sections where merging them would obscure contributions.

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

Start with the [Phase 02 spec overview](phase-02/README.md) for the task checklist and dependencies. The [phase allocation](../docs/planning/phase-02.md#task-allocation) groups those tasks by owner and project area. Specs hold requirements, branches, commits and checks. Further features need specs before implementation.

| Spec                                                | Task                                 | Owner   |
| --------------------------------------------------- | ------------------------------------ | ------- |
| [01](phase-02/01-full-project-figma-tammzz.md)       | Shared full-app Figma design          | @Tammzz |
| [02](phase-02/02-database-migrations-bhavan.md)      | Database migrations                  | @Bhavan |
| [03](phase-02/03-booking-service-bhavan.md)          | Booking service                      | @Bhavan |
| [04](phase-02/04-message-and-participants-bhavan.md) | Message and participant models | @Bhavan |
| [05](phase-02/05-authentication-authorisation-tammzz.md) | Authentication and authorisation | @Tammzz |
| [06](phase-02/06-student-profile-backend-tara.md) | Student profile backend | @Tara: storage. @Tammzz: registration Student creation. @Bhavan/@Tammzz: other profile work. |
| [07](phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md) | Activity discovery, joining and invitations | @Bhavan: backend. @Tammzz: MVC integration. |

Spec 01 covers the shared full-app design. Specs 02–04 record backend commits, pending runtime checks and @Bhavan's review.

Spec 05 covers account operations, sessions and auth MVC under @Tammzz. Spec 06 covers Student persistence and profile deletion; spec 04 covers domain relationships and owner mapping. The [auth review](../docs/reviews/authentication-review.md) and [Student review](../docs/reviews/student-profile-review.md) hold the detailed rules and demo data. D01 registration feedback is approved and included in spec 05. @Tammzz owns Student creation/validation for registration. Profile reads/updates and deletion still need individual owners.

[Spec 07](phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md) covers participant data access and the discovery, joining and invitation features. Attendance/ending and chat still need specs.

Cross-spec sequencing lives in the overview rather than inside an individual spec.

## Phase 03: Subapp 2 · full app

The [Phase 03 outline](../docs/planning/phase-03.md) records the same full product with React and a separate .NET API. No implementation tasks are assigned yet. Use Phase 03 specs for that work once the team approves its plan.

The [full project checklist](../docs/planning/FULL_PROJECT_CHECKLIST.md) tracks work carried over from the basic app and ideas still deferred.
