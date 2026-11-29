# Spec 08: Subapp 1 backend unit tests

Owner: @Tara — [S08T01](#s08t01)

Status: Implemented

Branches: `testing` (@Tara) supplied the test project and the tests ([S08T01](#s08t01))

Integration: The test project and the tests merged to `main` through PR #58 at `3fe6b12`

Outstanding: None in this spec

## Scope

The course brief requires at least 12 backend unit tests for Subapp 1: six positive and six negative. They are a [Final MVC delivery gate](../../docs/planning/phase-02.md#final-mvc-delivery-gate) item that Phase 02 left open. The work happens now, alongside Phase 03.

## Requirements and contracts

- A test project `Subapp-1.Tests` beside `Subapp-1`, as in the course demo (`MyShop.Tests` in `5-Security-UniTesting/Demo-UnitTesting`): xUnit, with NSubstitute for the repositories, and a project reference to `Subapp-1`.
- At least 12 tests: six that check a successful outcome and six that check a refusal or failure. Tests use substitutes or an in-memory database, never the developer database.
- Good candidates are the services and validators whose results Subapp 1 already defines, for example: `BookingService` (a saved booking, a clash, an organiser who is busy, a cancellation after the start), `ParticipationService` (joining, a full booking), `MessageValidator` and `BookingTimeValidator`. The choice is @Tara's.
- `dotnet test` passes, and `dotnet build` for both projects has 0 warnings.

## Work

- [X] <a id="s08t01"></a> 🟢 **S08T01** — Create the Subapp 1 test project and write at least 12 backend unit tests, six positive and six negative

## Checks

- [X] `dotnet test` runs at least 12 tests, six positive and six negative, and all pass. Result: 12 test methods, 13 runs, all passed. Positive: `TryCreateBooking` saves and commits, `TryCancelBooking` deletes before the start, `TryJoinBooking` adds the member, `TryCheckIn` starts the attendance, `BookingTimeValidator` accepts a future slot and `MessageValidator` accepts normal text. Negative: `TryCreateBooking` returns Clash and saves nothing, `TryCancelBooking` refuses at and after the start (one test with two cases), `TryJoinBooking` returns Full on a full public booking, `BookingTimeValidator` refuses an end that is not after the start, and `MessageValidator` refuses a blank message and 501 characters. Every test uses NSubstitute substitutes, never a database
- [X] A test fails when the rule it checks is broken. Result: four rules were broken one at a time in a throwaway copy: the message length limit loosened by one, the clash check removed, cancelling allowed at the start, and the full-booking check loosened. Each time exactly the matching test failed, and the other 12 passed
- [X] `dotnet build` for both projects has 0 warnings. Result: `dotnet build` in `Subapp-1` builds `RoomBooking.slnx`, which now includes `Subapp-1.Tests`, with 0 warnings and 0 errors
- [X] Independent owner review, testing and debugging. Result: @Tara reviewed, tested and debugged the tests by hand

## References

- Course demo: [Demo-UnitTesting](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-UnitTesting).
