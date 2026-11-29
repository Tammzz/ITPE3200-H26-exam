# ITPE3200-H26-exam

Alderwick Study Spaces: a responsive website where students book campus group rooms, join open study sessions and coordinate through chat. Team exam project for ITPE3200.

The [documentation guide](docs/README.md) explains where the product, design, planning and task records are.

## Deliveries and status

| Phase | Delivery             | Purpose and architecture                                                        |
| ----- | -------------------- | ------------------------------------------------------------------------------- |
| 01    | Subapp 1 · basic app | Early progress delivery for TA feedback. A simplified ASP.NET Core MVC app.     |
| 02    | Subapp 1 · full app  | Final MVC implementation with server-rendered Razor views. Complete.            |
| 03    | Subapp 2 · full app  | The same full product with a separate React frontend and .NET API. In progress. |

Both final subapps share features, behaviour and design.

### Phase 01 · Subapp 1 · basic app

- [X] MVC foundation ([spec 01](specs/phase-01/01-mvc-foundation-tammzz.md))
- [X] Backend: data layer, sample data and repository queries ([spec 02](specs/phase-01/02-backend-bhavan-tammzz.md))
- [X] Views and forms ([spec 03](specs/phase-01/03-views-and-forms-tammzz.md))
- [X] Error handling, logging and integrated QA ([spec 04](specs/phase-01/04-qa-reliability-tara.md))
- [X] Reviewed and accepted by the team ([Phase 01 quality gate](docs/planning/phase-01.md#quality-gate))

### Phase 02 · Subapp 1 · full app

- [X] Basic-app quality gate accepted and full-app design started.
- [X] Shared design scope and initial Figma structural audit recorded.
- [X] Redesign and approve each journey using the existing library.
- [X] Prepare each approved journey's MVC handoff and implementation spec. Auth can precede the remaining full-app design.
- [ ] Implement and verify the full MVC app against the final-delivery requirements. The app is implemented and merged. The separate verification tasks were dropped, so some [delivery gate](docs/planning/phase-02.md#final-mvc-delivery-gate) checks were not run.

The [Phase 02 plan](docs/planning/phase-02.md) and [spec overview](specs/phase-02/README.md) record the delivered work. All 54 Phase 02 tasks are complete.

### Phase 03 · Subapp 2 · full app

- [X] Phase 02 accepted and the Subapp 2 plan agreed by the team.
- [X] API: Subapp 1's backend behind an ASP.NET Web API with JWT sign-in ([specs 01–07](specs/phase-03/README.md)).
- [X] React client with every Subapp 1 journey ([specs 01–07](specs/phase-03/README.md)).
- [X] Colour palette in Figma and the client. Subapp 1 keeps the grayscale colours ([spec 09](specs/phase-03/09-colour-palette.md)).
- [X] Landing page for visitors in both apps ([spec 10](specs/phase-03/10-landing-page.md)).
- [X] Desktop landing page in the narrow column, in Figma and both apps ([S10T04 to S10T06](specs/phase-03/10-landing-page.md#desktop-layout-in-the-narrow-column)).
- [X] Subapp 1 backend unit tests ([spec 08](specs/phase-03/08-subapp1-unit-tests.md)).
- [ ] Course criteria and delivery fixes: client-side validation in Subapp 1 and the README for the examiner ([spec 11](specs/phase-03/11-criteria-fixes.md)).
- [X] Every spec check ticked, including the owner reviews.

The [Phase 03 plan](docs/planning/phase-03.md) and [spec overview](specs/phase-03/README.md) record the delivered work. 28 of the 30 Phase 03 tasks are complete.

## Prerequisites

Subapp 1 is an ASP.NET Core 10 MVC app written in C#, with server-rendered Razor views.

| Part     | Technology                                                            |
| -------- | --------------------------------------------------------------------- |
| Runtime  | .NET 10 SDK (check with `dotnet --list-sdks`)                         |
| Data     | Entity Framework Core with SQLite. Migrations run at startup          |
| Accounts | ASP.NET Core Identity with cookie sign-in                             |
| Styling  | Tailwind CSS v4. The built CSS is committed, so Node.js is not needed |
| Logging  | Serilog, to the console and `Subapp-1/Logs/`                          |
| Browsers | Current Chrome, Edge, Firefox and Safari                              |

Subapp 2 has a separate ASP.NET Core 10 Web API (`Subapp-2/api`) and a React client written in TypeScript (`Subapp-2/client`). The API uses the same .NET 10 SDK. The client needs Node.js 20.19 or later, or 22.12 or later, with npm (check with `node --version`).

## Install and run

### Subapp 1

From the project root:

```powershell
cd Subapp-1
dotnet run
```

`dotnet run` restores the packages, builds the app and starts it at http://localhost:5242. Stop it with Ctrl+C.

For HTTPS, run `dotnet dev-certs https --trust` once, then start with `dotnet run --launch-profile https`.

Use the HTTPS address (https://localhost:7143) to sign in. The sign-in cookie is always marked Secure, so it is only sent over HTTPS. Chrome, Edge and Firefox treat http://localhost as secure and accept the cookie anyway, but Safari does not, so signing in at http://localhost:5242 fails there.

The first start creates the SQLite database `Subapp-1/BookingRoom.db` with sample rooms, bookings and the default accounts. Times are stored in UTC and shown in campus time (Europe/Oslo).

To start again with fresh sample data, stop the app, delete the database files from `Subapp-1` and run it again:

```powershell
Remove-Item -LiteralPath BookingRoom.db, BookingRoom.db-shm, BookingRoom.db-wal -ErrorAction SilentlyContinue
```

On macOS and Linux: `rm -f BookingRoom.db BookingRoom.db-shm BookingRoom.db-wal`.

### Subapp 1 unit tests

From the project root:

```powershell
cd Subapp-1.Tests
dotnet test
```

The 12 backend unit tests use xUnit and NSubstitute substitutes, so they never touch a database. `dotnet build` in `Subapp-1` builds the tests too, because `RoomBooking.slnx` includes the test project.

### Subapp 2 API

From the project root:

```powershell
cd Subapp-2/api
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48)))
dotnet run --launch-profile https
```

The `user-secrets` line is needed only once. It gives the API a random key for signing its sign-in tokens, stored in your user profile and never in the repository. Without it, the API stops at startup with a message saying so. On macOS and Linux, use `dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"` instead.

The API starts at https://localhost:7038. Use this HTTPS address, because it's the one the React client calls. A plain `dotnet run` uses the HTTP profile at http://localhost:5020 instead. Run `dotnet dev-certs https --trust` once, if you haven't already for Subapp 1.

The first start creates the API's own SQLite database, `Subapp-2/api/BookingRoomApi.db`, with the same sample rooms, bookings and default accounts as Subapp 1. To start again with fresh sample data, stop the API and delete `BookingRoomApi.db` and its `-shm` and `-wal` files from `Subapp-2/api`.

#### API documentation

While the API runs, open https://localhost:7038/scalar (or `/scalar/v1`). Scalar lists every endpoint with its request and response types and lets you send test requests. It reads the OpenAPI document at https://localhost:7038/openapi/v1.json. Both pages exist only in development, and both launch profiles run the API in development.

Registration, sign-in and the room and option endpoints need no token. To try the others:

1. Open `POST /api/account/login` and send a default account from [Default accounts](#default-accounts), for example `{ "email": "student-01@alderwick.edu", "password": "tst123.stalder!" }`.
2. Copy `token` from the response.
3. On each other request, add the header `Authorization: Bearer <token>`. Without it the API answers 401.

The [API contract](specs/phase-03/api-contract.md) lists each endpoint's results and status codes.

### Subapp 2 client

Start the API first, then, in a second terminal from the project root:

```powershell
cd Subapp-2/client
npm install
npm run dev
```

`npm install` is needed only the first time and after the packages change. The client opens at http://localhost:5173, the only address the API accepts calls from, so keep that port free. It calls the API at https://localhost:7038, set in `.env.development`. To use another address, put `VITE_API_URL=<address>` in `.env.development.local`, which Git ignores.

`npm run build` checks the types, runs ESLint and builds the client into `dist`. Any warning fails it.

The client's API types in `src/api/schema.d.ts` are generated from the API's OpenAPI document. After changing a request or response type in the API, start the API with `dotnet run` (the HTTP profile), run `npm run types` in `Subapp-2/client` and commit the updated file with the change.

## Default accounts

Every default account uses the password tst123.stalder!

| Student      | Email                    | Password        |
| ------------ | ------------------------ | --------------- |
| Miya Cruz    | student-01@alderwick.edu | tst123.stalder! |
| Alex Chen    | student-02@alderwick.edu | tst123.stalder! |
| Idris Bayan  | student-03@alderwick.edu | tst123.stalder! |
| Jonas Larsen | student-04@alderwick.edu | tst123.stalder! |
| Sara Adams   | student-05@alderwick.edu | tst123.stalder! |

Guests can browse Book a room and the room pages. The Dashboard, Join a room, My bookings, the booking and invitation pages and My profile need sign-in. A guest at `/` gets a landing page with Book a room, Join a room, Sign in and Create an account.

## Project structure

```text
ITPE3200-H26-exam/
├── Subapp-1/               Subapp 1: the ASP.NET Core MVC app
│   ├── Controllers/        MVC actions
│   ├── Models/             Domain entities: Room, Booking, Student, BookingParticipant, BookingAttendance and Message
│   ├── ViewModels/         Input and display models for the views
│   ├── Views/              Razor views, the shared layout and partials
│   ├── DAL/                Database context, repositories and sample data
│   ├── Service/            Booking, participation, account and profile rules
│   ├── Helpers/            Shared rules, such as campus-time conversion and session checks
│   ├── Migrations/         EF Core schema migrations
│   ├── Data/               Common-password list and its source
│   ├── Styles/             Tailwind source with the design tokens
│   ├── wwwroot/            Built CSS, scripts, icons and fonts
│   └── Program.cs          Startup: services, Identity, logging and routing
├── Subapp-1.Tests/         Subapp 1 backend unit tests (xUnit and NSubstitute)
├── Subapp-2/               Subapp 2: the same product with a React client and a separate .NET API
│   ├── api/                ASP.NET Core Web API, with Subapp 1's backend copied in
│   │   ├── Controllers/    API controllers and their shared base class
│   │   ├── Models/         Copied unchanged from Subapp 1
│   │   ├── DAL/            Copied unchanged from Subapp 1
│   │   ├── Service/        Copied unchanged from Subapp 1
│   │   ├── Migrations/     Copied unchanged from Subapp 1
│   │   ├── Helpers/        Subapp 1's rule helpers, plus the status table, error answers and UTC time rule
│   │   ├── Data/           Common-password list and its source
│   │   └── Program.cs      Startup: services, Identity, JSON, OpenAPI, CORS and logging
│   └── client/             React client (Vite and TypeScript)
│       ├── public/         Fonts and the icon sprite, copied from Subapp 1
│       └── src/            Pages by feature (auth, profile, home, bookings), the API service layer and shared components
├── docs/                   Product, design, planning, reviews and quality records
└── specs/                  Task specs for each phase
```
