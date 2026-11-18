# Spec 03: Accounts and profiles

Owners:

* @Bhavan — [S03T09](#s03t09)
* @Tammzz — [S03T02](#s03t02)–[S03T08](#s03t08), [S03T10](#s03t10), [S03T11](#s03t11)
* @Tara — [S03T01](#s03t01)

Status: In progress

Branches: `feature/student-profile-backend` and `feature/account-backend` (S03T03–S03T07) are merged. `feature/auth-mvc` (S03T08) is merged. `feature/profile-deletion` (S03T09) is merged. `feature/after-ending-updates` added the due-release check to profile deletion and is merged. `feature/booking-access` (S03T10) and `fix/account-pages-figma` (the S03T08 visual-check fixes) are merged through one pull request from `fix/account-pages-figma`

Integration: Storage foundation merged at `4e5db12`. S03T03 merged to `main` through PR #12 at `0ea6c78`. S03T04–S03T07 are included in `main` at `1771d8e`. S03T09 merged to `main` through PR #29 at `799a5f8`, and its due-release check through PR #31 at `eb5522d`. S03T08 merged to `main` through PR #33 at `7a93df4`. S03T10 and the S03T08 visual-check fixes merged to `main` through PR #35

Outstanding: The remaining checks. See [Checks](#checks)

## Scope

Deliver student registration, sign-in/out, sessions, profiles and account deletion for Phase 02 MVC. Identity handles credentials. Student remains a separate domain entity. [Feature specs](README.md) own booking, participation and chat operations.

## Requirements and contracts

### Accounts and registration

ASP.NET Core Identity stores email, password hashes and account security in IdentityUser. Student is a POCO, not an IdentityUser subclass: StudentId is its generated key. Required unique UserId links to IdentityUser.Id. Name/Programme are required strings and GraduationYear is nullable int. StudentId is int and UserId is string. Email remains in Identity and read-only in profiles. The existing IdentityDbContext keeps them with Rooms/Bookings in SQLite.

| Field           | Rule                                                                                                             |
| --------------- | ---------------------------------------------------------------------------------------------------------------- |
| Name            | Required. Follow Name below                                                                                      |
| Email           | Required valid format. No university-domain restriction                                                          |
| Password        | Required. Security rules below                                                                                   |
| Programme       | Required: Bachelor in IT (BIT), MSc in Nursing (MSN), BSc in Astrobiology. BIT and Bachelor in IT are one option |
| Graduation year | Optional: blank, 2027, 2028 or 2029. Reject other supplied values                                                |

Create Identity and Student in one database transaction. Sign in only after both save. Roll back both on failure. S03T03 supplies Student creation/validation. S03T04 controls account creation and the transaction. Use the same validation for profile editing.

For a duplicate email, show “This email is already registered. Sign in or use another email.” beside Email with a Sign in link. Retain other entries and clear the password. D01 accepts the account-existence disclosure. Sign-in failures remain generic.

Use Identity with cookies. External sign-in/SSO/OAuth/OIDC, email delivery, confirmation and password recovery are outside the MVP. Registration proves neither email ownership nor university eligibility. State this in the product brief/report. Landing and expiry-dialog designs remain deferred.

### Name

Trim surrounding spaces, reject blank names and allow accents, apostrophes, hyphens and other writing systems. Limit to 200 characters after trimming. This is a project limit. Apply it to registration, profile editing and backend checks.

### Student creation for registration

S03T03 extends the existing Student repository using the current schema. `StudentProfileInput` carries Name, Programme and optional GraduationYear. Shared options store Bachelor in IT, MSc in Nursing and BSc in Astrobiology. BIT/Bachelor in IT (BIT) and MSc in Nursing (MSN) map to those labels. The shared validator trims the name and returns errors keyed by field name.

`IStudentCreationService.TryCreateStudent(userId, profile)` takes the new Identity account ID from registration code. It checks the account and existing Student link, then saves a Student. It returns Created with the generated StudentId, InvalidProfile with field errors, AccountNotFound or ProfileAlreadyExists. Unexpected database failures reach central error handling. Never accept this account ID from a profile form.

StudentRepository now has FindStudentByUserId and TryCreateStudent alongside the email lookup. A duplicate cannot replace a profile already tracked in the request. The unique UserId index also rejects simultaneous duplicate inserts. The repository returns false for duplicates. If an insert fails the unique check, it removes that insert from EF tracking so it cannot be saved later.

Student creation uses registration's DbContext and transaction. S03T04 starts and commits that transaction, then signs in. S03T07 reuses the field rules for editing. S03T03 adds no migration or account/session behaviour.

### Passwords and sessions

| Control                  | Rule                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| ------------------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Passwords                | Identity handles hashing and verification. Accept 15–128 characters, including spaces and Unicode. Do not require particular character combinations or scheduled password changes. Reject entries in a local copy of [SecLists' Pwdb top-1,000,000 list](https://github.com/danielmiessler/SecLists/blob/master/Passwords/Common-Credentials/Pwdb_top-1000000.txt), filtered to its 15–128-character entries, during registration and password changes. Allow paste and autofill. |
| Password changes         | Require current and new passwords, with an MVC form and failure/success states.                                                                                                                                                                                                                                                                                                                                                                                                   |
| Account lockout          | Five failed logins trigger a five-minute lockout. Keep sign-in failures generic. Field-format errors can be specific.                                                                                                                                                                                                                                                                                                                                                             |
| Submission limits        | Per IP: three login POSTs and three registration POSTs per minute, counted separately, including successful and invalid submissions. Reject excess requests with HTTP 429/retry feedback, without queuing. Shared IPs share the limits.                                                                                                                                                                                                                                           |
| Session expiry           | Enforce an eight-hour maximum from sign-in on the server. No inactivity timeout or Remember me. An expiry dialog is optional.                                                                                                                                                                                                                                                                                                                                                     |
| Cookies                  | HTTPS-only, HttpOnly and SameSite=Lax.                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| Signing out all sessions | Logout, password changes and account deletion sign the user out on every device. Check Identity's security stamp on protected requests to reject old sign-ins.                                                                                                                                                                                                                                                                                                                    |

The password list is checked offline and blocks only listed passwords. Keep its source URL and version beside the local copy. Check passwords exactly as entered. Do not trim spaces or change characters.

### Account operations and sessions (S03T04–S03T06)

`IAccountService`/`AccountService` owns the account operations. Controllers pass form values and the signed-in principal. They never pass an account ID or Student ID from a form.

| Operation                                 | Result                                                                                                                                                                                                   |
| ----------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `CreateAccount(email, password, profile)` | Registered, InvalidFields with field errors (`EmailAlreadyRegistered` marks D01) or Failed. Saves IdentityUser and Student in one transaction and does not sign in. Registration and seeding both use it |
| `Register(email, password, profile)`      | CreateAccount, then sign-in after the commit                                                                                                                                                             |
| `SignIn(email, password)`                 | SignedIn, Failed (unknown email or wrong password), LockedOut, or AccountUnavailable (no Student profile; logged)                                                                                        |
| `SignOut(principal)`                      | Changes the security stamp, then removes the cookie                                                                                                                                                      |
| `ChangePassword(principal, current, new)` | Changed (signed out on every device, including this one), InvalidFields, WrongCurrentPassword, AccountNotFound or Failed                                                                                 |

Registration checks every field before saving and reports all problems together. Field keys and the adopted Figma messages are in `AccountFields`. Two simultaneous registrations with one email hit Identity's unique username index. The second gets the D01 result. Unexpected database failures reach central error handling.

Identity setup in `Program.cs` (the approved [D18 account choices](../../docs/reviews/backend-contracts-review.md#accounts-and-sessions)):

- Email is the username. Identity requires unique emails and compares them ignoring case. Email format is checked by the service, so the username-character restriction is off
- `RequiredLength` is 15 and no character classes are required. `AccountPasswordValidator` adds the 128-character maximum and an exact match against `Subapp-1/Data/common-passwords.txt`: the 5,406 entries of 15–128 characters from SecLists' Pwdb top-1,000,000 list. The 10,000-entry list was replaced because only one of its entries met the minimum. `Data/README.md` records the source, commit, filter and checksums. Identity's validators run on every password it hashes, including seeded ones
- Five failed sign-ins lock sign-in for five minutes. No confirmed email is required

Sessions use `AccountSession`. The cookie is HttpOnly, Secure (always) and SameSite=Lax. It is a session cookie, with an eight-hour `ExpireTimeSpan` and no sliding expiration. Sign-in adds a `signed_in_utc` claim. On every request with a cookie, the server checks that claim against the eight-hour limit. It then checks Identity's security stamp (`ValidationInterval` is zero) and that the account still has a Student profile. Any failure signs the request out. `KeepSignInTime` copies the claim when Identity rebuilds the claims, so renewing the cookie never extends the limit. A broken account/profile link is logged.

`AccountRateLimits` defines two fixed-window policies, `sign-in` and `register`. Each allows three POSTs per IP address per minute, with no queue. Rejected requests get HTTP 429 with `Retry-After`. `UseRateLimiter` runs after routing and before authentication, so invalid forms count. S03T08's POST actions opt in with `[EnableRateLimiting]`.

`DemoAccounts` seeds the five [review profiles](../../docs/reviews/authentication-review.md#student-profiles) through `CreateAccount` on every startup, after rooms and bookings. Each account uses its own scope. Existing emails are skipped, so a changed password is never reset. The shared demo password is in the README.

### Destinations and booking continuation

| Situation                                     | Outcome                                                                                                                                         |
| --------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- |
| Ordinary login or registration                | Sign in and open Dashboard.                                                                                                                     |
| Mobile/tablet guest opens View room           | Keep the basic-app room details and availability layout. The bottom action is Sign in to book room. Signed-in students see Continue to booking. |
| Desktop guest selects a room                  | Keep the basic-app timeline and bottom selection bar. Its action is Sign in to book room. Signed-in students see Continue to booking.           |
| Guest selects Sign in to book room            | Open sign-in, with registration available. Return to the booking form with room/date/time retained. Authentication never reserves a booking.    |
| Logout or invalid/external return destination | Open Book a room. Accept only validated local return destinations.                                                                              |
| Unavailable slot                              | Return to room selection, explain the conflict and retain usable selections.                                                                    |
| Account has no valid Student profile          | Block protected actions, sign out and log the broken account/profile link.                                                                      |
| Hidden private record                         | Return 404 without disclosing it.                                                                                                               |
| Forbidden action on a visible record          | Return access denied.                                                                                                                           |

After sign-in, check that the selected room and times are still valid. Check availability again when the student confirms the booking. Follow the recovery screens when selections are no longer usable. Never include passwords or a submitted Student ID in the return URL.

### Account and profile MVC (S03T08)

S03T08 needed [S02T06](02-data-foundation.md#s02t06)'s sample booking owners and [S04T06](04-booking-management.md#s04t06)'s booking queries for the signed-in student. Both are merged, so Dashboard and My bookings can show each signed-in student's own bookings.

The member header and menu left out Join a room until [S05T08](05-participation-attendance.md#s05t08) built that page. S05T08 added it between Book a room and My bookings, as in Figma.

What the pages do:

- **Routes:** `AccountController` has Login, Register, Logout (POST only), AccessDenied and Unavailable. `ProfileController` requires sign-in and has Index, Edit, ChangePassword and Delete. Delete is a GET for the confirmation dialog and a POST to delete, like Delete booking. Every POST checks the antiforgery token. The Login and Register POSTs use the `sign-in` and `register` rate-limit policies.
- **Results:** each service result opens its Figma state. Field errors appear beside their fields, and a banner sums them up. Its wording depends on which fields failed: required fields, a password problem or anything else. Passwords are never sent back to the browser. A graduation year that does not bind (only possible in a changed request) counts as a year outside the list, so the shared validator refuses it.
- **Sign-in field checks:** before the account is looked up, an empty field or an invalid email gets its message beside the field (`Account / signin-invalid`, `signin-required`). The email check is the same rule registration uses (`AccountFields.EmailFormatError`). These messages show nothing about which accounts exist and never count towards the lockout. A wrong email and password pair still gets the generic banner.
- **Too many attempts:** the rate limiter refuses a post before MVC runs. `HomeController.StatusPage` then shows the Sign in or Create your account form again with status 429, the banner "Too many attempts. Wait a minute, then try again." and the entries that were sent.
- **Return addresses:** a return URL is followed only when `Url.IsLocalUrl` accepts it. Otherwise sign-in and registration open the Dashboard, and Sign out opens Book a room. On the room page and the desktop selection bar a guest sees "Sign in to book room". After the same time checks, it opens Sign in with the booking form address (room, date and times) as the return URL. Nothing is reserved.
- **Dashboard:** requires sign-in. The greeting uses the profile name ("Hi, Miya Cruz"). After registration it shows "Account created. You are signed in." once. On desktop the banner is as wide as the two action buttons. Next booking appears only when the student has an upcoming booking, as in the `registered` master.
- **Page not found:** every 404 shows the `Account / not-found` layout: "Page not found", "This page is unavailable." and a Book a room button, which also works for guests. The activity pages have their own version with a back link (`Join a room / not-found`), added in [S05T08](05-participation-attendance.md#s05t08).
- **Header:** guests see only the brand, which links to Book a room because the Dashboard needs sign-in. Members get Dashboard, Book a room, Join a room (from S05T08), My bookings and My profile. The menu ends with Sign out (a form post) and Close menu.
- **Access denied:** one page, "You do not have permission to do this.", for the cookie's access-denied path and for every 403 shown through the status pages.
- **Missing profile:** an account without a Student profile is signed out, logged and sent to "Unable to open your account". The session check usually catches this before a page runs.
- **Clear year:** posts the form back with the year set to Not provided and saves nothing. Save changes saves it.
- **Not reachable:** `Account / profile-error` ("Your changes were not saved. Try again.") has no matching result, because `UpdateProfile` has no Failed result. An unexpected failure reaches the error page. A failed password change (`Failed`) also reaches the error page.

### Profile operations

| Operation              | Input                                              | Result                                                                |
| ---------------------- | -------------------------------------------------- | --------------------------------------------------------------------- |
| Load profile           | Signed-in account                                  | Own name/email/programme/optional year, or missing profile            |
| Save profile           | Signed-in account and name/programme/optional year | Saved, field errors or missing profile                                |
| Create Student         | New Identity UserId and validated profile fields   | Student saved inside registration's transaction, or field/save errors |
| Delete account/profile | Signed-in account and attendance/organiser checks  | Deleted, blocked with reason, or missing profile                      |

Show field errors beside inputs and retain non-sensitive entries. A missing Student link blocks protected access, signs out and logs the integration fault. Find the actor through their account. Never trust a submitted Student ID/name.

S03T07 implements loading and saving in `IStudentProfileService`/`StudentProfileService`. `GetProfile(userId)` returns name, Identity email, programme and year, or null when the account has no Student profile (logged). `UpdateProfile(userId, profile)` reuses `StudentProfileValidator`. It returns Saved, InvalidProfile with field errors or ProfileNotFound. `StudentRepository.UpdateStudentProfile` changes only Name, Programme and GraduationYear. The userId comes from the sign-in cookie.

### Account deletion

Block deletion while the student is checked in or organises a future or ongoing booking. Use [spec 05&#39;s check-out/ending actions](05-participation-attendance.md) and [spec 04&#39;s cancellation](04-booking-management.md) to resolve these before deletion.

| Relationship                     | Outcome                                                                                                 |
| -------------------------------- | ------------------------------------------------------------------------------------------------------- |
| Student and Identity account     | Delete both and end all logins through spec 03                                                          |
| Historical booking and organiser | Keep the booking, clear its Student link and show “Deleted user”                                        |
| Message and sender               | Keep the Message/Booking link, clear its Student link and show “Deleted user”                           |
| Membership/attendance history    | Keep Booking links and history, clear the Student link and show “Deleted user”                          |
| Future joined bookings           | End membership and free the reserved seat                                                               |
| Pending invitations              | Remove the rows and the student from active lists. Do not mark them declined. Free their reserved seats |

Follow [spec 02&#39;s keys and deletion relationships](02-data-foundation.md#implementation-contract). Its separate participant key preserves history after Student links are cleared. Account/session invalidation follows [spec 03](03-accounts-profiles.md#passwords-and-sessions). [S03T09](#s03t09) checks the deletion blockers, removes pending invitations, frees Joined seats and deletes the Identity account in one transaction on the same DbContext. Any failure rolls everything back.

S03T09 adds `IStudentProfileService.TryDeleteProfile(userId, nowUtc)`. It starts the transaction before its checks, so a check-in or a new booking saved at the same moment cannot slip in. It returns `CheckedIn` or `OrganisesUnfinishedBooking` without changing anything, `ProfileNotFound` for an account without a Student, or `Deleted`. On deletion it removes the student's invitations, changes their Joined rows in bookings that have not ended to CheckedOut, deletes the Student with `IStudentRepository.DeleteStudent`, and then deletes the Identity account. Memberships in bookings that have ended stay Joined as history. If Identity refuses, the service throws and the whole transaction rolls back. Student's CRUD is `TryCreateStudent`, `FindStudentByUserId`, `UpdateStudentProfile` and `DeleteStudent`. It first runs the [S05T07](05-participation-attendance.md#s05t07) due-release check, outside its transaction because the check opens its own, so a booking that missed its attendance deadline counts as ended. The blockers and memberships use the actual ending time (`EarlyEndedUtc ?? EndUtc`).

Notes for the account pages ([S03T08](#s03t08)):

- After `Deleted`, call `IAccountService.SignOut(User)` and redirect to the sign-in page with “Your account was deleted.” Other devices are signed out on their next request, because their account no longer exists
- Each blocker has its own designed banner, with My bookings as a link inside the sentence. `CheckedIn`: "You can't delete your account yet. You're checked in to a booking. Check out in My bookings first." `OrganisesUnfinishedBooking`: "You can't delete your account yet. You organise a booking that hasn't ended. Cancel or end it in My bookings first." See [spec 01](01-shared-design.md)
- `ProfileNotFound` follows the missing-profile handling above

### Access and deletion

Guests see rooms/availability without activity or student details. Activity discovery needs sign-in. My bookings/My profile use the signed-in student's records. Hidden records return 404. Forbidden actions on visible records return access denied.

Feature services enforce membership, authorship and current organiser permissions. Participation owns invitee/former-member access and chat owns write permissions. S03T10 connects those rules to controllers without duplicating the feature contracts here.

Use typed models, server validation and antiforgery on account/profile POSTs. Complete existing Identity services and middleware in the order HTTPS → routing → authentication → authorisation → endpoints/static assets. Cookies do not require session middleware. Preserve logging and keep passwords/cookies out of logs and return URLs.

Seed demo profiles from the [account review](../../docs/reviews/authentication-review.md#student-profiles) through Identity with the normal password checks. Newly registered users choose their own password. Owner mapping follows in the data foundation. It never uses matching names as proof of ownership.

### Booking page permissions (S03T10)

What S03T10 changed in the booking pages:

- **Sign-in:** every `BookingsController` page needs sign-in: My bookings, the booking form, Check your booking, Room reserved, Booking details, Edit booking and the delete dialog. A guest is sent to Sign in with the page address as the return URL, so a guest who picks a room returns to the booking form. `DraftUnavailable` stays open because it is a status page. Book a room and the room page stay open to guests.
- **Current student:** `ICurrentStudentService` reads the student from the sign-in cookie only. The demo-student fallback for guests and the `DemoStudent` helper are removed. `GetStudent` also returns the profile, so Check your booking can name the organiser.
- **Access:** `IBookingAccessService.GetAccess(bookingId, studentId, nowUtc)` returns one of four answers, using the same visibility rule as the chat and the activity preview:

| Access      | Who                                                                                      | Booking details                | Organiser pages |
| ----------- | ---------------------------------------------------------------------------------------- | ------------------------------ | --------------- |
| `Organiser` | `OrganiserStudentId` is the current student                                              | Full page with Edit and Delete | Allowed         |
| `Member`    | A Joined or CheckedOut row, not the organiser                                            | Read only, no actions or lead  | 403             |
| `Denied`    | A pending (unexpired) invitation, or no row on a Public booking                          | Preview, 403 on Members, Chat  | 403             |
| `Hidden`    | No row on a Private booking, an expired invitation only, a campus block or an unknown ID | 404                            | 404             |

- **Organiser pages:** Edit booking (GET and POST), the delete dialog and its POST, Room reserved, Change room (`Navigate`) and Book a room or the room page with a `bookingId`. A BookingId sent in a form or address never grants access. A guest who adds a `bookingId` to Book a room gets 404. `TryCancelBooking` still checks the organiser again inside its transaction.
- **Later booking pages:** members get the booking page with its Overview, Members and Chat tabs, without Edit booking or Cancel booking ([S04T07](04-booking-management.md#s04t07), [S06T03](06-booking-chat.md#s06t03)). Until [S05T08](05-participation-attendance.md#s05t08), invitees and other students on Public bookings got the Access denied page. Since S05T08 their Overview opens the invitation or activity preview instead, and the Members and Chat tabs stay 403. The attendance card follows in [S05T09](05-participation-attendance.md#s05t09).
- **Organiser name:** new bookings save an empty `Booking.Name`. "Booked by" shows the organiser's profile name, or "Deleted user" when the account is gone. At startup, after the sample-owner mapping, `DBInit` empties the copied names on student bookings ([spec 02](02-data-foundation.md#implementation-contract)). Campus blocks keep "Campus services".
- **Missing profile:** the session check signs out an account without a Student profile on its next request, logs it and sends it to Sign in. If the profile goes during a request, the booking pages sign the account out, log it and open "Unable to open your account", as the Dashboard does.

## Work

- [X] <a id="s03t01"></a> 🟢 **S03T01** — Implement the Student/Identity storage foundation (depends on [S02T03](02-data-foundation.md#s02t03))
- [X] <a id="s03t02"></a> 🟢 **S03T02** — Define authentication behaviour and security rules
- [X] <a id="s03t03"></a> 🟢 **S03T03** — Implement Student creation and validation for registration (depends on [S03T01](#s03t01), [S03T02](03-accounts-profiles.md#s03t02))
- [X] <a id="s03t04"></a> 🟢 **S03T04** — Implement registration, sign-in and password-change operations (depends on [S03T03](03-accounts-profiles.md#s03t03))
- [X] <a id="s03t05"></a> 🟢 **S03T05** — Implement session management and account security (depends on [S03T02](#s03t02), [S03T01](03-accounts-profiles.md#s03t01))
- [X] <a id="s03t06"></a> 🟢 **S03T06** — Seed demo accounts and Student profiles (depends on [S03T04](#s03t04))
- [X] <a id="s03t07"></a> 🟢 **S03T07** — Implement profile reads and updates (depends on [S03T03](#s03t03))
- [X] <a id="s03t08"></a> 🟢 **S03T08** — Build account and profile views/controllers (depends on [S01T02](01-shared-design.md#s01t02), [S01T03](01-shared-design.md#s01t03), [S01T04](01-shared-design.md#s01t04), [S02T06](02-data-foundation.md#s02t06), [S04T06](04-booking-management.md#s04t06))
- [X] <a id="s03t09"></a> 🟢 **S03T09** — Implement profile deletion while preserving shared history (depends on [S02T05](02-data-foundation.md#s02t05), [S03T05](03-accounts-profiles.md#s03t05), [S05T03](05-participation-attendance.md#s05t03), [S05T02](05-participation-attendance.md#s05t02) · decision [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s03t10"></a> 🟢 **S03T10** — Connect identity and permissions to feature controllers (depends on [S03T04](#s03t04), [S03T05](#s03t05), [S04T06](04-booking-management.md#s04t06))
- [ ] <a id="s03t11"></a> 🟢 **S03T11** — Verify accounts and profiles and prepare the handoff (depends on [S03T04](#s03t04), [S03T05](#s03t05), [S03T06](#s03t06), [S03T08](#s03t08))

## Checks

- [X] Registration saves account/Student together, leaves neither on failure and automatically signs in on success. Result: the S03T04 service checks cover the transaction and rollback. Through the page, a valid registration redirected to the Dashboard, already signed in
- [X] D01 duplicate feedback, generic login failures and retained non-sensitive fields work without redisplaying passwords. Result: through the pages, see [S03T08 checks](#s03t08-checks)
- [X] Name/programme/year validation and all password controls above run on the server, including the local common-password list. Result: the service checks below, and through the pages the required, name-length, unreadable-year, password-length and common-password states
- [ ] Account lockout and separate three-per-minute login/registration IP limits work, including shared-IP requests, 429 feedback and no writes on rejection. Result so far: through the pages, the fourth sign-in post and the fourth registration post in a minute got 429 with `Retry-After` and the limit banner, and the refused registration saved no account. All requests came from one IP address, so separate browser sessions shared the limit. Lockout is covered by the service checks only
- [ ] Eight-hour expiry, safe cookies and security-stamp checks reject expired/revoked sessions; logout/password change/deletion end all device sessions. Result so far: the cookie is Secure, HttpOnly, SameSite=Lax and a session cookie. Sign out, a password change and account deletion each signed out a second session as well. The eight-hour limit is covered by the service checks only
- [ ] Auth preserves interrupted room/date/time without reserving a booking, rejects unsafe returns and handles stale selections. Confirmation rechecks availability. Result so far: a guest's Sign in to book room opened Sign in with the booking form address, and signing in returned to it. An external return URL opened the Dashboard instead. Stale selections and the confirmation recheck belong to the booking pages (S04T07)
- [ ] Own-profile loading/editing, missing-profile handling and direct-request permissions work with two accounts. Result so far: each account saw and changed only its own profile, which comes from the sign-in cookie. Guests asking for profile pages were sent to Sign in. An account whose Student was deleted from the database was signed out by the session check on its next request, sent to Sign in and logged. The booking pages' direct-request permissions pass with three accounts (see [S03T10 checks](#s03t10-checks))
- [ ] Account deletion enforces the attendance/organiser blockers, retains Deleted user history and frees future membership/invitation seats. Result so far: on a throwaway database, a student who was checked in, or who organised a booking in progress, was refused and nothing changed. A deleted student's Student and account were removed. Their memberships in upcoming and in-progress bookings became CheckedOut with no student and held no seat. Their past membership, their messages and the bookings stayed, with the student cleared, and their invitations were removed. An open attendance record or an organised booking that had ended did not block. A refused Identity delete rolled everything back, and a deletion started during a check-in waited for it and was refused. With the stored endings, a student checked in alone to a booking that had missed its attendance deadline, not yet processed, was deleted after the release was saved at the deadline. Students in bookings that met the deadline were still refused. Through the account page, a checked-in student and an organiser of an unfinished booking each got their banner with a My bookings link, and nothing changed. A student with neither was deleted, signed out on both devices and shown "Your account was deleted."
- [ ] Antiforgery and secret-free logging work; forms match the adopted responsive designs with keyboard/focus, announcements, measured contrast and 200% zoom. Result so far: a sign-in post without the antiforgery token got 400, and the request log held no passwords. The pages match their Figma masters at 390, 768 and 1440px, and keyboard use, focus and 200% zoom were checked in a browser (see [S03T08 checks](#s03t08-checks)). They add no new colour pairs. Screen-reader announcements have not been checked
- [ ] Independent owner review, testing and debugging

### S03T10 checks

- [X] Build with `dotnet build Subapp-1/RoomBooking.csproj --no-restore`: 0 warnings and 0 errors. No styles changed
- [X] Run the app on a throwaway database built by the migrations and send real HTTP requests (curl with cookie jars and antiforgery tokens), signed in as Miya Cruz, Jonas Larsen and Alex Chen. All 64 checks pass. Three failed on the first run because the script expected the wrong thing: Check your booking has no "Booked by" row, today's Algorithms revision was already on the Past tab, and the session check, not the page, signs out an account without a profile
- [X] Guests: My bookings, Booking details, Edit booking and the booking form redirect to Sign in. The booking form keeps its address as the return URL. Book a room, the room page and the lost-draft page open. Book a room with a `bookingId` answers 404
- [X] Organiser: Booking details shows "Booked by Miya Cruz", Edit, Delete and the lead. Change room opens Book a room in edit mode
- [X] Member: Miya on Jonas's Algorithms revision and Jonas on Miya's Database revision each get Booking details without Edit, Delete or the lead. For Miya, Edit booking, the delete dialog, Room reserved, the Edit and Delete posts, `Navigate` with that BookingId and Book a room in edit mode each answer 403 with "You do not have permission to do this." The refused Edit post changed nothing
- [X] Hidden and denied: another student's Private booking without a row, a campus block and an unknown ID answer 404, including the Edit and Delete posts, `Navigate` and both room pages in edit mode. The refused delete left the booking in place. A pending invitation (Miya to Academic writing practice, Alex to Project planning) and a Public booking without a row answer 403
- [X] Lists: My bookings shows the student's own and joined bookings, and leaves out bookings with no row and pending invitations
- [X] Create: Check your booking and Confirm booking save the booking with Miya as organiser, an empty `Name` and her Joined row. Room reserved shows "Booked by Miya Cruz". Another student opening it gets 404
- [X] Deleted organiser, simulated by clearing `OrganiserStudentId` as account deletion does: a member sees "Booked by Deleted user", and the former organiser gets 403 on Edit booking
- [X] Copied names: a new database stores no names on student bookings, and campus blocks keep "Campus services". After old names were written back and the app restarted, an owned booking and an ownerless non-sample booking were emptied, and an unowned sample was mapped again and then emptied. `PRAGMA foreign_key_check` found nothing and `integrity_check` returned ok
- [X] Browser and debugger checks by @Tammzz on a throwaway database: the guest redirect, the organiser and member Booking details, the 403 and 404 pages at 390, 768 and 1440px, keyboard use and 200% zoom. With a breakpoint in My bookings and the Student deleted mid-request, the page signed the account out, logged it and opened "Unable to open your account"

### S03T08 checks

- [X] Build with `dotnet build Subapp-1/RoomBooking.csproj --no-restore`, with the CSS rebuilt by the Tailwind CLI: 0 warnings and 0 errors
- [X] Run the app with the `https` profile on a throwaway database and send real HTTP requests (curl with cookie jars and antiforgery tokens). All 90 checks pass. Six failed on the first run because of mistakes in the check script, and passed when checked again: three searches missed text the page encodes as HTML (en dash and apostrophes), one expected the empty year option to be marked as selected, one post was refused because the rate limit was already used up, and Git Bash turned `/Rooms` into a Windows path
- [X] Guests: the Dashboard and profile pages redirect to Sign in. The header shows only the brand, which links to Book a room. Sign in and Create your account open. Access denied answers 403 with its sentence, also through the status pages
- [X] Sign in: a wrong password shows the generic banner (`role="alert"`), keeps the email and leaves the password empty. Success opens the Dashboard or a local return URL. An external return URL is ignored. A signed-in student opening Sign in goes to the Dashboard
- [X] Sign-in field checks, on a second throwaway database: empty fields show "Complete the required fields below." with both field messages and both fields marked invalid. An invalid email shows "Check the highlighted field and try again." and "Enter a valid email address." and keeps the email. A wrong password for a real email still shows only the generic banner. The database then held one failed attempt for that account, so the field errors were not counted. Registration still shows both email messages after its check moved to `AccountFields.EmailFormatError`
- [X] Create your account: empty fields show "Complete the required fields below." and four field messages. A registered email (in another letter case) shows the D01 message and a Sign in link that keeps the return URL. The other entries stay and the password is not sent back. Success signs in, and the Dashboard shows the registered banner once
- [X] Profile: My profile shows the name, email, programme label and year, or Not provided. Edit profile shows the email read only, refuses a 201-character name and an unreadable year, and keeps the entries. Clear year saves nothing. Save changes redirects to My profile with the toast and the new values
- [X] Change password: the required, wrong current password, length and common states each show their banner and messages with empty boxes. Success opens Sign in with "Password changed. Sign in again."
- [X] Guest booking entry: the room page and the desktop selection bar say "Sign in to book room". Continue opens Sign in with the booking form address as the return URL. A signed-in student sees "Continue to booking" and goes straight to the form
- [X] Compare each page with its Figma masters at 390, 768 and 1440px. Result: headless Chrome screenshots of the running app on a throwaway database, set side by side with the masters at the same scale, for 39 states (the 37 account masters except `register-failed` and `profile-error`, which no result leads to, plus four Delete account states). Five differences were found and fixed. The 404 page used the Phase 01 panel and now follows `Account / not-found`. The Dashboard showed an empty Next booking panel and a full-width registration banner, and now hides the panel and keeps the banner as wide as the two buttons. The Delete account dialog filled the tablet width and now uses the 520px desktop dialog width, as the tablet masters do. This also applies to Delete booking. After Clear year, focus fell back to the heading and now goes to the year field. The open menu's close icon was kept, and the `Account / menu` masters now show it instead of the menu icon. On request, the mobile and tablet header was then lined up with the page content in both Figma and code: the menu and close icons sit at the right of their 44px touch area, and on tablet the header and back-link row content is capped at 600px and centred. Measured in the app, the brand, back arrow and icon edges match the content edges at 390, 768 and 1023px, and desktop is unchanged. After the fixes, the changed states match at all three widths. Left for later specs: Join a room in the header, menu and Dashboard (S05T08), Dashboard invitations (S04T07, S05T08) and regular-weight card times (S04T07)
- [X] Keyboard use, focus and 200% zoom in a browser, checked by @Tammzz
- [ ] Screen-reader announcements in a browser

### S03T04–S03T07 checks

- [X] Build with `dotnet build Subapp-1/RoomBooking.csproj --no-restore -p:TailwindCli=`: 0 warnings and 0 errors. CSS generation was skipped; no styles changed
- [X] Run 55 service checks on a disposable SQLite database, using the same Identity options as `Program.cs`. Password length 14/15/128/129, exact common-list match, spaces/Unicode and the demo password pass
- [X] Registration saves account and profile together, signs in and trims/normalises email and profile values. Duplicate email in another case returns D01. All invalid fields are reported together with nothing saved. A failed profile save rolls back the account. Two simultaneous registrations with one email leave one account and give the other D01
- [X] Sign-in matches email case-insensitively and the password exactly. An unknown email and a wrong password both return Failed. The fifth failure locks sign-in for five minutes, including for the correct password. An account without a profile is blocked
- [X] The session claim is valid at 7 h 59 min and expired at 8 h. A missing claim counts as expired, and rebuilt claims keep the original time. Password change reports a wrong current password and new-password errors without changing the stamp. Success replaces the stamp, swaps the password and removes this request's cookie. Sign-out replaces the stamp
- [X] Profile read includes the Identity email. Update trims, maps programme labels and clears the year. Invalid updates and missing profiles save nothing. Seeding creates the five demo profiles. A second run adds nothing and keeps a changed password. Passwords are hashed and SQLite integrity passes
- [X] Start the app on a disposable database: migrations apply and the five demo accounts are created through the normal checks
- [ ] Rate limits, cookie flags, eight-hour expiry, cross-device sign-out and missing-profile rejection through real HTTP requests. Result so far: rate limits, cookie flags and cross-device sign-out pass through S03T08's pages (see [S03T08 checks](#s03t08-checks)). The eight-hour expiry and missing-profile rejection were not tested over HTTP

Limitation kept for the MVP: the adopted locked-out message is specific. Unknown emails never lock, so it shows that an account exists. Registration already discloses registered emails under D01.

### S03T03 checks

- [X] Build with `dotnet build Subapp-1/RoomBooking.csproj --no-restore -p:TailwindCli=`: 0 warnings and 0 errors. CSS generation was skipped; no styles changed
- [X] Run 36 validation/service checks on disposable SQLite databases. Valid programme/year combinations, name trimming/length/Unicode, field errors, missing accounts, generated IDs and the existing email lookup pass
- [X] Reject duplicate profiles in one request and simultaneous requests without replacing existing data or leaving a failed insert tracked. Account/Student commit and rollback pass under the caller's transaction. Unexpected save failures, including an unrelated unique constraint, reach the caller. Rollback leaves neither record. SQLite integrity passes

These checks exercise the backend service. Registration/sign-in and MVC forms are not implemented by S03T03.

<details>
<summary>Storage contribution and checks</summary>

Build of `4e5db12` passed with no warnings or errors using `dotnet build Subapp-1/RoomBooking.csproj --no-restore -p:TailwindCli=`. CSS regeneration was skipped.

@Tammzz completed the manual database checks and reported success: a fresh database contains both migrations and the expected tables; upgrading a database containing a room and booking preserves their values and leaves the new organiser link null. Foreign-key and integrity checks pass. A second migration run reports no pending changes. These checks used separate test files, leaving the developer database untouched.

Separate account-link constraint tests were not run. Check the remaining account/profile behaviour through the completed features. The course-required backend unit tests remain in the Phase 02 plan.

- [X] Build the received storage foundation
- [X] Create a fresh database with both migrations and the expected tables. Foreign-key and integrity checks pass, as reported by @Tammzz
- [X] Upgrade an old-schema database containing a room and booking. Preserve their values, add a null organiser link and rerun migrations without further changes, as reported by @Tammzz
- [ ] Check profile loading, saving, validation, own-profile access and profile deletion with shared history preserved. Authentication and seeding checks belong to spec 03
- [ ] Each contributor independently reviews, tests and debugs their own work. Tara's foundation review remains separate from Bhavan/Tammzz's follow-up checks

</details>

## References

Use ASVS 5.0.0 V6 Authentication, V7 Session Management and V8 Authorisation to select and verify the relevant controls. V10 OAuth/OIDC becomes applicable if external identity integration is added. This plan does not claim an ASVS verification level.

- Professor's [Identity setup](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-Authentication-Authorisation-1/MyShop) and [MVC account journey](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-Authentication-Authorisation-2/MyShop).
- Microsoft: [Identity configuration](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0) and [MVC antiforgery protection](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0).
- Microsoft: [Identity database setup](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/customize-identity-model?view=aspnetcore-10.0).
- Microsoft: [Identity account lookup](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.identity.usermanager-1.findbyidasync?view=aspnetcore-10.0) and [EF transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions).
- [OWASP ASVS 5.0.0](https://asvs.owasp.org/) and [authorisation guidance](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html).
