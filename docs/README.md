# Documentation guide

Where each document is, what it holds and which part of the project it belongs to.

## Delivery map

| Phase | Delivery              | Boundary                                                                                                     |
| ----- | --------------------- | ------------------------------------------------------------------------------------------------------------ |
| 01    | Subapp 1 · basic app | Early MVC progress delivery for TA feedback. Its implementation and checks are historical evidence.          |
| 02    | Subapp 1 · full app  | Final MVC delivery, including design, backend development, views, integration and verification. In progress. |
| 03    | Subapp 2 · full app  | The same full product through React and a separate .NET API. Implementation has not started.                 |

The final subapps share features, behaviour and design. Their architecture differs. In older notes, V1 means the basic app and V2 means the full MVC app. Design and preparation are tasks within Phase 02, not the name or limit of that phase.

## Documents

Use `product/` for scope, `design/` for design decisions, `planning/` for plans/backlog, `reviews/` for team proposals and feedback, `quality/` for delivery evidence and `meetings/` for meeting records. Task specs live in `specs/`.

How we work with them:

- **Plan first:** each phase starts with a plan that sets the scope, the owners and the quality gate.
- **Record work in specs:** use the [spec template](../specs/TEMPLATE.md). Related tasks may share one, with each contribution listed in the phase allocation. Tick checks only after running them.
- **Close the phase:** the team reviews the result against the gate. Carry unfinished work into the full project checklist.

| Document                                                                                 | What it holds                                                                                                | Belongs to                                |
| ---------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------ | ----------------------------------------- |
| [README](../README.md)                                                                    | How to run the app, the Figma links and the current status.                                                  | The whole project                         |
| [PRODUCT.md](product/PRODUCT.md)                                                                  | What the product is for and what the current phase covers.                                                   | The whole project                         |
| [DESIGN.md](design/DESIGN.md), [DESIGN_REFERENCES.md](design/DESIGN_REFERENCES.md)                       | Design decisions and the Figma pages behind them.                                                            | The whole project                         |
| [HEURISTIC_EVALUATION.md](quality/phase-01/HEURISTIC_EVALUATION.md)                                        | Basic-app usability findings to review during full-app design.                                               | Phase 01 evidence and Phase 02 follow-ups |
| [ACCESSIBILITY.md](quality/phase-01/ACCESSIBILITY.md), `quality/phase-01/lighthouse/`                      | Basic-app accessibility checks and the original Lighthouse reports. New full-app journeys need fresh checks. | Phase 01 evidence                         |
| [planning/phase-01.md](planning/phase-01.md)                                                  | Early delivery scope, allocation and recorded quality gate.                                                  | **Phase 01: Subapp 1 · basic app** |
| [Specs 01 to 04](../specs/README.md#phase-01-subapp-1--basic-app), in `specs/phase-01/` | What was built and checked for the early delivery.                                                           | **Phase 01: Subapp 1 · basic app** |
| [planning/phase-02.md](planning/phase-02.md)                                                  | Full MVC scope, task boundaries, branch/commit evidence and quality gates.                                  | **Phase 02: Subapp 1 · full app**  |
| [Phase 02 Figma spec](../specs/phase-02/01-full-project-figma-tammzz.md)                  | Shared full-app journey decisions, component reuse and design verification.                                  | A design task within Phase 02             |
| [Phase 02 backend specs 02–04](../specs/README.md#phase-02-subapp-1--full-app)           | Migrations, booking service and draft message/participant models.                                            | Backend tasks within Phase 02             |
| [Phase 02 auth spec](../specs/phase-02/05-authentication-authorisation-tara-tammzz.md) | Account foundation, auth MVC integration, access rules, MVP limits and open contracts. | Auth planning within Phase 02 |
| [Auth group review](reviews/authentication-review.md) | Standalone account/security proposal, supplied demo profiles, journey rules and remaining group decisions. | Phase 02 review, not implementation evidence |
| [planning/phase-03.md](planning/phase-03.md)                                                  | React/API delivery scope and what must be agreed before implementation.                                      | **Phase 03: Subapp 2 · full app**  |
| [FULL_PROJECT_CHECKLIST.md](planning/FULL_PROJECT_CHECKLIST.md)                                    | Carried-over work, open decisions and deferred ideas.                                                        | Across the full-app deliveries            |
| [Meeting notes](meetings/2026-10-22.md), in `meetings/` | Discussion and task allocation. Carry confirmed decisions into the phase plan and task specs. Unresolved or conflicting notes remain questions. | Team coordination |

## How the phases are kept apart

- **Phase 01 records the early milestone.** Clarify its labels when needed, but keep the original implementation scope, results and remaining checks intact.
- **Phase 02 delivers the full MVC app.** Follow its allocation and final gate. Finishing a design/backend task does not finish the phase.
- **Phase 03 delivers the React/API app.** Its scope is agreed. Detailed planning and implementation still need approval.
- **Whole-project documents grow with the project.** They are updated in every phase.
- **The checklist connects the phases.** Items link to the new phase's spec when picked up; completion remains unticked until the work is verified.
- **Personal notes** (`my-*.md`) stay on each member's machine and are not in Git.
- **Shared docs describe the project.** Keep personal workflow, checkout state and uncommitted-work details in personal notes.

## Branches

Use `main` for integration and a focused branch for related work. Allocation and specs record ownership and checks.

### Naming new branches

Use `<type>/<short-topic>`:

| Type         | Use                                       | Example                      |
| ------------ | ----------------------------------------- | ---------------------------- |
| `feature/` | New app functionality                     | `feature/booking-chat`     |
| `fix/`     | Bug fixes                                 | `fix/booking-overlap`      |
| `docs/`    | Documentation changes                     | `docs/phase-scope`         |
| `chore/`   | Tooling, setup and workspace housekeeping | `chore/project-organisation` |

- Use lowercase words separated by hyphens. Keep one slash between the type and topic.
- Name the task, not the person/tool. Add `mvc`, `react` or `api` only to avoid ambiguity.
- Use a new branch for unrelated work.
- Reserve the bare type names. A branch named `docs` blocks `docs/<topic>` in the same local or remote namespace.
- Start from updated `main`. Check local/remote names before creating or renaming branches, without overwriting existing work.
- Keep existing names while their work is active. Renaming or removing published branches needs coordination with their owner.
- Retire finished branches after confirming their tips are included in `main` and no open pull request uses them. Keep their source branch names in the specs as historical evidence.
- Update this inventory when a branch is created, renamed, merged or retired. Update the relevant spec's Branches field when its task branch changes.
- Recheck the tables when creating or switching branches, at the end of each task on the branch and before committing. Include affected specs, phase documents and other documentation in the same commit as the work. Prepare these updates before pushing, with any planned push or merge clearly marked as pending.

These prefixes are our team convention. GitHub's [branch workflow guidance](https://docs.github.com/en/get-started/using-github/github-flow) recommends short, descriptive task branches. Its [naming guide](https://docs.github.com/en/get-started/using-git/dealing-with-special-characters-in-branch-and-tag-names) explains slash-separated names.

### Existing branches

This inventory includes agreed branches awaiting publication. **Merged** means the tip is included in shared `main`; specs record checks/review separately. Check published branches before starting:

```powershell
git fetch origin
git branch -r
```

#### Integration

| Branch | Purpose | State |
| --- | --- | --- |
| `main` | Shared integration branch. | Default branch. Receives reviewed work through pull requests. |

#### Features (`feature/`)

| Branch | Purpose | State |
| --- | --- | --- |
| None | — | No listed task branches. |

#### Fixes (`fix/`)

| Branch | Purpose | State |
| --- | --- | --- |
| None | — | No listed task branches. |

#### Documentation (`docs/`)

| Branch | Purpose | State |
| --- | --- | --- |
| `docs/phase-02-planning` | Phase 02 plan, allocation, task specs and auth review, plus the Phase 03 outline. | Planning merged to `main` at `977629e`. Implementation and unresolved decisions remain in the task specs. |

#### Housekeeping (`chore/`)

| Branch | Purpose | State |
| --- | --- | --- |
| `chore/project-organisation` | Documentation layout, spec template, branch conventions and Figma workspace organisation. | Repository organisation merged to `main` via `eeea5ef`. Figma organisation implemented. Independent review and integration of its documentation update remain pending. |

#### Legacy names

These branches predate the naming convention. Keep their names while the work is active unless a rename is agreed with the owner.

| Branch | Purpose | State |
| --- | --- | --- |
| `participants-students-message` | Draft message and booking-participant models. | Unmerged. Waiting for Student integration and agreed contracts. |
