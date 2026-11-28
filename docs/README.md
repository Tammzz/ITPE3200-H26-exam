# Documentation guide

Where each document is, what it holds and which part of the project it belongs to.

## Delivery map

| Phase | Delivery             | Boundary                                                                                                  |
| ----- | -------------------- | --------------------------------------------------------------------------------------------------------- |
| 01    | Subapp 1 · basic app | Early MVC progress delivery for TA feedback. Its implementation and checks are historical evidence.       |
| 02    | Subapp 1 · full app  | Final MVC delivery, including design, backend development, views, integration and verification. Complete. |
| 03    | Subapp 2 · full app  | The same full product through React and a separate .NET API. In progress.                                 |

The final subapps share features, behaviour and design. Their architecture differs. In older notes, V1 means the basic app and V2 means the full MVC app. Design and preparation are tasks within Phase 02, not the name or limit of that phase.

## Documents

Use `product/` for scope, `design/` for design decisions, `planning/` for plans/backlog, `reviews/` for team proposals and feedback, `quality/` for delivery evidence and `meetings/` for meeting records. Task specs live in `specs/`.

How we work with them:

- **Plan first:** each phase starts with a plan that sets the scope, the owners and the quality gate.
- **Develop open decisions in reviews:** use the [decision guide](reviews/README.md). Give each question an ID, prepare a proposal for the team and link it from the affected specs.
- **Record work in specs:** use the [spec template](../specs/TEMPLATE.md). Related tasks may share one, with each contribution listed in the phase allocation. Tick checks only after running them.
- **Close the phase:** the team reviews the result against the gate. Carry unfinished work into the full project checklist.

### Which document owns each fact

| Fact                                        | Authoritative home                                                                                                                                                                                                                                              |
| ------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Running the app and default accounts        | [Root README](../README.md)                                                                                                                                                                                                                                     |
| Documentation, development and branch rules | This guide. [Spec rules](../specs/README.md), the [template](../specs/TEMPLATE.md) and [review rules](reviews/README.md) define formats, IDs and statuses                                                                                                       |
| Product scope                               | [Product](product/PRODUCT.md)                                                                                                                                                                                                                                   |
| Visual rules and screen structure           | [Design](design/DESIGN.md), its [references](design/DESIGN_REFERENCES.md) and approved Figma sources                                                                                                                                                            |
| Owners and delivery gates                   | The [Phase 01](planning/phase-01.md), [Phase 02](planning/phase-02.md) and [Phase 03](planning/phase-03.md) plans                                                                                                                                               |
| Current behaviour and checks                | The implementing [spec](../specs/README.md), which owns the current feature contract                                                                                                                                                                            |
| Proposals, outcomes and reasons             | The [review and decision register](reviews/README.md). Before a spec exists, the approved review holds the feature contract. Once transferred, keep its outcome/reason and task links; keep each demo table in one linked home                                  |
| Task progress and evidence                  | Work and Checks in the spec. The [phase overview](../specs/phase-02/README.md) lists area status and cross-spec handovers; it does not duplicate task checkboxes. Input dependencies stay beside each Work task                                                 |
| Demo data                                   | [Profiles](reviews/authentication-review.md#student-profiles), [sample bookings](reviews/student-profile-review.md#sample-bookings) (owners, titles and activity labels), and [courses](reviews/activity-search-review.md#d04). Seed code owns implemented data |
| Deferred and unassigned work                | [Full-project checklist](planning/FULL_PROJECT_CHECKLIST.md)                                                                                                                                                                                                    |
| Historical evidence                         | [Meetings](meetings/2026-10-22.md), [Phase 01 specs](../specs/README.md#phase-01-subapp-1--basic-app), [accessibility](quality/phase-01/ACCESSIBILITY.md) and [usability findings](quality/phase-01/HEURISTIC_EVALUATION.md)                                    |

Each document needs a purpose, its phase and scope, and a short summary with direct links. Keep detailed rules and tables in their named home. Read that source before changing a summary.

Link every new shared document from its parent guide or relevant index. Review filenames use `<topic>-review.md`.

A new file or meeting note does not override a current contract. Change a settled rule through an explicit decision, identify what it replaces and update the affected spec and summaries in the same commit. Resolve conflicting claims before implementation. Preserve historical results with their source ref and milestone scope.

## How the phases are kept apart

- Phase 01 records the early milestone. Clarify its labels when needed, but keep the original implementation scope, results and remaining checks intact.
- Phase 02 delivers the full MVC app.
- Phase 03 delivers the React/API app. Its plan is a proposal under team review, including a scope check against the course brief. Implementation needs the approved plan.
- Whole-project documents grow with the project. They are updated in every phase.
- The checklist connects the phases. Replace picked-up feature checkboxes with spec links; track their progress in the spec.
- Personal notes stay on each member's machine and are not in Git.
- Shared docs describe the project. Keep personal workflow, checkout state and uncommitted-work details in personal notes.

## Development

The [root README](../README.md#install-and-run) covers running the app and resetting its sample data. Run these commands from `Subapp-1`.

### Database and migrations

SQLite stores the data in `Subapp-1/BookingRoom.db` (Git-ignored, with its `-shm` and `-wal` files). At startup, `Database.Migrate()` applies pending migrations. `DBInit` then adds sample rooms and bookings only when there are no rooms, and creates any missing default accounts. Existing data is kept. The sample bookings, with their owners and titles, are listed in the [sample-booking table](reviews/student-profile-review.md#sample-bookings).

- Run `dotnet tool restore` on first setup and when `dotnet-tools.json` changes.
- Pull shared changes before adding a migration. After changing an entity or DbContext, run `dotnet ef migrations add <name>` with a descriptive name.
- Remove the latest unapplied migration with `dotnet ef migrations remove`, rather than deleting its files.

Reset the database only to refresh sample data or to replace an old `EnsureCreated()` database whose data is no longer needed. Back up any bookings you want to keep. Normal pulls and schema updates use migrations. An old `EnsureCreated()` database has no data-preserving conversion; see [spec 02](../specs/phase-02/02-data-foundation.md#requirements-and-contracts) before replacing one.

### Testing on a throwaway database

To test without touching your own database, run a second instance on a throwaway one (create the folder first):

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5266 --ConnectionStrings:RoomBookingDbContextConnection="Data Source=C:/Temp/room-booking-check.db"
```

### Styles

[Design](design/DESIGN.md#building-the-css) explains how to rebuild the Tailwind CSS.

## Branches

Use `main` for integration. Each person keeps one reusable branch per type for their area of work and merges it through a pull request. Allocation and specs record ownership and checks.

### Naming and reusing branches

Use `<type>/<area>`:

| Type       | Use                                       | Example                  |
| ---------- | ----------------------------------------- | ------------------------ |
| `feature/` | New app functionality                     | `feature/mvc-pages`      |
| `fix/`     | Bug fixes                                 | `fix/mvc-pages`          |
| `docs/`    | Documentation changes                     | `docs/phase-02-planning` |
| `chore/`   | Tooling, setup and workspace housekeeping | `chore/workspace`        |

- Use lowercase words separated by hyphens. Keep one slash between the type and area.
- Name the area of work, not a single task or the person. Add `mvc`, `react` or `api` only to avoid ambiguity.
- Reuse your branch for the next piece of work of the same type and area. Create a new branch only for a new area, and do not push to someone else's branch.
- After a pull request merges, bring the branch up to date before reusing it: `git switch <branch>`, then `git pull origin main`. A merged branch is behind `main`, so this only moves it forward.
- One pull request can carry several tasks from the same branch. Name each task in its commits and in the pull request description.
- Figma-only work stays in Figma. Commit its spec/status updates on a `docs/` branch. Use `feature/` branches for app implementation.
- Reserve the bare type names. A branch named `docs` blocks `docs/<area>` in the same local or remote namespace.
- Start a new branch from updated `main`. Check local/remote names before creating or renaming branches, without overwriting existing work.
- Renaming or removing published branches needs coordination with their owner.
- Retire a branch when its owner stops using it, after confirming its tip is included in `main` and no open pull request uses it. Branches created before this convention are retired the same way. Keep their names in the specs as historical evidence.
- Update this inventory when a branch is created, renamed, merged or retired. Update the relevant spec's Branches field when a task's branch changes.
- Recheck the tables when creating or switching branches, at the end of each task on the branch and before committing. Include affected specs, phase documents and other documentation in the same commit as the work. Prepare these updates before pushing, with any planned push or merge clearly marked as pending.

These prefixes are our team convention. GitHub's [branch workflow guidance](https://docs.github.com/en/get-started/using-github/github-flow) recommends short-lived branches. We reuse branches per owner and area instead, to keep this list short, and update them from `main` after each merge. Its [naming guide](https://docs.github.com/en/get-started/using-git/dealing-with-special-characters-in-branch-and-tag-names) explains slash-separated names.

### Existing branches

This inventory includes agreed branches awaiting publication. **Merged** means the tip is included in shared `main`; specs record checks/review separately. Check published branches before starting:

```powershell
git fetch origin
git branch -r
```

#### Integration

| Branch | Purpose                    | State                                                         |
| ------ | -------------------------- | ------------------------------------------------------------- |
| `main` | Shared integration branch. | Default branch. Receives reviewed work through pull requests. |

#### Features (`feature/`)

| Branch                                 | Purpose                                                                                                                                                                                                                                                      | State                                                                                                                                                                                                                                                                         |
| -------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `feature/auth-design`                  | Earlier working branch for auth-design documentation.                                                                                                                                                                                                        | Retired from the plan. Documentation continues on `docs/phase-02-planning`.                                                                                                                                                                                                   |
| `feature/student-profile-backend`      | Student/Identity storage foundation under spec 03, contributed by @Tara.                                                                                                                                                                                     | Included in shared `main` at `4e5db12`. Build and manual fresh/upgrade database checks pass. Remaining profile work continues separately.                                                                                                                                     |
| `feature/account-backend`              | Account operations, sessions, demo seeding, profile reads/updates and Student creation (spec 03), owned by @Tammzz.                                                                                                                                          | S03T03 merged through PR #12 at `0ea6c78`. S03T04–S03T07 included in `main` at `1771d8e`. Service checks pass.                                                                                                                                                                |
| `feature/auth-mvc`                     | Account and profile views and controllers (spec 03), owned by @Tammzz.                                                                                                                                                                                       | Merged to `main` through PR #33 at `7a93df4`.                                                                                                                                                                                                                                 |
| `feature/booking-access`               | Sign-in on the booking pages, booking access for organisers and members, and organiser names from profiles (spec 03), owned by @Tammzz.                                                                                                                      | Merged to `main` through PR #35, together with `fix/account-pages-figma`.                                                                                                                                                                                                     |
| `feature/participant-data-access`      | Participant data access, Student email lookup, invitation operations and the organiser's participant row, owned by @Bhavan.                                                                                                                                  | Merged to `main` through PR #11 at `4bfbb77`. Attendance and remaining feature work continue under the specs.                                                                                                                                                                 |
| `feature/attendance-membership-models` | Attendance records and membership storage (spec 05), owned by @Tara.                                                                                                                                                                                         | Merged to `main` through PR #15 at `89a626f`. Spec 05 updates followed through PR #16 at `2b17cdf`.                                                                                                                                                                           |
| `feature/sample-owner-mapping`         | Links the sample bookings to their demo owners (spec 02), owned by @Bhavan.                                                                                                                                                                                  | Merged to `main` through PR #13 at `82b1d0c`.                                                                                                                                                                                                                                 |
| `feature/student-booking-lists`        | My bookings and Dashboard data for the signed-in student (spec 04), owned by @Bhavan.                                                                                                                                                                        | Merged to `main` through PR #14 at `4ff8f40`.                                                                                                                                                                                                                                 |
| `feature/attendance-data-access`       | Attendance data access and the remaining participant methods (spec 05), owned by @Bhavan.                                                                                                                                                                    | Merged to `main` through PR #20 at `ba6ff81`.                                                                                                                                                                                                                                 |
| `feature/activity-search`              | Activity fields, labels and activity search (spec 05), owned by @Bhavan.                                                                                                                                                                                     | Merged to `main` through PR #21 at `052a8c6`.                                                                                                                                                                                                                                 |
| `feature/joining`                      | Joining Public bookings and rejoining after check-out (spec 05), owned by @Bhavan.                                                                                                                                                                           | Merged to `main` through PR #23 at `ed03f27`.                                                                                                                                                                                                                                 |
| `feature/booking-saves`                | Full-app booking creation and editing, with D08 edit rules and initial invitations (spec 04), owned by @Bhavan.                                                                                                                                              | Merged to `main` through PR #25 at `250fb3e`.                                                                                                                                                                                                                                 |
| `feature/booking-chat`                 | Message validation and data access (spec 06), owned by @Bhavan.                                                                                                                                                                                              | Merged to `main` through PR #26 at `4371235`.                                                                                                                                                                                                                                 |
| `feature/chat-operations`              | Chat operations and permissions (spec 06), owned by @Bhavan.                                                                                                                                                                                                 | Merged to `main` through PR #27 at `0aa3b96`.                                                                                                                                                                                                                                 |
| `feature/profile-deletion`             | Profile deletion (spec 03), owned by @Bhavan.                                                                                                                                                                                                                | Merged to `main` through PR #29 at `799a5f8`.                                                                                                                                                                                                                                 |
| `feature/check-in-rules-release`       | Check-in, check-out, organiser handover, ending and automatic release (spec 05), owned by @Tara.                                                                                                                                                             | Merged to `main` through PR #30 at `e3778f7`.                                                                                                                                                                                                                                 |
| `feature/after-ending-updates`         | Invitation checks after stored endings (spec 05) and the due-release check in profile deletion (spec 03), owned by @Bhavan.                                                                                                                                  | Merged to `main` through PR #31 at `eb5522d`.                                                                                                                                                                                                                                 |
| `feature/booking-cancellation`         | Booking cancellation (spec 04), taken over from @Tara, owned by @Tammzz.                                                                                                                                                                                     | Merged to `main` through PR #32 at `bd63c1e`.                                                                                                                                                                                                                                 |
| `feature/sample-members-seed`          | Sample members, invitations and messages on new databases (spec 02), owned by @Bhavan.                                                                                                                                                                       | Merged to `main` through PR #34 at `9448765`.                                                                                                                                                                                                                                 |
| `feature/mvc-pages`                    | Reusable branch for the MVC pages (specs 04–06), owned by @Tammzz. Holds the S04T07 follow-up from `fix/organiser-busy-message`, the chat pages (S06T03), the discovery, joining and invitation pages (S05T08) and the attendance and ending pages (S05T09). | The S04T07 follow-up and S06T03 merged to `main` through PR #38 at `3829862`, S05T08 and S05T09 through PR #39, and the student suggestion menu (S05T11) with the Phase 02 close-out through PR #42 at `78dcc82`. Reused for the next MVC pages after `git pull origin main`. |
| `feature/booking-pages`                | Booking steps, booking page with Overview and Members, Edit booking, Cancel booking, My bookings and the selection-unavailable pages (spec 04), owned by @Tammzz.                                                                                            | Merged to `main` through PR #36.                                                                                                                                                                                                                                              |
| `feature/organiser-busy-check`         | Organiser-busy check when creating a booking (spec 04, D20), owned by @Bhavan.                                                                                                                                                                               | Merged to `main` through PR #37 at `fd1045e`.                                                                                                                                                                                                                                 |
| `feature/student-suggestions`          | Student suggestions under Invite students, found by the start of an email (spec 05, D21), owned by @Bhavan.                                                                                                                                                  | Merged to `main` through PR #40 at `9c0442c`.                                                                                                                                                                                                                                 |
| `feature/api`                          | Reusable branch for the Subapp 2 API (Phase 03 specs 01–07), owned by @Bhavan. Holds the API project from the copied Subapp 1 backend (S01T01) and the API contract (S01T02).                                                                                | The API project (S01T01) merged to `main` through PR #44 at `36b2b3d`, and the API contract (S01T02) through PR #45 at `88a0c1b`.                                                                                                                                             |
| `feature/api-jwtauth`                  | JWT sign-in, the token check and the account and profile endpoints of the Subapp 2 API (Phase 03 spec 02, S02T01), owned by @Bhavan.                                                                                                                         | Merged to `main` through PR #46 at `c58aa0a`.                                                                                                                                                                                                                                 |
| `feature/api-rooms`                    | Room search, the room page, the availability check and the room, location and activity options of the Subapp 2 API (Phase 03 spec 03, S03T01), owned by @Bhavan.                                                                                             | Merged to `main` through PR #47 at `8d735d7`.                                                                                                                                                                                                                                 |
| `feature/api-bookings`                 | My bookings, the booking page, Review and Confirm booking, Edit booking and Cancel booking in the Subapp 2 API (Phase 03 spec 03, S03T02), owned by @Bhavan.                                                                                                 | Merged to `main` through PR #48 at `6898cab`.                                                                                                                                                                                                                                 |
| `feature/api-activities`               | Join a room's activity search and preview, joining and the Members tab in the Subapp 2 API (Phase 03 spec 04, S04T01), owned by @Bhavan.                                                                                                                     | Merged to `main` through PR #49 at `e4d647c`.                                                                                                                                                                                                                                 |
| `feature/api-chat`                     | Reading, sending, editing and deleting chat messages in the Subapp 2 API (Phase 03 spec 05, S05T01), owned by @Bhavan.                                                                                                                                       | Merged to `main` through PR #50 at `e1f0ea3`.                                                                                                                                                                                                                                 |
| `feature/api-invitations`              | Inviting students, the student suggestions, the invitation list, and accepting and declining invitations in the Subapp 2 API (Phase 03 spec 06, S06T01), owned by @Bhavan.                                                                                   | Merged to `main` through PR #51 at `9cad6b1`.                                                                                                                                                                                                                                 |
| `feature/api-attendance`               | Check-in, check-out, End booking and the attendance card in the Subapp 2 API (Phase 03 spec 07, S07T01), owned by @Bhavan.                                                                                                                                   | Merged to `main` through PR #52 at `7b231f2`.                                                                                                                                                                                                                                 |

#### Fixes (`fix/`)

| Branch                       | Purpose                                                                                                                                                                                                                                                            | State                                                                                                                        |
| ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------------------------------- |
| `fix/error-page-wording`     | Error-page wording after a failed form post ([D11](reviews/README.md#p02-d11), spec 04), screen-reader-only result counts and the review page note (spec 01), owned by @Tammzz.                                                                                    | Merged to `main` through PR #17 at `a151cce` and PR #19 at `d64f893`. Deleted.                                               |
| `fix/room-occupied-ending`   | Room occupancy ignores attendance records from bookings past their end time (spec 05), owned by @Bhavan.                                                                                                                                                           | Merged to `main` through PR #22 at `9b100b4`.                                                                                |
| `fix/reserve-note`           | Removes "Nothing is reserved yet." from new bookings and keeps the note only while a booking is edited (spec 01), owned by @Tammzz.                                                                                                                                | Merged to `main` at `92f1346`. Deleted.                                                                                      |
| `fix/attendance-ending`      | Ending fixes after PR #30: no EarlyEndedUtc for scheduled endings, check-out by attendance record, early check-in during other bookings, End booking only after the start, memberships kept on ending and sample bookings excluded (spec 05), owned by @Tammzz.    | Merged to `main` at `5a2dd4f`, without a pull request.                                                                       |
| `fix/account-pages-figma`    | Account pages matched to Figma after the S03T08 visual check: 404 page, Dashboard banner and Next booking, 520px tablet dialogs, focus after Clear year, and the mobile and tablet header and back row lined up with the page content (spec 03), owned by @Tammzz. | Merged to `main` through PR #35. Branched from `feature/booking-access`, so the pull request also carried the S03T10 commit. |
| `fix/organiser-busy-message` | Shows the organiser-busy result (D20) on the booking steps and lines Cancel up with the date and time fields, as in Figma (spec 04, S04T07), owned by @Tammzz.                                                                                                     | Merged to `main` through PR #38 at `3829862`, carried by `feature/mvc-pages`. Retired.                                       |

#### Documentation (`docs/`)

| Branch                          | Purpose                                                                            | State                                                                                                                                                                                                  |
| ------------------------------- | ---------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `docs/phase-02-planning`        | Phase 02 specs, backend proposals, decisions, task references and Figma evidence.  | Merged to `main` at `ab26c7a` without a pull request, through PR #18 at `8c1fd25` and at `ee76d5f`. Updated from `main` at `bd63c1e`.                                                                  |
| `docs/booking-deletion`         | Booking-deletion and early-ending review from Bhavan.                              | Merged to `main` through PR #10 at `0a7c1f2`. Its rules are recorded in the current reviews and specs.                                                                                                 |
| `docs/spec-02-checks-db`        | Spec 02 startup, migration and relationship checks, owned by @Bhavan.              | Merged to `main` through PR #28 at `e24e558`.                                                                                                                                                          |
| `docs/attendance-merge-records` | Records the attendance ending fixes and PR #31 as merged.                          | Merged to `main` at `7dfe05c` without a pull request.                                                                                                                                                  |
| `docs/chat-verification`        | Chat and historical access verification (spec 06, S06T04), owned by @Bhavan.       | Merged to `main` through PR #41 at `f0dcd0d`.                                                                                                                                                          |
| `docs/phase-03-planning`        | Phase 03 planning: the Subapp 2 plan proposal and its decisions, owned by @Tammzz. | The plan merged to `main` at `50556ac`, the Phase 03 specs through PR #43 and the colour palette spec at `d37fa47`, without a pull request. The S09T01 and S09T02 Figma records merged through PR #53. |

#### Housekeeping (`chore/`)

| Branch                       | Purpose                                                                                   | State                                                                                                             |
| ---------------------------- | ----------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------- |
| `chore/project-organisation` | Documentation layout, spec template, branch conventions and Figma workspace organisation. | Repository organisation merged via `eeea5ef`. Figma organisation and documentation merged to `main` at `2f22177`. |

#### Legacy names

These branches predate the naming convention. Keep their names while the work is active unless a rename is agreed with the owner.

| Branch                          | Purpose                                                                 | State                                                                                                                  |
| ------------------------------- | ----------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------- |
| `participants-students-message` | Message/participant mapping, migration and new sample titles (spec 02). | Merged to `main` through PR #9 at `26f5f60`. Sample-owner mapping followed on `feature/sample-owner-mapping` (PR #13). |
