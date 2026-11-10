# Activity fields, search times and release

Status: Approved

Specs: [01: Shared design](../../specs/phase-02/01-shared-design.md), [02: Data foundation](../../specs/phase-02/02-data-foundation.md), [04: Booking management](../../specs/phase-02/04-booking-management.md), [05: Participation and attendance](../../specs/phase-02/05-participation-attendance.md)

Decision: [P02-D15](README.md#p02-d15), [P02-D16](README.md#p02-d16), [P02-D07](README.md#p02-d07)

D15 and D16 are implemented in the backend. D07 is not implemented yet. The [participation spec](../../specs/phase-02/05-participation-attendance.md#requirements-and-contracts) holds the complete contracts and checks.

<a id="d15"></a>

## D15 · Activity fields and defaults

Concerns: @Bhavan, @Tammzz

Default bookings to Private. Programme and course are optional so general study sessions need no label. Give existing bookings the Private default, apply the [sample-booking table](student-profile-review.md#sample-bookings) to recognised samples, and leave other bookings unlabelled ([S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01)).

Choose Programme before Course, listing only that programme's courses. Changing or clearing Programme clears Course. Use these controls when creating a booking ([S01T06](../../specs/phase-02/01-shared-design.md#s01t06)).

<a id="d16"></a>

## D16 · Search by overlapping time

Concerns: @Bhavan, @Tammzz

Show public activities overlapping the selected window, including ongoing sessions. Exclude ended/released bookings and show full activity times ([S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01)). This finds sessions students can still join rather than requiring the whole booking to fit inside their search window ([S01T07](../../specs/phase-02/01-shared-design.md#s01t07), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)).

<a id="d07"></a>

## D07 · Ending and release

Concerns: @Bhavan, @Tammzz, @Tara

A check-out leaving fewer than two attendees ends the booking immediately, including when the sole attendee leaves during the initial 15 minutes. Rejoining is possible only while the booking is active ([S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06), [S05T07](../../specs/phase-02/05-participation-attendance.md#s05t07)).

Automatic release sets EarlyEndedUtc. If the attendance deadline is missed, save that deadline even when processing runs later: a 14:00 booking ends at 14:15, not when the job runs at 14:18. Release must work without an open browser, and membership requests must check for ending before cleanup runs ([S05T07](../../specs/phase-02/05-participation-attendance.md#s05t07)).

Manual ending, automatic release and scheduled ending close only attendance records still open, using the ending time and preserving earlier departures. Show “Checked out automatically” for generated departures ([S05T09](../../specs/phase-02/05-participation-attendance.md#s05t09)). Keep scheduled StartUtc/EndUtc unchanged. Ending retains history, separate from [D09's cancellation](booking-deletion-review.md#d09).
