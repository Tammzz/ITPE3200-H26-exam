# Task 02 — Database migrations

Owner: @Bhavan

Status: Implemented.

Branches: `switch-to-migrations`.

Integration: Merged to `main` through PR #7.

Outstanding: Tool setup, migration/seed runtime checks, old-database recovery checks and independent owner review. See [Checks](#checks).

## Goal and boundary

Replace `EnsureCreated()` with versioned EF migrations in Phase 02. Existing screens remain from the basic app.

Evidence: `01015cd`, merged through PR #7. Prepared from code/history for @Bhavan's review. See the [allocation](../../docs/planning/phase-02.md#task-allocation).

## What was built

- [X] Add `Microsoft.EntityFrameworkCore.Design` to the MVC project.
- [X] Add the local `dotnet-ef` tool manifest at `Subapp-1/dotnet-tools.json`, pinned to 10.0.13.
- [X] Add the `InitDb` migration, its designer file and the context model snapshot under `Subapp-1/Migrations/`.
- [X] Call `Database.Migrate()` from `DBInit.Seed` at startup.
- [X] Seed only when `Rooms` has no rows, replacing the `EnsureCreated()` return-value check.
- [X] Update the README with migration setup and model-change commands.

The initial migration creates Rooms and Bookings, their keys, the RoomId index and the required booking-to-room relationship. It adds no Student, Message or participant tables.

## Setup and existing data

Run migration commands from `Subapp-1`. `dotnet tool restore` restores the declared tool. `dotnet ef migrations add <name>` creates a migration after a model change. Application startup applies pending migrations. The [README](../../README.md#database) holds the shared run instructions.

The old `EnsureCreated()` database has no migration history. This change provides no conversion that preserves its data. The commit's reset instructions apply to disposable sample databases. Keep a backup before replacing a database whose bookings matter. No database was reset while preparing this spec.

The rooms-based guard should prevent reseeding after all bookings are deleted. Runtime verification is pending.

## Checks

Recorded during documentation preparation:

- [X] Inspect the migration, package reference, tool manifest and startup seed path against `01015cd` and current `main`.
- [X] Build current `main` at `f87c668`: `dotnet build Subapp-1/RoomBooking.csproj --no-restore -p:TailwindCli=` passed with 0 warnings and 0 errors during the branch update. CSS regeneration was skipped.

Remaining checks, using disposable databases:

- [ ] Restore the declared EF tool and confirm the README commands work.
- [ ] Start without a database and confirm the initial migration and sample data are created.
- [ ] Restart and confirm migration history and sample rows are not duplicated.
- [ ] Delete the sample bookings while keeping rooms. Restart and confirm bookings stay deleted.
- [ ] Confirm the old-database failure and recovery instructions against a copy of an `EnsureCreated()` database.
- [ ] @Bhavan's independent review, testing and debugging, without AI.

## References

- [Phase 02](../../docs/planning/phase-02.md) and [full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md).
- [Booking service](03-booking-service-bhavan.md) and [draft message and participant models](04-message-and-participants-bhavan.md).
