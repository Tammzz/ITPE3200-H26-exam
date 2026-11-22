# Spec 04: Activities and joining

Owners:

* @Bhavan — [S04T01](#s04t01)
* @Tammzz — [S04T02](#s04t02)

Status: Planned

Branches: Not created. Planned: `feature/api` (@Bhavan) and `feature/client` (@Tammzz)

Integration: Not merged to `main`

## Scope

Join a room in Subapp 2: activity search with its filters, the activity preview, joining and rejoining, and the booking page's Members tab. The rules are Subapp 1's, in [Phase 02 spec 05](../phase-02/05-participation-attendance.md). Invitations follow in [spec 06](06-invitations.md).

## Requirements and contracts

### Activity and joining endpoints (S04T01)

- `GET /api/activities` and `/api/activities/{id}` through `ActivityDiscoveryService`, with the same filters, seat counts and visibility rules as Subapp 1. A hidden booking is 404.
- `POST /api/bookings/{id}/join` through `TryJoinBooking`. Joined and Rejoined succeed. Full, Conflict and BookingClosed are 409. The student comes from the token.
- `GET /api/bookings/{id}/members` gives the booking page's members from `BookingAccessService` and the participant data, with pending invitees in their own group.

### Join a room and Members pages (S04T02)

Activity search with its filters and results, the activity preview with Join, Rejoin and the Full, Conflict, ended and released states, and the booking page's Members tab. The pages follow the approved Join a room designs and Subapp 1's wording.

## Work

- [ ] <a id="s04t01"></a> 🟠 **S04T01** — Add the activity search, preview, joining and members endpoints (depends on [S01T01](01-foundation.md#s01t01), [S02T01](02-accounts-authentication.md#s02t01))
- [ ] <a id="s04t02"></a> 🟠 **S04T02** — Build Join a room, the activity preview, joining and the Members tab (depends on [S03T03](03-rooms-bookings.md#s03t03), [S04T01](#s04t01))

## Checks

- [ ] Search matches Subapp 1 for the same filters. Private bookings and campus blocks stay out, and a released booking is not listed
- [ ] Two students joining for the last seat get one Joined and one 409. A repeated Join changes nothing
- [ ] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom
- [ ] Independent owner review, testing and debugging
