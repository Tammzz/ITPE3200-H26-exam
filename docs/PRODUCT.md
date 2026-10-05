# Product

Shared product context. Use the current phase plan for delivery requirements and your personal phase document for assigned work and progress.

## Purpose and users

A responsive website for university students to reserve group rooms, join public bookings and coordinate activities before and after meeting. Students can book for an existing group or find an open activity to join. A management user maintains rooms, equipment and teaching/exam reservations in the broader product.

The prototype uses a fictional university and test student accounts where accounts are part of the delivery. The design starts with mobile and also covers tablet and desktop browsers; mobile wireframes on figma use a website header and hamburger menu.

## Long-term direction

The main routes are **Book a room** and **Join a room**:

1. Find a room by date and time, including a Now option.
2. Reserve immediately with activity details, public/private visibility and invitations. Confirmation checks availability and booking limits; invitees can respond later without delaying the reservation.
3. Join an available seat in a public booking or enter its waitlist.
4. At least two members must check in within 15 minutes of the scheduled start to retain the room. The organiser need not be one of them; otherwise the room is released.
5. After the booking, authorised chat is read-only. Contact sharing is voluntary; personal statistics and Book again support returning with a new date and fresh invitations.

The aim is to prevent conflicting or unused reservations and make group coordination easier. These are product goals, not claims that the current code implements them.

## Current phase: Subapp 1 V1 · basic MVC

- ASP.NET Core 10 MVC with server-rendered Razor views.
- 2 entities: Room and Booking. Equipment is simple Room data.
- Room browsing and booking CRUD across the agreed six page families: room exploration, room details, booking form, confirmation, booking list and booking details, with their required edit, delete, empty, validation and success states.
- No authentication or User entity. The demo student is presentation data only.
- Accounts, joining, invitations, attendance, chat, notifications and management features are outside this phase.

- [x] Built, checked and accepted by the team. The plan, the owners and the quality gate are in the [Phase 01 plan](phases/phase-01.md).

This product brief does not replace the assessed requirements analysis.

## Later deliveries

Later deliveries stay provisional until their course briefs and team allocations are confirmed. Do not read future requirements out of the broader Figma designs, and do not carry Subapp 1's limits into later phases by habit. What Subapp 1 V1 left for later is in the [full project checklist](FULL_PROJECT_CHECKLIST.md).

## References

- [Design decisions](DESIGN.md) and [Figma references](DESIGN_REFERENCES.md).
- [Current shared phase](phases/phase-01.md); each member maintains their ignored personal copy.
- [Foundation spec](../specs/phase-01/01-mvc-foundation-tammzz.md) and subsequent task specs.