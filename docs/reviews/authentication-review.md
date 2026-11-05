# Authentication, student accounts and access

Status: Approved

Specs: [05: Authentication and authorisation](../../specs/phase-02/05-authentication-authorisation-tammzz.md)

Decision: [P02-D01](README.md#p02-d01)

ASP.NET Core **Identity** is the built-in account system used in the professor's MVC demo. It handles passwords and sign-in. We add our own Student profile and booking permissions.

## How the account links to Student

Spec tasks: [S05T01](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t01)

Identity stores credentials. Student stores the profile. They have separate IDs and a unique account link. [Spec 06](../../specs/phase-02/06-student-profile-backend-tara.md#requirements-and-contracts) defines the storage and profile contract.

## Registration and demo accounts

Use one registration form, with graduation year optional. Account and profile creation succeed together before automatic sign-in. [Spec 05](../../specs/phase-02/05-authentication-authorisation-tammzz.md#accounts-and-registration) defines fields, options and failure handling.

### Student profiles

Spec tasks: [S05T04](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t04)

Use these demo profiles when seeding accounts.

| Profile | Name         | Email                    | Programme            | Graduation year |
| ------- | ------------ | ------------------------ | -------------------- | --------------- |
| 1       | Miya Cruz    | student-01@alderwick.edu | Bachelor in IT (BIT) | 2027            |
| 2       | Alex Chen    | student-02@alderwick.edu | MSc in Nursing       | 2028            |
| 3       | Idris Bayan  | student-03@alderwick.edu | BSc in Astrobiology  | 2029            |
| 4       | Jonas Larsen | student-04@alderwick.edu | Bachelor in IT       | 2027            |
| 5       | Sara Adams   | student-05@alderwick.edu | MSc in Nursing       | 2028            |

Registration options are defined in [spec 05](../../specs/phase-02/05-authentication-authorisation-tammzz.md#accounts-and-registration).

Use one shared password for these five demo accounts. Create them through Identity and apply the same password checks as registration. Newly registered accounts choose their own password.

### Sample booking owners

Spec tasks: [S04T03](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t03)

Use the [nine-booking owner table](student-profile-review.md#sample-booking-owners). It is the single planned mapping for S04T03. [D05](sample-booking-titles-review.md#d05) defines replacement titles. Preserve unmatched bookings and keep campus blocks ownerless. Current rows come from [DBInit](../../Subapp-1/DAL/DBInit.cs).

## Passwords and failed logins

Spec tasks: [S05T03](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t03)

Password rules, common-password checks, lockout and submission limits follow [spec 05&#39;s security settings](../../specs/phase-02/05-authentication-authorisation-tammzz.md#passwords-and-sessions). Sign-in failures use a generic message. Registration's duplicate-email outcome is [D01](#d01).

## How long login lasts

Sign-in lasts up to eight hours, with no inactivity timeout. Logout, password changes and deletion end all device sessions. [Spec 05](../../specs/phase-02/05-authentication-authorisation-tammzz.md#passwords-and-sessions) owns the duration, cookies and security-stamp checks.

## Where login takes the student

Ordinary sign-in or registration opens Dashboard. An interrupted booking returns to its form with the room, date and time kept. Signing in does not reserve it. Logout opens Book a room. The [destination table](../../specs/phase-02/05-authentication-authorisation-tammzz.md#destinations-and-booking-continuation) defines safe returns and recovery cases.

## Who can see and do what

Spec tasks: [S05T06](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t06)

Guests browse rooms. Activity discovery requires sign-in, and booking actions require membership or organiser permissions. [Spec 05](../../specs/phase-02/05-authentication-authorisation-tammzz.md#access-and-deletion) defines the access boundary and hidden-record responses. [D04](activity-search-review.md#d04) holds activity labels, preview fields and course options.

## Deleting an account

Block deletion while the student is checked in or organises a future or ongoing booking. Shared history remains as “Deleted user”. [Spec 06](../../specs/phase-02/06-student-profile-backend-tara.md#account-deletion) defines retained records and freed seats; spec 05 ends the account's sessions.

## Who builds what

Use the [phase allocation](../planning/phase-02.md#task-allocation) for ownership and the [spec overview](../../specs/phase-02/README.md) for implementation order. Verification belongs to [S05T07](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t07).

<a id="d01"></a>

## D01 · Email already registered

Spec tasks: [S05T02](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t02), [S05T05](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t05)

Status: Approved

Show “This email is already registered. Sign in or use another email.” beside Email, with a Sign in link. Keep the other form entries and clear the password.

This reveals that an account exists, which is an accepted MVP limitation. Automatic sign-in after registration also makes successful and duplicate registrations distinguishable.

## Deferred ideas

Status: Deferred

A guest landing page and login-expiry dialog can wait until the core journeys are implemented. Revisit them then. A dialog must not extend a login after the eight-hour limit.

## Implementation references

- [Microsoft: Identity settings and lockout](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0)
- [OWASP: password and login guidance](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)
- [OWASP: login expiry and cookies](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
