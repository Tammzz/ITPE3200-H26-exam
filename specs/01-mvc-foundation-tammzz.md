# Task 01 — MVC foundation

Author: @Tammzz

## Goal and boundary
Create a runnable, database-free ASP.NET Core MVC foundation for our next views/forms task. This task does not implement the six product views, domain entities, database CRUD, custom error handling/logging or assessed analysis documents.

## Implementation
- Application: RoomBooking; project directly in Subapp-1/RoomBooking.csproj; solution RoomBooking.slnx.
- Target net10.0 with nullable reference types and implicit usings. No authentication.
- Standard Controllers, Models, Views and wwwroot structure; shared layout, view imports/startup and validation scripts retained.
- Program.cs uses AddControllersWithViews, conventional Home/Index routing and MapStaticAssets. Standard template exception handling remains for the assigned member to extend.
- No additional NuGet references: MVC comes from Microsoft.NET.Sdk.Web. Bootstrap, jQuery and validation scripts are the template's local assets, not a new frontend framework decision.
- The shared Razor layout imports the official Google Fonts stylesheet for upright DM Sans across its full variable weight range, 100–1000 (including intermediate weights), while retaining the optical-size range 9–40, with display=swap and preconnect links. No local font files or font packages are included.
- Google Fonts supplies the font-face declarations. A single --font-family-ui variable controls typography; body is 400 and headings 700. Controls inherit the family, and a system sans-serif fallback remains available.
- Preserve template content as scaffolding until Task 02. Website font selection is DM Sans; wireframes remain Lato.

## Course alignment
Reference the professor's patterns rather than copying an entire lab application:
- MVC starter: https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/Introduction/FirstMVC
- Input validation (next task): https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/4-ErrorHandling-Logging/Demo-ErrorHandlingLogging-3-InputValidation

The starter targets .NET 10. The validation lab uses Data Annotations and ModelState; database/logging portions belong to our teammates.

## Reproduction
From the repository root:
```powershell
dotnet restore Subapp-1/RoomBooking.slnx
dotnet build Subapp-1/RoomBooking.slnx --no-restore
dotnet run --project Subapp-1/RoomBooking.csproj --launch-profile http
```
Open the address printed by the application. No database, Node installation or secrets are required.

## Acceptance / status
Implementation was prepared on Git branch `setup/mvc-foundation`. The following checks were completed on 29 September 2026 during the foundation setup; they are historical verification results, not a new test run.

- Restore succeeded; build completed with 0 warnings and 0 errors.
- Home, template Privacy, CSS, Bootstrap and jQuery returned HTTP 200.
- Browser inspection found the Google Fonts stylesheet, loaded font status and passing regular/bold font checks. Body weight was 400, heading weight 700, and the navigation button used the DM Sans font family.
- The scaffold showed no horizontal overflow at 390px and 1280px widths.
- No entity/database packages or product CRUD implementation were included.

Remaining verification: a forced font-network failure was not simulated; the system sans-serif fallback is configured in CSS. Product form controls and booking journeys must be checked when those views are implemented. These results cover the foundation only.

## Next task — not implemented here
Agree routes, view models and POST destinations with the backend member; then implement the six page families and supporting states as clearly labelled previews with sample data and server input validation. Record a separate task specification before that milestone. The backend member later connects persistence; no preview success message proves a booking was saved.