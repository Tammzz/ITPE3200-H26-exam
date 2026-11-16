# ITPE3200-H26-exam

Alderwick Study Spaces: a responsive website where students book campus group rooms, join open study sessions and coordinate through chat. Team exam project for ITPE3200.

The [documentation guide](docs/README.md) explains where the product, design, planning and task records are.

## Deliveries and status

| Phase | Delivery             | Purpose and architecture                                                        |
| ----- | -------------------- | ------------------------------------------------------------------------------- |
| 01    | Subapp 1 · basic app | Early progress delivery for TA feedback. A simplified ASP.NET Core MVC app.     |
| 02    | Subapp 1 · full app  | Final MVC implementation with server-rendered Razor views. In progress.         |
| 03    | Subapp 2 · full app  | The same full product with a separate React frontend and .NET API. Not started. |

Both final subapps share features, behaviour and design.

### Phase 01 · Subapp 1 · basic app

- [x] MVC foundation ([spec 01](specs/phase-01/01-mvc-foundation-tammzz.md))
- [x] Backend: data layer, sample data and repository queries ([spec 02](specs/phase-01/02-backend-bhavan-tammzz.md))
- [x] Views and forms ([spec 03](specs/phase-01/03-views-and-forms-tammzz.md))
- [x] Error handling, logging and integrated QA ([spec 04](specs/phase-01/04-qa-reliability-tara.md))
- [x] Reviewed and accepted by the team ([Phase 01 quality gate](docs/planning/phase-01.md#quality-gate))

### Phase 02 · Subapp 1 · full app

- [x] Basic-app quality gate accepted and full-app design started.
- [x] Shared design scope and initial Figma structural audit recorded.
- [ ] Redesign and approve each journey using the existing library.
- [ ] Prepare each approved journey's MVC handoff and implementation spec. Auth can precede the remaining full-app design.
- [ ] Implement and verify the full MVC app against the final-delivery requirements.

The [Phase 02 plan](docs/planning/phase-02.md) and [spec overview](specs/phase-02/README.md) track the remaining work. Accounts, sessions and profiles have backend services, but their pages are not built yet.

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

## Default accounts

Every default account uses the password tst123.stalder!.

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
├── docs/                   Product, design, planning, reviews and quality records
└── specs/                  Task specs for each phase
```
