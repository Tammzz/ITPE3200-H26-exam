# Invitations and joining

Status: Approved

Specs: [01: Shared design](../../specs/phase-02/01-shared-design.md), [03: Accounts and profiles](../../specs/phase-02/03-accounts-profiles.md), [05: Participation and attendance](../../specs/phase-02/05-participation-attendance.md)

Decision: [P02-D02](README.md#p02-d02), [P02-D03](README.md#p02-d03), [P02-D13](README.md#p02-d13)

The [participation contract](../../specs/phase-02/05-participation-attendance.md#participant-operations) holds the full rules.

<a id="d02"></a>

## D02 · Invitations

Concerns: @Bhavan, @Tammzz, @Tara

Invitations reserve a seat without counting as attendance. Acceptance keeps that seat; decline or expiry removes the pending row ([S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02), [S05T05](../../specs/phase-02/05-participation-attendance.md#s05t05)). Waitlists and individual 15-minute holds are outside the MVP.

The organiser can invite students while creating a booking ([S01T06](../../specs/phase-02/01-shared-design.md#s01t06)). Members see pending names/status; invitees retain limited access until accepting ([S01T08](../../specs/phase-02/01-shared-design.md#s01t08), [S03T10](../../specs/phase-02/03-accounts-profiles.md#s03t10), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)).

<a id="d03"></a>

## D03 · Joining and seat limits

Concerns: @Bhavan, @Tammzz

Public joining is first come, first served for free seats ([S01T07](../../specs/phase-02/01-shared-design.md#s01t07), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)). Repeated requests do not add another membership or seat, and overlap checks use active memberships ([S03T10](../../specs/phase-02/03-accounts-profiles.md#s03t10), [S05T04](../../specs/phase-02/05-participation-attendance.md#s05t04)). [D06](attendance-review.md#d06) adds check-out/re-entry without treating historical participation as a reserved seat.

Joining and rejoining are implemented in the backend. The Join a room pages are not built yet.

<a id="d13"></a>

## D13 · Invitations sent after the start

Concerns: @Bhavan, @Tammzz, @Tara

Before-start invitations expire at scheduled start; invitations sent at/after start expire when the booking ends or is released ([S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02), [S05T05](../../specs/phase-02/05-participation-attendance.md#s05t05)). Neither changes the two-member deadline. Show expired invitations clearly in the response screens ([S01T08](../../specs/phase-02/01-shared-design.md#s01t08), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)).

[D07](activity-discovery-rules-review.md#d07) covers the release timing used for invitation expiry.
