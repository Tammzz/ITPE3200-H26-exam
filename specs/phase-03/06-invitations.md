# Spec 06: Invitations

Owners:

* @Bhavan — [S06T01](#s06t01)
* @Tammzz — [S06T02](#s06t02)

Status: Planned

Branches: Not created. Planned: `feature/api` (@Bhavan) and `feature/client` (@Tammzz)

Integration: Not merged to `main`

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

- [ ] <a id="s06t01"></a> 🟢 **S06T01** — Add the invitation and student suggestion endpoints (depends on [S03T02](03-rooms-bookings.md#s03t02), [S04T01](04-activities-joining.md#s04t01))
- [ ] <a id="s06t02"></a> 🟠 **S06T02** — Build Invite students, the suggestion menu, the invitation preview and the invitation lists (depends on [S04T02](04-activities-joining.md#s04t02), [S06T01](#s06t01))

## Checks

- [ ] Only the organiser invites and only the invitee answers. Both expiry rules apply, and an invitation never takes a second seat
- [ ] Suggestions leave out the signed-in student, members and pending invitees, and the 31st search in a minute is refused
- [ ] The suggestion menu works with the arrow keys, Enter and Escape, and the field still takes a full email
- [ ] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom
- [ ] Independent owner review, testing and debugging
