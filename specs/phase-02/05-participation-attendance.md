# Spec 05: Participation and attendance

Owners:

* @Bhavan — activity data/search, participant data access, joining/rejoining and invitations
* @Tara — attendance visits and membership storage, check-in/out, handover and ending/release
* @Tammzz — MVC views/controllers and integration

Status: In progress

Branches: `feature/participant-data-access` contains the participant repository, Student lookup and invitation service (S05T03, S05T05). Other implementation branches are not assigned

Integration: Pull request #11 open, not merged to `main`

Outstanding: Participant data access, discovery, joining/invitations, attendance and membership storage, ending and MVC integration

## Scope

Implement activity discovery and the participation lifecycle for Phase 02 MVC: invitation/join → check-in → check-out/re-entry or ending. The data foundation supplies existing relationships. Accounts supplies identity. Booking management owns cancellation and chat owns messages.

## Requirements and contracts

### Activity data and discovery

- Programme/course describes the activity, independently of its organiser's studies. Use the [D04 course table](../../docs/reviews/activity-search-review.md#course-options) and account programme options
- Reuse Book a room's date/time, campus, building, floor, capacity and equipment filters, adding programme/course. Vacant only stays on room search
- Signed-in students discover public bookings. Preview title, room, time, programme/course and remaining places. Hide private bookings from discovery and participant/chat details from previews
- Default new bookings to Private. Programme and course are optional, including for public bookings. Choose Programme before enabling Course, and list only its D04 courses. Changing or clearing Programme clears Course. Validate the pair on the server
- Migrate existing bookings to Private. Apply the [sample-booking labels](../../docs/reviews/student-profile-review.md#sample-bookings) to recognised samples, leave other existing bookings unlabelled and preserve their other values. Campus blocks have no labels and stay out of activity discovery
- Selected programme/course filters exclude unlabelled bookings; Any includes them. Hide empty labels. New bookings use the organiser's choices
- Match public activities that overlap the selected window, including ongoing sessions. Use `effectiveEndUtc = EarlyEndedUtc ?? EndUtc`, `StartUtc < filterEndUtc && effectiveEndUtc > filterStartUtc`, and `effectiveEndUtc > nowUtc`. Exclude released bookings before cleanup. For a 14:00–16:00 search, 13:30–15:30 matches; ending at 14:00 or starting at 16:00 does not
- Describe results as activities during the selected time and show full booking times. Matching does not guarantee a seat: recheck capacity and conflicts when joining. Convert campus-time filters to UTC on the server

### Participant operations

| State                                  | Seat     | Access                                                   |
| -------------------------------------- | -------- | -------------------------------------------------------- |
| Unexpired Invited                      | Reserved | Limited accept/decline preview                           |
| Active Joined, before or after arrival | Reserved | Member details. Chat subject to writing rules            |
| Checked out/history                    | Free     | Booking details/read-only chat and eligibility to rejoin |

Capacity is Room.Capacity. Count unexpired invitations and active Joined members, with the organiser once. Public joins are first come for free seats. Invite/accept/join/rejoin must check capacity and save atomically so only one request wins the last seat.

Only the organiser invites registered students by email. Reject current Joined/Invited duplicates. Only the invitee responds: acceptance changes Invited to Joined without consuming another seat. Decline/expiry deletes the pending row, freeing it and allowing a later invite. All Joined members can see pending invitees' names/status in a separate Members group.

Invitations sent before scheduled start expire at that start. Those sent at/after start expire at ending/release. Expired rows cannot hold seats or be accepted before cleanup. Invitations do not extend the attendance deadline or gain a separate 15-minute timer.

Join/accept/rejoin rejects overlap with another active membership. Checked-out history does not conflict. Repeated Join for an active member opens details. An Invited student sees the invitation preview. Repeated requests never add duplicate participation or another seat. A former private member needs no new invitation but must pass the same capacity/conflict/active-booking checks before restoring membership.

### Attendance and membership

- Check-in needs active membership and opens 15 minutes before start only if the room is available and empty. Two different members must have recorded arrival and be present together by scheduled start plus 15 minutes
- Early arrival never starts the timer. Someone arriving at 13:45 for a 14:00 booking counts from 14:00 without checking in again. The second attendee is due by 14:15
- Other attendees may check in late while active. Check-out requires a previous check-in, ends active membership and frees the seat/overlap restriction while retaining history, details and read-only chat. Both roles use Check out, with no separate Leave booking action
- Re-entry can restore a free seat and chat writing while active, including private bookings. Never erase previous visits or create a duplicate participation
- Store active/history state, private re-entry eligibility and join order beyond the existing schema. Derive actor/time from signed-in identity and server UTC. Coordinate participant/attendance writes, ending and simultaneous re-entry in one transaction

### Attendance storage

Keep the unique BookingId/StudentId relationship on `BookingParticipant`. Store visits in a separate `BookingAttendance` table, with many visits linked to one participant ([D17](../../docs/reviews/attendance-review.md#d17)):

| Field                | Meaning                                             |
| -------------------- | --------------------------------------------------- |
| BookingAttendanceId  | Generated primary key                               |
| BookingParticipantId | Required link to the participation record           |
| CheckedInUtc         | Arrival time in server UTC                          |
| CheckedOutUtc        | Departure time in server UTC, null while checked in |

Each check-in creates a visit. Check-out closes only the open visit. Rejoining restores membership on the same participant row; the next check-in starts another visit. Keep earlier visits unchanged. Repeated check-in requests while already checked in must leave one open visit, not add another.

Count different students who are currently checked in, not the number of visit rows. Two visits by one student cannot satisfy the two-person requirement.

The current schema still stores CheckedInUtc/CheckedOutUtc on BookingParticipant. Move those values into attendance rows before removing the old fields, preserving existing records through a migration. Update participant queries and check-in/out writes together. Tara owns this storage change; coordinate it with Bhavan's repository work and one EF migration author at a time.

Student deletion keeps attendance through the retained participant record with its Student link cleared. Booking cancellation deletes attendance along with the booking's participants. This table and migration are not implemented.

### Organiser handover and ending

If the organiser checks out and the booking continues, transfer the role to the earliest-joined member still checked in. If a check-out leaves fewer than two attendees, including nobody, end immediately. This also applies during the initial 15 minutes. Rejoining is allowed only while the booking remains active; it cannot reopen an ended booking.

Only the current organiser uses End booking. Manual ending, automatic release and scheduled ending close visits still open and expire pending invitations. Preserve earlier departures and label generated departures “Checked out automatically”.

Keep scheduled StartUtc/EndUtc unchanged. Set nullable EarlyEndedUtc for manual early endings and automatic release. A missed attendance deadline uses that deadline as the ending time, even if processed later. For a 14:00 booking processed at 14:18, save 14:15, not 14:18. Use the ending time for visits automatically checked out; scheduled ending uses EndUtc.

Allow zero or one attendee while waiting during the initial 15 minutes, until a check-out ends the booking or the attendance deadline is missed. Run automatic release on the server without an open browser. Recheck deadlines and ending inside membership transactions, so delayed processing cannot allow late joining, inviting or acceptance. Save ending, invitation expiry and automatic check-outs together. Search, room availability and chat use the same ending decision before cleanup.

### MVC integration

Use the approved search/member/attendance designs, typed models, server validation and antiforgery. Pending invitees retain a limited preview. Former members retain details/read-only chat and Rejoin. Show empty, full, overlap, expired-invite, ended/released, access-denied and save/load-failure states. Retain filters/non-sensitive inputs on recoverable errors. Display server UTC in campus time.

Operations take a booking, signed-in Student and server time, plus target email for Invite or filter selections for search. Check missing records, active membership/permissions, expiry and ending on every write. An old page cannot bypass ending or checkout. Repeated requests must not duplicate visits, invitations or handovers.

## Work

- [ ] <a id="s05t01"></a> **S05T01** — Implement activity fields, search filters and previews (depends on [S02T03](02-data-foundation.md#s02t03) · decisions [D15](../../docs/reviews/README.md#p02-d15), [D16](../../docs/reviews/README.md#p02-d16))
- [ ] <a id="s05t02"></a> **S05T02** — Implement attendance visits and membership storage (depends on [S02T05](02-data-foundation.md#s02t05))
- [ ] <a id="s05t03"></a> **S05T03** — Implement participant data access and coordinated transactions (depends on [S02T05](02-data-foundation.md#s02t05))
- [ ] <a id="s05t04"></a> **S05T04** — Implement joining, re-entry, capacity and conflict checks (depends on [S05T01](#s05t01), [S05T03](#s05t03))
- [ ] <a id="s05t05"></a> **S05T05** — Implement invitations, responses and expiry (depends on [S05T03](#s05t03))
- [ ] <a id="s05t06"></a> **S05T06** — Implement check-in, check-out and automatic organiser handover (depends on [S05T02](#s05t02), [S05T03](05-participation-attendance.md#s05t03))
- [ ] <a id="s05t07"></a> **S05T07** — Implement session ending and automatic release (depends on [S05T06](#s05t06) · decision [D07](../../docs/reviews/README.md#p02-d07))
- [ ] <a id="s05t08"></a> **S05T08** — Build discovery, joining and invitation views/controllers (depends on [S01T06](01-shared-design.md#s01t06), [S01T07](01-shared-design.md#s01t07), [S01T08](01-shared-design.md#s01t08), [S03T04](03-accounts-profiles.md#s03t04), [S03T05](03-accounts-profiles.md#s03t05))
- [ ] <a id="s05t09"></a> **S05T09** — Build attendance and ending views/controllers (depends on [S01T10](01-shared-design.md#s01t10), [S03T04](03-accounts-profiles.md#s03t04), [S03T05](03-accounts-profiles.md#s03t05))
- [ ] <a id="s05t10"></a> **S05T10** — Verify discovery, joining and invitation journeys (depends on [S05T08](#s05t08))
- [ ] <a id="s05t11"></a> **S05T11** — Verify attendance, handover and ending journeys (depends on [S05T06](#s05t06), [S05T07](#s05t07), [S05T09](#s05t09))

## Checks

- [X] Inspect and exercise the published participant repository at `3a062a5` against S05T03. Its deliverable is not yet verified. Result: every participant repository method and the email lookup ran on a throwaway database, both directly and through the invitation service, on the branch after `3a062a5`. All 25 checks passed, including two invitations racing for the last seat (one saved, one refused as full) and the overlap check ignoring bookings that have ended
- [ ] Activity fields persist with Private defaults and optional labels. Programme/Course controls clear invalid combinations; server validation rejects them. Migration applies the sample labels and preserves other bookings
- [ ] Search uses overlapping time windows, includes active ongoing sessions, excludes ended/released bookings before cleanup and hides private/member-only details
- [ ] Join/invite/accept/rejoin preserve one participation, count the organiser once and cannot overfill under concurrent requests
- [ ] Both invitation expiry rules apply before cleanup; only the organiser invites and the invitee responds. Result so far: on a throwaway database, an invitation sent before the start held its seat until the start, then could not be accepted and no longer blocked a new invitation. One sent at the start still held its seat afterwards. A member who was not the organiser was refused, a student with no link got not-found, and students could only accept or decline their own invitation. Still to check: expiry when a booking is released early, once the ending work (S05T07) exists
- [ ] Early arrival/late arrival and the fixed two-member deadline behave as above. An occupied room rejects early check-in; two separate arrivals without two people together do not retain it
- [ ] Checkout frees one seat/conflict restriction and retains details/read-only chat. Re-entry preserves earlier visits and private eligibility; repeated requests do not duplicate state
- [ ] Two visits by the same student keep one participant and two attendance rows with separate times. Only the current visit closes on check-out; repeated requests cannot create two open visits or count one student twice
- [ ] The migration preserves existing check-in/out values before removing the participant fields. Student deletion retains visit history; booking cancellation removes that booking's visits
- [ ] Organiser handover picks the earliest-joined attendee still present. A departure leaving one or nobody ends immediately, including during the first 15 minutes
- [ ] Manual early ending and automatic release set EarlyEndedUtc without changing scheduled times. They preserve earlier departures, close attendees/invitations, release availability and reject further membership/attendance/chat writes, including without an open browser
- [ ] Delayed release saves the missed deadline and uses it for automatic check-outs. Scheduled ending uses EndUtc. Only open visits close, earlier departures remain unchanged and generated departures are labelled automatic
- [ ] Fresh/upgrade migrations preserve existing bookings/history. Responsive MVC journeys have clear focus, keyboard access, announcements and recoverable failures
- [ ] Each contributor independently reviews, tests and debugs their work
