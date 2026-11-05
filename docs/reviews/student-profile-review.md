# Student profile backend

Status: Approved

Specs: [06: Student profile backend](../../specs/phase-02/06-student-profile-backend-tara.md)

Decision: [P02-D12](README.md#p02-d12)

<a id="d12"></a>

## D12 · Student profile rules

Spec tasks: [S06T01](../../specs/phase-02/06-student-profile-backend-tara.md#s06t01), [S06T02](../../specs/phase-02/06-student-profile-backend-tara.md#s06t02), [S06T03](../../specs/phase-02/06-student-profile-backend-tara.md#s06t03), [S05T02](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t02), [S06T04](../../specs/phase-02/06-student-profile-backend-tara.md#s06t04), [S04T02](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t02), [S05T03](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t03), [S04T03](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t03)

Keep Student separate from IdentityUser and link them through UserId. [Spec 06](../../specs/phase-02/06-student-profile-backend-tara.md#requirements-and-contracts) owns the model, profile operations and validation. Spec 05 owns account security.

### Profile operations

Students read and edit only their own profile. The [operation table](../../specs/phase-02/06-student-profile-backend-tara.md#profile-operations) defines inputs, results and missing-profile handling.

### Name

Use one full-name field. Apply [spec 06&#39;s name rules](../../specs/phase-02/06-student-profile-backend-tara.md#name) in registration, profile editing and backend checks.

### Account deletion

Block deletion while the student is checked in or organises a future or ongoing booking. Keep shared history as “Deleted user”. The [deletion contract](../../specs/phase-02/06-student-profile-backend-tara.md#account-deletion) defines cleared links, removed invitations and freed places. Keys and relationship configuration belong to [spec 04](../../specs/phase-02/04-message-and-participants-bhavan.md#implementation-contract).

<a id="sample-booking-owners"></a>

### Sample booking owners

Owners for the [sample seed](../../Subapp-1/DAL/DBInit.cs). Days are relative to its first run, times are campus time.

Use the current seed titles and the owners below. Map explicit Student IDs rather than matching names.

| Current title     | Room  | Day           | Time         | Owner        |
| ----------------- | ----- | ------------- | ------------ | ------------ |
| Database revision | A-204 | First-run day | 14:00–16:00 | Miya Cruz    |
| Project planning  | B-103 | +1            | 10:00–11:30 | Miya Cruz    |
| Exam preparation  | A-206 | +4            | 12:00–15:00 | Miya Cruz    |
| Group study       | A-206 | −2           | 10:00–11:00 | Miya Cruz    |
| Group study       | A-204 | First-run day | 09:00–10:30 | Idris Bayan  |
| Group study       | A-206 | First-run day | 10:00–11:30 | Alex Chen    |
| Group study       | B-101 | First-run day | 08:00–09:00 | Jonas Larsen |
| Group study       | B-105 | First-run day | 09:30–12:00 | Sara Adams   |
| Group study       | A-206 | First-run day | 13:30–15:30 | Alex Chen    |

@Bhavan maps Student IDs. Preserve unmatched bookings. Campus blocks have no Student owner.

<a id="d05"></a>

[D05 · Sample booking titles](sample-booking-titles-review.md#d05) defines the replacement titles. The table above shows the current seed.

The [spec overview](../../specs/phase-02/README.md) shows how Student persistence connects to authentication, domain links and deletion. Profile requirements and evidence stay in spec 06.
