# Spec 07: Activity discovery, joining and invitations

Owners:

* @Bhavan — activity queries, participant data access and backend operations.
* @Tammzz — views, controllers and integration.

Status: In progress

Branches: `feature/participant-data-access`

Integration: Not merged to `main`

## Scope

Deliver signed-in activity discovery, public joining and booking invitations for Phase 02's full MVC app. Follow the [phase allocation](../../docs/planning/phase-02.md#task-allocation).

[Spec 01](01-full-project-figma-tammzz.md) owns the designs, [spec 04](04-message-and-participants-bhavan.md#implementation-contract) owns participant relationships/migrations, and [spec 05](05-authentication-authorisation-tammzz.md) supplies account identity and access handling. Chat, attendance/ending and other booking-management actions remain separate work.

## Requirements and contracts

### Activity data and discovery

Use [D04&#39;s search, preview and course rules](../../docs/reviews/activity-search-review.md#d04). Programme and course describe the activity.

- Add programme, course and public/private visibility fields to Booking. Coordinate mapping and migrations with spec 04
- D15 must specify which fields are optional and how existing bookings receive values and visibility before migration
- Integrate these fields with booking creation and the existing `IBookingService` save checks
- Reuse the room-search filters and add programme and course. Keep Vacant only on room search
- Require sign-in for activity search and previews. Exclude private bookings from discovery. Do not expose participant details or chat in public previews

### Participant operations

Follow [D02 · Invitations](../../docs/reviews/invitations-joining-review.md#d02), [D03 · Joining and seats](../../docs/reviews/invitations-joining-review.md#d03) and [D13 · Later invitation expiry](../../docs/reviews/invitations-joining-review.md#d13). Use async repositories and services.

| Operation           | Information needed                                         | Outcome to handle                                                                                                                                                        |
| ------------------- | ---------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Search/preview      | Signed-in student and filters                              | Permitted previews and remaining places, no matches, or an error loading results                                                                                         |
| Join public booking | Booking, signed-in student and server time                 | Joined, existing membership, no free seat, conflicting joined booking, missing/ended/released booking or access denied                                                   |
| Invite student      | Booking, signed-in organiser, target email and server time | Seat reserved, already Invited/Joined, no free seat, unknown student, missing/ended/released booking or access denied                                                    |
| Accept/decline      | Booking, signed-in invitee, response and server time       | Membership saved or invitation removed. Handle expired/missing invitations, conflicting joined bookings on acceptance, missing/ended/released bookings and access denied |

- Find the acting Student through their signed-in account. Convert form date/time selections to UTC in the controller. Backend operations use server UTC
- Count current `Invited` and `Joined` seats, including the organiser once. Acceptance keeps the existing seat. Membership is separate from attendance
- Check capacity and save the participant change in one transaction. If requests compete for the last seat, only one may succeed. Do not create duplicate memberships
- Store the invitation timing needed for both expiry rules. Expired rows must not reserve seats or be accepted while cleanup is delayed
- Repeated Join opens booking details for Joined students and the invitation preview for Invited students. Acceptance is still required for full member access. Repeated Accept must not create another membership
- Use the ending/release contract when determining whether operations are still allowed. Invitations never extend the attendance deadline

### MVC integration

Build search, previews, join actions and invitation responses from spec 01's designs. Spec 05 supplies authentication.

Use typed models, server-side validation and antiforgery protection for changes. Tell students if the booking is full, they have another booking at that time, or their invitation has expired. Show validation and save errors, and confirm successful changes. Keep filters and non-sensitive input on recoverable errors. Apply [spec 05&#39;s hidden-record/access responses](05-authentication-authorisation-tammzz.md#destinations-and-booking-continuation).

## Work

- [ ] <a id="s07t01"></a> **S07T01** — Implement activity fields, search filters and previews (depends on [S02T03](02-database-migrations-bhavan.md#s02t03) · decisions [D15](../../docs/reviews/README.md#p02-d15))
- [ ] <a id="s07t02"></a> **S07T02** — Implement participant data access and coordinated transactions (depends on [S04T02](04-message-and-participants-bhavan.md#s04t02))
- [ ] <a id="s07t03"></a> **S07T03** — Implement public joining, capacity and conflict checks (depends on [S07T01](#s07t01), [S07T02](#s07t02))
- [ ] <a id="s07t04"></a> **S07T04** — Implement invitations, responses and expiry (depends on [S07T02](#s07t02))
- [ ] <a id="s07t05"></a> **S07T05** — Build feature views/controllers and connect them to the backend (depends on [S01T06](01-full-project-figma-tammzz.md#s01t06), [S01T07](01-full-project-figma-tammzz.md#s01t07), [S01T08](01-full-project-figma-tammzz.md#s01t08), [S05T02](05-authentication-authorisation-tammzz.md#s05t02), [S05T03](05-authentication-authorisation-tammzz.md#s05t03))
- [ ] <a id="s07t06"></a> **S07T06** — Verify the completed journeys and failure cases (depends on [S07T05](#s07t05))

Dependencies and execution order are in the [phase overview](README.md).

## Checks

Implementation and runtime checks are pending.

- [ ] Activity data persists and the combined filters/previews follow D04 without exposing private/member-only details
- [ ] Joining, accepting and repeated requests follow D03. Concurrent requests cannot exceed capacity, and the organiser counts once
- [ ] Invitations reserve one seat. Acceptance keeps it; decline/expiry frees it. Both expiry rules apply even before cleanup
- [ ] Only the organiser can invite and only the invitee can respond. Guessed URLs and a Student ID supplied in a form cannot bypass access checks
- [ ] Ended/released bookings reject further joining/invitations. Later invitations do not extend the attendance deadline
- [ ] Complete the search, join and invitation journeys at mobile, tablet and desktop widths, including keyboard access and failure feedback
- [ ] Each contributor independently reviews, tests and debugs their own work

## Open decisions

| Decision and review                                                                                           | Team response needed                        | Blocks                                                                                                                                       |
| ------------------------------------------------------------------------------------------------------------- | ------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------- |
| [D15 · Activity fields and existing-booking defaults](../../docs/reviews/README.md#p02-d15) — Needs proposal | @Tammzz/@Bhavan                             | Required versus optional programme/course fields, values for existing bookings and their public/private visibility before S07T01's migration |
| [D07 · Ending/release contract](../../docs/reviews/README.md#p02-d07) — Needs proposal                       | @Tara, with @Bhavan/@Tammzz for integration | Rejecting joins/invitations and expiring invitations when a booking ends or is released. Attendance/ending still needs a spec                |
