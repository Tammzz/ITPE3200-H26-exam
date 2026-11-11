# Chat messages

Status: Approved

Specs: [06: Booking chat](../../specs/phase-02/06-booking-chat.md), [01: Shared design](../../specs/phase-02/01-shared-design.md)

Decision: [P02-D14](README.md#p02-d14)

<a id="d14"></a>

## D14 · Message validation

Concerns: @Bhavan, @Tammzz

### Current behaviour

`Message.Content` is a string with no required rule and no length limit. A comment in the model suggests 500 characters, but no limit has been chosen. SQLite stores it as TEXT, which has no length limit either. Nothing validates messages yet, because chat data access ([S06T01](../../specs/phase-02/06-booking-chat.md#s06t01)) is not built.

### Rules

- Remove spaces and line breaks at the start and end of a message before checking or saving it. Keep the rest as typed ([S06T01](../../specs/phase-02/06-booking-chat.md#s06t01)).
- A message that is blank after trimming is refused with “Write a message before sending.”
- A message can be at most 500 characters after trimming. A longer one is refused with “Use 500 characters or fewer.”, matching the booking title and description errors. Most emoji count as two or more characters, because .NET and the browser both count UTF-16 code units.
- Editing follows the same rules. A message cannot be edited to blank, Delete removes it instead.
- A refused message stays in the composer so the author can fix it ([S06T03](../../specs/phase-02/06-booking-chat.md#s06t03)).
- Messages are stored as typed. Razor encodes them on display, so HTML or script shows as plain text. Nothing is stripped.

### Backend work

[S06T01](../../specs/phase-02/06-booking-chat.md#s06t01) implements these checks.

- The chat input model has `[Required]` and `[StringLength(500)]`, with the error messages above. The composer field has `maxlength="500"`, which stops typing past the limit without JavaScript.
- The message service trims and checks the content again before saving, so an edited form cannot skip the rules. A refused message returns a validation result and saves nothing.
- No entity change and no migration. A `[MaxLength(500)]` attribute on `Message.Content` would add a migration that changes nothing in SQLite, so it is optional.
- Repeated or simultaneous sends are separate messages. The rules do not change existing data, because no messages exist yet.

The text rules and message data access are implemented. The service check (S06T02) and the input model and composer (S06T03) are not built yet.

Line breaks: a browser posts each line break as `\r\n` but counts it as one character for `maxlength`. `MessageValidator.Normalise` therefore turns `\r\n` into `\n` before trimming and checking. `[StringLength(500)]` checks the posted text before that, so it would still count each line break as two and refuse messages the composer allowed. Proposed for the input model (S06T03): keep `[Required]` and check the length with `MessageValidator.Validate`, for example through `IValidatableObject`. Waiting for @Tammzz.

### Design

The composer shows the error below the field and keeps the typed text ([S01T09](../../specs/phase-02/01-shared-design.md#s01t09)). An unexpected failure while sending shows the Something went wrong page, as for every other form ([spec 04](../../specs/phase-02/04-booking-management.md#cancellation-and-failure-feedback)).
