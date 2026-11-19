# Overlapping bookings for the organiser

Status: Approved

Specs: [04: Booking management](../../specs/phase-02/04-booking-management.md), [01: Shared design](../../specs/phase-02/01-shared-design.md)

Decision: [P02-D20](README.md#p02-d20)

Proposed by @Tammzz after testing the booking pages. Approved by @Bhavan, who owns the booking service.

<a id="d20"></a>

## D20 · Organiser busy at the new booking's time

Concerns: @Bhavan, @Tammzz

Task: [S04T08](../../specs/phase-02/04-booking-management.md#s04t08) (booking service), owned by @Bhavan. The booking pages part is in [S04T07](../../specs/phase-02/04-booking-management.md#s04t07), owned by @Tammzz

### Current behaviour

A student can create a booking at a time when they are already in another booking, as long as the rooms differ. `IBookingService.TryCreateBooking` only checks that the room is free. It does not look at the organiser's other memberships. The booking pages (S04T07) show this: a student organised Database revision in A-204 at 14:00–16:00 and then created Revision in B-101 at 13:30–15:00 on the same day.

The other ways into a booking already refuse an overlap:

- Joining, accepting an invitation and rejoining return `Conflict` when the student is an active member of another booking at the same time ([D03](invitations-joining-review.md#d03)).
- Moving a booking's room or time is refused when the organiser or a joined member is busy at the new time ([D08](booking-edits-review.md#d08)).

So the rule is the same everywhere except at creation, which is the gap.

### Proposed rules

- Creating a booking is refused when the organiser is an active member of another booking that overlaps the new time. The [D03](invitations-joining-review.md#d03) overlap rule applies: joined memberships only, using the booking's actual end (`EarlyEndedUtc ?? EndUtc`), ignoring bookings that have already ended. Two bookings overlap when `a.StartUtc < b.EndUtc && a.EndUtc > b.StartUtc`, so one may start exactly when the other ends.
- Checked-out memberships, pending invitations and campus blocks do not count. A pending invitation is checked when it is accepted, as today.
- Invited students are not checked when the booking is created. Their overlap is checked when they accept, as today.
- Nothing is saved when the check fails. The form keeps everything that was typed, including the invited students.
- Existing overlapping bookings stay as they are. The rule applies to new bookings only.
- Editing is unchanged: D08 already checks the organiser on a room or time change, and text-only edits skip it.

### Backend work

[S04T08](../../specs/phase-02/04-booking-management.md#s04t08), owned by @Bhavan, because the booking service is his (S04T04).

- No new fields or migrations.
- `TryCreateBooking` checks the organiser with the existing participant overlap query inside its transaction, after the room clash check and before saving. The transaction already holds the SQLite write lock, so two creations by the same organiser at the same moment cannot both pass ([D18](backend-contracts-review.md#d18)).
- Add one result to `ResultsFromBooking` for this refusal: `OrganiserBusy`. `Clash` stays for the room.
- Add a read-only check the booking form can call before Confirm, like `CheckInvitees`, so the problem shows on Add booking details and Check your booking instead of only after Confirm. It takes the organiser's StudentId and the UTC times and saves nothing. This is `IBookingService.IsOrganiserBusy`. It also takes the current time, so bookings that have ended are ignored.
- A booking without an organiser (a campus block) skips the check.

### Booking pages

[S04T07](../../specs/phase-02/04-booking-management.md#s04t07), owned by @Tammzz:

- Review booking and Confirm booking show an error banner on Add booking details, with the Date & time fields open and every entry kept. Proposed wording: “You're already in another booking at this time. Choose another time.”
- The new result from Confirm shows the same banner. It does not use the Selection no longer valid page, because the room is still free and only the time needs to change.

### Design

A new state on Add booking details, `Book / organiser-busy`, at 390, 768 and 1440px. It reuses the `Book / create-form` layout with the error banner and the Date & time card open on mobile and tablet. This is new Figma work for @Tammzz under [spec 01](../../specs/phase-02/01-shared-design.md), to be approved before the code follows it.

Approved by @Tammzz and added to the masters and section 05 ([spec 01](../../specs/phase-02/01-shared-design.md#organiser-already-in-another-booking)), then built in S04T07 with the proposed wording.

### Decisions

@Bhavan approved the proposal and answered the two questions:

1. **Text-only edits**: they stay unchecked. They cannot change the time, and D08 already checks the organiser on a room or time change.
2. **Wording**: keep the generic banner. Naming the other booking is not needed for the MVP.
