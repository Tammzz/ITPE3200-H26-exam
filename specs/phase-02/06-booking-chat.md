# Spec 06: Booking chat

Owners:

* @Bhavan — [S06T01](#s06t01), [S06T02](#s06t02), [S06T04](#s06t04)
* @Tammzz — [S06T03](#s06t03)

Status: Implemented

Branches: `feature/booking-chat` supplied message validation and data access, and `feature/chat-operations` supplied chat operations and permissions. `feature/mvc-pages` supplied the chat pages (S06T03). All three are merged. `docs/chat-verification` records the verification (S06T04)

Integration: Message validation and data access merged through PR #26 (`4371235`); chat operations and permissions through PR #27 (`0aa3b96`). The chat pages merged through PR #38 (`3829862`)

Outstanding: The team-wide review check. See [Checks](#checks)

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

## Chat pages (S06T03)

The Chat tab is the third tab on the booking page, after Overview and Members. Every address keeps `from=dashboard` (or `from=activities`, from S05T08) when the page was opened from the Dashboard or Join a room, so the back link and the button at the end of the tab ("Back to dashboard", "Back to activities" or "Back to My bookings") follow it. S05T08 changed "Back to Dashboard" to Figma's "Back to dashboard".

| Address                                           | What it does                                                                                                                            |
| ------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------- |
| `GET /Bookings/Details/{id}?tab=chat`             | The chat: messages by campus day, the read-only banner, the empty state or the load error, and the composer while the student can write |
| `POST /Bookings/{id}/Messages`                    | Send. Opens the chat again at the composer (`#chat-message`), which takes focus                                                         |
| `GET /Bookings/{id}/Messages/{messageId}/Edit`    | The chat with an edit form in place of the student's own message (`chat-editing`). The box takes focus                                  |
| `POST /Bookings/{id}/Messages/{messageId}/Edit`   | Save. Opens the chat at the message (`#message-{messageId}`), which takes focus                                                         |
| `GET /Bookings/{id}/Messages/{messageId}/Delete`  | The "Delete message?" dialog over the chat, built like the Cancel booking dialog. Keep message and Escape go back to the message        |
| `POST /Bookings/{id}/Messages/{messageId}/Delete` | Delete. Opens the chat with the "Message deleted" toast                                                                                 |

- **Access:** the page first runs the booking page check from [spec 03](03-accounts-profiles.md#booking-page-permissions-s03t10) (404 for a hidden booking, 403 for a pending invitee or a student who isn't a member), then `GetChat`. The edit and delete pages also need the message: 404 when it isn't in this booking, 403 when someone else wrote it, and the plain chat when the student can no longer write.
- **Form:** both forms post one field, `Message.Content`. `ChatMessageInput` checks it with `[Required]` and `MessageValidator.Validate`. The booking and message come from the address, and the sender and times from the server.
- **Results:** `Blank` and `TooLong` show the D14 message under the box and keep the typed text, even an emptied edit. `CheckedOut` and `BookingEnded` show the chat again in its read-only state with status 409, so a post from an old page is not mistaken for a success. 404 and 403 follow the notes above.
- **Load error:** only the chat read is caught. If `GetChat` fails, the tab shows "We couldn’t load messages" with Try again (status 500), and the error is logged. Sends, edits and deletes are not caught, so a failed write shows Something went wrong ([D11](../../docs/reviews/README.md#p02-d11)).
- **Message menu:** your own message is a link to its menu (`#message-menu-{id}`), which opens through CSS `:target` without JavaScript. With JavaScript it is a menu button (`aria-haspopup="menu"`, `aria-expanded`). Enter, Space or a click opens it with focus on Edit. The arrow keys, Home and End move between Edit and Delete. Escape or a click outside closes it and returns focus to the message. Tab out of it just closes it.
- **Message box:** a visually hidden "Message" label, `maxlength="500"` and an icon-only Send named "Send". The box grows with its text up to `size/composer-max-height` (144px) and then scrolls. Without JavaScript it stays one line high and scrolls. The edit box works the same way.

**Copy and differences from Figma**

- Figma only draws the empty chat for a student who can write ("Start the conversation with the other members."). A read-only empty chat says "Nobody has sent a message in this booking."
- Figma's chat masters use the Join a room example, so their last button reads "Back to activities". The booking page uses the back link's target instead, as on the Members tab.
- The edit form uses the same growing box as the composer, so a long message can be edited. Figma draws it as a one-line field.

## Work

- [X] <a id="s06t01"></a> 🟢 **S06T01** — Implement message data access and validation (depends on [S02T05](02-data-foundation.md#s02t05) · decisions [D14](../../docs/reviews/README.md#p02-d14), [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s06t02"></a> 🟢 **S06T02** — Implement chat operations and permissions (depends on [S06T01](#s06t01), [S05T03](05-participation-attendance.md#s05t03), [S05T02](05-participation-attendance.md#s05t02) · decision [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s06t03"></a> 🟢 **S06T03** — Build chat views/controllers (depends on [S01T09](01-shared-design.md#s01t09), [S03T04](03-accounts-profiles.md#s03t04), [S03T05](03-accounts-profiles.md#s03t05))
- [X] <a id="s06t04"></a> 🟢 **S06T04** — Verify chat and historical access (depends on [S06T02](#s06t02), [S06T03](#s06t03))

## Checks

- [X] Saved messages reload in time order with the correct sender and campus-time display. Updates/deletions persist. Result: on a throwaway database, a chat reloaded oldest first, with equal times by the lower ID, and each message had its sender. An edit kept the new text and its edit time, and a delete removed only that message. Through the service, a sent message had the signed-in student as sender and the given server time as SentUtc, and an edit kept SentUtc. Through the chat pages (S06T03, HTTP checks on a throwaway database): the messages showed oldest first under a campus-day heading ("Wednesday, 18 November"), each with its sender and campus time (UTC + 1 in November) and "(you)" on the student's own. A sent message was saved with the signed-in student and the server time, even when the post also carried a student ID and a time. An edit kept SentUtc, set EditedUtc and showed "· Edited", and a delete removed the message and showed "Message deleted" once
- [X] Another student cannot edit/delete an author's message. Guests, pending invitees and unrelated students cannot read/write chat through direct requests. Result: on a throwaway database, the service refused another student's edit and delete, including a deleted user's message, and an edit through another booking's ID. Pending invitees and unrelated students got no messages and could not write. Pending invitees got 403, because they can see the booking's preview. Unrelated students got 404 for a Private booking and 403 for a Public one. Through the chat pages (S06T03): a guest was sent to Sign in with the chat address as the return address, and a guest's send was sent to Sign in as well. A pending invitee got 403 for the chat and for a send. An unrelated student got 404 on a Private booking (for a send too, even a blank one) and 403 on a Public one. An unknown booking and a campus block gave 404. Another student's message gave 403 for the edit page, the delete dialog, Save and Delete, and a message from another booking gave 404, also when posted through that other booking's ID. A post without the antiforgery token gave 400. Nothing was saved by any refused request
- [X] Check-out makes chat read-only, re-entry restores writing, and ending rejects all writes, including edits/deletes from old pages. Result: on a throwaway database, a checked-out member could read but not send, edit or delete, and could write again after rejoining. After the end, every send, edit and delete was refused. A send from a page loaded before check-out was refused, and a send that started while a check-out was saving waited for it and was refused. Through the chat pages (S06T03), with the participant row set to CheckedOut in the database: the chat showed the checked-out banner with no composer and no message menu. Send, Save and Delete answered 409 with the read-only chat and saved nothing, and an old edit page opened the plain chat. Set back to Joined, the student could send again. On an ended booking the chat showed the ended banner and no composer, and a send or delete answered 409 and kept the messages. Through the attendance card and chat pages (S06T04), 101 HTTP checks passed on a throwaway database, with only the running bookings added directly. After a real check-out, the chat showed the checked-out banner with no composer and no message menu, and every message stayed readable. Send, Save and Delete from pages loaded before the check-out answered 409 and saved nothing, and the old edit and delete addresses opened the plain chat. After Rejoin the student could send again. When the organiser checked out, the earliest-joined member still checked in became organiser and could write, and the old organiser's chat was read-only. After End booking, a check-out that left one student, a release saved when the chat opened and the scheduled end, every member and former member saw the ended banner and could read every message. Every send, edit and delete from an old page answered 409 and saved nothing, and Rejoin was refused
- [X] D14 validation is applied on the server. HTML/script-like content is displayed as text, and recoverable failures retain the submitted text without showing false success. Result: MessageValidator trims only the ends, refuses blank text and more than 500 characters after trimming (an emoji counts as two), and keeps HTML as typed. A line break posted as \r\n is saved as \n and counts as one character, so 491 letters and 9 line breaks are allowed. The message service checks the text again and saves nothing when it is refused. Through the chat pages (S06T03): a blank message and 501 characters were refused with the D14 message under the box, the typed text was kept and nothing was saved. 491 letters and 9 posted line breaks were saved as 500 characters with no `\r`. An emptied or too long edit showed the same messages and changed nothing. HTML and a script tag in a message showed as text
- [X] Student deletion retains messages with Deleted user. Booking cancellation removes only that booking's chat. Result: deleting a student's account kept their message and its text with no sender, and deleting a booking removed only its chat. Through profile deletion (S03T09), the student's messages also stayed with no sender. Through Cancel booking (S04T05), on a throwaway database, cancelling a booking deleted its 2 messages and kept another booking's message. Through the chat page (S06T03), a message with no sender showed "Deleted user" with its time, and nobody could edit it (403)
- [X] Empty, failed-load and read-only states work across mobile/tablet/desktop, with keyboard focus and accessible feedback. Result (S06T03): the empty, load-error (500, with the Messages table hidden for one request), checked-out, ended and deleted-user states, the typed, blank, too-long, editing, edit-blank, menu and delete-dialog states were compared with the Figma masters at 390, 768 and 1440px and match, apart from the differences listed under [Chat pages](#chat-pages-s06t03). In headless Chrome, the menu opened with Enter, Space and a click, the arrow keys, Home and End moved between Edit and Delete, and Escape and an outside click closed it with focus back on the message. Focus came back to the composer after Send, to the message after Save and after Keep message (Escape), and to the dialog title on Delete. The page behind the dialog was inert. The message box was 44px for one line and stopped at 144px with a scroll bar. Without JavaScript the message link opened its menu. By hand (S06T04), in Chrome on Windows with Narrator: Narrator read each message's sender, time and text, the checked-out and ended banners, the blank and too-long errors and "Message deleted", and announced the message menu and the delete dialog. At 200% zoom, the chat, booking details and profile pages had nothing cut off or overlapping and no sideways scrolling. With the keyboard only, a message could be sent, edited and deleted, and an edit and a delete could be cancelled. The focus was always visible and landed in the expected place after each action. Nothing failed
- [ ] Each contributor independently reviews, tests and debugs their work
