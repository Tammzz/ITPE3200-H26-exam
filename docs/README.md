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
- **Develop open decisions in reviews:** use the [decision guide](reviews/README.md). Give each question an ID, prepare a proposal for the team and link it from the affected specs.
- **Record work in specs:** use the [spec template](../specs/TEMPLATE.md). Related tasks may share one, with each contribution listed in the phase allocation. Tick checks only after running them.
- **Close the phase:** the team reviews the result against the gate. Carry unfinished work into the full project checklist.

### Which document owns each fact

| Fact                              | Authoritative home                                                                                                                                                                                                                                                                |
| --------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Running the app                   | [Root README](../README.md)                                                                                                                                                                                                                                                        |
| Documentation and branch rules    | This guide. [Spec rules](../specs/README.md), the [template](../specs/TEMPLATE.md) and [review rules](reviews/README.md) define formats, IDs and statuses                                                                                                                            |
| Product scope                     | [Product](product/PRODUCT.md)                                                                                                                                                                                                                                                      |
| Visual rules and screen structure | [Design](design/DESIGN.md), its [references](design/DESIGN_REFERENCES.md) and approved Figma sources                                                                                                                                                                                |
| Owners and delivery gates         | The [Phase 01](planning/phase-01.md), [Phase 02](planning/phase-02.md) and [Phase 03](planning/phase-03.md) plans                                                                                                                                                                    |
| Current behaviour and checks      | The implementing [spec](../specs/README.md), which owns the current feature contract                                                                                                                                                                       |
| Proposals, outcomes and reasons   | The [review and decision register](reviews/README.md). Before a spec exists, the approved review holds the feature contract. Once transferred, keep its outcome/reason and task links; keep each demo table in one linked home                                                                                                                                        |
| Task progress and evidence        | Work and Checks in the spec. The [phase overview](../specs/phase-02/README.md) lists area status and cross-spec handovers; it does not duplicate task checkboxes. Input dependencies stay beside each Work task                                                                                                                                                |
| Demo data | [Profiles](reviews/authentication-review.md#student-profiles), [sample bookings](reviews/student-profile-review.md#sample-bookings) (owners, titles and activity labels), and [courses](reviews/activity-search-review.md#d04). Seed code owns implemented data |
| Deferred and unassigned work      | [Full-project checklist](planning/FULL_PROJECT_CHECKLIST.md)                                                                                                                                                                                                                       |
| Historical evidence               | [Meetings](meetings/2026-10-22.md), [Phase 01 specs](../specs/README.md#phase-01-subapp-1--basic-app), [accessibility](quality/phase-01/ACCESSIBILITY.md) and [usability findings](quality/phase-01/HEURISTIC_EVALUATION.md)                                                          |

Each document needs a purpose, its phase and scope, and a short summary with direct links. Keep detailed rules and tables in their named home. Read that source before changing a summary.

Link every new shared document from its parent guide or relevant index. Review filenames use `<topic>-review.md`.

A new file or meeting note does not override a current contract. Change a settled rule through an explicit decision, identify what it replaces and update the affected spec and summaries in the same commit. Resolve conflicting claims before implementation. Preserve historical results with their source ref and milestone scope.

## How the phases are kept apart

- Phase 01 records the early milestone. Clarify its labels when needed, but keep the original implementation scope, results and remaining checks intact.
- Phase 02 delivers the full MVC app.
- Phase 03 delivers the React/API app. Its scope is agreed. Detailed planning and implementation still need approval.
- Whole-project documents grow with the project. They are updated in every phase.
- The checklist connects the phases. Replace picked-up feature checkboxes with spec links; track their progress in the spec.
- Personal notes stay on each member's machine and are not in Git.
- Shared docs describe the project. Keep personal workflow, checkout state and uncommitted-work details in personal notes.

## Branches

Use `main` for integration and a focused branch for related work. Allocation and specs record ownership and checks.

### Naming new branches

Use `<type>/<short-topic>`:

| Type         | Use                                       | Example                        |
| ------------ | ----------------------------------------- | ------------------------------ |
| `feature/` | New app functionality                     | `feature/booking-chat`       |
| `fix/`     | Bug fixes                                 | `fix/booking-overlap`        |
| `docs/`    | Documentation changes                     | `docs/phase-scope`           |
| `chore/`   | Tooling, setup and workspace housekeeping | `chore/project-organisation` |

- Use lowercase words separated by hyphens. Keep one slash between the type and topic.
- Name the task, not the person/tool. Add `mvc`, `react` or `api` only to avoid ambiguity.
- Use a new branch for unrelated work.
- Figma-only work stays in Figma. Commit its spec/status updates on a `docs/` branch. Use `feature/` branches for app implementation.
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

| Branch   | Purpose                    | State                                                         |
| -------- | -------------------------- | ------------------------------------------------------------- |
| `main` | Shared integration branch. | Default branch. Receives reviewed work through pull requests. |

#### Features (`feature/`)

| Branch                              | Purpose                                                                                                | State                                                                                                                                         |
| ----------------------------------- | ------------------------------------------------------------------------------------------------------ | --------------------------------------------------------------------------------------------------------------------------------------------- |
| `feature/auth-design`             | Earlier working branch for auth-design documentation.                                                  | Retired from the plan. Documentation continues on `docs/phase-02-planning`.                                      |
| `feature/student-profile-backend` | Student/Identity storage foundation under spec 03, contributed by @Tara.                               | Included in shared `main` at `4e5db12`. Build and manual fresh/upgrade database checks pass. Remaining profile work continues separately. |
| `feature/account-backend`         | Account operations, sessions, demo seeding and Student creation for registration (spec 03), owned by @Tammzz. | Planned. Not created. Uses Student storage from spec 03.                                                                                      |
| `feature/auth-mvc`                | Approved auth views/controllers under spec 03, owned by @Tammzz.                                       | Planned. Not created. Auth wireframes approved. Requires the relevant backend operations.                                                     |
| `feature/participant-data-access` | Participant data access and the invitation service under spec 05, plus the organiser's participant row (spec 04), owned by @Bhavan. | Published. Not included in shared `main`. Pull request planned once accepting and declining invitations are done. |

#### Fixes (`fix/`)

| Branch | Purpose | State                    |
| ------ | ------- | ------------------------ |
| None   | —      | No listed task branches. |

#### Documentation (`docs/`)

| Branch                     | Purpose                                                                                    | State                                                                                                                                     |
| -------------------------- | ------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------- |
| `docs/phase-02-planning` | Phase 02 specs, decisions, task references and Figma evidence. | Published through `491de69`, including the six-area spec consolidation and review updates. Integration with shared `main` is pending. |
| `docs/booking-deletion` | Booking-deletion and early-ending review from Bhavan. | Merged to `main` through PR #10 at `0a7c1f2`. Its rules are recorded in the current reviews and specs. |

#### Housekeeping (`chore/`)

| Branch                         | Purpose                                                                                   | State                                                                                                                                                              |
| ------------------------------ | ----------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `chore/project-organisation` | Documentation layout, spec template, branch conventions and Figma workspace organisation. | Repository organisation merged via `eeea5ef`. Figma organisation and documentation merged to `main` at `2f22177`. |

#### Legacy names

These branches predate the naming convention. Keep their names while the work is active unless a rename is agreed with the owner.

| Branch                            | Purpose                                       | State                                                           |
| --------------------------------- | --------------------------------------------- | --------------------------------------------------------------- |
| `participants-students-message` | Message/participant mapping, migration and new sample titles (spec 02). | Merged to `main` through PR #9 at `26f5f60`. Sample-owner mapping remains pending. |
