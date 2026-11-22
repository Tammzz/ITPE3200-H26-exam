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
- [ ] Redesign and approve each journey using the existing library.
- [ ] Prepare each approved journey's MVC handoff and implementation spec. Auth can precede the remaining full-app design.
- [ ] Implement and verify the full MVC app against the final-delivery requirements.

The [Phase 02 plan](docs/planning/phase-02.md) and [spec overview](specs/phase-02/README.md) record the delivered work. All 54 Phase 02 tasks are complete.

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

### Subapp 2 API

From the project root:

```powershell
cd Subapp-2/api
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48)))
dotnet run --launch-profile https
```

The `user-secrets` line is needed only once. It gives the API a random key for signing its sign-in tokens, stored in your user profile and never in the repository. Without it, the API stops at startup with a message saying so. On macOS and Linux, use `dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"` instead.

The API starts at https://localhost:7038. Use this HTTPS address, because it's the one the React client calls. A plain `dotnet run` uses the HTTP profile at http://localhost:5020 instead. Run `dotnet dev-certs https --trust` once, if you haven't already for Subapp 1.

In development, Scalar at https://localhost:7038/scalar shows the endpoints and lets you try them, from the OpenAPI document at `/openapi/v1.json`.

The first start creates the API's own SQLite database, `Subapp-2/api/BookingRoomApi.db`, with the same sample rooms, bookings and default accounts as Subapp 1. To start again with fresh sample data, stop the API and delete `BookingRoomApi.db` and its `-shm` and `-wal` files from `Subapp-2/api`.

## Default accounts

Every default account uses the password tst123.stalder!

| Student      | Email                    | Password        |
| ------------ | ------------------------ | --------------- |
| Miya Cruz    | student-01@alderwick.edu | tst123.stalder! |
| Alex Chen    | student-02@alderwick.edu | tst123.stalder! |
| Idris Bayan  | student-03@alderwick.edu | tst123.stalder! |
| Jonas Larsen | student-04@alderwick.edu | tst123.stalder! |
| Sara Adams   | student-05@alderwick.edu | tst123.stalder! |

Guests can browse Book a room and the room pages. The Dashboard, My bookings, the booking pages and My profile need sign-in.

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
├── Subapp-2/               Subapp 2: the same product with a React client and a separate .NET API
│   └── api/                ASP.NET Core Web API, with Subapp 1's backend copied in
│       ├── Controllers/    API controllers and their shared base class
│       ├── Models/         Copied unchanged from Subapp 1
│       ├── DAL/            Copied unchanged from Subapp 1
│       ├── Service/        Copied unchanged from Subapp 1
│       ├── Migrations/     Copied unchanged from Subapp 1
│       ├── Helpers/        Subapp 1's rule helpers, plus the status table, error answers and UTC time rule
│       ├── Data/           Common-password list and its source
│       └── Program.cs      Startup: services, Identity, JSON, OpenAPI, CORS and logging
├── docs/                   Product, design, planning, reviews and quality records
└── specs/                  Task specs for each phase
```
