# Task 02 — Backend alignment with the Subapp 1 ERD and prototypes

Author: @Tammzz

Status: **complete, merged to `main`.** Builds cleanly; checks pass with the current seed (see Checks).

## Goal and boundary
Bring the Room/Booking backend (branched from `foundation-for-backend`, commit `f45f350`) in line with the ERD and the Subapp 1 prototypes, so the views task can use real data.

Changed: entities, sample data, repositories and the booking result enum. Not changed: controllers, views and form validation (spec 03), and logging and exception handling (Tara). The `try`/`catch` + `throw` blocks and transactions are left as they were for the logging work.

## What changed and why
| Problem in `f45f350` | Change |
|---|---|
| `Room.Campus` missing (ERD change) | `Room.Campus` added. |
| The Unavailable state (teaching, exams, maintenance) could not be shown | `Booking.Type` added: `StudentBooking` (default), `Teaching`, `Exam`, `Maintenance`, stored as int. ERD change. |
| Loading a booking and then calling `Update` threw a tracking error | Reads use `AsNoTracking`. `Update` loads the stored booking and copies only `RoomId`, `Title`, `Description`, `StartUtc` and `EndUtc`; `Name` and `Type` never come from a form. |
| `Create`/`Update` accepted an end before the start | Both return `InvalidTimeRange` unless the end is after the start and both times are on :00 or :30 (so the shortest booking is 30 minutes). This is the database-side guard; the form shows the message. |
| Sample data didn't match the prototypes | Five prototype rooms and twelve bookings, relative to the first-run date (below). |
| My bookings would list everyone's bookings | `Helpers/DemoStudent.cs` (Miya Cruz). `GetBookings` returns only that organiser's `StudentBooking` rows. |
| No queries for filters, dropdowns, the timeline or My bookings | See Repository methods. |

New files: `Models/BookingType.cs`, `DAL/RoomSearch.cs`, `DAL/BookingListQuery.cs` (with `BookingTab`), `Helpers/DemoStudent.cs`, `Helpers/EquipmentOptions.cs` (Whiteboard, Display, Power outlets, Blackboard, Projector — the filter checkboxes and seed data use these exact strings).

## Repository methods
All reads use `AsNoTracking`; room results are ordered by name.

| Method | Used by | Rule |
|---|---|---|
| `GetCampuses()`, `GetBuildings(campus)`, `GetFloors(campus, building)` | Dependent filter dropdowns | Distinct values, ordered. |
| `SearchRooms(RoomSearch s)` | Mobile results, Filters (n) | Campus, building, floor, `Capacity >= MinCapacity`, all chosen equipment. With `VacantOnly` and both times set, rooms with an overlapping booking are left out. |
| `GetRoomsWithBookings(dayStartUtc, dayEndUtc, s)` | Desktop timeline | `SearchRooms` filters plus that day's bookings in start order. Day range from `CampusTimeConversion.CampusDayTimelineRange`. |
| `GetRoomWithBookings`, `GetById`, `GetAvailableRooms` | Room page, forms | Unchanged. `GetAllRooms` no longer loads every booking. |
| `GetBookings(BookingListQuery q)` | My bookings, Dashboard | Organiser = `q.Organiser`. Upcoming: `EndUtc > NowUtc`, soonest first (a booking in progress is upcoming). Past: `EndUtc <= NowUtc`, latest first. Search: title or room name, case-insensitive `LIKE`. Date range: overlaps `[FromUtc, ToUtc)`, ignored unless both are set. |

## Sample data
Created once, on the first run, by `DBInit`. Days are relative to the campus date of that run; times are campus time (Europe/Oslo) and start and end on :00 or :30. All rooms are on Willow Campus.

| Room | Building | Floor | Seats | Equipment |
|---|---|---|---|---|
| A-204 | Building A | 2 | 6 | Whiteboard, Display |
| A-206 | Building A | 2 | 8 | Whiteboard, Projector |
| B-101 | Building B | 1 | 4 | Display, Power outlets |
| B-103 | Building B | 1 | 10 | Whiteboard, Projector |
| B-105 | Building B | 1 | 6 | Power outlets, Blackboard |

| Title | Room | Day | Time | Organiser |
|---|---|---|---|---|
| Database revision | A-204 | today | 14:00–16:00 | Miya Cruz (description: "Review exercises from week 2.") |
| Project planning | B-103 | today + 1 | 10:00–11:30 | Miya Cruz |
| Exam preparation | A-206 | today + 4 | 12:00–15:00 | Miya Cruz |
| Group study | A-206 | today − 2 | 10:00–11:00 | Miya Cruz (the Past tab booking) |
| Group study | A-204 | today | 09:00–10:30 | Sample student |
| Group study | A-206 | today | 10:00–11:30 | Sample student |
| Group study | A-206 | today | 13:30–15:30 | Sample student |
| Group study | B-101 | today | 08:00–09:00 | Sample student |
| Group study | B-105 | today | 09:30–12:00 | Sample student |
| Maintenance | A-204 | today | 12:00–13:00 | Campus services (`Maintenance`) |
| Exam | B-101 | today | 15:00–18:00 | Campus services (`Exam`) |
| Teaching | B-103 | today | 11:00–12:30 | Campus services (`Teaching`) |

At the prototype's selected time (today 14:00–16:00), B-103 and B-105 are free. Before 16:00 on the first-run day, Upcoming has three bookings and Past one; after that, Database revision moves to Past, and after a few days Upcoming is empty. Delete `BookingRoom.db*` with the app stopped to reseed before a demo.

## Notes for the views task
- Pass `DemoStudent.Name` to `Create` (as `Booking.Name`) and to `GetBookings`. Form models have no `Name` or `Type`.
- Show `Type != StudentBooking` as an Unavailable block with its title; other students' bookings as Booked without their title.
- Always send both date bounds or neither; `VacantOnly` needs both times.
- SQLite `LIKE` ignores case only for A–Z (`Øving` does not match `øving`).
- No ownership check: Edit and Delete are only linked from the demo student's own bookings. Ownership belongs with accounts in a later phase. (Spec 03 step 8 adds a check in the controllers, `DemoStudent.Owns`.)

## Checks
- Build: 0 warnings, 0 errors (.NET SDK 10.0.203). A fresh run creates the database with 5 rooms and 12 bookings, and a second run adds nothing. Every repository method above was called against a copy of the seeded database and returned the expected rows and results (`Success`, `Clash`, `InvalidTimeRange`, `NotFoundRoom`, `BookingNotFound`, Delete true/false).
- With the current seed: Vacant only for 14:00–16:00 returns B-103 and B-105; A-204 12:00–13:00 and 12:30–13:30 return `Clash`; 16:00–17:00 after Database revision returns `Success`; moving Project planning onto A-206 10:00–12:00 returns `Clash`; the day timeline returns 5 rooms with 9 bookings in start order.
- Half-hour rule: 14:00–14:30 passes; 14:00–14:15 and 13:45–15:30 return `InvalidTimeRange` (console test).
- **Not tested:** controllers and views (not built yet), two simultaneous bookings for the same slot, a first run in winter time.

## Open questions for the team
- Should search also match the description? It currently matches the title and room name.
