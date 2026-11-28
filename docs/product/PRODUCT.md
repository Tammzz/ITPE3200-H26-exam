# Product

## Purpose and users

A responsive website for students to book group rooms, join open activities and coordinate through chat. Accounts are student-only. Rooms remain campus data, without a management interface.

Use a fictional university and demo accounts. Support mobile, tablet and desktop browsers, with a header/hamburger menu on compact layouts.

## Delivery structure

[Phase 01 — Subapp 1 · basic app](../planning/phase-01.md) was the early MVC progress delivery for TA feedback. [Phase 02 — Subapp 1 · full app](../planning/phase-02.md) completes the final MVC app. [Phase 03 — Subapp 2 · full app](../planning/phase-03.md) delivers the same product through React and a separate .NET API.

Both final apps share features, behaviour and design. Older records call the basic app V1 and the full MVC app V2.

## Agreed full-app direction

The main routes are **Book a room** and **Join a room**:

1. Find a room by date and time, including a Now option.
2. Reserve immediately with activity details, public/private visibility and invitations. Confirmation checks availability and submitted details. Invitees can respond later without delaying the reservation.
3. Join an available seat in a public booking after viewing its summary. Search uses Book a room's date/time and room filters, plus activity programme/course. Use the existing three programmes and [D04 course list](../reviews/activity-search-review.md#d04). The activity label is independent of the organiser's studies. Waitlists are deferred.
4. Two different members must be checked in together by 15 minutes after scheduled start to retain the room. The organiser need not be one of them. Release the room if this requirement is missed.
5. After the booking, authorised chat is read-only. Students manage their own profiles. Account/profile deletion is blocked while the student is checked in or organises a future or ongoing booking. Shared booking/chat/attendance history remains labelled “Deleted user”. Contact sharing, statistics and Book again are deferred.

These features are planned. Legacy Figma screens remain proposals until approved. The [checklist](../planning/FULL_PROJECT_CHECKLIST.md) tracks deferred ideas.

Invitations reserve seats; acceptance keeps the seat and grants member access. Decline or expiry frees it. All Joined members can see pending invitees' names and invitation status in a separate Members section. Joining uses free seats first come, first served. The [participation contract](../../specs/phase-02/05-participation-attendance.md#participant-operations) defines expiry, conflicts and repeated requests. [D06](../reviews/attendance-review.md#d06) defines check-out, freed seats, former-member re-entry and automatic organiser handover. Checked-out members retain booking details and read-only chat. A check-out leaving fewer than two attendees ends the booking immediately, including during the first 15 minutes.

Only the organiser can use Cancel booking, and only before it starts. Cancellation deletes the booking, chat, participants and attendance records for everyone and frees the slot ([D09](../reviews/booking-deletion-review.md#d09)). A booking that ended before its start, after an early check-in, can still be cancelled. Ending a started booking keeps its history.

## Access and MVP identity limitation

Guests can search/filter rooms, open details and see availability without activity or student details. Sign-in is required to discover public bookings. Private bookings stay out of discovery. Booking creation, management, chat, invitations and attendance require the relevant permissions.

On mobile/tablet, guests open View room, then use Sign in to book room on room details. On desktop, that action appears in the room-selection bar. Keep room/date/time through sign-in or registration and return to the booking form. Reserve only at confirmation, after rechecking availability.

Phase 02 will use Identity and cookies, with automatic sign-in after registration. There is no email delivery, confirmation or email-based recovery. Registration verifies neither email ownership nor student eligibility. Include this limitation in the assessed report. The [auth spec](../../specs/phase-02/03-accounts-profiles.md) records the planned implementation.

Registration reports when an email is already in use, so account existence is not hidden. This MVP trade-off is covered by [D01](../reviews/authentication-review.md#d01).

Identity owns credentials; Student holds the profile. [Spec 03](../../specs/phase-02/03-accounts-profiles.md) defines access and profile behaviour. The [group review](../reviews/authentication-review.md) holds demo data and decision context. Signed-out visitors get a landing page at `/`, and signed-in students the Dashboard ([Phase 03 spec 10](../../specs/phase-03/10-landing-page.md)). An expiry dialog is deferred.

## Current phase: Subapp 1 · full app

Phase 02 includes design, development and verification. Approve each journey before building its views.

`main` has the basic screens, migrations, the booking service, the account and profile backend, invitations, per-student My bookings and Dashboard data, attendance and membership storage, joining, attendance and ending operations, chat operations, the account and profile pages (PR #33), the booking pages (PR #36), the chat pages (PR #38), and Join a room with invitations and the attendance and ending pages (PR #39). See the [phase plan](../planning/phase-02.md) for remaining work.

The scope adds accounts, own profiles/deletion, public/private bookings, invitations, joining, check-out, chat and attendance. [Spec 03](../../specs/phase-02/03-accounts-profiles.md#account-deletion) defines account/profile deletion. [Participation/attendance](../../specs/phase-02/05-participation-attendance.md), [booking management](../../specs/phase-02/04-booking-management.md) and [chat](../../specs/phase-02/06-booking-chat.md) own the remaining feature operations. Every Phase 02 decision is approved and recorded in those specs.

## Early delivery: Subapp 1 · basic app

- ASP.NET Core 10 MVC with server-rendered Razor views.
- 2 entities: Room and Booking. Equipment is simple Room data.
- Room browsing and booking CRUD across the agreed six page families: room exploration, room details, booking form, confirmation, booking list and booking details, with their required edit, delete, empty, validation and success states.
- No authentication or User entity. The demo student is presentation data only.
- Accounts, joining, invitations, attendance and chat were outside Phase 01. Their agreed full-app scope belongs to Phases 02 and 03. Notifications and management features remain deferred or excluded as listed above.

- [x] Built, checked and accepted by the team. The plan, the owners and the quality gate are in the [Phase 01 plan](../planning/phase-01.md).

This product brief does not replace the assessed requirements analysis.

## References

- [Design decisions](../design/DESIGN.md) and [Figma references](../design/DESIGN_REFERENCES.md).
- [Current shared phase](../planning/phase-02.md); each member maintains their ignored personal copy.
- [Foundation spec](../../specs/phase-01/01-mvc-foundation-tammzz.md) and subsequent task specs.
