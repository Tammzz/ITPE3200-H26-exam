# Spec 05: Booking chat

Owners:

* @Bhavan — [S05T01](#s05t01)
* @Tammzz — [S05T02](#s05t02)

Status: Implemented

Branches: `feature/api-chat` (@Bhavan) supplied the message endpoints ([S05T01](#s05t01)). The Chat tab ([S05T02](#s05t02)) was built on `feature/client` (@Tammzz)

Integration: The message endpoints merged to `main` through PR #50 at `e1f0ea3`, and the Chat tab through PR #55

Outstanding: None in this spec. Rejoin, which makes a checked-out member's chat writable again, came with the attendance card in [spec 07](07-attendance-ending.md)

## Scope

The booking page's Chat tab in Subapp 2: reading, sending, editing and deleting messages, and the read-only states. The rules are Subapp 1's, in [Phase 02 spec 06](../phase-02/06-booking-chat.md).

## Requirements and contracts

### Message endpoints (S05T01)

- `GET`, `POST /api/bookings/{id}/messages` and `PUT`, `DELETE /api/bookings/{id}/messages/{messageId}` through `MessageService`.
- The response for `GET` includes the student's chat access, so the page knows whether to show the composer, the read-only notice or nothing. Blank and too-long messages are 400 with Subapp 1's messages. Checked-out and ended are 409. Someone else's message is 403.

### Chat tab (S05T02)

The message list, the composer, editing and deleting own messages with the message menu, and the read-only, empty and load-error states. Messages are rendered as text, never as HTML.

### What the Chat tab does

- **Address.** `/bookings/details/{id}?tab=chat`, keeping `from=`. "Delete message?" has its own address, `/bookings/{id}/messages/{messageId}/delete`, as Cancel booking has, so Back closes it.
- **Messages are React text,** never HTML, so tags and scripts show as typed. Line breaks are kept. Each campus day has its heading ("Thursday, 1 October"), and the sender line reads "Name (you) · 12:41 · Edited". A deleted account shows as "Deleted user".
- **Refresh.** The chat is read when the tab opens and again after each send, edit and delete, which also brings in the other members' new messages. As in Subapp 1 there is no timer. The answer to each write shows straight away, so a failed read afterwards never hides it.
- **Composer.** A visually hidden "Message" label, a box that grows to about five lines and then scrolls, and an icon-only Send. The client checks the text first with Subapp 1's messages ("Write a message before sending.", "Use 500 characters or fewer."), and the API checks again. After a send, the box is empty and keeps focus, and screen readers hear "Message sent."
- **Message menu.** Your own message is a menu button. A click, Enter or Space opens Edit and Delete with focus on Edit. The arrow keys, Home and End move between them, Escape or a click outside closes the menu and returns focus to the message, and Tab closes it.
- **Edit** puts the form in the message's place with its text, focused. Save shows "Edited" and returns focus to the message. Cancel and Escape return focus without saving. Saving an emptied message shows "Write a message before sending."
- **Delete** opens the dialog with the message in quotes. Keep message and Escape return focus to the message. Delete message shows "Message deleted" at the top of the tab, and focus goes to the composer.
- **Read-only and other states.** A checked-out member or an ended booking gets Subapp 1's information note, no composer and no menu. An empty chat says "No messages yet" with the note for writers or readers. A failed read shows "We couldn’t load messages" with Try again. A write refused with 409 reads the chat again, which then shows the note, and focus moves to it. A message from another booking or a deleted one shows Not found, and someone else's message Access denied.
- **Styles.** `site.css` adds `button.chat-bubble` and `button.menu-item`, because the client's message and menu items are buttons where Subapp 1's are links. The rules only set text alignment, the pointer and the item width, and they match nothing in Subapp 1.

## Work

- [X] <a id="s05t01"></a> 🟢 **S05T01** — Add the message endpoints (depends on [S01T01](01-foundation.md#s01t01), [S02T01](02-accounts-authentication.md#s02t01))
- [X] <a id="s05t02"></a> 🟢 **S05T02** — Build the Chat tab (depends on [S04T02](04-activities-joining.md#s04t02), [S05T01](#s05t01))

## Checks

- [X] Only members can write while the booking is open. Former members and ended bookings get read-only chat, and others get 403 or 404. Result: on throwaway databases with the same seed, 15 added bookings covering each chat state and 15 added messages, the API's chat matched Subapp 1's Chat tab in 174 comparisons for three students, before and after the writes. The messages, their order, the sender lines, Edit and Delete, the read-only notices, the empty states and the composer were the same. The same 38 sends, edits and deletes gave the same results in both apps and left the same messages. Members of open bookings could write. Checked-out members and ended, ended early or released bookings got the read-only chat, and writes there were 409. Invitees and non-members of Public bookings got 403, and hidden, unknown and campus-block bookings 404. Someone else's message was 403, and a message reached through another booking's address 404. The apps differ only for blank text from a student who can no longer write: the API answers 409, while Subapp 1 checks the text first and shows the read-only chat
- [X] A message containing HTML or a script shows as plain text. Result: the API saved a message with `<script>` and `<b>` tags and returned it unchanged, as text. In the client (headless Edge), a message with `<img onerror>`, `<b>` and `<script>` tags and a line break showed every tag as typed, over two lines. The chat held no `img`, `b` or `script` element, and neither script ran
- [X] The journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom. Result (headless Edge, against a throwaway API): 46 scripted checks passed on the Chat tab. They cover sending, the blank and too-long messages, the growing composer, the message menu by keyboard and pointer, editing with a blank edit and Escape, deleting with Keep message, Escape and the toast, Not found and Access denied for the dialog address, the ended note, both empty states, the load error with Try again, and Access denied for a non-member. Focus stays in the composer after a send, returns to the message after the menu, an edit or Keep message, and goes to the composer after a deletion. Each state matched its Figma frame at 390, 768 and 1440px. No page scrolls sideways at 720px (200% zoom) or 320px. Not tested yet: a screen reader, and the checked-out note in the browser (the same code path as the ended note). @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] Independent owner review, testing and debugging. Result: @Tammzz reviewed, tested and debugged the client task and @Bhavan the API task, by hand
