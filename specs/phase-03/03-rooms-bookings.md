# Spec 03: Rooms and bookings

Owners:

* @Bhavan — [S03T01](#s03t01), [S03T02](#s03t02)
* @Tammzz — [S03T03](#s03t03), [S03T04](#s03t04)

Status: Implemented

Branches: `feature/api-rooms` (@Bhavan) supplied the room and option endpoints ([S03T01](#s03t01)), and `feature/api-bookings` (@Bhavan) the booking endpoints ([S03T02](#s03t02)). The client pages ([S03T03](#s03t03), [S03T04](#s03t04)) were built on `feature/client` (@Tammzz)

Integration: The room and option endpoints merged to `main` through PR #47 at `8d735d7`, the booking endpoints through PR #48 at `6898cab`, and the client pages through PR #54

Outstanding: None in this spec. Invite students on the booking form and the invitation lists came with [spec 06](06-invitations.md), the attendance card with End booking with [spec 07](07-attendance-ending.md), and the Members and Chat tabs with [spec 04](04-activities-joining.md) and [spec 05](05-chat.md)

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

### What the client pages do

- **Addresses.** Subapp 1's in lower case: `/rooms`, `/rooms/filters`, `/rooms/details/{id}`, `/bookings/create`, `/bookings/review`, `/bookings/confirmation/{id}`, `/bookings/details/{id}`, `/bookings/delete/{id}` (the Cancel booking dialog over the Overview), `/bookings/edit/{id}` and `/bookings`. Book a room, the filters and the room page are open to guests.
- **The search lives in the address.** Date, times, filters, Vacant only, the page of room columns, the calendar month and the selected room, so every state has its own address and Back works. Missing or unusable values get Subapp 1's defaults, and filters that can't match are dropped.
- **The date and time rules run in the client first,** with Subapp 1's messages and banners (`bookingTime.ts`), then in the API. Continue to booking asks the API whether the room is free, and Review booking runs `POST /api/bookings/check`.
- **The form between the steps** is kept in memory (`BookingDraftContext`), never in storage. Change room and the room link take it along, Cancel brings it back as it was, and signing out clears it. After a reload, Book a room, the room page and Check your booking show Subapp 1's "no longer valid" page, and Change room on Edit booking shows "Booking draft unavailable".
- **A guest** who picks a room goes to Sign in with the form as the page to return to. Sign in and Create your account then say "… to continue with A-204, Thu, 1 Oct 2026 14:00–16:00. Nothing is reserved yet."
- **Refusals** show Subapp 1's sentences: a busy organiser opens Date & time with Cancel, a clash at Confirm offers another room or time with the draft kept, and Edit booking shows the clash and refused-change banners. A started booking keeps its room and time, with the information banner.
- **Added by later tasks.** PR #55 added the tab row with the Members and Chat tabs ([S04T02](04-activities-joining.md#s04t02), [S05T02](05-chat.md#s05t02)), and a non-member gets the activity preview in place of the Overview. PR #56 added Invite students on the form, the Invitations tab and the invitation preview for a pending invitee ([S06T02](06-invitations.md#s06t02)), and the attendance card with End booking ([S07T02](07-attendance-ending.md#s07t02)). Edit booking is now Primary only while the card has no action.

## Work

- [X] <a id="s03t01"></a> 🟢 **S03T01** — Add the room and option endpoints (depends on [S01T01](01-foundation.md#s01t01))
- [X] <a id="s03t02"></a> 🟢 **S03T02** — Add the booking endpoints: create, read, edit, cancel, lists and Dashboard (depends on [S01T01](01-foundation.md#s01t01), [S02T01](02-accounts-authentication.md#s02t01))
- [X] <a id="s03t03"></a> 🟢 **S03T03** — Build Book a room, the booking form, the booking page's Overview, Edit booking and Cancel booking (depends on [S02T02](02-accounts-authentication.md#s02t02), [S03T01](#s03t01), [S03T02](#s03t02))
- [X] <a id="s03t04"></a> 🟢 **S03T04** — Build My bookings and the Dashboard (depends on [S02T02](02-accounts-authentication.md#s02t02), [S03T02](#s03t02))

## Checks

- [X] Each endpoint returns the status from the shared mapping for every result: clash, organiser busy, refused change, already started, not found and access denied. Result: on throwaway databases, every room and booking endpoint gave each result its status and name from `ResultStatus`. That covers 409 for a clash, a busy organiser or member, a refused room or time change, a started booking and an ended one, 404 for an unknown room and a hidden booking, 403 for a student who doesn't organise the booking, and 400 with Subapp 1's messages for invalid fields. No refusal saved or deleted anything
- [X] A booking saved in the client shows the same room and campus times on the booking page, in My bookings and in Subapp 1's rules. Result: on throwaway databases with the same seed, the API's My bookings and booking page matched Subapp 1 for all five demo accounts: 47 lists, 70 booking pages and 9 edit forms gave the same bookings, campus times, texts, buttons and refusals. In the client (headless Edge against a throwaway API), a booking made for 18:00–20:00 showed 18:00–20:00 on Check your booking, Room reserved, the booking page and Edit booking, and the seed bookings showed their campus times in My bookings and on the Dashboard
- [X] Room search, the timeline and room details match Subapp 1 for the same filters and date. Result: on throwaway databases with the same seed, the API gave the same rooms, free states and timeline blocks as Subapp 1 for 37 room searches and 30 room pages. It differs only for filter values Subapp 1's form never sends, such as a building without its campus: Subapp 1 drops them, and the API applies them as sent, as the contract says. In the client, Book a room, the filters page and the room page draw the API's rooms and blocks, and match their Figma frames at 390, 768 and 1440px. Not compared with Subapp 1 page by page yet. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom. Result (headless Edge, against a throwaway API): 79 scripted checks passed on the journeys and refusals, from Book a room to Cancel booking, My bookings and the Dashboard, as a guest and as a student. Each page matched its Figma frame at 390, 768 and 1440px, apart from the parts listed for later tasks. Enter works on Select room and Continue to booking, focus moves to each new page's heading, stays on a changed Start, returns to Cancel booking when the dialog closes and goes to the search field after Clear search. No page scrolls sideways at 720px (200% zoom) or 320px. Not tested yet: a screen reader. Fixed after @Bhavan's manual check: Book a room lost its heading focus once its data loaded, because the full page replaced the loading view and its heading, so the next Tab started in the header. The layout now gives the new heading focus. Checked in headless Edge with Enter on each header link: the old code left focus on the page body on Book a room and Join a room, the fix puts it on the heading on every page. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] Independent owner review, testing and debugging. Result: @Tammzz reviewed, tested and debugged the client tasks and @Bhavan the API tasks, by hand
