# Spec 04: Activities and joining

Owners:

* @Bhavan — [S04T01](#s04t01)
* @Tammzz — [S04T02](#s04t02)

Status: In progress

Branches: `feature/api-activities` (@Bhavan) supplied the activity, joining and members endpoints ([S04T01](#s04t01)). The client pages are planned on `feature/client` (@Tammzz)

Integration: The activity, joining and members endpoints merged to `main` through PR #49 at `e4d647c`

Outstanding: Join a room, the activity preview, joining and the Members tab in the client ([S04T02](#s04t02)). See [Work](#work)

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

- [X] <a id="s04t01"></a> 🟢 **S04T01** — Add the activity search, preview, joining and members endpoints (depends on [S01T01](01-foundation.md#s01t01), [S02T01](02-accounts-authentication.md#s02t01))
- [ ] <a id="s04t02"></a> 🟢 **S04T02** — Build Join a room, the activity preview, joining and the Members tab (depends on [S03T03](03-rooms-bookings.md#s03t03), [S04T01](#s04t01))

## Checks

- [X] Search matches Subapp 1 for the same filters. Private bookings and campus blocks stay out, and a released booking is not listed. Result: on throwaway databases with the same seed and ten added bookings, one in each state, the API found the same activities as Subapp 1 in 126 searches covering the first visit, seven days and 17 filters, made by three students. Private bookings, campus blocks and ended or released bookings never appeared, and the activity preview matched Subapp 1 in 72 cases. The API differs only for filter values Subapp 1's form never sends, such as an unknown programme or a building without its campus: Subapp 1 drops them, and the API applies them as sent, as the contract says
- [X] Two students joining for the last seat get one Joined and one 409. A repeated Join changes nothing. Result: on throwaway databases, two students sent Join for the last seat at the same moment in 10 rounds, and every round gave one `Joined` and one 409 `Full`, with the seats never over capacity. Three students for the last two seats gave two `Joined` and one `Full` in all 5 rounds. A repeated Join answered `AlreadyMember` and kept the join time. The same 30 joins, in the same order, gave the same results in both apps and left the same member rows, and the Members tab matched Subapp 1 in 174 comparisons, before and after the joins
- [ ] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom
- [ ] Independent owner review, testing and debugging
