# Spec 04: Activities and joining

Owners:

* @Bhavan — [S04T01](#s04t01)
* @Tammzz — [S04T02](#s04t02)

Status: Implemented

Branches: `feature/api-activities` (@Bhavan) supplied the activity, joining and members endpoints ([S04T01](#s04t01)). The client pages ([S04T02](#s04t02)) were built on `feature/client` (@Tammzz)

Integration: The activity, joining and members endpoints merged to `main` through PR #49 at `e4d647c`, and the client pages through PR #55

Outstanding: None in this spec. The invitation preview and Invite students on the Members tab came with [spec 06](06-invitations.md), and Rejoin on the attendance card with [spec 07](07-attendance-ending.md)

## Scope

Join a room in Subapp 2: activity search with its filters, the activity preview, joining and rejoining, and the booking page's Members tab. The rules are Subapp 1's, in [Phase 02 spec 05](../phase-02/05-participation-attendance.md). Invitations follow in [spec 06](06-invitations.md).

## Requirements and contracts

### Activity and joining endpoints (S04T01)

- `GET /api/activities` and `/api/activities/{id}` through `ActivityDiscoveryService`, with the same filters, seat counts and visibility rules as Subapp 1. A hidden booking is 404.
- `POST /api/bookings/{id}/join` through `TryJoinBooking`. Joined and Rejoined succeed. Full, Conflict and BookingClosed are 409. The student comes from the token.
- `GET /api/bookings/{id}/members` gives the booking page's members from `BookingAccessService` and the participant data, with pending invitees in their own group.

### Join a room and Members pages (S04T02)

Activity search with its filters and results, the activity preview with Join, Rejoin and the Full, Conflict, ended and released states, and the booking page's Members tab. The pages follow the approved Join a room designs and Subapp 1's wording.

### What the client pages do

- **Addresses.** Subapp 1's in lower case: `/activities` (Join a room), `/activities/filters` (Filter activities on mobile and tablet) and `/activities/{id}` (the activity preview). The booking page's tabs are `/bookings/details/{id}`, `?tab=members` and `?tab=chat`, and they keep `from=`.
- **A guest** gets "Sign in to join a room" at the same address, as in Subapp 1. Its Sign in comes back to that address.
- **The search lives in the address,** with Subapp 1's defaults: today from the half hour that's running now (the API's `defaultWindow`) until 22:00, and another day from opening time. Unknown filters are dropped, and so is a course from another programme. Activity course lists only the chosen programme's courses. Book a room and Join a room share the filter fields (`RoomFilterFields`).
- **States.** End not after start shows the field message and lists nothing. No results offers Change filters on mobile and tablet, and Clear filters when filters are set. A failed search keeps the page with "We could not load activities. Try again. Your filters are kept." and Try again.
- **Cards.** A card for a booking the student is in says View booking and opens the booking page. The others open the preview, which keeps the search for its back link and Back to activities.
- **The preview** opens the booking page for a member or former member. An ended or released activity shows Subapp 1's closed page whatever the student's place. A hidden or unknown booking shows "Page not found · This page is unavailable. Return to activity search."
- **Joining.** The button reads "Joining…" while the join is sent, and a second press does nothing. A join opens the Overview with "You joined …", "You rejoined …" or "You have already joined this activity." After Full or Conflict, the preview loads again with Subapp 1's banner. Focus moves to the banner, because Activity full replaces the button. A booking that has closed then shows its closed page.
- **The booking page for a non-member.** The Overview hands over to the activity preview, as Subapp 1 redirects there. The Members and Chat tabs show Access denied.
- **Members tab.** The seats, the joined members with the organiser first, the invitations that hold a seat, initials avatars, "Organiser · You" or "You" on the student's own row, and the back button. Changing tab keeps focus on the chosen tab.
- **Added by a later task.** PR #56 sends a pending invitee, and a join answered with `AlreadyInvited`, to the invitation preview, and adds Invite students on the Members tab ([S06T02](06-invitations.md#s06t02)).

## Work

- [X] <a id="s04t01"></a> 🟢 **S04T01** — Add the activity search, preview, joining and members endpoints (depends on [S01T01](01-foundation.md#s01t01), [S02T01](02-accounts-authentication.md#s02t01))
- [X] <a id="s04t02"></a> 🟢 **S04T02** — Build Join a room, the activity preview, joining and the Members tab (depends on [S03T03](03-rooms-bookings.md#s03t03), [S04T01](#s04t01))

## Checks

- [X] Search matches Subapp 1 for the same filters. Private bookings and campus blocks stay out, and a released booking is not listed. Result: on throwaway databases with the same seed and ten added bookings, one in each state, the API found the same activities as Subapp 1 in 126 searches covering the first visit, seven days and 17 filters, made by three students. Private bookings, campus blocks and ended or released bookings never appeared, and the activity preview matched Subapp 1 in 72 cases. The API differs only for filter values Subapp 1's form never sends, such as an unknown programme or a building without its campus: Subapp 1 drops them, and the API applies them as sent, as the contract says
- [X] Two students joining for the last seat get one Joined and one 409. A repeated Join changes nothing. Result: on throwaway databases, two students sent Join for the last seat at the same moment in 10 rounds, and every round gave one `Joined` and one 409 `Full`, with the seats never over capacity. Three students for the last two seats gave two `Joined` and one `Full` in all 5 rounds. A repeated Join answered `AlreadyMember` and kept the join time. The same 30 joins, in the same order, gave the same results in both apps and left the same member rows, and the Members tab matched Subapp 1 in 174 comparisons, before and after the joins
- [X] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom. Result (headless Edge, against a throwaway API): 43 scripted checks passed on Join a room, Filter activities, the preview, joining and the Members tab, as a guest, a member, a non-member and an invitee. They cover the filters, the empty, load-error and end-before-start states, Conflict and Full with focus on the banner, the closed and not-found pages, and the hand-over from the booking page to the preview. Join activity works with Enter and Space, and focus stays on Find activities and on the chosen tab. Each page matched its Figma frame at 390, 768 and 1440px. No page scrolls sideways at 720px (200% zoom) or 320px. Not tested yet: a screen reader. Join a room had the same heading focus fault as Book a room, fixed in the layout ([spec 03](03-rooms-bookings.md#checks)). @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] Independent owner review, testing and debugging. Result: @Tammzz reviewed, tested and debugged the client task and @Bhavan the API task, by hand
