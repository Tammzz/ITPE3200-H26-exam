# Invitations and joining

Status: Approved

Specs: [01: Shared full-app Figma design](../../specs/phase-02/01-full-project-figma-tammzz.md), [04: Message and participant models](../../specs/phase-02/04-message-and-participants-bhavan.md), [05: Authentication and authorisation](../../specs/phase-02/05-authentication-authorisation-tammzz.md), [07: Activity discovery, joining and invitations](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md)

Decision: [P02-D02](README.md#p02-d02), [P02-D03](README.md#p02-d03), [P02-D13](README.md#p02-d13)

<a id="d02"></a>

## D02 · Invitations

Spec tasks: [S04T02](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t02), [S01T06](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t06), [S01T08](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t08), [S05T06](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t06), [S07T04](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t04), [S07T05](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05)

| Student's position     | Reserves a place? | Counts as checked in? |
| ---------------------- | ----------------- | --------------------- |
| Invited                | Yes               | No                    |
| Joined after accepting | Yes               | No                    |
| Joined and checked in  | Yes               | Yes                   |

Acceptance keeps the same seat and grants full member access. Until then, invitees see a limited booking preview.

* Two different members must check in within 15 minutes of the scheduled start to keep the room
* Invite before or during the booking
* Joined members can check in late while it's active
* Unanswered invitations sent before the start expire at the scheduled start
* If the organiser is alone at the start, they can invite again or make the booking public within the same check-in window
* There is no separate 15-minute invitation timer

### Code changes

| Current                                                                                                    | Change                                                                                                                                                              |
| ---------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `main`: Student, Identity, `OrganiserStudentId`, `Room.Capacity`                                     | Reuse for email lookup, organiser checks and capacity                                                                                                               |
| Model branch: `BookingParticipant` has `Invited`, `Joined`, `Declined`. Records are not stored yet | Keep `Invited`/`Joined`. [Spec 04](../../specs/phase-02/04-message-and-participants-bhavan.md) handles mapping/migrations; [spec 07](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md) adds participant data access |
| `IBookingService`: creation/editing only                                                                 | Add invite, accept and decline operations                                                                                                                           |
| `EndUtc` exists. Early ending/release is missing                                                         | Use attendance/ending rules to reject invitations after release or a missed check-in deadline ([D07](README.md#p02-d07))                                                                                         |

### Operation checks

- Every action checks that the booking exists and hasn't ended or been released
- **Invite:** organiser only, registered student's email. Reject if full or the student is already Joined/Invited. Save `Status = Invited`
- Only the invitee can accept or decline an unexpired `Invited` row
- **Accept:** save `Invited → Joined`
- **Decline or expiry:** delete the pending row and free its seat. A later invitation creates a new row. Keep joined members' history
- Use signed-in identity and server UTC
- Expired invitations cannot hold seats or be accepted, even before cleanup

<a id="d03"></a>

## D03 · Joining and seat limits

Spec tasks: [S01T07](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t07), [S05T06](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t06), [S07T03](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t03), [S07T05](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05)

- Use `Room.Capacity` as the seat limit. Count `Invited` and `Joined`, including the organiser once
- Public joining is first come, first served for seats not already reserved
- If an existing member clicks Join again, open booking details without changing membership. Repeated Accept requests must not add another membership or use another place
- If invitations or public joins compete for the last free seat, only one succeeds
- Reject joining or accepting an invitation if it overlaps another booking the student has joined
- Allow joining until the booking ends or is released

<a id="d13"></a>

## D13 · Invitations sent after the start

Spec tasks: [S04T02](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t02), [S01T08](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t08), [S07T04](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t04), [S07T05](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05)

Invitations sent at or after the scheduled start expire when the booking ends or is released. Sending another invitation does not extend the two-member check-in deadline.

[Spec 07](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md) covers implementation of these rules. Attendance/ending still needs a spec.
