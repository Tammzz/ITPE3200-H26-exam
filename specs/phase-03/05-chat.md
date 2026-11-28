# Spec 05: Booking chat

Owners:

* @Bhavan — [S05T01](#s05t01)
* @Tammzz — [S05T02](#s05t02)

Status: In progress

Branches: `feature/api-chat` (@Bhavan) supplied the message endpoints ([S05T01](#s05t01)). The client pages are planned on `feature/client` (@Tammzz)

Integration: The message endpoints merged to `main` through PR #50 at `e1f0ea3`

Outstanding: The Chat tab in the client ([S05T02](#s05t02)). See [Work](#work)

## Scope

The booking page's Chat tab in Subapp 2: reading, sending, editing and deleting messages, and the read-only states. The rules are Subapp 1's, in [Phase 02 spec 06](../phase-02/06-booking-chat.md).

## Requirements and contracts

### Message endpoints (S05T01)

- `GET`, `POST /api/bookings/{id}/messages` and `PUT`, `DELETE /api/bookings/{id}/messages/{messageId}` through `MessageService`.
- The response for `GET` includes the student's chat access, so the page knows whether to show the composer, the read-only notice or nothing. Blank and too-long messages are 400 with Subapp 1's messages. Checked-out and ended are 409. Someone else's message is 403.

### Chat tab (S05T02)

The message list, the composer, editing and deleting own messages with the message menu, and the read-only, empty and load-error states. Messages are rendered as text, never as HTML.

## Work

- [X] <a id="s05t01"></a> 🟢 **S05T01** — Add the message endpoints (depends on [S01T01](01-foundation.md#s01t01), [S02T01](02-accounts-authentication.md#s02t01))
- [ ] <a id="s05t02"></a> 🟠 **S05T02** — Build the Chat tab (depends on [S04T02](04-activities-joining.md#s04t02), [S05T01](#s05t01))

## Checks

- [X] Only members can write while the booking is open. Former members and ended bookings get read-only chat, and others get 403 or 404. Result: on throwaway databases with the same seed, 15 added bookings covering each chat state and 15 added messages, the API's chat matched Subapp 1's Chat tab in 174 comparisons for three students, before and after the writes. The messages, their order, the sender lines, Edit and Delete, the read-only notices, the empty states and the composer were the same. The same 38 sends, edits and deletes gave the same results in both apps and left the same messages. Members of open bookings could write. Checked-out members and ended, ended early or released bookings got the read-only chat, and writes there were 409. Invitees and non-members of Public bookings got 403, and hidden, unknown and campus-block bookings 404. Someone else's message was 403, and a message reached through another booking's address 404. The apps differ only for blank text from a student who can no longer write: the API answers 409, while Subapp 1 checks the text first and shows the read-only chat
- [ ] A message containing HTML or a script shows as plain text. Result so far: the API saved a message with `<script>` and `<b>` tags and returned it unchanged, as text. The Chat tab comes with [S05T02](#s05t02)
- [ ] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom
- [ ] Independent owner review, testing and debugging
