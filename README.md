# ITPE3200-H26-exam

Team campus room-booking project. The current delivery is Subapp 1, built with ASP.NET Core 10 MVC.

New team members: read the shared [product context](docs/PRODUCT.md), [design decisions](docs/DESIGN.md) and [Phase 01 plan](docs/phases/phase-01.md). Create a short docs/phases/my-phase-01.md for your assignment, tasks, blockers and handover. Personal my-* documents stay local and Git-ignored; shared plans and the task specs in [specs/](specs/) stay in Git.

## Figma pages
- [Subapp 1 · Canvas](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=0-1) — MVC wireframes, the ERD, and notes on the data model and date/time rule.
- [Subapp 1 · Mobile walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=211-4918) — connected MVC screens.
- [Subapp 1 · Tablet walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=876-45862) — the mobile screens at 768px, content capped at 600px.
- [Subapp 1 · Desktop walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=459-1909) — connected desktop screens at 1440px.
- [Full project · Mobile wireframes & flows](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5112) — broader-product screens and journey diagrams.
- [Full project · Mobile walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=106-2001) — connected broader-product screens.
- [Full project · Sitemap](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5114) — overall page structure.
- [Project library](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5113) — shared components and icons.
- [Explorations · not decisions](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=955-48820) — archived explorations (typography, alternative Book a room layouts). Not part of any spec.

These links open Figma design pages. Use Present in a walkthrough page to run its prototype. Full-project references do not expand the current Subapp 1 scope.

## Run Subapp 1
Prerequisite: .NET 10 SDK. Check with `dotnet --list-sdks`.

From the repository root:
```powershell
dotnet restore Subapp-1/RoomBooking.slnx
dotnet build Subapp-1/RoomBooking.slnx --no-restore
dotnet run --project Subapp-1/RoomBooking.csproj --launch-profile http
```
Open the local address printed in the terminal; stop with Ctrl+C. For the template HTTPS profile, trust a local development certificate with `dotnet dev-certs https --trust`, then use `--launch-profile https`.

## Current status
- MVC foundation: done ([spec 01](specs/01-mvc-foundation-tammzz.md)).
- Backend alignment: entities, sample data and repository queries done and merged to `main` ([spec 02](specs/02-backend-alignment-tammzz.md)).
- Views and forms: in progress ([spec 03](specs/03-views-and-forms-tammzz.md)). The foundation, shared partials, Dashboard, Book a room and room page are built. Step 6 adds Add booking details → Check your booking → Room reserved, with retained input, validation and clash handling. Review saves nothing; Confirm revalidates and saves through the existing repository, then redirects to confirmation. AI checks passed on disposable databases; the developer has completed testing, reported a clean build and marked step 6 complete. The commit remains pending. My bookings, booking details and editing are later steps, so those links still return 404.
- No authentication.

Step 6 follows the [approved design decisions](specs/03-views-and-forms-tammzz.md#step-6-design-decisions): confirmation has no back navigation, the clash state has one room-change action, and Try again returns through Review. Room changes and Review/back retain an encrypted, authenticated request-carried draft for two hours. Separate tabs carry separate drafts; missing or expired drafts show a recovery page. Without JavaScript, mobile Edit uses the room page with Continue and Cancel.

## Structure
- `Subapp-1/Controllers`: MVC actions.
- `Subapp-1/Models`: Room, Booking, BookingType and the error model.
- `Subapp-1/Views`: Razor views, shared layout and partials.
- `Subapp-1/ViewModels`: input and display models for the views.
- `Subapp-1/Styles`: `site.css`, the Tailwind input with the design tokens.
- `Subapp-1/wwwroot`: built CSS, scripts, the icon sprite and template libraries (included locally; no npm or LibMan install).
- `Subapp-1/DAL`: database context, sample data (`DBInit`) and repositories.
- `Subapp-1/Helpers`: shared helpers, e.g. campus time ↔ UTC conversion.
- `Subapp-1/Program.cs`: application setup and routing.

NuGet: `Microsoft.EntityFrameworkCore.Sqlite` 10.*.

## Database
SQLite, file `Subapp-1/BookingRoom.db` (Git-ignored). SQLite also keeps `BookingRoom.db-shm` and `BookingRoom.db-wal` next to it; `BookingRoom.db*` below means all three.
- The first run creates the database and adds the sample data. After that, data persists between runs, including your own changes; deleted sample data is not added back.
- **To reset, stop the app and delete `BookingRoom.db*`.** Do this after pulling an entity change (currently `Room.Campus` and `Booking.Type`), because `EnsureCreated` never updates an existing database, and before a demo, because the sample bookings are dated relative to the first run.
- Sample data matches the Subapp 1 prototypes: five rooms on Willow Campus (A-204, A-206, B-101, B-103, B-105); four bookings for the demo student, Miya Cruz (three upcoming, one past); five other students' bookings; and three campus blocks (Teaching, Exam, Maintenance) that show as Unavailable. Details are in [spec 02](specs/02-backend-alignment-tammzz.md#sample-data).
- There are no accounts. New bookings are made in the demo student's name (`Helpers/DemoStudent.cs`), and My bookings lists only hers.
- Times are stored in UTC and shown in campus time (Europe/Oslo) through `Helpers/CampusTimeConversion.cs`. Bookings start and end on :00 or :30.

For save checks without touching the working database, start a separate app instance with a disposable absolute SQLite path and another port:
```powershell
dotnet run --no-launch-profile --project Subapp-1/RoomBooking.csproj -- --urls http://127.0.0.1:5266 --ConnectionStrings:RoomBookingDbContextConnection="Data Source=C:/Temp/room-booking-check.db"
```
Create the parent directory first. The usual seed initialises this separate database; do not reset the working database for these checks. Confirmation reads an actual saved row, whereas Review is only a preview.

## Styles
Tailwind CSS v4, built with the standalone CLI (no Node install). Edit `Subapp-1/Styles/site.css`; never edit `Subapp-1/wwwroot/css/site.css`, which is the built file and is committed. You only need the CLI when you change styles or add class names to a view:
1. Download the CLI for your system (v4.3.3) from the [Tailwind releases](https://github.com/tailwindlabs/tailwindcss/releases/tag/v4.3.3) into `Subapp-1/tools/` (Git-ignored):
   - Windows: `tailwindcss-windows-x64.exe`, saved as `tailwindcss.exe`.
   - macOS: `tailwindcss-macos-arm64` (Apple silicon) or `tailwindcss-macos-x64` (Intel), saved as `tailwindcss`.
   - Linux: `tailwindcss-linux-x64` or `tailwindcss-linux-arm64`, saved as `tailwindcss`.
   - On macOS and Linux, make it executable: `chmod +x Subapp-1/tools/tailwindcss`. If macOS blocks it, run `xattr -d com.apple.quarantine Subapp-1/tools/tailwindcss`.
2. Run `dotnet build`. It rebuilds the CSS when the CLI is present and skips that step when it is not. To build the CSS alone: `tools/tailwindcss -i Styles/site.css -o wwwroot/css/site.css --optimize` from `Subapp-1` (`tools\tailwindcss.exe` on Windows).

Supported browsers: current Chrome, Edge, Firefox and Safari, on desktop and mobile (Tailwind v4's baseline: Chrome and Edge 111+, Safari 16.4+, Firefox 128+). `--optimize` rewrites nested CSS and media ranges so these versions read the built file.

## Typography
DM Sans, self-hosted in `Subapp-1/wwwroot/fonts` (variable font, weights 100–1000 and optical sizes, Latin and Latin Extended files; SIL Open Font License in `OFL.txt`). No request goes to Google or another third party. `font-display: swap` shows a system sans-serif until it loads. It is set once in the Tailwind theme (`--font-sans` in `Styles/site.css`), at optical size 14.

## Collaboration
Work in focused branches and hand over a buildable, reviewed milestone. Each member commits their own work. Don't commit, push or expand another member's scope without an explicit instruction.

@Tammzz owns all views and their backend integration, including controllers, form contracts, entity/view-model mapping, repository calls and save/result handling. @Bhavan2001 owns repository internals and database checks; QA & Reliability remains @Tarmiya's.
