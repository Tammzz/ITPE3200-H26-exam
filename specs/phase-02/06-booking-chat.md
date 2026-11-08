# Spec 06: Booking chat

Owners:

* @Bhavan — message data access, validation and chat operations
* @Tammzz — MVC views, controllers and integration

Status: Planned

Branches: Not created

Integration: Not merged to `main`

## Scope

Implement booking chat for the full MVC app, following the [phase allocation](../../docs/planning/phase-02.md#task-allocation). Build on spec 02's Message storage, spec 05's participant data access and spec 03's identity/access handling. Designs remain under [S01T09](01-shared-design.md#s01t09).

## Requirements and contracts

- Active members may read the booking's chat and send messages before/during the booking. Only the author can edit/delete their messages while they have writing access
- Checked-out former members retain read-only chat. Successful re-entry restores writing access. After scheduled or early ending, authorised members can read but nobody can send, edit or delete messages
- Pending invitees, guests and unrelated students do not gain chat access through a preview or a guessed booking/message ID
- Derive the sender from signed-in identity. Use server UTC for `SentUtc`/`EditedUtc` and display campus time. Never trust a submitted sender or timestamp
- D14 must settle blank content and maximum length before validation is implemented. The commented 500-character example is not a chosen limit. Encode message text in Razor and show usable validation/save errors
- Use async data access and chronological ordering. Check booking membership, authorship and ending state on each write so an old page cannot bypass a check-out or ending
- Preserve messages when a Student is deleted, displaying Deleted user for cleared links. Cancel booking deletes its chat for everyone under D09. Reuse the relationships from spec 02

Read operations take a booking and signed-in student. Writes also take message content or a message ID. Handle success, validation failure, missing booking/message, denied access, read-only booking and save failure. A failed save must not display a fake persisted message.

MVC follows S01T09 at all three widths, using typed models and antiforgery protection. Keep entered text on recoverable errors. Show empty chat, unavailable chat and read-only states.

## Work

- [ ] <a id="s06t01"></a> 🟠 **S06T01** — Implement message data access and validation (depends on [S02T05](02-data-foundation.md#s02t05) · decisions [D14](../../docs/reviews/README.md#p02-d14), [D18](../../docs/reviews/README.md#p02-d18))
- [ ] <a id="s06t02"></a> 🟠 **S06T02** — Implement chat operations and permissions (depends on [S06T01](#s06t01), [S05T03](05-participation-attendance.md#s05t03), [S05T02](05-participation-attendance.md#s05t02) · decision [D18](../../docs/reviews/README.md#p02-d18))
- [ ] <a id="s06t03"></a> 🟠 **S06T03** — Build chat views/controllers (depends on [S01T09](01-shared-design.md#s01t09), [S03T04](03-accounts-profiles.md#s03t04), [S03T05](03-accounts-profiles.md#s03t05))
- [ ] <a id="s06t04"></a> 🟠 **S06T04** — Verify chat and historical access (depends on [S06T02](#s06t02), [S06T03](#s06t03))

## Checks

- [ ] Saved messages reload in time order with the correct sender and campus-time display. Updates/deletions persist
- [ ] Another student cannot edit/delete an author's message. Guests, pending invitees and unrelated students cannot read/write chat through direct requests
- [ ] Check-out makes chat read-only, re-entry restores writing, and ending rejects all writes, including edits/deletes from old pages
- [ ] D14 validation is applied on the server. HTML/script-like content is displayed as text, and recoverable failures retain the submitted text without showing false success
- [ ] Student deletion retains messages with Deleted user. Booking cancellation removes only that booking's chat
- [ ] Empty, failed-load and read-only states work across mobile/tablet/desktop, with keyboard focus and accessible feedback
- [ ] Each contributor independently reviews, tests and debugs their work

## Open decisions

| Decision and review                                                                               | Team response needed                                   | Blocks                                                                         |
| ------------------------------------------------------------------------------------------------- | ------------------------------------------------------ | ------------------------------------------------------------------------------ |
| [D14 · Message validation](../../docs/reviews/README.md#p02-d14) — Needs proposal                 | @Bhavan/@Tammzz                                        | Blank content, maximum length and field feedback in S06T01                     |
| [D18 · Backend implementation details](../../docs/reviews/backend-contracts-review.md#d18) — Open | @Bhavan and @Tammzz, with @Tara for ending integration | Message operation results and atomic membership/ending checks in S06T01–S06T02 |
