# Task 05 — Backend data layer: entities, database setup, repositories and campus time

Author: @Bhavan2001

Status: **implemented and merged to `main`; ** Builds with 0 warnings and 0 errors (5 Oct 2026, .NET SDK 10.0.400).

## Goal and boundary
Give Subapp 1 a persistent SQLite data layer for exactly two entities, Room and Booking. That means repositories the controllers can call, database-side booking rules, and one shared rule for campus time and UTC.

In scope (Phase 01 allocation): entities and database mapping, database setup and sample data, repository CRUD, record-existence checks, database-dependent checks such as booking overlaps, and the expected results the views display.

Out of scope:
- Controllers, view models, form validation and the campus-time conversion in the controllers. These belong to @Tammzz, see [spec 03](03-views-and-forms-tammzz.md).
- Exception handling and logging. These belong to Tara, see [spec 04](04-qa-reliability-tara.md).

[Spec 02](02-backend-alignment-tammzz.md), by @Tammzz, later extended this layer to match the ERD and prototypes. Its changes are credited there and only summarised below, so the current contract is in one place.

## What I built

| Commit | Date | Work |
| --- | --- | --- |
| `f11f5f8` | 30 Sep | `Room` and `Booking` entities and `RoomBookingDbContext`. `Microsoft.EntityFrameworkCore.Sqlite 10.*` and the connection string. `DBInit` with sample data. `IBookingRepository`/`BookingRepository` with CRUD and the overlap check inside a transaction. `IRoomRepository`/`RoomRepository` reads. DI registration. `*.db` files Git-ignored. |
| `bc9668e` | 1 Oct | Changes from @Tammzz's review: data persists across restarts, sample data only on first creation, one database location, setup in every environment, the `ResultsFromBooking` enum, room-existence checks, the return/throw contract, `GetRoomWithBookings` for the room timeline, `Helpers/CampusTimeConversion`, and the README database section. |
| `ace5e02` | 5 Oct | `ILogger<T>` injected into both repositories, ready for log messages. |

## Database setup
- **Location.** The file is always `Subapp-1/BookingRoom.db`. `Program.cs` reads `ConnectionStrings:RoomBookingDbContextConnection` and resolves its file name against `ContentRootPath`. Before this change, the relative path `Data Source=BookingRoom.db` depended on the terminal folder: starting from the repository root and from `Subapp-1` gave two separate databases.
- **Creation.** `DBInit.Seed` runs on every start, in every environment. `EnsureCreated()` creates the file and the tables only if they are missing. An existing database is never deleted or changed, because the original `EnsureDeleted()` was removed.
- **Sample data.** It is added only when `EnsureCreated()` returns `true`, meaning the database was just created. Deleted sample bookings stay deleted after a restart. To reset, stop the app and delete `Subapp-1/BookingRoom.db*`. The current sample rooms and bookings are @Tammzz's (spec 02), and their times are converted with `CampusTimeConversion`.
- **Run instructions** are in the README: *Run Subapp 1* and *Database*.

## Repository contract
This is the rule agreed with @Tammzz and Tara:

| Situation | The repository |
| --- | --- |
| An unexpected database failure | Rethrows (`throw;`). Tara's central handling logs it and shows the generic 500 page |

`ResultsFromBooking`:

| Value | Meaning | Source |
| --- | --- | --- |
| `Success` | Saved | me |
| `Clash` | Overlaps another booking in the same room | me |
| `NotFoundRoom` | `RoomId` doesn't match a room | me |
| `BookingNotFound` | `Update`: the booking doesn't exist | me |
| `InvalidTimeRange` | End not after start, or a time not on :00/:30 | @Tammzz, spec 02 |

**Overlap rule**, used everywhere: two bookings overlap when `a.StartUtc < b.EndUtc && a.EndUtc > b.StartUtc`. A booking ending exactly when another starts doesn't clash. `Update` excludes the booking's own id.

**Check-and-save.** `Create` and `Update` run the room check, the overlap check and the save in one transaction. Microsoft.Data.Sqlite starts it with `BEGIN IMMEDIATE`, so two requests can't both pass the check for the same slot. The transaction is rolled back automatically if it's never committed.

The room check lives in `BookingRepository` because "a booking must belong to an existing room" is a booking rule, and it has to share the transaction with the save. A service layer is deferred until later phases bring more rules (booking limits, check-in, waitlists).

| Method | Returns | Author |
| --- | --- | --- |
| `BookingRepository.GetAll()` | All bookings with their room, by start time | me |
| `BookingRepository.FindBookingById(id)` | The booking with its room, or `null` | me (`AsNoTracking`: spec 02) |
| `BookingRepository.BookingHasOverlap(roomId, bookingId, startUtc, endUtc)` | `bool` | me |
| `BookingRepository.Create(booking)` | `ResultsFromBooking`. EF sets `booking.BookingId` on success | me |
| `BookingRepository.Update(booking)` | `ResultsFromBooking`. Copies only `RoomId`, `Title`, `Description` and the times onto the stored booking | me; field copy: spec 02 |
| `BookingRepository.Delete(id)` | `false` = not found | me |
| `BookingRepository.GetBookings(query)` | My bookings: tabs, search and date range | spec 02 |
| `RoomRepository.GetAllRooms()`, `GetById(id)` | Rooms only, without bookings; `GetById` returns `null` if not found | me |
| `RoomRepository.GetAvailableRooms(startUtc, endUtc)` | Rooms with no overlapping booking, by name | me |
| `RoomRepository.GetRoomWithBookings(roomId, startUtc, endUtc)` | One room with only the bookings that overlap the range, in start order, or `null`. Used for the room page timeline | me |


All repository parameters and entity times are **UTC**.

## Campus time: `Helpers/CampusTimeConversion`
Forms and pages use **Europe/Oslo** campus time, and the database stores **UTC**. All conversions go through this static class, which uses the time zone's own rules, so there is no fixed +1/+2 offset.

| Member | Purpose |
| --- | --- |
| `CampusTimeZone` | `TimeZoneInfo` for `"Europe/Oslo"`, looked up once |
| `TryConvertToUtc(campusTime, out utcTime)` | Campus time → UTC. Returns `false` for times that don't exist (spring change, e.g. 02:30 on 29 Mar 2026) or happen twice (autumn change, e.g. 02:30 on 25 Oct 2026), so the form can show a message |
| `TryToConvertToCampusTime(utcTime)` | UTC → campus time for display. It marks the input as UTC first, because SQLite returns times without their `Kind`. This direction can't fail |
| `CampusDayTimelineRange(date)` | One campus day (00:00 to next 00:00) as a UTC range, so bookings just after midnight count on the right Oslo day. Midnight is always valid in Oslo, so it isn't checked |

Used by `BookingsController`, `RoomsController`, `BookingDisplay`, `BookingListBuilder`, `RoomSearchBuilder` and `DBInit`.

## Entities
- **`Booking.Name`** is the organiser's display name, because Subapp 1 has no User entity. It is never taken from a form: controllers set it to `DemoStudent.Name` (spec 02/03). **`Title`** is the activity title.
- **`Booking.Room`** is non-nullable with `= default!`: a booking always has a room. The relationship is required through the non-nullable `int RoomId` foreign key. The navigation is only filled when it's loaded with `Include`. Forms bind view models, not the entity, so it doesn't need `[ValidateNever]`.
- `Room.Equipment` is a `List<string>` that EF stores as JSON. `Room.Campus` and `Booking.Type` were added in spec 02.

## Checks
- **5 Oct 2026:** `dotnet build Subapp-1/RoomBooking.slnx` gives 0 warnings and 0 errors.
- **1 Oct 2026, with the sample data of that time:**
  - Starting from the repository root with the README command created only `Subapp-1/BookingRoom.db`, with no second file in the root.
  - A start without a database created both tables and inserted the sample rooms and bookings.
  - A restart ran no `CREATE` or `INSERT`.
  - These checks used a backup of the developer database, which was restored afterwards.
- **With the current sample data:** spec 02 records a fresh run (5 rooms, 12 bookings, nothing added on a second run) and a result for every repository method (`Success`, `Clash`, `InvalidTimeRange`, `NotFoundRoom`, `BookingNotFound`, Delete true/false). Spec 04 records Tara's fresh-clone setup, persistence and repository-failure checks, which reached the generic 500 page with central logging.
- **Tested by me:**
  - two simultaneous bookings for the same slot (relies on SQLite's write lock)
  - a first run in winter time
  - a start outside Development on the current code
- **Owner's independent QA without AI** (phase-01 quality gate): Completed.*

## Known limitations and follow-ups
| Item | Owner | Note |
| --- | --- | --- |
| `_logger` is injected but not used in the repositories | Bhavan| Spec 04 doesn't require per-CRUD repository logging. Failures are logged centrally. Add messages in a later phase if wanted. |
| Times read from SQLite have `Kind = Unspecified` | Bhavan | `CampusTimeConversion` relabels them, so display is correct. Code that calls `ToLocalTime()`/`ToUniversalTime()` directly would be wrong. A UTC `ValueConverter` in `RoomBookingDbContext` would fix this at the source. |
| `TryToConvertToCampusTime` has a `Try` name but can't fail | Bhavan, with @Tammzz | Renaming to `ConvertToCampusTime` touches 17 call sites in @Tammzz's code, so agree before changing it. |
| Leftovers | Bhavan | The empty `if (app.Environment.IsDevelopment()) { }` in `Program.cs`, and the "Potentially add an Error" note in `ResultsFromBooking.cs`. The team decided to throw. |
| `EnsureCreated` instead of migrations | Team | A schema change means deleting the database. A real deployment would use EF Core migrations and no sample data. |
| No ownership check in the repositories | Later phase | Controllers check `DemoStudent.Owns` (spec 03). Real ownership comes with accounts. |
|DAL|Bhavan| For a later phase remove domain rules from repositories to a domain handler/service

## References
- [Phase 01](../docs/phases/phase-01.md) · [Product](../docs/PRODUCT.md)
- [Spec 02 — Backend alignment](02-backend-alignment-tammzz.md) · [Spec 03 — Views and forms](03-views-and-forms-tammzz.md) · [Spec 04 — QA & Reliability](04-qa-reliability-tara.md)
