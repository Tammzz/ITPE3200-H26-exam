# Spec 05: Booking chat

Owners:

* @Bhavan — [S05T01](#s05t01)
* @Tammzz — [S05T02](#s05t02)

Status: Planned

Branches: Not created. Planned: `feature/api` (@Bhavan) and `feature/client` (@Tammzz)

Integration: Not merged to `main`

## Scope

The booking page's Chat tab in Subapp 2: reading, sending, editing and deleting messages, and the read-only states. The rules are Subapp 1's, in [Phase 02 spec 06](../phase-02/06-booking-chat.md).

## Requirements and contracts

### Message endpoints (S05T01)

- `GET`, `POST /api/bookings/{id}/messages` and `PUT`, `DELETE /api/bookings/{id}/messages/{messageId}` through `MessageService`.
- The response for `GET` includes the student's chat access, so the page knows whether to show the composer, the read-only notice or nothing. Blank and too-long messages are 400 with Subapp 1's messages. Checked-out and ended are 409. Someone else's message is 403.

### Chat tab (S05T02)

The message list, the composer, editing and deleting own messages with the message menu, and the read-only, empty and load-error states. Messages are rendered as text, never as HTML.

## Work

- [ ] <a id="s05t01"></a> 🟢 **S05T01** — Add the message endpoints (depends on [S01T01](01-foundation.md#s01t01), [S02T01](02-accounts-authentication.md#s02t01))
- [ ] <a id="s05t02"></a> 🟠 **S05T02** — Build the Chat tab (depends on [S04T02](04-activities-joining.md#s04t02), [S05T01](#s05t01))

## Checks

- [ ] Only members can write while the booking is open. Former members and ended bookings get read-only chat, and others get 403 or 404
- [ ] A message containing HTML or a script shows as plain text
- [ ] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom
- [ ] Independent owner review, testing and debugging
