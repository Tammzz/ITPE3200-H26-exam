# Booking deletion and early ending

Status: Open

Specs: [01: Shared full-app Figma design](../../specs/phase-02/01-full-project-figma-tammzz.md), [04: Message and participant models](../../specs/phase-02/04-message-and-participants-bhavan.md)

Decision: [P02-D09](README.md#p02-d09)

Responses needed from @Tammzz (My bookings and delete dialog designs) and @Tara (ending rules).

<a id="d09"></a>

## D09 · Deleting versus ending a booking

### Current behaviour

The organiser can delete their own booking at any time, including during and after it. Deleting removes the booking and frees the room. This comes from the [Phase 01 delete journey](../../specs/phase-01/03-views-and-forms-tammzz.md#s03t08). This decision replaces it for Phase 02.

### Agreed by the team

- The organiser can delete a booking only before it starts.
- Deleting removes everything linked to the booking: members, pending invitations, attendance and chat.
- From the scheduled start, the organiser can end the booking early instead. Ending keeps the booking, its chat and its attendance as history, and frees the rest of the room's time.
- A booking that has ended, on time or early, cannot be deleted.
- As the [phase plan's server rules](../planning/phase-02.md#remaining-feature-decisions) require, the server checks the time. A changed form or an old page cannot delete a started booking.

### Proposed by @Bhavan

- Deleting is still allowed before the start, even if a member has checked in early. That attendance is removed with the booking.
- Other members are not told when a booking is deleted. It disappears from their My bookings and invitation lists. Notifications are deferred.
- Early ending is saved in a new nullable `EarlyEndedUtc` field on Booking. `EndUtc` keeps the scheduled end. The final field is chosen with the [ending rules](README.md#p02-d07).

### Unanswered questions

- Do @Tammzz and @Tara agree with the three proposed points?
- @Tara: does the automatic release, when too few members check in, use the same field?

### Work that still needs a spec

The server rule for deleting and the End booking action have no spec tasks yet. Booking management and attendance/ending both still need specs.
