# Spec 06: Booking chat

Owners:

* @Bhavan — [S06T01](#s06t01), [S06T02](#s06t02), [S06T04](#s06t04)
* @Tammzz — [S06T03](#s06t03)

Status: In progress

Branches: `feature/booking-chat` supplied message validation and data access, and `feature/chat-operations` supplied chat operations and permissions. Both are merged

Integration: Message validation and data access merged through PR #26 (`4371235`); chat operations and permissions through PR #27 (`0aa3b96`). MVC and checks remain unfinished

Outstanding: [S06T03 and S06T04](#work) and the [checks](#checks)

## Scope

Implement booking chat for the full MVC app, following the [phase allocation](../../docs/planning/phase-02.md#task-allocation). Build on spec 02's Message storage, spec 05's participant data access and spec 03's identity/access handling. Designs remain under [S01T09](01-shared-design.md#s01t09).

## Requirements and contracts

- Active members may read the booking's chat and send messages before/during the booking. Only the author can edit/delete their messages while they have writing access
- Checked-out former members retain read-only chat. Successful re-entry restores writing access. After scheduled or early ending, authorised members can read but nobody can send, edit or delete messages
- Pending invitees, guests and unrelated students do not gain chat access through a preview or a guessed booking/message ID
- Derive the sender from signed-in identity. Use server UTC for `SentUtc`/`EditedUtc` and display campus time. Never trust a submitted sender or timestamp
- Trim spaces and line breaks at both ends before checking or saving. Refuse blank messages with “Write a message before sending.” and messages over 500 characters with “Use 500 characters or fewer.” Edits follow the same rules; Delete removes a message instead of an empty edit. Check in both the input model and the service, and set `maxlength="500"` on the composer. No migration ([D14](../../docs/reviews/chat-messages-review.md#d14)). Encode message text in Razor and keep the typed text after a refused message
- Load chat by BookingId, ordered by SentUtc then MessageId. Edit and delete check both the BookingId and MessageId and the author. Set SentUtc on insert and EditedUtc on edit
- Run membership/ending checks and the message save in the shared transaction, so a simultaneous check-out or ending cannot let a message save after access is lost
- Use async data access. Check booking membership, authorship and ending state on each write so an old page cannot bypass a check-out or ending
- Preserve messages when a Student is deleted, displaying Deleted user for cleared links. Cancel booking deletes its chat for everyone under D09. Reuse the relationships from spec 02

Read operations take a booking and signed-in student. Writes also take message content or a message ID. Handle success, validation failure, missing booking/message, denied access and read-only booking, following spec 05's [operation results](05-participation-attendance.md#operations-and-results). An unexpected save failure shows the Something went wrong page, as in [spec 04](04-booking-management.md#cancellation-and-failure-feedback). A failed save must not display a fake persisted message.

S06T01 adds `MessageValidator` and `IMessageRepository`. `MessageValidator.Normalise` turns each `\r\n` into `\n` and trims the ends, so a line break counts as one character, as it does for the composer's `maxlength`. `Validate` returns `BlankError`, `TooLongError` or null. `MaxLength` and the two error texts are constants, so the chat input model ([S06T03](#s06t03)) can reuse them, for example `[Required(ErrorMessage = MessageValidator.BlankError)]`. `[StringLength]` would count each posted line break as two characters, so the input model should check the length with `MessageValidator.Validate` instead, as proposed in the [message validation review](../../docs/reviews/chat-messages-review.md#d14). `IMessageRepository` provides `GetMessagesForBooking`, `FindMessage`, `AddMessage`, `EditMessage`, `DeleteMessage` and `StartTransaction`. It never checks membership, authorship or ending; [S06T02](#s06t02) does that inside one transaction.

S06T02 adds `IMessageService`. Each method takes the signed-in student's ID and the server time, never values from a form.

| Call                                                               | Behaviour                                                                                                                                                                                                                                      |
| ------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `GetChat(bookingId, studentId, nowUtc)`                            | Saves nothing except a release that is due (see below). Returns a `BookingChat`: the student's `ChatAccess`, and the messages oldest first when they may read them. `CanRead`, `CanWrite` and `CanChange(message)` tell the page what to show. |
| `TrySendMessage(bookingId, studentId, content, nowUtc)`            | In one transaction: check access, then the text with `MessageValidator`, then save the normalised text with `nowUtc` as `SentUtc`.                                                                                                             |
| `TryEditMessage(bookingId, messageId, studentId, content, nowUtc)` | In one transaction: check access, find the message in this booking, check the author and the text, then save it with `nowUtc` as `EditedUtc`.                                                                                                  |
| `TryDeleteMessage(bookingId, messageId, studentId, nowUtc)`        | In one transaction: check access, find the message in this booking and check the author, then delete it.                                                                                                                                       |

Reading and every write use the same access rule:

| The student's row     | Booking open         | Booking ended   |
| --------------------- | -------------------- | --------------- |
| None, Private booking | `Hidden` (404)       | `Hidden` (404)  |
| None, Public booking  | `Denied` (403)       | `Denied` (403)  |
| Unexpired invitation  | `Denied` (403)       | `Denied` (403)  |
| Joined                | `CanWrite`           | `ReadOnlyEnded` |
| CheckedOut            | `ReadOnlyCheckedOut` | `ReadOnlyEnded` |

An expired invitation counts as no row, as in the activity preview. The ending comes from `ParticipationRules.IsOpen`, which uses the actual ending time stored by [S05T07](05-participation-attendance.md#s05t07). The chat page and every write run its due-release check first, so a release that is due is saved before BookingEnded is returned.

The writes return `Sent`, `Edited`, `Deleted`, `Blank`, `TooLong`, `BookingNotFound`, `MessageNotFound`, `AccessDenied`, `CheckedOut` or `BookingEnded`. Access is checked before the text, so a hidden booking always gives `BookingNotFound`.

Notes for the chat pages ([S06T03](#s06t03)):

- `Hidden`, `BookingNotFound` and `MessageNotFound` show 404. `Denied` and `AccessDenied` show 403
- `Blank` and `TooLong` show `MessageValidator.BlankError` or `TooLongError` under the composer and keep the typed text
- After `CheckedOut` or `BookingEnded`, show the chat again. `GetChat` then returns the read-only access, so the page shows its read-only state
- Show Edit and Delete only where `CanChange(message)` is true. The writes check the author again
- A repeated Delete returns `MessageNotFound`

MVC follows S01T09 at all three widths, using typed models and antiforgery protection. Keep entered text on recoverable errors. Show empty chat, unavailable chat and read-only states.

## Work

- [X] <a id="s06t01"></a> 🟢 **S06T01** — Implement message data access and validation (depends on [S02T05](02-data-foundation.md#s02t05) · decisions [D14](../../docs/reviews/README.md#p02-d14), [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s06t02"></a> 🟢 **S06T02** — Implement chat operations and permissions (depends on [S06T01](#s06t01), [S05T03](05-participation-attendance.md#s05t03), [S05T02](05-participation-attendance.md#s05t02) · decision [D18](../../docs/reviews/README.md#p02-d18))
- [ ] <a id="s06t03"></a> 🟢 **S06T03** — Build chat views/controllers (depends on [S01T09](01-shared-design.md#s01t09), [S03T04](03-accounts-profiles.md#s03t04), [S03T05](03-accounts-profiles.md#s03t05))
- [ ] <a id="s06t04"></a> 🟠 **S06T04** — Verify chat and historical access (depends on [S06T02](#s06t02), [S06T03](#s06t03))

## Checks

- [ ] Saved messages reload in time order with the correct sender and campus-time display. Updates/deletions persist. Result so far: on a throwaway database, a chat reloaded oldest first, with equal times by the lower ID, and each message had its sender. An edit kept the new text and its edit time, and a delete removed only that message. Through the service, a sent message had the signed-in student as sender and the given server time as SentUtc, and an edit kept SentUtc. Still to check: campus-time display, once the chat page exists
- [ ] Another student cannot edit/delete an author's message. Guests, pending invitees and unrelated students cannot read/write chat through direct requests. Result so far: on a throwaway database, the service refused another student's edit and delete, including a deleted user's message, and an edit through another booking's ID. Pending invitees and unrelated students got no messages and could not write. Pending invitees got 403, because they can see the booking's preview. Unrelated students got 404 for a Private booking and 403 for a Public one. Still to check: the same through the chat pages, and signed-out guests (S06T03)
- [ ] Check-out makes chat read-only, re-entry restores writing, and ending rejects all writes, including edits/deletes from old pages. Result so far: on a throwaway database, a checked-out member could read but not send, edit or delete, and could write again after rejoining. After the end, every send, edit and delete was refused. A send from a page loaded before check-out was refused, and a send that started while a check-out was saving waited for it and was refused. Still to check: with Tara's check-out and ending (S05T06, S05T07) and from the chat page
- [ ] D14 validation is applied on the server. HTML/script-like content is displayed as text, and recoverable failures retain the submitted text without showing false success. Result so far: MessageValidator trims only the ends, refuses blank text and more than 500 characters after trimming (an emoji counts as two), and keeps HTML as typed. A line break posted as \r\n is saved as \n and counts as one character, so 491 letters and 9 line breaks are allowed. The message service checks the text again and saves nothing when it is refused. Still to check: a message near the limit with line breaks sent from the composer, and display and kept text on the chat page (S06T03)
- [ ] Student deletion retains messages with Deleted user. Booking cancellation removes only that booking's chat. Result so far: deleting a student's account kept their message and its text with no sender, and deleting a booking removed only its chat. Through profile deletion (S03T09), the student's messages also stayed with no sender. Through Cancel booking (S04T05), on a throwaway database, cancelling a booking deleted its 2 messages and kept another booking's message. Still to check: that the chat page shows Deleted user for these messages (S06T03)
- [ ] Empty, failed-load and read-only states work across mobile/tablet/desktop, with keyboard focus and accessible feedback
- [ ] Each contributor independently reviews, tests and debugs their work
