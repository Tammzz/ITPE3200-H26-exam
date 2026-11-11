# Student profiles and sample bookings

Status: Approved

Specs: [01: Shared design](../../specs/phase-02/01-shared-design.md), [02: Data foundation](../../specs/phase-02/02-data-foundation.md), [03: Accounts and profiles](../../specs/phase-02/03-accounts-profiles.md)

Decision: [P02-D05](README.md#p02-d05), [P02-D12](README.md#p02-d12)

<a id="d05"></a>

## D05 · Replacement titles

Concerns: @Bhavan, @Tammzz

Use the six replacement titles in the [sample-booking table](#sample-bookings) when mapping existing sample owners ([S02T06](../../specs/phase-02/02-data-foundation.md#s02t06)). New databases already use these titles.

Use the same titles in booking creation/confirmation ([S01T06](../../specs/phase-02/01-shared-design.md#s01t06)), My bookings and invitation examples ([S01T08](../../specs/phase-02/01-shared-design.md#s01t08)).

<a id="d12"></a>

## D12 · Student profile rules

Concerns: @Bhavan, @Tammzz, @Tara

Student remains separate from IdentityUser ([S03T01](../../specs/phase-02/03-accounts-profiles.md#s03t01)). Registration creates the profile and account together ([S03T03](../../specs/phase-02/03-accounts-profiles.md#s03t03), [S03T04](../../specs/phase-02/03-accounts-profiles.md#s03t04)). Students view and edit their own profile ([S03T07](../../specs/phase-02/03-accounts-profiles.md#s03t07)).

Account deletion removes personal records while keeping shared history as Deleted user ([S03T09](../../specs/phase-02/03-accounts-profiles.md#s03t09), [S02T05](../../specs/phase-02/02-data-foundation.md#s02t05)) and ends all sessions ([S03T05](../../specs/phase-02/03-accounts-profiles.md#s03t05)). The [accounts/profile contract](../../specs/phase-02/03-accounts-profiles.md#profile-operations) owns operations, validation and deletion.

<a id="sample-bookings"></a>

## Sample bookings

Use this table for sample owners, titles, activity labels and visibility. It combines [D12's owners](#d12), [D05's titles](#d05) and [D15's labels](activity-discovery-rules-review.md#d15). Day 0 is the seed's first-run campus date. Times are campus time; Blank means no activity label. Two samples are Public so Join a room has activities to show; the rest keep D15's Private default.

| Original title    | Title                    | Room · day · time        | Owner        | Programme      | Course                    | Visibility |
| ----------------- | ------------------------ | ------------------------ | ------------ | -------------- | ------------------------- | ---------- |
| Database revision | Database revision        | A-204 · 0 · 14:00–16:00  | Miya Cruz    | Bachelor in IT | IT2100 · Database Systems | Private    |
| Project planning  | Project planning         | B-103 · +1 · 10:00–11:30 | Miya Cruz    | Blank          | Blank                     | Private    |
| Exam preparation  | Exam preparation         | A-206 · +4 · 12:00–15:00 | Miya Cruz    | Blank          | Blank                     | Private    |
| Group study       | Web development practice | A-206 · −2 · 10:00–11:00 | Miya Cruz    | Bachelor in IT | IT2200 · Web Applications | Private    |
| Group study       | Exam revision            | A-204 · 0 · 09:00–10:30  | Idris Bayan  | Blank          | Blank                     | Private    |
| Group study       | Group project            | A-206 · 0 · 10:00–11:30  | Alex Chen    | Blank          | Blank                     | Private    |
| Group study       | Algorithms revision      | B-101 · 0 · 08:00–09:00  | Jonas Larsen | Bachelor in IT | Blank                     | Public     |
| Group study       | Nursing study group      | B-105 · 0 · 09:30–12:00  | Sara Adams   | MSc in Nursing | Blank                     | Private    |
| Group study       | Nursing reading club     | A-206 · 0 · 13:30–15:30  | Alex Chen    | MSc in Nursing | Blank                     | Public     |

Map owners by Student ID, not matching names. Apply owner/title changes to recognised samples after account seeding ([S02T06](../../specs/phase-02/02-data-foundation.md#s02t06)); apply activity labels with the new activity fields ([S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01)). Preserve unmatched bookings.

Maintenance, Exam and Teaching are campus blocks. They have no Student owner or activity labels and stay out of activity discovery.

New databases already use the renamed titles. Owners are assigned at startup. Activity labels and visibility are set by the seed and by the activity fields migration.
