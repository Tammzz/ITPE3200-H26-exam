# Spec 03: Rooms and bookings

Owners:

* @Bhavan — [S03T01](#s03t01), [S03T02](#s03t02)
* @Tammzz — [S03T03](#s03t03), [S03T04](#s03t04)

Status: In progress

Branches: `feature/api-rooms` (@Bhavan) supplied the room and option endpoints ([S03T01](#s03t01)), and `feature/api-bookings` (@Bhavan) the booking endpoints ([S03T02](#s03t02)). The client pages are planned on `feature/client` (@Tammzz)

Integration: The room and option endpoints merged to `main` through PR #47 at `8d735d7`, and the booking endpoints through PR #48 at `6898cab`

Outstanding: The booking pages, My bookings and the Dashboard ([S03T03](#s03t03), [S03T04](#s03t04)). See [Work](#work)

## Scope

Book a room, the booking page's Overview, editing and cancelling a booking, My bookings and the Dashboard in Subapp 2. The rules are Subapp 1's, in [Phase 02 spec 04](../phase-02/04-booking-management.md). Invitations on the booking form follow in [spec 06](06-invitations.md).

## Requirements and contracts

### Room and option endpoints (S03T01)

- `GET /api/rooms` (search with Subapp 1's filters, each room with the chosen day's timeline), `/api/rooms/{id}` and `/api/rooms/{id}/availability`, from `RoomRepository`. Read-only. Guests can use them, without activity or student details.
- `GET /api/options/rooms`, `/api/options/locations` and `/api/options/activities` for the time slots and default selection, seats and equipment, campuses, buildings and floors, and programmes and courses, so the client keeps no copies of the lists.

### Booking endpoints (S03T02)

- `POST /api/bookings`, `POST /api/bookings/check` for Review booking, `GET`, `PUT`, `DELETE /api/bookings/{id}` and `GET /api/bookings?tab=`, through `BookingService`, `BookingAccessService` and `GetBookings`. The Dashboard has no endpoint of its own: it is built from these lists, the profile and the invitations.
- The organiser always comes from the token. Create and edit return the same results as in Subapp 1, including `OrganiserBusy` and `RoomOrTimeChangeRefused`, mapped to status codes. Cancel uses `TryCancelBooking` and is refused once the booking has started.

### Booking pages (S03T03)

Room search with its filters, the timeline, room details with the floor plan, the booking form steps and Review booking, the confirmation, the booking page's Overview tab, Edit booking with its refused and locked states, and Cancel booking with its dialog. The form sends the campus date and times, and the API converts them to UTC. React state carries the form between steps. A guest who picks a room signs in and comes back to the same room, date and time.

### My bookings and Dashboard (S03T04)

My bookings with its Upcoming and Past tabs and search, and the Dashboard with the next booking. The pages follow the approved designs and Subapp 1's empty states and wording.

## Work

- [X] <a id="s03t01"></a> 🟢 **S03T01** — Add the room and option endpoints (depends on [S01T01](01-foundation.md#s01t01))
- [X] <a id="s03t02"></a> 🟢 **S03T02** — Add the booking endpoints: create, read, edit, cancel, lists and Dashboard (depends on [S01T01](01-foundation.md#s01t01), [S02T01](02-accounts-authentication.md#s02t01))
- [ ] <a id="s03t03"></a> 🟢 **S03T03** — Build Book a room, the booking form, the booking page's Overview, Edit booking and Cancel booking (depends on [S02T02](02-accounts-authentication.md#s02t02), [S03T01](#s03t01), [S03T02](#s03t02))
- [ ] <a id="s03t04"></a> 🟢 **S03T04** — Build My bookings and the Dashboard (depends on [S02T02](02-accounts-authentication.md#s02t02), [S03T02](#s03t02))

## Checks

- [X] Each endpoint returns the status from the shared mapping for every result: clash, organiser busy, refused change, already started, not found and access denied. Result: on throwaway databases, every room and booking endpoint gave each result its status and name from `ResultStatus`. That covers 409 for a clash, a busy organiser or member, a refused room or time change, a started booking and an ended one, 404 for an unknown room and a hidden booking, 403 for a student who doesn't organise the booking, and 400 with Subapp 1's messages for invalid fields. No refusal saved or deleted anything
- [ ] A booking saved in the client shows the same room and campus times on the booking page, in My bookings and in Subapp 1's rules. Result so far: on throwaway databases with the same seed, the API's My bookings and booking page matched Subapp 1 for all five demo accounts: 47 lists, 70 booking pages and 9 edit forms gave the same bookings, campus times, texts, buttons and refusals. The pages come with [S03T03](#s03t03) and [S03T04](#s03t04)
- [ ] Room search, the timeline and room details match Subapp 1 for the same filters and date. Result so far: on throwaway databases with the same seed, the API gave the same rooms, free states and timeline blocks as Subapp 1 for 37 room searches and 30 room pages. It differs only for filter values Subapp 1's form never sends, such as a building without its campus: Subapp 1 drops them, and the API applies them as sent, as the contract says. The pages come with S03T03
- [ ] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom
- [ ] Independent owner review, testing and debugging
