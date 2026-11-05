# Spec 05: Authentication and authorisation

Owner: @Tammzz — account operations, session controls and MVC forms/controllers. Feature owners enforce permissions in their backend operations.

Status: Planned

Branches: Planned: `feature/account-backend` and `feature/auth-mvc`. Neither branch has been created.

Integration: Not merged to `main`.

## Scope

Add student accounts and sign-in to the [Phase 02 MVC app](../../docs/planning/phase-02.md), using the professor's Identity pattern. This spec covers account operations, sessions and auth forms/controllers.

The [group review](../../docs/reviews/authentication-review.md) holds demo profiles and decision context. The [Student review](../../docs/reviews/student-profile-review.md#sample-booking-owners) holds the planned booking-owner mapping.

Use the [Student storage and profile operations in spec 06](06-student-profile-backend-tara.md) and domain links in spec 04. The [phase overview](README.md) shows dependencies.

## Requirements and contracts

### Accounts and registration

**Identity** is ASP.NET Core's built-in account system. Its `IdentityUser` record stores email, password hashes and account security information. Use cookie sign-in. External sign-in, SSO and OAuth/OIDC are outside the MVP.

**Student** is a separate normal C# class (**POCO**), not a subclass of IdentityUser. It holds profile data. Its required, unique `UserId` links to `IdentityUser.Id`; bookings use `StudentId`. Email stays in Identity and is read-only in profiles.

The storage foundation in spec 06 already uses `IdentityDbContext<IdentityUser>` and keeps Rooms, Bookings, Students and Identity tables in the same SQLite database. Build on its migrations. Keep `base.OnModelCreating(modelBuilder)` before the Student relationship rules.

One registration form collects:

| Field                 | Rule                                                                                                                        |
| --------------------- | --------------------------------------------------------------------------------------------------------------------------- |
| Name, email, password | Required. Accept any valid email format, without a university-domain restriction. Password rules are below.                 |
| Programme             | Required: Bachelor in IT (BIT), MSc in Nursing (MSN) or BSc in Astrobiology. BIT and Bachelor in IT are the same programme. |
| Graduation year       | Optional: blank, 2027, 2028 or 2029. Reject other supplied values.                                                          |

Create the Identity account and Student profile in one database transaction. Sign in only after both are saved. If either fails, roll back both.

For an email already in use, show “This email is already registered. Sign in or use another email.” beside Email, with a Sign in link. Retain the other form entries and clear the password. [D01](../../docs/reviews/authentication-review.md#d01) accepts the account-existence disclosure as an MVP limitation. This does not change generic sign-in failure messages.

Use the [profile-operation contract](06-student-profile-backend-tara.md#profile-operations) and [name rules](06-student-profile-backend-tara.md#name) for registration's Student fields.

No email delivery, verification or recovery. Omit verification and Forgot password screens. Apply the [nine-booking owner mapping](../../docs/reviews/student-profile-review.md#sample-booking-owners) before ownership implementation. Preserve unmatched records and keep the three campus blocks distinct.

### Passwords and sessions

| Control                  | Rule                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| ------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Passwords                | Identity handles hashing and verification. Accept 15–128 characters, including spaces and Unicode. Do not require particular character combinations or scheduled password changes. Reject entries in a local copy of [SecLists&#39; common-password list](https://github.com/danielmiessler/SecLists/blob/master/Passwords/Common-Credentials/10k-most-common.txt) during registration and password changes. Allow paste and autofill. |
| Password changes         | Require current and new passwords, with an MVC form and failure/success states.                                                                                                                                                                                                                                                                                                                                                        |
| Account lockout          | Five failed logins trigger a five-minute lockout. Keep sign-in failures generic. Field-format errors can be specific.                                                                                                                                                                                                                                                                                                                  |
| Submission limits        | Per IP: three login POSTs and three registration POSTs per minute, counted separately, including successful and invalid submissions. Reject excess requests with HTTP 429/retry feedback, without queuing. Shared IPs share the limits.                                                                                                                                                                                                |
| Session expiry           | Enforce an eight-hour maximum from sign-in on the server. No inactivity timeout or Remember me. An expiry dialog is optional.                                                                                                                                                                                                                                                                                                          |
| Cookies                  | HTTPS-only, HttpOnly and SameSite=Lax.                                                                                                                                                                                                                                                                                                                                                                                                 |
| Signing out all sessions | Logout, password changes and account deletion sign the user out on every device. Check Identity's security stamp on protected requests to reject old sign-ins.                                                                                                                                                                                                                                                                         |

The password list is checked offline and blocks only listed passwords. Keep its source URL and version beside the local copy. Check passwords exactly as entered. Do not trim spaces or change characters.

### Destinations and booking continuation

| Situation                                     | Outcome                                                                                                                                         |
| --------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- |
| Ordinary login or registration                | Sign in and open Dashboard.                                                                                                                     |
| Mobile/tablet guest opens View room           | Keep the basic-app room details and availability layout. The bottom action is Sign in to book room; signed-in students see Continue to booking. |
| Desktop guest selects a room                  | Keep the basic-app timeline and bottom selection bar. Its action is Sign in to book room; signed-in students see Continue to booking.           |
| Guest selects Sign in to book room            | Open sign-in, with registration available. Return to the booking form with room/date/time retained. Authentication never reserves a booking.    |
| Logout or invalid/external return destination | Open Book a room. Accept only validated local return destinations.                                                                              |
| Unavailable slot                              | Return to room selection, explain the conflict and retain usable selections.                                                                    |
| Account has no valid Student profile          | Block protected actions, sign out and log the broken account/profile link.                                                                      |
| Hidden private record                         | Return 404 without disclosing it.                                                                                                               |
| Forbidden action on a visible record          | Return access denied.                                                                                                                           |

After sign-in, check that the selected room and times are still valid. Check availability again when the student confirms the booking. Follow the recovery screens when selections are no longer usable. Never include passwords or a submitted Student ID in the return URL.

### Access and deletion

[Spec 07](07-activity-discovery-joining-invitations-bhavan-tammzz.md) owns discovery, joining and invitation operations/views. This spec supplies identity, sessions and shared access handling.

- Guests can search/filter rooms, open details and see availability, without activity titles/descriptions, organisers or participants.
- Activity discovery and public-booking previews require sign-in. Show title, room, time, activity course/programme and remaining places. The activity label is independent of the organiser's studies. Exclude private bookings from discovery and require permission to access them.
- Use the nine courses and fictional codes in [D04 · Course options](../../docs/reviews/activity-search-review.md#d04) for activity labels and filtering. Apply the six replacement seed titles in [D05 · Sample booking titles](../../docs/reviews/sample-booking-titles-review.md#d05) during S04T03.
- Creating, managing or joining a booking requires sign-in. Check whether the student may perform that action on that booking. Membership rules control access to invitations, participant details, chat and attendance.
- An invited student can preview enough of the booking to accept or decline. Full member access starts only after acceptance is saved. Leaving or being removed from a booking removes chat access. Members can read an ended booking's chat but cannot add messages.
- Apply the [invitation/joining contract](../../docs/reviews/invitations-joining-review.md) for seats, overlaps, expiry and repeated requests. An invitation grants only a preview until acceptance, not full member access or attendance.
- My bookings and My profile show only the signed-in student's records. No public student profiles or admin role.
- Delete the account/profile using [spec 06's deletion contract](06-student-profile-backend-tara.md#account-deletion), including its attendance/organiser checks and retained history. Spec 05 invalidates all sessions and handles the MVC outcome.

### MVP identity limitation

The app does not check whether someone owns their email address or is a university student. It also has no email-based password recovery. State these MVP limits in the product brief and assessed report.

### Ownership and integration

| Owner                  | Boundary                                                                                                                                                                                              |
| ---------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| @Tammzz                | Build registration, sign-in/out, password-change operations, demo account seeding and session controls, plus MVC forms/controllers, input models, routes, feedback and return destinations.           |
| Spec 06 contributors   | Provide Student storage and profile persistence. Registration uses that persistence in the account/profile transaction.                                                                               |
| Feature backend owners | Services check membership, organiser rights, message authorship and which actions are allowed at each booking stage. Repositories read and save data. Use the account and Student links defined here. |

The storage foundation includes initial Identity service/middleware registration. @Tammzz completes account services, cookie settings and security controls. Follow the startup order in the [spec overview](README.md). Keep existing logging/error handling. The request order is HTTPS redirection, routing, authentication, authorisation, then mapped endpoints/static assets. Auth cookies do not require session middleware.

Find Student through the signed-in account, replacing `DemoStudent` and ownership checks based on names. Do not trust a Student ID or name submitted by the browser as proof of identity, including hidden fields. Organiser permissions apply to the specific booking.

Use typed input models, server validation and antiforgery checks on state-changing requests, including account POSTs. Public room responses expose only guest-visible fields.

## Work

- [X] <a id="s05t01"></a> **S05T01** — Define authentication behaviour and security rules
- [ ] <a id="s05t02"></a> **S05T02** — Implement registration, sign-in and password-change operations (depends on [S06T02](06-student-profile-backend-tara.md#s06t02))
- [ ] <a id="s05t03"></a> **S05T03** — Implement session management and account security (depends on [S05T01](#s05t01), [S06T01](06-student-profile-backend-tara.md#s06t01))
- [ ] <a id="s05t04"></a> **S05T04** — Seed demo accounts and Student profiles (depends on [S05T02](#s05t02))
- [ ] <a id="s05t05"></a> **S05T05** — Build the authentication forms and controllers (depends on [S01T02](01-full-project-figma-tammzz.md#s01t02), [S01T04](01-full-project-figma-tammzz.md#s01t04))
- [ ] <a id="s05t06"></a> **S05T06** — Connect identity and permissions to feature controllers (depends on [S05T02](#s05t02), [S05T03](#s05t03))
- [ ] <a id="s05t07"></a> **S05T07** — Verify authentication and prepare the implementation handoff (depends on [S05T02](#s05t02), [S05T03](#s05t03), [S05T04](#s05t04), [S05T05](#s05t05))

## Checks

Use a separate test database after implementation. Runtime auth checks are pending.

Planning checks passed: links, allocation/spec references, intro fields and shared-doc privacy. Runtime checks and independent implementation review remain pending.

- [ ] Registration creates a consistent account/Student pair and signs in without sending email. Failure leaves no incomplete pair
- [ ] An email already in use shows the D01 field message and Sign in link, retains other entries and clears the password without creating an account or Student
- [ ] Registration accepts a blank graduation year, requires the other four fields and rejects supplied programme/year values outside the listed options
- [ ] Valid/invalid login, sign-out, expiry and abuse controls work. Password changes reject a wrong current password and invalidate old sessions after success
- [ ] Each IP gets separate limits of three login and three registration POSTs per minute. Excess submissions receive 429/retry feedback and save nothing. Verify the limits separately from account lockout, including requests from two browsers sharing an IP
- [ ] Guests can browse rooms and availability without receiving activity or student details. Direct requests to protected areas also require sign-in
- [ ] Sign-in and registration preserve an interrupted room/date/time selection. Neither saves a booking. Invalid/external return addresses and stale selections have safe outcomes
- [ ] Booking confirmation rechecks availability after authentication, including a slot taken while the student was signing in
- [ ] With two accounts, reject unauthorised booking/profile reads and writes through guessed IDs, changed identities or reused drafts. Check private discovery, non-member chat and organiser-only actions as integrated
- [ ] Missing or invalid antiforgery tokens reject state-changing MVC requests. Passwords, cookies and other authentication secrets are absent from application logs and return URLs
- [ ] Migration and ownership mapping preserve existing data. Account changes and deletion invalidate access as described above
- [ ] Deletion is blocked while the student is checked in or organises a future or ongoing booking. It removes the account/profile and keeps shared booking/chat/attendance history under “Deleted user” with cleared Student links. Future memberships and pending invitations disappear from active lists and reserved places are freed
- [ ] Registration and password changes reject listed common passwords using the local file, without a network request. Other password rules still apply
- [ ] Screens match the wireframes at 390, 768 and 1440px. Check labels, keyboard/focus, screen-reader feedback, contrast and 200% zoom. Retain non-sensitive input on errors without redisplaying passwords
- [ ] Independent review, testing and debugging by the owners

## References

Use ASVS 5.0.0 V6 Authentication, V7 Session Management and V8 Authorisation to select and verify the relevant controls. V10 OAuth/OIDC becomes applicable if external identity integration is added. This plan does not claim an ASVS verification level.

- Professor's [Identity setup](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-Authentication-Authorisation-1/MyShop) and [MVC account journey](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-Authentication-Authorisation-2/MyShop).
- Microsoft: [Identity configuration](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0) and [MVC antiforgery protection](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0).
- Microsoft: [Identity database setup](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/customize-identity-model?view=aspnetcore-10.0).
- [OWASP ASVS 5.0.0](https://asvs.owasp.org/) and [authorisation guidance](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html).
