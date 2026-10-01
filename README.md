# ITPE3200-H26-exam

Team campus room-booking project. The current delivery is Subapp 1, built with ASP.NET Core 10 MVC.

New team members: start with the [AI workflow guide](docs/ai-workflow-guide.md). Read the shared [product context](docs/PRODUCT.md), [design decisions](docs/DESIGN.md) and [Phase 01 plan](docs/phases/phase-01.md). Create a short docs/phases/my-phase-01.md for your assignment, tasks, blockers and handover. Personal my-* documents stay local and Git-ignored; shared plans and [task specs](specs/01-mvc-foundation-tammzz.md) remain in Git.

## Figma pages
- [Subapp 1 · Canvas](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=0-1) — current MVC wireframes, ERD and typography exploration.
- [Subapp 1 · Mobile walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=211-4918) — connected MVC screens.
- [Full project · Mobile wireframes & flows](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5112) — broader-product screens and journey diagrams.
- [Full project · Mobile walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=106-2001) — connected broader-product screens.
- [Full project · Sitemap](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5114) — overall page structure.
- [Project library](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5113) — shared components and icons.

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
This is the MVC skeleton and font foundation. Home and Privacy are template scaffolding. Product views, validation and database CRUD are not implemented yet. There is no database setup requirement or authentication.

## Structure
- Subapp-1/Controllers: MVC actions.
- Subapp-1/Models: template error model; domain entities belong to the backend member.
- Subapp-1/Views: Razor pages within MVC, shared layout and partials.
- Subapp-1/wwwroot: local CSS, scripts, template libraries.
- Subapp-1/Program.cs: application setup and routing.
- Subapp-1/DAL: database context, sample data (DBInit) and repositories.
- Subapp-1/Helpers: shared helpers, e.g. campus time ↔ UTC conversion.

The template libraries are included locally; no npm or LibMan install is needed. 
Added NuGet package: Microsoft.EntityFrameworkCore.Sqlite 10.*. 

## Database 
Uses a SQLite Database
- The first start with the commands in #Run Subapp1 now creates the Db, and adds sample data that can have crud operations done to it, meaning it will persist. 
- If you run the application again, the sample data if removed in earlier run is not added again, as mentioned it is persistent now, this is also gitingored therefore its not commited. 
- Only way to regain sample data is to delete .db file, meaning you also delete any other CRUD operations you might have done on the entities here. This must be done while the application is not running.
-  Forms and views will use the Oslo Timezone, while the times of the bookings are stored as utc. Through the helper.  

## Typography
DM Sans is the current website family (headings and body). Edit `--font-family-ui` in site.css to change it later. The shared layout loads the full upright variable weight range (100–1000) of DM Sans from Google Fonts using its hosted stylesheet and display=swap. The site uses a system sans-serif fallback while loading or if the font is unavailable.

## Collaboration
Work in focused branches and hand over a buildable, reviewed milestone. Changes in this setup are intentionally uncommitted; the repository owner will commit them. Do not commit, push or expand another member's scope without an explicit instruction.
