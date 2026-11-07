# ITPE3200-H26-exam

Team campus room-booking project. We are building the full MVC app from the basic app reviewed by the TAs. The code has basic screens, EF migrations, booking/invitation services, Student/Identity storage and a service for creating Student profiles. Registration and sign-in remain unfinished.

Start with the [documentation guide](docs/README.md), then read [Product](docs/product/PRODUCT.md), [Design](docs/design/DESIGN.md) and the [Phase 02 plan](docs/planning/phase-02.md). Personal notes stay local and Git-ignored.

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

See the [phase plan](docs/planning/phase-02.md), [Figma spec](specs/phase-02/01-shared-design.md) and [Phase 03 outline](docs/planning/phase-03.md) for scope and ownership.

[Migrations](specs/phase-02/02-data-foundation.md), the [booking service](specs/phase-02/04-booking-management.md) and [Message/participant storage](specs/phase-02/02-data-foundation.md) are merged. Sample-owner mapping and feature operations remain unfinished.

[Spec 05](specs/phase-02/05-participation-attendance.md) plans attendance/ending, [spec 04](specs/phase-02/04-booking-management.md) booking management, and [spec 06](specs/phase-02/06-booking-chat.md) chat. Their task dependencies are in the [spec overview](specs/phase-02/README.md).

[Auth](specs/phase-02/03-accounts-profiles.md) is planned, not implemented. Guests will browse rooms and availability. Activity discovery requires sign-in, and booking actions require permission. The MVP has no email verification or email-based recovery and cannot verify student eligibility. See the [identity limitation](docs/product/PRODUCT.md#access-and-mvp-identity-limitation).

## Run Subapp 1


- **.NET:** install the .NET 10 SDK (check with `dotnet --list-sdks`).
- **Node.js:** not needed. Built CSS is included.
- **Login:** none. The app opens on the dashboard as the demo student, and every page is reachable from there.

Open a terminal in the project root folder and run:
```powershell
cd Subapp-1
dotnet run
```
`dotnet run` downloads the packages, builds the app and starts it. Open the address printed in the terminal (http://localhost:5242); stop with Ctrl+C. The other commands in this README are also run from the `Subapp-1` folder.

For HTTPS, run `dotnet dev-certs https --trust` once and start with `dotnet run --launch-profile https`.

## Database

SQLite, in `Subapp-1/BookingRoom.db` (Git-ignored, with its `-shm` and `-wal` files).
- **Startup:** `Database.Migrate()` applies pending migrations. `DBInit` seeds sample data only when there are no rooms. Existing changes are kept.
- **Sample data:** five rooms on Willow Campus, four bookings for the demo student (Miya Cruz), five for other students and three campus blocks. Details in [spec 02](specs/phase-01/02-backend-bhavan-tammzz.md#sample-data).
- **Accounts:** Identity/Student storage exists, but registration and sign-in are not implemented. New bookings still use the demo student's name (`Helpers/DemoStudent.cs`).
- **Times** are stored in UTC and shown in campus time (Europe/Oslo). Bookings start and end on :00 or :30.

**Reset disposable sample data:** use this only to refresh demo dates/data or replace an old `EnsureCreated()` database whose data is no longer needed. Back up any bookings you want to keep. Normal pulls and schema updates use migrations, not a reset.

Stop the app and run these commands from `Subapp-1`. Restart to create fresh sample data:
```powershell
Remove-Item -LiteralPath BookingRoom.db, BookingRoom.db-shm, BookingRoom.db-wal -ErrorAction SilentlyContinue
```
On macOS and Linux: `rm -f BookingRoom.db BookingRoom.db-shm BookingRoom.db-wal`.

The migration change has no data-preserving conversion for an old `EnsureCreated()` database. See [spec 02](specs/phase-02/02-data-foundation.md#requirements-and-contracts) before replacing one.

To test without touching your database, run a second instance on a throwaway one (create the folder first):
```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5266 --ConnectionStrings:RoomBookingDbContextConnection="Data Source=C:/Temp/room-booking-check.db"
```

**Model changes:** run these from `Subapp-1`:

- Run `dotnet tool restore` on first setup and when `dotnet-tools.json` changes.
- Pull shared changes before adding a migration. After changing an entity or DbContext, run `dotnet ef migrations add <name>` with a descriptive name.
- Remove the latest unapplied migration with `dotnet ef migrations remove`, rather than deleting its files. Startup applies pending migrations.

## Structure

| Folder in `Subapp-1/` | Holds                                                                   |
| --------------------- | ----------------------------------------------------------------------- |
| `Controllers`         | MVC actions                                                             |
| `Models`              | Room, Booking, Student and BookingType                                  |
| `ViewModels`          | Input and display models for the views                                  |
| `Views`               | Razor views, the shared layout and partials                             |
| `DAL`                 | Database context, sample data (`DBInit`) and repositories               |
| `Service`             | Booking rules, transactional create/update operations and their results |
| `Helpers`             | Shared rules, for example the time validator and campus time conversion |
| `Styles`              | `site.css`, the Tailwind input with the design tokens                   |
| `wwwroot`             | Built CSS, scripts, icons, fonts and client libraries                   |
| `Program.cs`          | Application setup, logging and routing                                  |
| `Migrations`          | Versioned EF schema changes                                             |

NuGet packages: EF Core SQLite, Serilog and EF Core Design (migrations). Logs go to the console and to `Logs/`.

## Styles

Tailwind CSS v4 with the standalone CLI (no Node install). DM Sans is self-hosted in `wwwroot/fonts`.
- Edit `Subapp-1/Styles/site.css`. Never edit `wwwroot/css/site.css`: it is the built file, and it is committed, so the app runs without the CLI.
- You only need the CLI when you change styles or add class names. Download v4.3.3 from the [Tailwind releases](https://github.com/tailwindlabs/tailwindcss/releases/tag/v4.3.3) into `Subapp-1/tools/` and save it as `tailwindcss.exe` (Windows) or `tailwindcss` (macOS and Linux, then `chmod +x`).
- `dotnet build` rebuilds the CSS when the CLI is there and skips that step when it is not.
- Supported browsers: current Chrome, Edge, Firefox and Safari.

## Figma pages

- [Shared · Design system & components](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5113): tokens, typography, icons and approved reusable controls. Unvetted components stay on Explorations.
- Full app, shared by Phase 02 MVC and Phase 03 React/API: [screen masters](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1247-27675), [documentation and project guide](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5112) and [sitemap](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=23-185). The [mobile](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=106-2001), [tablet](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1412-40005) and [desktop](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1412-40006) prototype pages contain the adopted registration/sign-in, profile and guest-booking journeys. The [legacy 408px walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1412-40004) is archived on Explorations.
- [Explorations · Proposals & archive](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1254-16969): proposals, draft source components, review notes and prototypes stay here until vetted. Now contains active work, Parked is added when needed, and Archive keeps recorded decisions and historical references. Move sources to master/shared component pages only after explicit approval.
- Basic app (Phase 01): [screen masters](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1247-27674), [documentation and ERD](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=0-1), and [mobile](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=211-4918), [tablet](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=876-45862) and [desktop](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=459-1909) walkthroughs. Former canvas state specimens are retained beside the walkthroughs pending duplicate cleanup.

Use Present on a device page and choose a journey to run its prototype.

## Collaboration

Use focused branches and pull requests, following the [branch guide](docs/README.md#branches).
