# Spec 06: Invitations

Owners:

* @Bhavan — [S06T01](#s06t01)
* @Tammzz — [S06T02](#s06t02)

Status: In progress

Branches: `feature/api-invitations` (@Bhavan) supplied the invitation and student suggestion endpoints ([S06T01](#s06t01)). The client pages are planned on `feature/client` (@Tammzz)

Integration: The invitation and student suggestion endpoints merged to `main` through PR #51 at `9cad6b1`

Outstanding: Invite students, the suggestion menu, the invitation preview and the invitation lists in the client ([S06T02](#s06t02)). See [Work](#work)

## Scope

Inviting students, the student suggestions, the invitation preview, Accept and Decline, and the invitation lists in Subapp 2. Planned, not optional. The rules are Subapp 1's, in [Phase 02 spec 05](../phase-02/05-participation-attendance.md) and [D21](../../docs/reviews/student-suggestions-review.md#d21).

## Requirements and contracts

### Invitation endpoints (S06T01)

- `POST /api/bookings/invitees/check` for the booking form, and initial invitations sent with `POST /api/bookings`.
- `POST /api/bookings/{id}/invitations` and `/invitation/accept`, `DELETE /api/bookings/{id}/invitation` for Decline, and `GET /api/invitations`, through `ParticipationService`.
- `GET /api/bookings/invitees/suggestions` through `SuggestInvitees`, with the same rules and the limit of 30 searches a minute per account. The typed text is never logged.

### Invitation pages (S06T02)

Invite students on the booking form and on the Members tab, the student suggestion menu (a combobox, as in Subapp 1), the invitation preview with Accept and Decline, the My bookings Invitations tab and the Dashboard Invitations section.

## Work

- [X] <a id="s06t01"></a> 🟢 **S06T01** — Add the invitation and student suggestion endpoints (depends on [S03T02](03-rooms-bookings.md#s03t02), [S04T01](04-activities-joining.md#s04t01))
- [ ] <a id="s06t02"></a> 🟢 **S06T02** — Build Invite students, the suggestion menu, the invitation preview and the invitation lists (depends on [S04T02](04-activities-joining.md#s04t02), [S06T01](#s06t01))

## Checks

- [X] Only the organiser invites and only the invitee answers. Both expiry rules apply, and an invitation never takes a second seat. Result: on throwaway databases with the same seed and 25 added bookings, the same 27 invitation requests and 29 accepts and declines, sent in the same order, gave the same results in both apps and left the same member and invitation rows. Only the organiser could invite: other students got 403, or 404 for a Private booking they have no place in. Accept and Decline only look up the student's own invitation, so students without one got 404 and the organiser `AlreadyMember`. An invitation sent before the start ran out at the start, and one sent after the start could still be accepted while the booking was in progress. Accepting kept the invitation's seat, so a full booking stayed at 4 of 4. Two invitations for the last seat at the same moment gave one 201 and one 409 `Full` in all 5 rounds, and the same student invited twice at once got one invitation in all 3 rounds. A closed booking gave `BookingClosed` with `bookingStatus` `Ended` or `Released`, as on Subapp 1's closed pages, also when the release fell due during Accept or Decline. The Invitations and Members tabs matched Subapp 1 in 368 comparisons, before and after the writes, and Add under Invite students matched in 15 cases. Add differs only for an earlier email on the list that no longer belongs to a student: the API marks it at the next Add, and Subapp 1 at Review
- [X] Suggestions leave out the signed-in student, members and pending invitees, and the 31st search in a minute is refused. Result: the API's suggestions matched Subapp 1's in 23 searches, 20 before and 3 after the invitations. The signed-in student, the emails already on the booking form's list, and the booking's members, checked-out members and pending invitees were left out, and a student who declined was suggested again. Fewer than 3 characters gave an empty list, and so did an ended booking. Another student's booking gave 403, or 404 when it was hidden. The 31st search in a minute got 429 with `Retry-After: 60`, while another account searched straight after and got 200. The typed text never reached the logs
- [ ] The suggestion menu works with the arrow keys, Enter and Escape, and the field still takes a full email
- [ ] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom
- [ ] Independent owner review, testing and debugging
