# Attendance

Status: Approved

Specs: [01: Shared design](../../specs/phase-02/01-shared-design.md), [03: Accounts and profiles](../../specs/phase-02/03-accounts-profiles.md), [05: Participation and attendance](../../specs/phase-02/05-participation-attendance.md)

Decision: [P02-D06](README.md#p02-d06), [P02-D17](README.md#p02-d17)

<a id="d06"></a>

## D06 · Attendance, re-entry and organiser handover

Concerns: @Bhavan, @Tammzz, @Tara

Use one Check out action for both roles ([S01T10](../../specs/phase-02/01-shared-design.md#s01t10), [S05T09](../../specs/phase-02/05-participation-attendance.md#s05t09)). It frees the seat while retaining history, details/read-only chat and private re-entry eligibility ([S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02), [S05T04](../../specs/phase-02/05-participation-attendance.md#s05t04)). The organiser role passes automatically to the earliest-joined member still checked in if the booking continues ([S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06), [S03T10](../../specs/phase-02/03-accounts-profiles.md#s03t10)).

Early check-in does not move the scheduled-start-plus-15-minute deadline. This avoids starting a different timer for each arrival. The [participation contract](../../specs/phase-02/05-participation-attendance.md#attendance-and-membership) owns all timing, membership and handover rules, with their combined checks in its [Checks](../../specs/phase-02/05-participation-attendance.md#checks). [D07](activity-discovery-rules-review.md#d07) covers ending and automatic release.

Use CheckedOut for a departed member and JoinedUtc for handover order. Rejoining resets that time, putting the member at the back. The [membership storage contract](../../specs/phase-02/05-participation-attendance.md#membership-storage) defines the fields and coordinated writes ([S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02), [S05T03](../../specs/phase-02/05-participation-attendance.md#s05t03), [S05T04](../../specs/phase-02/05-participation-attendance.md#s05t04), [S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06)).

<a id="d17"></a>

## D17 · Separate attendance records

Concerns: @Bhavan, @Tammzz, @Tara

Keep one participation record per student and booking. Store each check-in in a linked `BookingAttendance` row so returning does not overwrite earlier check-in/out times ([S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02)).

Rejoining restores membership in an active booking. Checking in starts an attendance record; checking out closes that attendance record. Repeated requests must not create duplicate open attendance records ([S05T03](../../specs/phase-02/05-participation-attendance.md#s05t03), [S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06)). Earlier attendance times must remain intact after re-entry ([spec 05 checks](../../specs/phase-02/05-participation-attendance.md#checks)).

The [attendance storage contract](../../specs/phase-02/05-participation-attendance.md#attendance-storage) defines the fields and migration. Include the new relationship in the ERD ([S01T13](../../specs/phase-02/01-shared-design.md#s01t13)). This storage is implemented in the backend.
