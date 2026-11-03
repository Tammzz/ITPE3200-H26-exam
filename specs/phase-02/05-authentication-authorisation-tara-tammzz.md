# Task 05 — Authentication and authorisation

Owner: @Tara — account foundation. @Tammzz — MVC views and controller integration. Feature owners enforce permissions in their backend operations.

Status: Planned

Branches: Implementation branches not created. Follow the [branch naming convention](../../docs/README.md#naming-new-branches) and record them here.

Integration: Not merged to `main`.

Outstanding: Remaining choices, operation contracts, design approval, implementation and checks. See [Open decisions](#open-decisions) and [Checks](#checks).

## Scope

Add Identity accounts, cookies and booking permissions to [Phase 02](../../docs/planning/phase-02.md), following the professor's MVC pattern. Razor forms/controllers call Identity account operations. This task implements MVC only.

The [group review](../../docs/reviews/authentication-review.md) holds team feedback, demo profiles and the booking-ownership worksheet.

Registration depends on Tara's Student model/account-link task, which still needs a spec. General feature MVC, joining, chat and attendance are separate tasks.

## Requirements and contracts

### Accounts and registration

Use standard `IdentityUser` for credentials/email and first-party cookies. External sign-in, SSO and OAuth/OIDC are outside the MVP.

Student has its own `StudentId`, a required unique `UserId`, name, programme and optional graduation year. Domain relationships use Student IDs. Store email only in Identity and show it read-only in the profile.

One registration form collects:

| Field | Rule |
| --- | --- |
| Name, email, password | Required. Accept any valid email format, without a university-domain restriction. Password rules are below. |
| Programme | Required: Bachelor in IT (BIT), MSc in Nursing (MSN) or BSc in Astrobiology. BIT and Bachelor in IT are the same programme. |
| Graduation year | Optional: blank, 2027, 2028 or 2029. Reject other supplied values. |

Create Identity and Student together in one transaction in the existing SQLite database, using an Identity-enabled DbContext and migrations. Commit both before signing in. Failure must leave neither record.

No email delivery, verification or recovery. Omit verification and Forgot password screens. Assign the nine student seed bookings after Figma, before ownership implementation, using the [worksheet](../../docs/reviews/authentication-review.md#sample-bookings-to-assign). Preserve unresolved records and keep the three campus blocks distinct.

### Passwords and sessions

| Control | Agreed rule |
| --- | --- |
| Passwords | Identity hashes/verifies them. Accept 15–128 characters, spaces and Unicode. No required character combinations or periodic expiry. Reject common passwords and allow paste/autofill. |
| Password changes | Require current and new passwords, with an MVC form and failure/success states. |
| Account lockout | Five failed logins trigger a five-minute lockout. Keep sign-in failures generic. Field-format errors can be specific. |
| Submission limits | Per IP: three login POSTs and three registration POSTs per minute, counted separately, including successful and invalid submissions. Reject excess requests with HTTP 429/retry feedback, without queuing. Shared IPs share the limits. |
| Session expiry | Enforce an eight-hour maximum from sign-in on the server. No inactivity timeout or Remember me. An expiry dialog is optional. |
| Cookies | HTTPS-only, HttpOnly and SameSite=Lax. |
| Revocation | Logout, password changes and deletion invalidate all sessions. Check Identity's security stamp on protected requests. |

### Destinations and booking continuation

| Situation | Outcome |
| --- | --- |
| Ordinary login or registration | Sign in and open Dashboard. |
| Guest selects Book this room | Require login/registration, then return to the booking form with room/date/time retained. Authentication never reserves a booking. |
| Logout or invalid/external return destination | Open Book a room. Accept only validated local return destinations. |
| Unavailable slot | Return to room selection, explain the conflict and retain usable selections. |
| Missing Student link | Refuse protected access, sign out and log the integration fault. |
| Hidden private record | Return 404 without disclosing it. |
| Forbidden action on a visible record | Return access denied. |

Revalidate room/time selections after auth and availability again at booking confirmation. Agree recovery for stale/invalid selections before implementation. Return addresses must contain no passwords or posted Student identities.

### Access and deletion

- Guests can search/filter rooms, open details and see availability, without activity titles/descriptions, organisers or participants.
- Activity discovery and public-booking previews require sign-in. Show title, room, time, activity course/programme and remaining places. The activity label is independent of the organiser's studies. Exclude private bookings from discovery and require permission to access them.
- Booking creation/management and participation require sign-in and the relevant resource permission. Membership rules govern invitations, participant details, chat and attendance.
- Pending invitations grant only the preview needed to respond. Saved acceptance grants member access. Leaving or losing membership removes chat access. Retained members can read ended conversations but cannot write.
- Scope My bookings and profiles to the signed-in student. No public student profiles or admin role.
- Before deletion, require check-out and resolution of future/ongoing organised bookings through normal booking rules. Delete Identity and the personal Student profile, invalidate sessions and retain shared booking/chat/attendance history as “Deleted user”. Never cascade deletion through shared history. Retained links and future membership/invitation effects remain to agree.

### MVP identity limitation

Accounts identify users within the app but verify neither email ownership nor university-student status. Record this and the absence of email-based recovery in the product brief and assessed report.

### Ownership and integration

| Owner | Boundary |
| --- | --- |
| @Tara | Identity storage/configuration, account operations and Student-link integration. Coordinate migrations with the Student task and agree results with @Tammzz. |
| @Tammzz | Auth design, registration/sign-in/out/password-change forms and controllers, input models, routes, feedback and safe returns. Connect identity and permission results to feature controllers. |
| Feature backend owners | Enforce membership, organiser, authorship and lifecycle rules in their services. Repositories provide the required data access. Reuse this spec's access boundaries rather than inventing separate account identities. |

Agree operation inputs/results and startup order before editing `Program.cs`. Authentication comes before authorisation. Keep the existing error handling, static assets and migrations. Auth cookies do not require the demo's session middleware.

Resolve Student from the signed-in account, replacing `DemoStudent` and name-based ownership. Posted IDs, names and hidden controls cannot grant access. Organiser permission belongs to a booking, not a global account role.

Use typed input models, server validation and antiforgery checks on state-changing requests, including account POSTs. Public room responses expose only guest-visible fields.

## Work

- [x] Agree Identity with cookies, no real email delivery, guest room browsing and signed-in activity discovery.
- [x] Agree the interrupted booking journey and document the MVP identity limitation.
- [x] Separate auth MVC work from general MVC work in the phase allocation.
- [x] Record the technical baseline and prepare review V2 with the five demo profiles, team feedback and remaining questions.
- [x] Record team feedback on optional graduation year, option lists, registration destinations, request limits, activity labels and deletion behaviour. Add the seed-booking inventory and keep remaining contracts explicit.
- [ ] Choose the password list and settle account-operation/deletion contracts with their owners.
- [ ] Approve the access journey in [design spec 01](01-full-project-figma-tammzz.md). Reconcile registration success and guest navigation before adoption.
- [ ] Create dedicated implementation branches and record them here and in the branch inventory.
- [ ] Implement and verify @Tara's account foundation through migrations.
- [ ] Implement @Tammzz's approved auth views/controllers, including password changes and signed-in identity integration.
- [ ] Connect feature permissions as their backend operations become available. Record anything still pending.
- [ ] Complete the checks below, document the limitation in the assessed report and record independent owner review.

## Checks

Run on a disposable database after implementation. No runtime auth checks have been run.

Planning checks passed: links, allocation/spec references, intro fields and shared-doc privacy. Review V2 is ready for team feedback. Runtime checks, design adoption and independent review remain pending.

- [ ] Registration creates a consistent account/Student pair and signs in without sending email. Failure leaves no incomplete pair.
- [ ] Registration accepts a blank graduation year, requires the other four fields and rejects supplied programme/year values outside the agreed lists.
- [ ] Valid/invalid login, sign-out, expiry and abuse controls work. Password changes reject a wrong current password and invalidate old sessions after success.
- [ ] Each IP gets separate limits of three login and three registration POSTs per minute. Excess submissions receive 429/retry feedback and save nothing. Verify the limits separately from account lockout, including requests from two browsers sharing an IP.
- [ ] Guests can browse rooms and availability without receiving activity or student details. Direct requests to protected areas also require sign-in.
- [ ] Sign-in and registration preserve an interrupted room/date/time selection. Neither saves a booking. Invalid/external return addresses and stale selections have safe outcomes.
- [ ] Booking confirmation rechecks availability after authentication, including a slot taken while the student was signing in.
- [ ] With two accounts, reject unauthorised booking/profile reads and writes through guessed IDs, changed identities or reused drafts. Check private discovery, non-member chat and organiser-only actions as integrated.
- [ ] Missing or invalid antiforgery tokens reject state-changing MVC requests. Passwords, cookies and other authentication secrets are absent from application logs and return URLs.
- [ ] Migration and ownership mapping preserve existing data. Account changes and deletion invalidate access according to the agreed policy.
- [ ] Deletion requires check-out and resolution of future/ongoing organised bookings, removes the account/profile and retains shared booking/chat/attendance history under “Deleted user” without broken links. Verify the agreed future membership/invitation effects.
- [ ] Approved screens match at 390, 768 and 1440px. Check labels, keyboard/focus, screen-reader feedback, contrast and 200% zoom. Retain non-sensitive input on errors without redisplaying passwords.
- [ ] Independent review, testing and debugging by the owners. AI must not mark this complete.

## Open decisions

Resolve each item with the affected owner before implementing it:

| Contract | Still to agree |
| --- | --- |
| Registration and existing data | Operation inputs/results, duplicate-email feedback and explicit ownership of the nine student seed bookings after Figma. Preserve unresolved ownership until mapped. |
| Security | Choose the common-password blocklist source. Implement and verify the agreed security policies in the steps/checks below. |
| Journey design | Form/password-change/error states and final prototype approval. Destinations are settled. Landing page and expiry dialog remain optional. |
| Feature contracts | Invitation transitions, capacity/conflicts and activity course/programme inputs/filters. Meaning, preview fields and chat access are settled above. |
| Account deletion | Retained foreign keys and future membership/invitation effects, agreed with the Student and feature owners. Follow the settled deletion policy above. |

Use ASVS 5.0.0 V6 Authentication, V7 Session Management and V8 Authorisation to select and verify the relevant controls. V10 OAuth/OIDC becomes applicable if external identity integration is added. This plan does not claim an ASVS verification level.

## References

- Professor's [Identity setup](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-Authentication-Authorisation-1/MyShop) and [MVC account journey](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-Authentication-Authorisation-2/MyShop).
- Microsoft: [Identity configuration](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0) and [MVC antiforgery protection](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0).
- [OWASP ASVS 5.0.0](https://asvs.owasp.org/) and [authorisation guidance](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html).
