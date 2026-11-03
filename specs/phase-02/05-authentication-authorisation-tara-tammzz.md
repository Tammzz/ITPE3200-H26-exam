# Task 05 — Authentication and authorisation

Owner: @Tara — account foundation. @Tammzz — MVC views and controller integration. Feature owners enforce permissions in their backend operations.

Status: Planned

Branches: Implementation branches not created. Follow the [branch naming convention](../../docs/README.md#naming-new-branches) and record them here.

Integration: Not merged to `main`.

Outstanding: Remaining choices, operation contracts, design approval, implementation and checks. See [Open decisions](#open-decisions) and [Checks](#checks).

## Goal and boundary

Add Identity accounts, cookies and booking permissions to [Phase 02](../../docs/planning/phase-02.md), following the professor's MVC pattern. Razor forms/controllers call Identity account operations. This task implements MVC only.

The [group review](../../docs/reviews/authentication-review.md) holds team feedback, demo profiles and the booking-ownership worksheet.

The allocation gives Tara's account foundation and Tammzz's auth MVC work separate rows under this spec. Registration depends on Tara's Student model/account link, which needs its own spec. General feature MVC, joining, chat and attendance keep their separate tasks.

## Agreed behaviour

- Use Identity accounts and first-party cookies. External sign-in, university SSO and OAuth/OIDC are outside this MVP.
- Use standard `IdentityUser` for credentials and email. Student has its own `StudentId`, a required unique `UserId` link, name, programme and optional graduation year. Domain relationships use Student IDs. Email belongs to Identity only, is read-only in the MVP profile and has no university-domain restriction.
- One registration form collects name, email, password, programme and graduation year. The first four are required; graduation year is optional. Programme options are Bachelor in IT (BIT), MSc in Nursing (MSN) and BSc in Astrobiology; years are 2027–2029. Allow a blank year and validate supplied values against the agreed options. Treat BIT and Bachelor in IT as the same programme. Successful account/Student creation signs the student in. Failed creation must not leave an incomplete account/profile pair.
- No email delivery, confirmation or email-based recovery. Omit verification and Forgot password journeys.
- Guests may search and filter rooms, open room details and see availability. Availability must not disclose the organiser, activity title/description or participants.
- Creating or managing bookings requires sign-in and the relevant resource permission.
- Activity discovery, public-booking listings and limited previews require sign-in. A public booking is discoverable by signed-in students. Private bookings are excluded from discovery and require the relevant access permission.
- Membership/booking permissions govern invitations, participant details, chat and attendance.
- My bookings and own profile are scoped to the signed-in student. There is no public student-profile area or admin role.
- Create the account and Student in one transaction in the existing SQLite database, through an Identity-enabled DbContext and migrations. Commit before sign-in. Assign the nine student seed bookings after the Figma screens are settled, before implementing ownership. Preserve unresolved records and keep the three campus blocks distinct. The review's [booking inventory](../../docs/reviews/authentication-review.md#sample-bookings-to-assign) is the assignment worksheet.

### Security and journey baseline

Identity hashes/verifies passwords. Accept 15–128 characters, including spaces/Unicode, with no required character combinations or periodic expiry. Reject common passwords and allow paste/autofill. Password changes require the current and new password, with their own MVC form and result states.

Five failed logins trigger a five-minute account lockout. Each IP separately gets three login POSTs and three registration POSTs per minute, including successful and invalid submissions. Reject excess requests with HTTP 429/retry feedback and no queue. Shared IPs share these limits. Keep sign-in failures generic and field-validation errors specific.

Enforce an eight-hour limit from sign-in on the server, with no inactivity timeout or Remember me. Cookies are HTTPS-only, HttpOnly and SameSite=Lax. Logout, password changes and deletion invalidate all sessions. Check Identity's security stamp on protected requests. An expiry dialog remains optional.

Login and automatic sign-in after registration open Dashboard, unless continuing a booking. Logout and invalid/external return destinations open Book a room. For an unavailable slot, return to room selection with an explanation and usable input retained. A missing Student link refuses access, signs out and logs the fault. Hidden private records return 404. Forbidden actions on visible records return access denied.

Public-booking previews show activity title, room, time, course/programme and remaining places. Course/programme describes the activity, independently of the organiser's studies. Pending invitations grant only the preview needed to respond. Saved acceptance grants member access. Leaving or losing membership removes chat access. Retained members can read ended conversations without writing.

Before account deletion, require check-out from attended sessions and resolution of future/ongoing organised bookings through the normal booking rules. Delete the Identity account and personal Student profile, invalidate all sessions and keep shared booking/chat/attendance history labelled “Deleted user”. Do not cascade deletion through shared history. Agree the retained database links, future memberships and pending-invitation effects before implementation.

### Continue after sign-in or registration

A guest can choose a room, date and time, then select Book this room. Require sign-in or registration before opening the booking form. Preserve that selection through both paths and return to the form after success. Authentication never submits or reserves a booking.

Allow only validated local return destinations. Revalidate the selected room and times on return, and check availability again at booking confirmation. Define the recovery state for a stale or invalid selection before implementation. Do not carry passwords or posted Student identities in return addresses.

### MVP identity limitation

Registration verifies neither email ownership nor university-student status. Accounts support app identity and permissions, not verified campus eligibility. Record this limitation and the absence of email-based recovery in the product brief and assessed report.

## Ownership and integration

| Owner | Boundary |
| --- | --- |
| @Tara | Identity storage/configuration, account operations and Student-link integration. Coordinate migrations with the Student task and agree results with @Tammzz. |
| @Tammzz | Auth design, registration/sign-in/out/password-change forms and controllers, input models, routes, feedback and safe returns. Connect identity and permission results to feature controllers. |
| Feature backend owners | Enforce membership, organiser, authorship and lifecycle rules in their services. Repositories provide the required data access. Reuse this spec's access boundaries rather than inventing separate account identities. |

Agree operation inputs/results and startup order before editing `Program.cs`. Authentication comes before authorisation. Keep the existing error handling, static assets and migrations. Auth cookies do not require the demo's session middleware.

Resolve Student from the signed-in account, replacing `DemoStudent` and name-based ownership. Posted IDs, names and hidden controls cannot grant access. Organiser permission belongs to a booking, not a global account role.

Use typed input models, server validation and antiforgery checks on state-changing requests, including account POSTs. Public room responses expose only guest-visible fields.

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

## Steps and evidence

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

## References

- Professor's [Identity setup](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-Authentication-Authorisation-1/MyShop) and [MVC account journey](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-Authentication-Authorisation-2/MyShop).
- Microsoft: [Identity configuration](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0) and [MVC antiforgery protection](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0).
- [OWASP ASVS 5.0.0](https://asvs.owasp.org/) and [authorisation guidance](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html).
