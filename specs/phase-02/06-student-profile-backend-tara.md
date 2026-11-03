# Task 06 — Student profile backend

Owner: @Tara

Status: Planned

Branch: `feature/student-profile-backend`

Integration: Not merged to `main`

Outstanding: Contract agreement, implementation and checks below.

## Scope

Implement Student persistence for [Phase 02](../../docs/planning/phase-02.md#task-allocation): model, account link, own-profile reads/updates and deletion relationships. Identity/account operations belong to [spec 05](05-authentication-authorisation-tara-tammzz.md). @Tammzz owns MVC integration. @Bhavan owns Booking, participation and Message integration.

## Requirements and contracts

- Student has `StudentId`, required unique `UserId` linked to IdentityUser, name, programme and optional graduation year. Use [spec 05&#39;s field rules](05-authentication-authorisation-tara-tammzz.md#accounts-and-registration). Email stays in Identity and is read-only in profiles.
- Provide async profile persistence. Resolve the acting Student from the signed-in account, never a posted identity. Permit only own-profile reads/updates. Agree inputs, validation limits and success/failure results with @Tammzz before coding.
- Coordinate EF configuration/migrations with spec 05 and @Bhavan. Registration saves Identity and Student atomically. Domain relationships use Student IDs, not names. Agree explicit seed ownership before mapping existing bookings. Preserve unresolved records and ownerless campus blocks.
- Follow [spec 05&#39;s deletion policy](05-authentication-authorisation-tara-tammzz.md#access-and-deletion): check-out and organised-booking resolution first, remove account/profile, revoke sessions and retain shared history as “Deleted user”. Agree retained links with @Bhavan before implementing deletion. Never cascade-delete shared history.

## Work

- [ ] Agree profile operations, validation and relationship/deletion contracts with the affected owners.
- [ ] Implement model, async persistence and coordinated migrations. Connect registration/deletion through spec 05.
- [ ] Update affected docs and record implementation branch/commit evidence.

## Checks

Planning checks passed: template, 90 local links/anchors and whitespace. Runtime checks not run. Use disposable databases after implementation.

- [ ] Build and apply migrations to fresh and existing disposable databases. Verify unique account links, foreign keys and preserved records.
- [ ] Verify valid profile reads/updates persist after restart. Reject invalid fields and cross-account access without saving changes.
- [ ] Verify registration failure leaves neither record. Deletion enforces prerequisites and preserves shared history without broken links, including agreed membership/invitation effects.
- [ ] @Tara's independent review, testing and debugging, without AI.

## Open decisions

- @Tara/@Tammzz: profile operation inputs/results and name validation limits, blocking persistence/MVC integration.
- @Tara/@Bhavan: retained foreign keys, future memberships/invitations and seed-owner mapping, blocking relationship migrations and deletion integration.
