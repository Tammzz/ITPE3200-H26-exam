# Phase 03 — Subapp 2 · full app

Status: **Complete.** Every API task merged to `main` through PRs #44 to #52. The client project, the thin slice and the account pages merged through PR #53, together with the colour palette on the Figma masters. The booking pages, My bookings and the Dashboard merged through PR #54, with the palette in the client. Join a room with the Members and Chat tabs merged through PR #55, so slices 1 to 6 are built and every course criterion is met. Invitations and the attendance card merged through PR #56, so the client has every feature Subapp 1 has. The landing page for signed-out visitors ([spec 10](../../specs/phase-03/10-landing-page.md)) is adopted in Figma and merged to `main` at `198af38`, and both apps have it through PR #57, Subapp 1 in grayscale. The Subapp 1 unit tests merged through PR #58, so the 25 planned tasks are done, with every check ticked, the owner reviews included. A follow-up put the desktop landing page in the narrow column, in Figma and both apps, through PR #59 ([S10T04](../../specs/phase-03/10-landing-page.md#s10t04) to [S10T06](../../specs/phase-03/10-landing-page.md#s10t06)). Subapp 1 keeps the grayscale colours, so the two apps show the before and after of the colour pass. Client-side validation in Subapp 1, because both apps are graded on client and server validation, merged through PR #60 ([spec 11](../../specs/phase-03/11-criteria-fixes.md)). The README for the examiner and the Figma fixes merged with it, so all 31 tasks are done. Only spec 11's owner review is still open.

This plan combines the first Phase 03 outline with @Bhavan's draft "Subapp 2 plan: API + React SPA". @Bhavan and @Tammzz agreed the decisions below.

## What the course brief requires

Subapp 2 is an ASP.NET 10 Web API with a single-page app (SPA) front end, such as React. It is worth about 30% of the grade (Subapp 1 about 40%, the report about 30%). The brief also says:

- The two subapps must **work independently**. Subapp 2 must run without Subapp 1.
- They may have **similar or distinct** user experiences and features. Both are graded against the same criteria.
- `dotnet build` and `npm run build` must finish without warnings.
- The 12 backend unit tests (six positive, six negative) are required for Subapp 1 only. @Tara wrote them in [spec 08](../../specs/phase-03/08-subapp1-unit-tests.md), merged through PR #58.
- The report covers both subapps. The whole team writes it, outside the repository, following the course's documentation template.

| Criterion                                         | Planned in Subapp 2                                                                                                                                                                       |                                                    |
| ------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------- |
| 3 domain entities with CRUD (Identity excluded)   | Booking, Message and Student (register, profile, profile edit, deletion)                                                                                                                  |                                                    |
| A many-to-many relationship                       | Student and Booking through BookingParticipant                                                                                                                                            |                                                    |
| A complex server-side domain rule                 | Room clash, capacity and overlapping-membership checks on booking and join                                                                                                                |                                                    |
| 2 kinds of conditional rendering                  | `if` and ternary/`&&` in React components                                                                                                                                                 |                                                    |
| Multi-parameter search and filtering              | Room search and Join a room filters                                                                                                                                                       |                                                    |
| Repository pattern, DAL and async database access | Repositories in the API, copied from Subapp 1                                                                                                                                             |                                                    |
| Client-side API service layer                     | One `fetch` wrapper and one service file per feature in the client                                                                                                                        |                                                    |
| DTOs                                              | Request and response DTOs on every endpoint. Entities are never returned                                                                                                                  |                                                    |
| Client and server validation, errors, `ILogger`   | Form validation in React, DTO and service checks in the API, Serilog                                                                                                                      |                                                    |
| Authentication and authorisation on both sides    | Identity and JWT in the API, protected routes and member checks in React                                                                                                                  |                                                    |
| Development setup                                 | A CORS policy in the API, as in the course demo, allowing only the Vite address and any header (for the token), without credentials. The client reads the API address from `VITE_API_URL` | No proxy setup, and the same pattern as the course |
| Delivery                                          | The API and the client run separately, as in the course demo. The README gives both commands: `dotnet run` in `api`, then `npm install` and `npm run dev` in `client`                     | The layout the course uses                         |

## Scope and build order

The aim is the same product as Subapp 1: the same journeys, rules and Figma designs, through an API and React. Because the backend is copied (below), most of the work is the API layer and the React pages.

Build in vertical slices: each feature area gets its endpoints and pages together. The order puts the slices that cover every course criterion first, so the app is complete against the brief even if time runs out before the last slices.

1. **Thin slice.** A sign-in page gets a token and calls one protected endpoint. This proves JWT, the dev setup, ProblemDetails and UTC dates before anything else is built.
2. **Book a room:** room search, timeline, room details and the booking form, with create, edit and cancel.
3. **My bookings and the Dashboard.**
4. **Join a room:** activity search and preview, and joining.
5. **Booking page:** members and chat.
6. **Account and profile pages,** including profile editing and account deletion.
7. **Invitations:** inviting, the invitation preview, Accept and Decline, and student suggestions.
8. **Attendance and ending:** check-in, check-out, handover and End booking.

After slice 6 every criterion is met. Slices 7 and 8 complete parity with Subapp 1 and are planned, not optional: their backend already exists, so the work is mostly their React pages. Only if time runs short and slice 8 is left out, the attendance deadline must not apply in Subapp 2. Otherwise every booking is released 15 minutes after it starts, because nobody can check in. Set `AttendanceRulesApply` to false after each booking is created, with `ExecuteUpdate` as `DBInit` does for the sample bookings. Leaving the release job out is not enough, because the services also run the release.

## What comes over from Subapp 1

**Copied unchanged.** These rules and data access are already built and checked.

| What                           | From Subapp 1                                                                                    | Note                                                                           |
| ------------------------------ | ------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------ |
| Entities and enums             | `Models/`                                                                                        | Booking, Room, Student, BookingParticipant, BookingAttendance, Message         |
| DbContext, migrations and seed | `DAL/` (RoomBookingDbContext, Migrations, DBInit, DemoAccounts)                                  | Same schema. The demo accounts and sample bookings are seeded the same way     |
| Repositories and query helpers | `DAL/` repositories, RoomFilter, BookingListFilter, RoomSearch, ActivitySearch, BookingListQuery | Registered as scoped, as now                                                   |
| Services and results           | `Service/`, including BookingAccessService, ParticipationRules and every result enum             | Booking, access, participation, attendance, chat, discovery, profile, creation |
| Background release             | `Service/BookingReleaseBackgroundService`                                                        | Runs the same way in an API host                                               |
| Rule helpers                   | `Helpers/` validators, option lists, password rules, rate limits and CampusTimeConversion        | Validation rules and option lists stay on the server                           |
| Common-password list           | `Data/common-passwords.txt`                                                                      | Startup fails without it                                                       |
| Settings                       | `appsettings.json`                                                                               | Serilog as before, with a new database file name                               |
| Floor plans                    | `wwwroot/maps`                                                                                   | Into `client/public`                                                           |

**Copied and adapted.** These change where they touch cookies or pages.

| What            | Change                                                                                                                                                                                                                                                                           |
| --------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Program.cs`    | Keep the Identity options, password validator, rate limits, Serilog, service registrations and the seed. Use `AddControllers` with enums as strings, `AddProblemDetails`, `AddIdentityCore` and JWT as the default sign-in. Drop the cookie, status-code pages and static assets |
| Account service | Sign-in returns a token. `CheckPasswordSignInAsync` keeps the lockout. Sign-out changes the security stamp. Registration and password change stay as they are                                                                                                                    |
| Session check   | `AccountSession` becomes the token check, run when each token is read: the account exists, the security stamp matches and the Student exists                                                                                                                                     |
| Controllers     | `ControllerBase` with `[ApiController]`. Keep each service call and its result `switch`, turn each case into a status code and return DTOs. Remove views, redirects, `TempData`, form prefixes and antiforgery                                                                   |
| Time slots      | `BookingTimeOptions` is served by an options endpoint, or kept as a TypeScript copy in the client                                                                                                                                                                                |

**Reference only.** Not copied, but it answers most DTO and component questions: the ViewModels and input models (fields of the DTOs and component props), the Razor views and partials (markup, classes and accessibility details), the page-shaping helpers (RoomSearchBuilder, BookingListBuilder, BookingDisplay, FloorPlans) and the steps of the booking form.

**Left out on purpose.** BookingDraft and its data protection (React state carries the form), ReturnAddress (React Router returns the student after sign-in), Identity's default token providers (no email confirmation or reset) and the MVC plumbing: cookie options, antiforgery, status-code pages, the Tailwind CLI build and the rest of `wwwroot`.

## Technical decisions

| Decision          | Proposal                                                                                                                                                                                                                                                                       | Why                                                                                                                                                                                               |
| ----------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Project structure | `Subapp-2/api` (ASP.NET 10 Web API) and `Subapp-2/client` (Vite, React, TypeScript), as in the course demos                                                                                                                                                                    | A clear split, in the layout the course uses                                                                                                                                                      |
| Backend reuse     | Copy the backend once the last Phase 02 pull request (#42) is settled. Apply any later Subapp 1 backend fix to both copies. No shared library                                                                                                                                  | Each subapp stays self-contained, and Subapp 1 is not restructured late                                                                                                                           |
| Database          | Its own SQLite file, with the same migrations and seed                                                                                                                                                                                                                         | Same ERD, and the demo accounts work in both subapps                                                                                                                                              |
| Authentication    | JWT valid for 8 hours, no refresh tokens, kept in `localStorage` as in the course demo. Each request checks the security stamp, the account and the Student. `AddIdentityCore`, or JWT set as the default scheme                                                               | Matches Subapp 1's 8-hour session. Sign-out, password change and deletion end sessions on other devices. `AddIdentity` would make the cookie the default and `[Authorize]` would ignore the token |
| Client tooling    | Vite with React and TypeScript, React Router and ESLint, as in the course demos. Tailwind with Subapp 1's design tokens instead of Bootstrap                                                                                                                                   | TypeScript catches wrong DTO fields at build time. The same tokens keep the Figma look                                                                                                            |
| Times             | Forms send a campus date (`yyyy-MM-dd`) and campus times (`HH:mm`) from the 30-minute lists, and the API converts them to UTC with Subapp 1's rules. Responses carry UTC with a `Z`, and React shows it in campus time with `Intl.DateTimeFormat`                              | One rule for every date. SQLite returns dates without the UTC label, so mark them as UTC                                                                                                          |
| Errors            | ProblemDetails for refusals and failures. Field errors as ValidationProblemDetails with Subapp 1's message texts                                                                                                                                                               | One error format for every page                                                                                                                                                                   |
| JSON              | Enums sent as strings                                                                                                                                                                                                                                                          | React receives `"Clash"` instead of `3`                                                                                                                                                           |
| Options           | Endpoints for equipment, programmes and courses, and campuses, buildings and floors                                                                                                                                                                                            | React keeps no copies of the lists                                                                                                                                                                |
| API documentation | Scalar on the OpenAPI document in development, as in the course demo                                                                                                                                                                                                           | For trying endpoints and as evidence in the report                                                                                                                                                |
| API types         | Generated from the OpenAPI document into `schema.d.ts` with openapi-typescript (`npm run types`). It worked in the thin slice, so hand-written types weren't needed. One person maintains the setup. Whoever changes a DTO regenerates the file and commits it with the change | A renamed DTO field breaks `npm run build` instead of a page                                                                                                                                      |

Every service result maps to a status code in one shared place:

| Service result                                         | Status                                          |
| ------------------------------------------------------ | ----------------------------------------------- |
| Saved, joined, sent, ended and other successes         | 200, 201 for a created record, 204 when no body |
| Not found, hidden                                      | 404                                             |
| Access denied                                          | 403                                             |
| Clash, full, conflict, booking closed, already started | 409                                             |
| Blank, too long, invalid fields, invalid activity      | 400 with field errors                           |

## API contract outline

Almost every endpoint wraps a service or repository method that already exists. Every endpoint except register and sign-in needs a token, and the student always comes from the token, never from the request body. The agreed [API contract](../../specs/phase-03/api-contract.md) gives each endpoint with its request and response DTOs, results and status codes.

| Area            | Endpoints                                                                                                                                                                                                | Code behind it                       |
| --------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------ |
| Account         | `POST /api/account/register`, `/login`, `/logout`; `PUT /api/me/password`                                                                                                                                | AccountService                       |
| Student profile | `GET`, `PUT /api/me/profile`; `DELETE /api/me`; `GET /api/options/profile`                                                                                                                               | StudentProfileService                |
| Rooms           | `GET /api/rooms`, `/api/rooms/{id}`, `/api/rooms/{id}/availability`; `GET /api/options/rooms`, `/locations`, `/activities`                                                                               | RoomRepository, option helpers       |
| Bookings        | `POST /api/bookings`, `/api/bookings/check`, `/api/bookings/invitees/check`; `GET`, `PUT`, `DELETE /api/bookings/{id}`; `GET /api/bookings`                                                              | BookingService, BookingAccessService |
| Activities      | `GET /api/activities`, `/api/activities/{id}`                                                                                                                                                            | ActivityDiscoveryService             |
| Participation   | `POST /api/bookings/{id}/join`, `/invitations`, `/invitation/accept`; `DELETE /api/bookings/{id}/invitation`; `GET /api/bookings/{id}/members`, `/api/invitations`, `/api/bookings/invitees/suggestions` | ParticipationService                 |
| Attendance      | `POST /api/bookings/{id}/check-in`, `/check-out`, `/end`                                                                                                                                                 | AttendanceService                    |
| Chat            | `GET`, `POST /api/bookings/{id}/messages`; `PUT`, `DELETE /api/bookings/{id}/messages/{messageId}`                                                                                                       | MessageService                       |

The Dashboard has no endpoint of its own: the client builds it from `GET /api/me/profile`, `GET /api/bookings` and `GET /api/invitations`, as the contract describes.

On the client, one `fetch` wrapper adds the token, signs out on 401 while keeping the current page, and reads ProblemDetails into field errors.

## Checks and evidence

- `dotnet build` and `npm run build` with 0 warnings.
- API checks on a throwaway database: 401 without a token, 403 and 404 for other students' records, and the right status for each service result.
- Client checks for each journey at 390, 768 and 1440px, with keyboard, focus, screen reader and 200% zoom, as in Phase 02.
- The readme explains how to run Subapp 2 on another machine and lists the demo logins.

## Final submission

The group hands in one zip file on WISEflow. The brief asks for the two code projects and a PDF with the project documentation. The team agreed to put only these in the zip:

1. `Subapp-1/`, with `Subapp-1.Tests/` beside it. The tests are part of the Subapp 1 project: `RoomBooking.slnx` includes them, so `dotnet build` in `Subapp-1` fails without them.
2. `Subapp-2/`, the API and the client.
3. `README.md`, which explains how to run both apps and lists the demo logins.
4. The documentation PDF, which lives outside the repository and is added to the zip last.

The team's working files stay out: `docs/`, `specs/`, `scripts/`, `.claude/`, `.github/`, `.vscode/`, `AGENTS.md` and the other files at the project root.

The brief asks to remove folders such as `bin`, `obj`, `node_modules` and `dist` to keep the file small. Local files also stay out: databases, `Logs`, the Tailwind CLI in `Subapp-1/tools` and `.env.*.local`. Git ignores all of these, so a zip of the tracked files leaves them out. From the project root, on updated `main`:

```powershell
git archive --format=zip -o submission.zip HEAD README.md Subapp-1 Subapp-1.Tests Subapp-2
```

Then add the documentation PDF to the zip. The README is written for the examiner, without links to `docs/` or `specs/` ([S11T02](../../specs/phase-03/11-criteria-fixes.md#s11t02)).

## Hosted demo

Both [live demos](../../README.md#live-demos) are up. The React client uses Vercel Hobby, and the API and Subapp 1 use separate Render Free web services. Each service creates its own SQLite demo database when it starts on a fresh instance. The [foundation spec](../../specs/phase-03/01-foundation.md#hosted-demo-checks) records the build and deployment checks.

## Risks

| Risk                                                         | What to do                                                                                    |
| ------------------------------------------------------------ | --------------------------------------------------------------------------------------------- |
| Dates arrive without a `Z`, so the browser shows wrong times | Mark dates as UTC when building DTOs. Check one booking time in the browser in the thin slice |
| `AddIdentity` makes the cookie the default sign-in           | Use `AddIdentityCore`, or set JWT as the default                                              |
| A script injected into the page could read a stored token    | Never render user text as HTML. No `dangerouslySetInnerHTML` for chat or names                |
| The two backends drift apart after the copy                  | Apply each later Subapp 1 backend fix to Subapp 2 as well                                     |
| DTO changes break pages late                                 | Agree the contract first. The generated TypeScript types catch it at build time               |
| Time runs out before parity                                  | Follow the build order, so every criterion is met after slice 6                               |

## Task allocation

Each row links the tasks in the [Phase 03 specs](../../specs/phase-03/README.md). The specs hold their progress and checks.

| Area                                             | Owner    | Spec tasks                                                                                                                                                                                                                                                                                                                                                 |
| ------------------------------------------------ | -------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| API: setup, copied backend and contract          | @Bhavan  | [S01T01](../../specs/phase-03/01-foundation.md#s01t01), [S01T02](../../specs/phase-03/01-foundation.md#s01t02)                                                                                                                                                                                                                                             |
| API: authentication and account endpoints        | @Bhavan  | [S02T01](../../specs/phase-03/02-accounts-authentication.md#s02t01)                                                                                                                                                                                                                                                                                        |
| API: room, option and booking endpoints          | @Bhavan  | [S03T01](../../specs/phase-03/03-rooms-bookings.md#s03t01), [S03T02](../../specs/phase-03/03-rooms-bookings.md#s03t02)                                                                                                                                                                                                                                     |
| API: activity, joining and message endpoints     | @Bhavan  | [S04T01](../../specs/phase-03/04-activities-joining.md#s04t01), [S05T01](../../specs/phase-03/05-chat.md#s05t01)                                                                                                                                                                                                                                           |
| API: invitation and attendance endpoints         | @Bhavan  | [S06T01](../../specs/phase-03/06-invitations.md#s06t01), [S07T01](../../specs/phase-03/07-attendance-ending.md#s07t01)                                                                                                                                                                                                                                     |
| Client: setup, service layer and app shell       | @Tammzz  | [S01T03](../../specs/phase-03/01-foundation.md#s01t03)                                                                                                                                                                                                                                                                                                     |
| Client: thin slice and account pages             | @Tammzz  | [S02T02](../../specs/phase-03/02-accounts-authentication.md#s02t02), [S02T03](../../specs/phase-03/02-accounts-authentication.md#s02t03)                                                                                                                                                                                                                   |
| Client: booking pages, My bookings and Dashboard | @Tammzz  | [S03T03](../../specs/phase-03/03-rooms-bookings.md#s03t03), [S03T04](../../specs/phase-03/03-rooms-bookings.md#s03t04)                                                                                                                                                                                                                                     |
| Client: Join a room, Members and Chat            | @Tammzz  | [S04T02](../../specs/phase-03/04-activities-joining.md#s04t02), [S05T02](../../specs/phase-03/05-chat.md#s05t02)                                                                                                                                                                                                                                           |
| Client: invitations and attendance               | @Tammzz  | [S06T02](../../specs/phase-03/06-invitations.md#s06t02), [S07T02](../../specs/phase-03/07-attendance-ending.md#s07t02)                                                                                                                                                                                                                                     |
| Colour palette: Figma and the client             | @Tammzz  | [S09T01](../../specs/phase-03/09-colour-palette.md#s09t01), [S09T02](../../specs/phase-03/09-colour-palette.md#s09t02), [S09T03](../../specs/phase-03/09-colour-palette.md#s09t03)                                                                                                                                                                         |
| Landing page: Figma, the client and Subapp 1     | @Tammzz  | [S10T01](../../specs/phase-03/10-landing-page.md#s10t01), [S10T02](../../specs/phase-03/10-landing-page.md#s10t02), [S10T03](../../specs/phase-03/10-landing-page.md#s10t03), [S10T04](../../specs/phase-03/10-landing-page.md#s10t04), [S10T05](../../specs/phase-03/10-landing-page.md#s10t05), [S10T06](../../specs/phase-03/10-landing-page.md#s10t06) |
| Course criteria and delivery fixes               | @Tammzz  | [S11T01](../../specs/phase-03/11-criteria-fixes.md#s11t01), [S11T02](../../specs/phase-03/11-criteria-fixes.md#s11t02), [S11T03](../../specs/phase-03/11-criteria-fixes.md#s11t03)                                                                                                                                                                         |
| Subapp 1 backend unit tests (12)                 | @Tara    | [S08T01](../../specs/phase-03/08-subapp1-unit-tests.md#s08t01)                                                                                                                                                                                                                                                                                             |
| Report for both subapps                          | Everyone | Written outside the repository                                                                                                                                                                                                                                                                                                                             |

## Before implementation

- [X] Review the full MVC delivery and its recorded quality gate with the team.
- [X] Confirm the Subapp 2 course criteria, owners, API contracts and task specs.
- [X] Agree project structure, tooling and backend reuse.
- [X] Define backend/API tests, frontend integration checks, accessibility checks and final-delivery evidence.
- [X] Approve the implementation plan before coding.

## References

- [Product](../product/PRODUCT.md), [Design](../design/DESIGN.md) and [documentation guide](../README.md).
- [Phase 01 — Subapp 1 · basic app](phase-01.md) and [Phase 02 — Subapp 1 · full app](phase-02.md).
- @Bhavan's draft "Subapp 2 plan: API + React SPA (proposal)": copy lists, technical decisions, API contract, build order and risks.
- Course React demos: [6-React-Intro](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/6-React-Intro), including `Demo-react-10-authentication-frontend`.
