# Task 02 — Backend: the data layer and its alignment with the ERD and prototypes

Owner: @Bhavan (Part 1) · @Tammzz (Part 2)

Status: Implemented

Branches: `foundation-for-backend` (Part 1) ·`fix/backend-alignment` (Part 2).

Integration: Merged to `main`.

Outstanding: None for the Phase 01 delivery. Later follow-ups are recorded under Known limitations and follow-ups and in the [full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md).

## Goal and boundary

Give Phase 01 — Subapp 1 · basic app a persistent SQLite data layer for exactly two entities, Room and Booking. Provide repositories the controllers can call, database-side booking rules and shared campus-time/UTC conversion. Then align that layer with the basic-app ERD and prototypes so the views task can use real data.

This spec records the early MVC progress delivery for TA feedback. Its two-entity limit and repository contracts describe that milestone. Phase 02 completes the full MVC app, including the later migrations and service layer. Phase 03 delivers the same full product through React and a .NET API.

- **Part 1, @Bhavan:** entities and database mapping, database setup, repository CRUD, record-existence checks, the overlap check, and the results the views display.
- **Part 2, @Tammzz:** Figma to codebase pass. Edits to the database layer so it matches the Figma prototypes; `Room.Campus`, `Booking.Type`, the half-hour rule, sample rooms and bookings from the prototypes, and the queries for filters, the timeline and My bookings. Built on Part 1, from commit `f45f350`.

Not in this task: controllers, view models and form validation ([spec 03](03-views-and-forms-tammzz.md)); exception handling and logging ([spec 04](04-qa-reliability-tara.md)). The repositories' `try`/`catch` + `throw` blocks were left as they were for the logging work.

## Part 1 — Data layer (@Bhavan)

### What was built

- [X] **`f11f5f8`:** `Room` and `Booking` entities and `RoomBookingDbContext`. EF Core SQLite and the connection string. `DBInit` with sample data. `IBookingRepository`/`BookingRepository` with CRUD and the overlap check inside a transaction. `IRoomRepository`/`RoomRepository` reads. DI registration. `*.db` files Git-ignored.
- [X] **`bc9668e`, after @Tammzz's review:** data persists across restarts, sample data only on first creation, one database location, setup in every environment, the `ResultsFromBooking` enum, room-existence checks, the return/throw contract, `GetRoomWithBookings` for the room timeline, `Helpers/CampusTimeConversion`, and the README database section.
- [X] **`ace5e02`:** `ILogger<T>` injected into both repositories, ready for log messages.

### Database setup

- **Location.** The file is always `Subapp-1/BookingRoom.db`. `Program.cs` reads `ConnectionStrings:RoomBookingDbContextConnection` and resolves its file name against `ContentRootPath`. Before this, the path depended on the terminal folder: starting from the repository root and from `Subapp-1` gave two separate databases.
- **Creation.** `DBInit.Seed` runs on every start, in every environment. `EnsureCreated()` creates the file and the tables only if they are missing. An existing database is never deleted or changed.
- **Sample data** is added only when `EnsureCreated()` returns `true`, meaning the database was just created. Deleted sample bookings stay deleted after a restart. To reset, see the [README](../../README.md#database).

### Repository contract

Agreed with @Tammzz and @Tara: an expected outcome is returned as a result, and an unexpected database failure is rethrown (`throw;`), so the central handling logs it and shows the 500 page.

| `ResultsFromBooking` | Meaning                                          | Added in |
| ---------------------- | ------------------------------------------------ | -------- |
| `Success`            | Saved                                            | Part 1   |
| `Clash`              | Overlaps another booking in the same room        | Part 1   |
| `NotFoundRoom`       | `RoomId` doesn't match a room                  | Part 1   |
| `BookingNotFound`    | `Update`: the booking doesn't exist            | Part 1   |
| `InvalidTimeRange`   | End not after start, or a time not on :00 or :30 | Part 2   |

- **Overlap rule,** used everywhere: two bookings overlap when `a.StartUtc < b.EndUtc && a.EndUtc > b.StartUtc`. A booking that ends exactly when another starts doesn't clash. `Update` leaves out the booking's own id.
- **Check-and-save.** `Create` and `Update` run the room check, the overlap check and the save in one transaction. Microsoft.Data.Sqlite starts it with `BEGIN IMMEDIATE`, so two requests can't both pass the check for the same slot. A transaction that is never committed is rolled back.
- **Why the room check is in `BookingRepository`:** "a booking must belong to an existing room" is a booking rule, and it has to share the transaction with the save.
- All repository parameters and entity times are **UTC**.

| Method                                                                       | Returns                                                                             |
| ---------------------------------------------------------------------------- | ----------------------------------------------------------------------------------- |
| `BookingRepository.GetAll()`                                               | All bookings with their room, by start time                                         |
| `BookingRepository.FindBookingById(id)`                                    | The booking with its room, or `null`                                              |
| `BookingRepository.BookingHasOverlap(roomId, bookingId, startUtc, endUtc)` | `bool`                                                                            |
| `BookingRepository.Create(booking)`                                        | `ResultsFromBooking`. EF sets `booking.BookingId` on success                    |
| `BookingRepository.Update(booking)`                                        | `ResultsFromBooking`                                                              |
| `BookingRepository.Delete(id)`                                             | `false` when the booking is not found                                             |
| `RoomRepository.GetAllRooms()`, `GetById(id)`                            | Rooms only, without bookings. `GetById` returns `null` when not found           |
| `RoomRepository.GetAvailableRooms(startUtc, endUtc)`                       | Rooms with no overlapping booking, by name                                          |
| `RoomRepository.GetRoomWithBookings(roomId, startUtc, endUtc)`             | One room with only the bookings that overlap the range, in start order, or `null` |

### Campus time: `Helpers/CampusTimeConversion`

Forms and pages use **Europe/Oslo** campus time, and the database stores **UTC**. Every conversion goes through this class, which uses the time zone's own rules, so there is no fixed +1 or +2 offset.

| Member                                       | Purpose                                                                                                                                                      |
| -------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `CampusTimeZone`                           | The `TimeZoneInfo` for `"Europe/Oslo"`, looked up once                                                                                                   |
| `TryConvertToUtc(campusTime, out utcTime)` | Campus time to UTC. Returns `false` for a time that doesn't exist (the spring change) or happens twice (the autumn change), so the form can show a message |
| `TryToConvertToCampusTime(utcTime)`        | UTC to campus time for display. It marks the input as UTC first, because SQLite returns times without their `Kind`. This direction can't fail              |
| `CampusDayTimelineRange(date)`             | One campus day as a UTC range, so a booking just after midnight counts on the right Oslo day                                                                 |

### Entities

- **`Booking.Name`** is the organiser's display name, because the basic app has no User entity. It never comes from a form. **`Title`** is the activity title.
- **`Booking.Room`** is non-nullable (`= default!`): a booking always has a room, through the required `RoomId` foreign key. It is only filled when loaded with `Include`.
- **`Room.Equipment`** is a `List<string>` that EF stores as JSON.

### Checks (@Bhavan)

- [X] `dotnet build Subapp-1/RoomBooking.slnx`: 0 warnings, 0 errors.
- [X] Starting from the repository root with the README command created only `Subapp-1/BookingRoom.db`, with no second file in the root.
- [X] A start without a database created both tables and added the sample rooms and bookings.
- [X] A restart ran no `CREATE` or `INSERT`.
- [X] Two simultaneous bookings for the same slot (relies on SQLite's write lock).
- [X] A first run in winter time.
- [X] A start outside Development on the current code.
- [X] Independent QA without AI.

The setup checks used a backup of the developer database, which was restored afterwards.

## Part 2 — Figma to codebase pass (@Tammzz)

After the views were designed in Figma, the database layer was compared with the ERD and the prototypes and edited where they differed.

### What changed and why

| Problem in `f45f350`                                                  | Change                                                                                                                                                                                             |
| ----------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Room.Campus` missing (ERD change)                                    | `Room.Campus` added.                                                                                                                                                                             |
| The Unavailable state (teaching, exams, maintenance) could not be shown | `Booking.Type` added: `StudentBooking` (default), `Teaching`, `Exam`, `Maintenance`, stored as int. ERD change.                                                                          |
| Loading a booking and then calling `Update` threw a tracking error    | Reads use `AsNoTracking`. `Update` loads the stored booking and copies only `RoomId`, `Title`, `Description`, `StartUtc` and `EndUtc`; `Name` and `Type` never come from a form. |
| `Create`/`Update` accepted an end before the start                  | Both return `InvalidTimeRange` unless the end is after the start and both times are on :00 or :30. This is the database-side guard; the form shows the message.                                  |
| Sample data didn't match the prototypes                                 | Five prototype rooms and twelve bookings, dated from the first run (below).                                                                                                                        |
| My bookings would list everyone's bookings                              | `Helpers/DemoStudent.cs` (Miya Cruz). `GetBookings` returns only that organiser's `StudentBooking` rows.                                                                                     |
| No queries for filters, dropdowns, the timeline or My bookings          | See the methods below.                                                                                                                                                                             |

New files: `Models/BookingType.cs`, `DAL/RoomSearch.cs`, `DAL/BookingListQuery.cs` (with `BookingTab`), `Helpers/DemoStudent.cs`, `Helpers/EquipmentOptions.cs` (the filter checkboxes and the sample data use its exact strings).

### Repository methods added

All reads use `AsNoTracking`; room results are ordered by name.

| Method                                                                       | Used by                     | Rule                                                                                                                                                                                                       |
| ---------------------------------------------------------------------------- | --------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `GetCampuses()`, `GetBuildings(campus)`, `GetFloors(campus, building)` | Dependent filter dropdowns  | Distinct values, ordered.                                                                                                                                                                                  |
| `SearchRooms(RoomSearch s)`                                                | Mobile results, Filters (n) | Campus, building, floor, `Capacity >= MinCapacity`, all chosen equipment. With `VacantOnly` and both times set, rooms with an overlapping booking are left out.                                        |
| `GetRoomsWithBookings(dayStartUtc, dayEndUtc, s)`                          | Desktop timeline            | The `SearchRooms` filters plus that day's bookings in start order.                                                                                                                                       |
| `GetBookings(BookingListQuery q)`                                          | My bookings, Dashboard      | One organiser. Upcoming: `EndUtc > NowUtc`, soonest first. Past: `EndUtc <= NowUtc`, latest first. Search: title or room name. Date range: overlaps `[FromUtc, ToUtc)`, ignored unless both are set. |

`GetAllRooms` no longer loads every booking.

### Sample data

Created once, on the first run, by `DBInit`. Days are relative to the campus date of that run; times are campus time and start and end on :00 or :30. All rooms are on Willow Campus.

| Room  | Building   | Floor | Seats | Equipment                 |
| ----- | ---------- | ----- | ----- | ------------------------- |
| A-204 | Building A | 2     | 6     | Whiteboard, Display       |
| A-206 | Building A | 2     | 8     | Whiteboard, Projector     |
| B-101 | Building B | 1     | 4     | Display, Power outlets    |
| B-103 | Building B | 1     | 10    | Whiteboard, Projector     |
| B-105 | Building B | 1     | 6     | Power outlets, Blackboard |

| Title             | Room  | Day        | Time         | Organiser                                                |
| ----------------- | ----- | ---------- | ------------ | -------------------------------------------------------- |
| Database revision | A-204 | today      | 14:00–16:00 | Miya Cruz (description: "Review exercises from week 2.") |
| Project planning  | B-103 | today + 1  | 10:00–11:30 | Miya Cruz                                                |
| Exam preparation  | A-206 | today + 4  | 12:00–15:00 | Miya Cruz                                                |
| Group study       | A-206 | today − 2 | 10:00–11:00 | Miya Cruz (the Past tab booking)                         |
| Group study       | A-204 | today      | 09:00–10:30 | Sample student                                           |
| Group study       | A-206 | today      | 10:00–11:30 | Sample student                                           |
| Group study       | A-206 | today      | 13:30–15:30 | Sample student                                           |
| Group study       | B-101 | today      | 08:00–09:00 | Sample student                                           |
| Group study       | B-105 | today      | 09:30–12:00 | Sample student                                           |
| Maintenance       | A-204 | today      | 12:00–13:00 | Campus services (`Maintenance`)                        |
| Exam              | B-101 | today      | 15:00–18:00 | Campus services (`Exam`)                               |
| Teaching          | B-103 | today      | 11:00–12:30 | Campus services (`Teaching`)                           |

At the prototype's selected time (today 14:00–16:00), B-103 and B-105 are free. After the first-run day the bookings move to Past one by one, so start with a fresh database before a demo.

### Notes for the views task

- Pass `DemoStudent.Name` to `Create` (as `Booking.Name`) and to `GetBookings`. Form models have no `Name` or `Type`.
- Show `Type != StudentBooking` as an Unavailable block with its title; other students' bookings as Booked without their title.
- Always send both date bounds or neither; `VacantOnly` needs both times.
- SQLite `LIKE` ignores case only for A–Z (`Øving` does not match `øving`).
- The repositories have no ownership check. The controllers check `DemoStudent.Owns` (spec 03); real ownership comes with accounts.

### Checks (@Tammzz)

- [X] Build: 0 warnings, 0 errors. A fresh run creates the database with 5 rooms and 12 bookings, and a second run adds nothing.
- [X] Every repository method was called against a copy of the sample database and returned the expected rows and results (`Success`, `Clash`, `InvalidTimeRange`, `NotFoundRoom`, `BookingNotFound`, Delete true and false).
- [X] Vacant only for 14:00–16:00 returns B-103 and B-105; A-204 12:00–13:00 and 12:30–13:30 return `Clash`; 16:00–17:00 after Database revision returns `Success`; the day timeline returns 5 rooms with 9 bookings in start order.
- [X] Half-hour rule: 14:00–14:30 passes; 14:00–14:15 and 13:45–15:30 return `InvalidTimeRange`.

Controllers and views were not built yet at this point; they are checked in spec 03.

## Known limitations and follow-ups

| Item                                                           | Owner                 | Note                                                                                                                                                                       |
| -------------------------------------------------------------- | --------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `_logger` is injected but not used in the repositories       | @Bhavan               | Spec 04 doesn't require repository logging; failures are logged centrally.                                                                                                 |
| Times read from SQLite have `Kind = Unspecified`             | @Bhavan               | `CampusTimeConversion` relabels them, so display is correct. A UTC `ValueConverter` in `RoomBookingDbContext` would fix it at the source.                            |
| `TryToConvertToCampusTime` has a `Try` name but can't fail | @Bhavan, with @Tammzz | A rename touches 17 call sites in the controllers and helpers, so agree first.                                                                                             |
| Leftovers                                                      | @Bhavan               | The empty `if (app.Environment.IsDevelopment()) { }` in `Program.cs`, and the "Potentially add an Error" note in `ResultsFromBooking.cs`. The team decided to throw. |
| `EnsureCreated` instead of migrations                        | Team                  | A schema change means deleting the database.                                                                                                                               |
| Domain rules live in the repositories | @Bhavan | Phase 01 kept these rules in repositories. [Phase 02 spec 03](../phase-02/03-booking-service-bhavan.md) records the service extraction. Further rules need agreement. Waitlists remain deferred. |

## Open questions for the team

- Should search also match the description? It currently matches the title and room name.

## References

- [Phase 01](../../docs/planning/phase-01.md) and [product context](../../docs/product/PRODUCT.md)
- [Spec 03, views and forms](03-views-and-forms-tammzz.md) and [spec 04, QA and reliability](04-qa-reliability-tara.md)
