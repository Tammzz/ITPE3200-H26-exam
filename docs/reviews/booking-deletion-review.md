# Booking cancellation

Status: Approved

Specs: [01: Shared design](../../specs/phase-02/01-shared-design.md), [02: Data foundation](../../specs/phase-02/02-data-foundation.md), [03: Accounts and profiles](../../specs/phase-02/03-accounts-profiles.md), [04: Booking management](../../specs/phase-02/04-booking-management.md)

Decision: [P02-D09](README.md#p02-d09)

<a id="d09"></a>

## D09 · Cancel bookings only before they start

Concerns: @Bhavan, @Tammzz, @Tara

Cancel booking is organiser-only physical deletion before the scheduled start, including after an early check-in ([S04T05](../../specs/phase-02/04-booking-management.md#s04t05), [S03T10](../../specs/phase-02/03-accounts-profiles.md#s03t10)). It removes that booking's child records for everyone ([S02T05](../../specs/phase-02/02-data-foundation.md#s02t05)) and supplies Booking's Delete operation in CRUD. The confirmation explains that deletion affects everyone ([S01T08](../../specs/phase-02/01-shared-design.md#s01t08), [S04T07](../../specs/phase-02/04-booking-management.md#s04t07)). The [booking contract](../../specs/phase-02/04-booking-management.md#cancellation-and-failure-feedback) owns enforcement and failure recovery ([spec 04 checks](../../specs/phase-02/04-booking-management.md#checks)).

Keep past bookings. There is no personal delete/hide-history action. Ending preserves shared history. Cancelled bookings disappear from everyone's My bookings and invitation lists. No deletion notifications are included while notifications are deferred.

PR #9 supplied the cascade relationships. [S04T05](../../specs/phase-02/04-booking-management.md#s04t05) added the cancellation workflow: the booking service checks the current organiser and the scheduled start inside the delete transaction. The booking pages still find the booking by the demo student's name until [S03T10](../../specs/phase-02/03-accounts-profiles.md#s03t10).
