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

## Current phase: Subapp 1 V1: basic MVC

- ASP.NET Core 10 MVC with server-rendered Razor views.
- 2 entities: Room and Booking. Equipment is simple Room data.
- Room browsing and booking CRUD across the agreed six page families: room exploration, room details, booking form, confirmation, booking list and booking details, with their required edit, delete, empty, validation and success states.
- No authentication or User entity. The demo student is presentation data only.
- Accounts, joining, invitations, attendance, chat, notifications and management features are outside this phase.

The MVC foundation, backend alignment, views, and Tara's error-handling, logging and internal QA work are recorded complete in their task specs. Unit/integration tests are not required for Subapp 1. The phase still awaits remaining owner reports and explicit team acceptance; external user testing and Safari/iPhone checks are deferred. Check the current phase documents and specs for progress.

## Team ownership and handover

The current allocation separates MVC foundation/views/forms/server input validation, entities/database CRUD and database-dependent checks, and QA & Reliability (error handling, logging and internal integrated QA across the whole codebase) plus assessed contract/requirements writing. Each member works only on their assigned part, recorded in their personal phase document.

Agree routes, view-model fields, form destinations, date/time handling and error conventions before integration. Label sample data clearly. Hand over tested behaviour, outstanding connections and the next owner. This product brief does not replace the assessed requirements analysis.

## Later deliveries

Subapp 2 and the final delivery remain provisional until their course briefs and allocations are confirmed. Accept the current phase's quality gate before opening the next: record check results, independent human QA, integration issues and team acceptance. Do not infer future requirements from the broader Figma designs or permanently carry Subapp 1's restrictions into later phases.

## References

- [Design decisions](DESIGN.md) and [Figma references](DESIGN_REFERENCES.md).
- [Current shared phase](phases/phase-01.md); each member maintains their ignored personal copy.
- [Foundation spec](../specs/01-mvc-foundation-tammzz.md) and subsequent task specs.