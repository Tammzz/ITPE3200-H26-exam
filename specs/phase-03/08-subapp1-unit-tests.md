# Spec 08: Subapp 1 backend unit tests

Owner: @Tara — [S08T01](#s08t01)

Status: Planned

Branches: Not created. Planned: `feature/unit-tests`

Integration: Not merged to `main`

## Scope

The course brief requires at least 12 backend unit tests for Subapp 1: six positive and six negative. They are a [Final MVC delivery gate](../../docs/planning/phase-02.md#final-mvc-delivery-gate) item that Phase 02 left open. The work happens now, alongside Phase 03.

## Requirements and contracts

- A test project `Subapp-1.Tests` beside `Subapp-1`, as in the course demo (`MyShop.Tests` in `5-Security-UniTesting/Demo-UnitTesting`): xUnit, with NSubstitute for the repositories, and a project reference to `Subapp-1`.
- At least 12 tests: six that check a successful outcome and six that check a refusal or failure. Tests use substitutes or an in-memory database, never the developer database.
- Good candidates are the services and validators whose results Subapp 1 already defines, for example: `BookingService` (a saved booking, a clash, an organiser who is busy, a cancellation after the start), `ParticipationService` (joining, a full booking), `MessageValidator` and `BookingTimeValidator`. The choice is @Tara's.
- `dotnet test` passes, and `dotnet build` for both projects has 0 warnings.

## Work

- [ ] <a id="s08t01"></a> 🟢 **S08T01** — Create the Subapp 1 test project and write at least 12 backend unit tests, six positive and six negative

## Checks

- [ ] `dotnet test` runs at least 12 tests, six positive and six negative, and all pass
- [ ] A test fails when the rule it checks is broken
- [ ] `dotnet build` for both projects has 0 warnings
- [ ] Independent owner review, testing and debugging

## References

- Course demo: [Demo-UnitTesting](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-UnitTesting).
