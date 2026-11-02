# ITPE3200-H26-exam

Team campus room-booking project. We are building the full Subapp 1 in ASP.NET Core MVC. Its basic app was the early progress delivery for TA feedback. The current code still has the basic app's screens.

Start with the [documentation guide](docs/README.md): it shows where each document is and which phase it belongs to. New team members then read the [product context](docs/product/PRODUCT.md), the [design decisions](docs/design/DESIGN.md) and the [Phase 01 record](docs/planning/phase-01.md). Personal `my-*` notes stay local and Git-ignored.

## Deliveries and status

| Phase | Delivery | Purpose and architecture |
| --- | --- | --- |
| 01 | Subapp 1 · basic app | Early progress delivery for TA feedback. A simplified ASP.NET Core MVC app. |
| 02 | Subapp 1 · full app | Final MVC implementation with server-rendered Razor views. In progress. |
| 03 | Subapp 2 · full app | The same full product with a separate React frontend and .NET API. Not started. |

The two final subapps share the agreed features, behaviour and design. Their architecture differs. See the [documentation guide](docs/README.md) for phase boundaries.

### Phase 01 · Subapp 1 · basic app
- [x] MVC foundation ([spec 01](specs/phase-01/01-mvc-foundation-tammzz.md))
- [x] Backend: data layer, sample data and repository queries ([spec 02](specs/phase-01/02-backend-bhavan-tammzz.md))
- [x] Views and forms ([spec 03](specs/phase-01/03-views-and-forms-tammzz.md))
- [x] Error handling, logging and integrated QA ([spec 04](specs/phase-01/04-qa-reliability-tara.md))
- [x] Reviewed and accepted by the team ([Phase 01 quality gate](docs/planning/phase-01.md#quality-gate))

The team accepted this early milestone. It is the foundation for the final Subapp 1 delivery.

## Run Subapp 1
- **.NET:** you need the .NET 10 SDK (check with `dotnet --list-sdks`). The app is ASP.NET Core 10 MVC for both the backend and the frontend.
- **Node.js:** not used. There is no `npm install` step; the CSS is already built and included.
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
- **First run:** `Database.Migrate()` creates database tables and the DBInit adds the necessary sample data. After that your changes are kept.
- **Sample data:** five rooms on Willow Campus, four bookings for the demo student (Miya Cruz), five for other students and three campus blocks. Details in [spec 02](specs/phase-01/02-backend-bhavan-tammzz.md#sample-data).
- **No accounts:** All new bookings are made in the demo student's name (`Helpers/DemoStudent.cs`).
- **Times** are stored in UTC and shown in campus time (Europe/Oslo). Bookings start and end on :00 or :30.

**How to reset db:** Stop the app, delete the database, and run the app again. It creates a new database with the original sample data (listed above).
```powershell
Remove-Item BookingRoom.db*
```
On macOS and Linux: `rm BookingRoom.db*`

Do this when:
- the app shows an error after you pulled new code.
- If you still have the database files from before the switch over to migrations. App will fail when started. 
- the sample bookings look old. Their dates are set on the day the database is created, so start fresh before a demo.
- If you've tinkered with the data during your dev runs, and want to start afresh.

To test without touching your database, run a second instance on a throwaway one (create the folder first):
```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5266 --ConnectionStrings:RoomBookingDbContextConnection="Data Source=C:/Temp/room-booking-check.db"
```

**Updating migrations for model change:** 
- Run `dotnet tool restore` once per machine, and again only if dotnet-tools.json changes.   
- Make sure to pull any changes before adding any migration. When changing an entity class or the DbContext, you run `dotnet ef migrations add <name>` name it after the change you've done. This is run from Subapp-1 only needed when you change a model then to update that change you will run this command. 
- If you want to undo a migration, run `dotnet ef migrations remove`, do not delete the migration files manually but use this command instead.


## Structure
| Folder in `Subapp-1/` | Holds |
| --- | --- |
| `Controllers` | MVC actions |
| `Models` | Room, Booking and BookingType |
| `ViewModels` | Input and display models for the views |
| `Views` | Razor views, the shared layout and partials |
| `DAL` | Database context, sample data (`DBInit`) and repositories |
| `Helpers` | Shared rules, for example the time validator and campus time conversion |
| `Styles` | `site.css`, the Tailwind input with the design tokens |
| `wwwroot` | Built CSS, scripts, icons, fonts and client libraries |
| `Program.cs` | Application setup, logging and routing |
| `Migrations` | EF Migrations, contains database schemas | 

NuGet packages: EF Core SQLite, Serilog and EF Core Design (migrations). Logs go to the console and to `Logs/`.

## Styles
Tailwind CSS v4 with the standalone CLI (no Node install). DM Sans is self-hosted in `wwwroot/fonts`.
- Edit `Subapp-1/Styles/site.css`. Never edit `wwwroot/css/site.css`: it is the built file, and it is committed, so the app runs without the CLI.
- You only need the CLI when you change styles or add class names. Download v4.3.3 from the [Tailwind releases](https://github.com/tailwindlabs/tailwindcss/releases/tag/v4.3.3) into `Subapp-1/tools/` and save it as `tailwindcss.exe` (Windows) or `tailwindcss` (macOS and Linux, then `chmod +x`).
- `dotnet build` rebuilds the CSS when the CLI is there and skips that step when it is not.
- Supported browsers: current Chrome, Edge, Firefox and Safari.

## Figma pages
- Subapp 1 · basic app: [canvas with wireframes and ERD](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=0-1), [mobile](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=211-4918), [tablet](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=876-45862) and [desktop](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=459-1909) walkthroughs. Figma still calls these pages “Subapp 1”.
- [Project library](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5113): shared components, icons and variables.
- Full project, active redesign for both final subapps (legacy frames remain provisional): [wireframes and flows](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5112), [mobile walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=106-2001), [sitemap](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5114).
- [Explorations](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=955-48820): active or archived ideas, not decisions.

Use Present on a walkthrough page to run its prototype (they're interactive).

## Collaboration
Work in focused branches, then create PR and hand over a buildable, reviewed milestone. Use the [branch naming convention and inventory](docs/README.md#branches) when creating a branch. Each member commits their own work and stays within their own scope.
