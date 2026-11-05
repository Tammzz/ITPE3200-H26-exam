# Spec 03: Booking service

Owner: @Bhavan

Status: Implemented

Branches: `backend-booking-service-layer`.

Integration: Merged to `main` through PR #8.

Outstanding: Booking journeys, service results, concurrency/failure checks. See [Checks](#checks).

## Scope

Move Create/Update existence, time-range and overlap checks from repositories to a service. Preserve existing journeys and results.

Evidence: `bc212e1`, merged through PR #8. Prepared from code/history for @Bhavan's review. Controller edits connect existing saves to the service. The [Phase 02 allocation](../../docs/planning/phase-02.md#task-allocation) records current ownership. Joining and attendance are separate tasks.

## Requirements and contracts

| Call                               | Behaviour                                                                                                                                  |
| ---------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------ |
| `TryCreateBooking(booking)`      | Check the time range, start a transaction, load the room and overlapping bookings, refuse a missing room or clash, then create and commit. |
| `TryUpdateBooking(booking)`      | Also check that the booking exists and exclude its BookingId from the clash check, then update and commit.                                 |
| Repository `Create` / `Update` | Persist the change. Expected booking-rule checks now belong to the service, so callers must use the service for these saves.               |
| Repository `Delete`              | Still returns `false` for a missing booking. The controller continues to call it directly.                                               |

The service returns `Success`, `Clash`, `NotFoundRoom`, `BookingNotFound` or `InvalidTimeRange`. The controller keeps its existing messages and redirects. Unexpected database failures still throw to the central error handler.

Inputs use UTC. End must be after start. Both times must be on :00 or :30, with seconds and milliseconds zero. Two bookings clash when `a.StartUtc < b.EndUtc && a.EndUtc > b.StartUtc`, so adjacent bookings are allowed.

The controllers still handle form validation, campus-time conversion, input/entity mapping and the demo-student ownership check. A proposed `InPast` result appears only in comments. It is not implemented. Accounts and new booking rules need their own agreed contracts.

Only Create/Update operations exist here. Joining, attendance, manual/automatic ending and effective-end availability remain unimplemented under the shared phase allocation.

## Work

- [X] <a id="s03t01"></a> **S03T01** — Implement the booking service and its repository contract
- [X] <a id="s03t02"></a> **S03T02** — Connect booking creation and editing to the service (depends on [S03T01](#s03t01))
- [X] <a id="s03t03"></a> **S03T03** — Handle booking saves within transactions (depends on [S03T01](#s03t01))

## Checks

Recorded during documentation preparation:

- [X] Inspect the service, repository signatures, dependency registration and two controller save calls against `bc212e1` and current `main`
- [X] Build of the inspected `main` at `f87c668`: `dotnet build Subapp-1/RoomBooking.csproj --no-restore -p:TailwindCli=` passed with 0 warnings and 0 errors during the branch update. CSS regeneration was skipped

Remaining checks, using disposable data:

- [ ] Create, edit and delete through the existing views and confirm persistence, messages and redirects
- [ ] Exercise every service result, including missing RoomId/BookingId and invalid time ranges
- [ ] Check a clash, adjacent bookings and editing a booking without changing its time
- [ ] Send simultaneous saves for the same slot and confirm only one succeeds and refused saves leave no partial data. A transaction is present in the code. Concurrency has not been verified here
- [ ] Trigger a database failure and confirm rollback, the error page and logging
- [ ] @Bhavan's independent review, testing and debugging

## References

- [Phase 02](../../docs/planning/phase-02.md) and [database migrations](02-database-migrations-bhavan.md).
- [Phase 01 views and forms](../phase-01/03-views-and-forms-tammzz.md), the accepted journey reference.
