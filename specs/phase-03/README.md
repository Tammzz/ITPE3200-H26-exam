# Phase 03 spec overview

Ten specs cover Subapp 2, the Subapp 1 unit tests, the colour palette for Figma and Subapp 2, and the landing page for both apps. Each spec owns its Work checkboxes, requirements and checks. The [phase allocation](../../docs/planning/phase-03.md#task-allocation) links each person's tasks, and the [Phase 03 plan](../../docs/planning/phase-03.md) holds the decisions, the build order and the API contract outline.

Colour-coded dots show a task's readiness:

🟢 Ready to start

🟠 Waiting for an unfinished prerequisite or an unsettled decision/proposal

🔴 Rejected or deferred

The checkboxes record when a task is completed.

**Task progress:** 23/25 completed

**Available tasks:** 2

Available tasks are unchecked tasks marked 🟢. Update both counts after completing a session or task, or after adding a spec or spec task.

| Spec                                                             | Status      | Current boundary                                                                                                                                                                                                                                                                                                   |
| ---------------------------------------------------------------- | ----------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| [01: Foundation and API contract](01-foundation.md)              | Implemented | API project ([S01T01](01-foundation.md#s01t01)) and [API contract](api-contract.md) ([S01T02](01-foundation.md#s01t02)) merged through PRs #44 and #45, and the client project ([S01T03](01-foundation.md#s01t03)) through PR #53                                                                                  |
| [02: Accounts and authentication](02-accounts-authentication.md) | Implemented | JWT and the account endpoints ([S02T01](02-accounts-authentication.md#s02t01)) merged through PR #46, and the thin slice and account pages ([S02T02](02-accounts-authentication.md#s02t02), [S02T03](02-accounts-authentication.md#s02t03)) through PR #53                                                         |
| [03: Rooms and bookings](03-rooms-bookings.md)                   | Implemented | Room and option endpoints ([S03T01](03-rooms-bookings.md#s03t01)) and booking endpoints ([S03T02](03-rooms-bookings.md#s03t02)) merged through PRs #47 and #48, and the booking pages, My bookings and the Dashboard ([S03T03](03-rooms-bookings.md#s03t03), [S03T04](03-rooms-bookings.md#s03t04)) through PR #54 |
| [04: Activities and joining](04-activities-joining.md)           | Implemented | Activity, joining and members endpoints ([S04T01](04-activities-joining.md#s04t01)) merged through PR #49, and Join a room, the activity preview and the Members tab ([S04T02](04-activities-joining.md#s04t02)) through PR #55                                                                                    |
| [05: Booking chat](05-chat.md)                                   | Implemented | Message endpoints ([S05T01](05-chat.md#s05t01)) merged through PR #50, and the Chat tab ([S05T02](05-chat.md#s05t02)) through PR #55                                                                                                                                                                               |
| [06: Invitations](06-invitations.md)                             | Implemented | Invitation and suggestion endpoints ([S06T01](06-invitations.md#s06t01)) merged through PR #51, and Invite students, the invitation preview and the invitation lists ([S06T02](06-invitations.md#s06t02)) through PR #56                                                                                           |
| [07: Attendance and ending](07-attendance-ending.md)             | Implemented | Attendance endpoints ([S07T01](07-attendance-ending.md#s07t01)) merged through PR #52, and the attendance card with check-in, check-out, Rejoin and End booking ([S07T02](07-attendance-ending.md#s07t02)) through PR #56                                                                                          |
| [08: Subapp 1 backend unit tests](08-subapp1-unit-tests.md)      | Planned     | The 12 unit tests the brief requires for Subapp 1                                                                                                                                                                                                                                                                  |
| [09: Colour palette](09-colour-palette.md)                       | Implemented | Figma done: exploration ([S09T01](09-colour-palette.md#s09t01)) and masters ([S09T02](09-colour-palette.md#s09t02)) merged through PR #53, and the client ([S09T03](09-colour-palette.md#s09t03)) through PR #54. Subapp 1 keeps the grayscale colours                                                             |
| [10: Landing page for visitors](10-landing-page.md)              | In progress | Figma adopted ([S10T01](10-landing-page.md#s10t01)) at `198af38`, without a pull request, and the client ([S10T02](10-landing-page.md#s10t02)) merged through PR #57. Subapp 1 ([S10T03](10-landing-page.md#s10t03)) is not built yet                                                                              |

## Connections between specs

Work lists keep task-level prerequisites. The build order in the [Phase 03 plan](../../docs/planning/phase-03.md#scope-and-build-order) sets the sequence: after spec 05 and the account pages every course criterion is met, and specs 06 and 07 complete parity with Subapp 1.

| Handover              | Connection                                                                                                                                                                                         |
| --------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| API and client        | Every API task builds on [S01T01](01-foundation.md#s01t01) and every page on [S01T03](01-foundation.md#s01t03). The contract ([S01T02](01-foundation.md#s01t02)) lets both halves work in parallel |
| Thin slice            | [S02T02](02-accounts-authentication.md#s02t02) proves JWT, CORS, errors, dates and generated types before the feature pages                                                                        |
| Booking page          | [S03T03](03-rooms-bookings.md#s03t03) builds the page and its Overview. Specs 04, 05 and 07 add the Members tab, the Chat tab and the attendance card                                              |
| Subapp 1 and Subapp 2 | The backend is copied from `main`. A later Subapp 1 backend fix is applied to both copies                                                                                                          |
