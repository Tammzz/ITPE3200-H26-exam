# Product

Product scope. The current phase plan records delivery requirements and task ownership.

## Purpose and users

A responsive website for students to book group rooms, join open activities and coordinate through chat. Accounts are student-only. Rooms remain campus data, without a management interface.

Use a fictional university and demo accounts. Support mobile, tablet and desktop browsers, with a header/hamburger menu on compact layouts.

## Delivery structure

[Phase 01 — Subapp 1 · basic app](../planning/phase-01.md) was the early MVC progress delivery for TA feedback. [Phase 02 — Subapp 1 · full app](../planning/phase-02.md) completes the final MVC app. [Phase 03 — Subapp 2 · full app](../planning/phase-03.md) delivers the same product through React and a separate .NET API.

Both final apps share features, behaviour and design. Older records call the basic app V1 and the full MVC app V2.

## Agreed full-app direction

The main routes are **Book a room** and **Join a room**:

1. Find a room by date and time, including a Now option.
2. Reserve immediately with activity details, public/private visibility and invitations. Confirmation checks availability and booking limits; invitees can respond later without delaying the reservation.
3. Join an available seat in a public booking after viewing its summary; filter by the activity's course/programme and location. The activity label is independent of the organiser's studies. Waitlists are deferred.
4. At least two members must check in within 15 minutes of the scheduled start to retain the room. The organiser need not be one of them; otherwise the room is released.
5. After the booking, authorised chat is read-only. Students manage their own profiles. Account/profile deletion requires check-out and resolution of bookings they organise, while shared booking/chat/attendance history remains labelled “Deleted user”. Contact sharing, statistics and Book again are deferred.

These are planned features. Current implementation is recorded below.

## Access and MVP identity limitation

Guests can search/filter rooms, open details and see availability without activity or student details. Sign-in is required to discover public bookings. Private bookings stay out of discovery. Booking creation, management, chat, invitations and attendance require the relevant permissions.

Book this room preserves room/date/time through sign-in or registration and returns to the form. Reserve only at confirmation, after rechecking availability.

Phase 02 will use Identity and cookies, with automatic sign-in after registration. There is no email delivery, confirmation or email-based recovery. Registration verifies neither email ownership nor student eligibility. Include this limitation in the assessed report. The [auth spec](../../specs/phase-02/05-authentication-authorisation-tara-tammzz.md) records the planned implementation.

Identity owns email/credentials. Student has a required unique UserId link. Accept any valid email format and keep email read-only in the profile. Login/registration opens Dashboard unless continuing a booking. Logout opens Book a room. The [group review](../reviews/authentication-review.md) holds demo data and open choices. A landing page and expiry dialog remain proposals.

## Current phase: Subapp 1 · full app

Phase 02 includes design, development and verification. Approve each journey before building its views.

`main` has migrations, a booking service, basic screens and the demo student. Message/participant models remain on a draft branch. See the [phase plan](../planning/phase-02.md) for remaining work.

The scope adds student registration/sign-in, own profiles and deletion, public/private bookings, invitations, joining/leaving, chat and attendance. Early check-in requires availability. Only the organiser may manually end a session. A check-out that leaves one attendee ends it automatically. At ending, checked-in members without a check-out time receive the effective session end as their check-out time. The initial check-in-window edge cases, retained deletion links and future membership/invitation effects still need agreement.

## Early delivery: Subapp 1 · basic app

- ASP.NET Core 10 MVC with server-rendered Razor views.
- 2 entities: Room and Booking. Equipment is simple Room data.
- Room browsing and booking CRUD across the agreed six page families: room exploration, room details, booking form, confirmation, booking list and booking details, with their required edit, delete, empty, validation and success states.
- No authentication or User entity. The demo student is presentation data only.
- Accounts, joining, invitations, attendance and chat were outside Phase 01. Their agreed full-app scope belongs to Phases 02 and 03. Notifications and management features remain deferred or excluded as listed above.

- [x] Built, checked and accepted by the team. The plan, the owners and the quality gate are in the [Phase 01 plan](../planning/phase-01.md).

This product brief does not replace the assessed requirements analysis.

## Full-app boundaries

Legacy Figma screens remain proposals until approved. The basic app's two-entity limit does not constrain the full apps. Phase 03 implementation has not started. The [checklist](../planning/FULL_PROJECT_CHECKLIST.md) tracks follow-ups and deferred ideas.

## References

- [Design decisions](../design/DESIGN.md) and [Figma references](../design/DESIGN_REFERENCES.md).
- [Current shared phase](../planning/phase-02.md); each member maintains their ignored personal copy.
- [Foundation spec](../../specs/phase-01/01-mvc-foundation-tammzz.md) and subsequent task specs.
