# Task 01 — MVC foundation

Author: @Tammzz

Status: **complete and committed** (branch `setup/mvc-foundation`).

## Goal and boundary
A runnable, database-free ASP.NET Core 10 MVC skeleton for the views task. Product views, entities, CRUD, error handling and the assessed documents were out of scope.

## What was set up
- Project `Subapp-1/RoomBooking.csproj`, solution `RoomBooking.slnx`, target `net10.0`, nullable reference types and implicit usings. No authentication.
- Standard Controllers, Models, Views and wwwroot; `AddControllersWithViews`, conventional Home/Index routing and `MapStaticAssets`. The template exception handling is left for @Tara to extend.
- No extra NuGet packages. Bootstrap, jQuery and the validation scripts are the template's local assets (spec 03 replaces Bootstrap with Tailwind).
- DM Sans loads from Google Fonts (upright, weights 100–1000, `display=swap`) through one `--font-family-ui` variable, with a system sans-serif fallback. Body 400, headings 700. (Spec 03 self-hosts DM Sans instead.)
- The template Home and Privacy pages stay as scaffolding until spec 03 replaces them.

Course patterns: [MVC starter](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/Introduction/FirstMVC), [input validation](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/4-ErrorHandling-Logging/Demo-ErrorHandlingLogging-3-InputValidation).

## Checks
- Restore and build: 0 warnings, 0 errors. Home, Privacy, CSS and scripts returned HTTP 200.
- DM Sans loaded at weights 400 and 700; no horizontal overflow at 390 and 1280px.
- Not tested: the font fallback with Google Fonts blocked.

## Next
Backend alignment is [spec 02](02-backend-alignment-tammzz.md); views and forms are [spec 03](03-views-and-forms-tammzz.md).
