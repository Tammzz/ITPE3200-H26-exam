# Authentication, student accounts and access

Status: Approved

Specs: [03: Accounts and profiles](../../specs/phase-02/03-accounts-profiles.md)

Decision: [P02-D01](README.md#p02-d01)

<a id="d01"></a>

## D01 · Email already registered

Concerns: @Bhavan, @Tammzz

Show that the email is already registered ([S03T04](../../specs/phase-02/03-accounts-profiles.md#s03t04)), with a Sign in link. Retain other entries and clear the password ([S03T08](../../specs/phase-02/03-accounts-profiles.md#s03t08)). The [accounts spec](../../specs/phase-02/03-accounts-profiles.md#accounts-and-registration) owns the exact message and registration behaviour.

Registration reveals whether an account exists. Automatic sign-in already distinguishes successful and duplicate registrations. Identity handles credentials, with a separate Student profile. Security, destinations, profile operations and deletion are defined once in the accounts spec.

### Student profiles

Use these demo profiles when seeding accounts ([S03T06](../../specs/phase-02/03-accounts-profiles.md#s03t06)).

| Profile | Name         | Email                    | Programme            | Graduation year |
| ------- | ------------ | ------------------------ | -------------------- | --------------- |
| 1       | Miya Cruz    | student-01@alderwick.edu | Bachelor in IT (BIT) | 2027            |
| 2       | Alex Chen    | student-02@alderwick.edu | MSc in Nursing       | 2028            |
| 3       | Idris Bayan  | student-03@alderwick.edu | BSc in Astrobiology  | 2029            |
| 4       | Jonas Larsen | student-04@alderwick.edu | Bachelor in IT       | 2027            |
| 5       | Sara Adams   | student-05@alderwick.edu | MSc in Nursing       | 2028            |

Registration options are defined in [spec 03](../../specs/phase-02/03-accounts-profiles.md#accounts-and-registration).

Use one shared password for these five demo accounts. Create them through Identity and apply the same password checks as registration. Newly registered accounts choose their own password.

### Sample booking owners

Apply the owners and titles in the [sample-booking table](student-profile-review.md#sample-bookings) after account/profile seeding ([S02T06](../../specs/phase-02/02-data-foundation.md#s02t06)).

## Deferred ideas

Status: Deferred

A guest landing page and expiry dialog can wait until core journeys are implemented. Revisit then. A dialog cannot extend the eight-hour login limit.

The landing page was picked up later in [Phase 03 spec 10](../../specs/phase-03/10-landing-page.md). The expiry dialog is still deferred.

## Implementation references

The [accounts spec references](../../specs/phase-02/03-accounts-profiles.md#references) include the professor's demo, Microsoft Identity guidance and OWASP controls.
