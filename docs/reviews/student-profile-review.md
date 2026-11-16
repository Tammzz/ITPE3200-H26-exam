# Student profiles and sample bookings

Status: Approved

Specs: [01: Shared design](../../specs/phase-02/01-shared-design.md), [02: Data foundation](../../specs/phase-02/02-data-foundation.md), [03: Accounts and profiles](../../specs/phase-02/03-accounts-profiles.md), [05: Participation and attendance](../../specs/phase-02/05-participation-attendance.md), [06: Booking chat](../../specs/phase-02/06-booking-chat.md)

Decision: [P02-D05](README.md#p02-d05), [P02-D12](README.md#p02-d12), [P02-D19](README.md#p02-d19)

<a id="d05"></a>

## D05 · Replacement titles

Concerns: @Bhavan, @Tammzz

Use the six replacement titles in the [sample-booking table](#sample-bookings) when mapping existing sample owners ([S02T06](../../specs/phase-02/02-data-foundation.md#s02t06)). New databases already use these titles.

Use the same titles in booking creation/confirmation ([S01T06](../../specs/phase-02/01-shared-design.md#s01t06)), My bookings and invitation examples ([S01T08](../../specs/phase-02/01-shared-design.md#s01t08)).

<a id="d12"></a>

## D12 · Student profile rules

Concerns: @Bhavan, @Tammzz, @Tara

Student remains separate from IdentityUser ([S03T01](../../specs/phase-02/03-accounts-profiles.md#s03t01)). Registration creates the profile and account together ([S03T03](../../specs/phase-02/03-accounts-profiles.md#s03t03), [S03T04](../../specs/phase-02/03-accounts-profiles.md#s03t04)). Students view and edit their own profile ([S03T07](../../specs/phase-02/03-accounts-profiles.md#s03t07)).

Account deletion removes personal records while keeping shared history as Deleted user ([S03T09](../../specs/phase-02/03-accounts-profiles.md#s03t09), [S02T05](../../specs/phase-02/02-data-foundation.md#s02t05)) and ends all sessions ([S03T05](../../specs/phase-02/03-accounts-profiles.md#s03t05)). The [accounts/profile contract](../../specs/phase-02/03-accounts-profiles.md#profile-operations) owns operations, validation and deletion.

<a id="sample-bookings"></a>

## Sample bookings

Use this table for sample owners, titles, activity labels and visibility. It combines [D12's owners](#d12), [D05's titles](#d05), [D15's labels](activity-discovery-rules-review.md#d15) and [D19's added booking](#d19). Day 0 is the seed's first-run campus date. Times are campus time; Blank means no activity label. Two samples are Public so Join a room has activities to show; the rest keep D15's Private default.

| Original title    | Title                     | Room · day · time        | Owner        | Programme      | Course                    | Visibility |
| ----------------- | ------------------------- | ------------------------ | ------------ | -------------- | ------------------------- | ---------- |
| Database revision | Database revision         | A-204 · 0 · 14:00–16:00  | Miya Cruz    | Bachelor in IT | IT2100 · Database Systems | Private    |
| Project planning  | Project planning          | B-103 · +1 · 10:00–11:30 | Miya Cruz    | Blank          | Blank                     | Private    |
| Exam preparation  | Exam preparation          | A-206 · +4 · 12:00–15:00 | Miya Cruz    | Blank          | Blank                     | Private    |
| Group study       | Web development practice  | A-206 · −2 · 10:00–11:00 | Miya Cruz    | Bachelor in IT | IT2200 · Web Applications | Private    |
| Group study       | Exam revision             | A-204 · 0 · 09:00–10:30  | Idris Bayan  | Blank          | Blank                     | Private    |
| Group study       | Group project             | A-206 · 0 · 10:00–11:30  | Alex Chen    | Blank          | Blank                     | Private    |
| Group study       | Algorithms revision       | B-101 · 0 · 08:00–09:00  | Jonas Larsen | Bachelor in IT | Blank                     | Public     |
| Group study       | Nursing study group       | B-105 · 0 · 09:30–12:00  | Sara Adams   | MSc in Nursing | Blank                     | Private    |
| Group study       | Nursing reading club      | A-206 · 0 · 13:30–15:30  | Alex Chen    | MSc in Nursing | Blank                     | Public     |
| None              | Academic writing practice | B-105 · +2 · 13:00–14:30 | Sara Adams   | Blank          | Blank                     | Private    |

Map owners by Student ID, not matching names. Apply owner/title changes to recognised samples after account seeding ([S02T06](../../specs/phase-02/02-data-foundation.md#s02t06)); apply activity labels with the new activity fields ([S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01)). Preserve unmatched bookings.

Maintenance, Exam and Teaching are campus blocks. They have no Student owner or activity labels and stay out of activity discovery.

New databases already use the renamed titles. Owners are assigned at startup. Activity labels and visibility are set by the seed and by the activity fields migration. Academic writing practice has no original title, because only new databases get it ([S02T07](../../specs/phase-02/02-data-foundation.md#s02t07)).

<a id="d19"></a>

## D19 · Sample members, invitations and messages

Status: Approved

Concerns: @Bhavan, @Tammzz

Task: [S02T07](../../specs/phase-02/02-data-foundation.md#s02t07), owned by @Bhavan

### Current behaviour

On the first run the seed creates the rooms and the sample bookings, and startup makes each sample's owner its organiser ([S02T06](../../specs/phase-02/02-data-foundation.md#s02t06)). The organiser is the only member. No sample has other members, invitations or messages, so every Members tab shows one person and every Chat tab is empty.

### Proposal

Seed a few members, pending invitations and messages on the sample bookings, so a fresh database shows the Members tab, the chat, invitations and the Join a room rules straight away. The plan below uses only the five demo students and respects the joining rules: no student holds two active memberships at overlapping times ([D03](invitations-joining-review.md#d03)), and no booking goes over its room's capacity.

| Booking                   | Room (seats) | Day · time       | Visibility | Organiser    | Joined members | Pending invitations | Messages | Seats used |
| ------------------------- | ------------ | ---------------- | ---------- | ------------ | -------------- | ------------------- | -------- | ---------- |
| Database revision         | A-204 (6)    | 0 · 14:00–16:00  | Private    | Miya Cruz    | Jonas, Sara    | Idris               | 4        | 4 of 6     |
| Project planning          | B-103 (10)   | +1 · 10:00–11:30 | Private    | Miya Cruz    | None           | Alex, Idris         | None     | 3 of 10    |
| Exam preparation          | A-206 (8)    | +4 · 12:00–15:00 | Private    | Miya Cruz    | Jonas          | Sara                | 2        | 3 of 8     |
| Web development practice  | A-206 (8)    | −2 · 10:00–11:00 | Private    | Miya Cruz    | Jonas          | None                | 3        | 2 of 8     |
| Exam revision             | A-204 (6)    | 0 · 09:00–10:30  | Private    | Idris Bayan  | None           | None                | None     | 1 of 6     |
| Group project             | A-206 (8)    | 0 · 10:00–11:30  | Private    | Alex Chen    | Jonas          | None                | 2        | 2 of 8     |
| Algorithms revision       | B-101 (4)    | 0 · 08:00–09:00  | Public     | Jonas Larsen | Miya           | None                | None     | 2 of 4     |
| Nursing study group       | B-105 (6)    | 0 · 09:30–12:00  | Private    | Sara Adams   | None           | Miya                | None     | 2 of 6     |
| Nursing reading club      | A-206 (8)    | 0 · 13:30–15:30  | Public     | Alex Chen    | None           | None                | 1        | 1 of 8     |
| Academic writing practice | B-105 (6)    | +2 · 13:00–14:30 | Private    | Sara Adams   | None           | Miya                | None     | 2 of 6     |

Seats count the organiser, Joined members and unexpired invitations, as in [spec 05](../../specs/phase-02/05-participation-attendance.md#participant-operations). An invitation expires when its booking starts, so the Database revision and Nursing study group invitations only last until 14:00 and 09:30 on the first-run day. Project planning's last until 10:00 the next day, Academic writing practice's until 13:00 on day +2 and Exam preparation's for four days.

### Each student's day 0

Day 0 is the busiest day. An organiser counts as a Joined member of their own booking.

| Student      | Active memberships on day 0                                       | Pending invitations                                         |
| ------------ | ----------------------------------------------------------------- | ----------------------------------------------------------- |
| Miya Cruz    | Algorithms revision 08:00–09:00, Database revision 14:00–16:00    | Nursing study group (day 0), Academic writing practice (+2) |
| Jonas Larsen | Algorithms revision, Group project 10:00–11:30, Database revision | None                                                        |
| Sara Adams   | Nursing study group 09:30–12:00, Database revision                | Exam preparation (+4)                                       |
| Alex Chen    | Group project, Nursing reading club 13:30–15:30                   | Project planning (+1)                                       |
| Idris Bayan  | Exam revision 09:00–10:30                                         | Database revision (day 0), Project planning (+1)            |

None of these overlap. A booking may start at the minute another ends, so Algorithms revision (until 09:00) and Exam revision (from 09:00) do not clash.

### Who can join the public bookings

Private bookings are reachable only by invitation. Other students get Page not found.

| Public booking                    | Can join          | Cannot join                                                                                             |
| --------------------------------- | ----------------- | ------------------------------------------------------------------------------------------------------- |
| Algorithms revision, until 09:00  | Sara, Alex, Idris | Jonas (organiser), Miya (already a member). It leaves search once it ends                               |
| Nursing reading club, 13:30–15:30 | Idris             | Alex (organiser). Miya, Jonas and Sara overlap with Database revision, so they see the conflict message |

This gives each demo account something to show:

- **Miya**: Database revision with members, a pending invitee and chat. The Past tab has Web development practice with read-only chat. Nursing reading club shows the conflict message. The Academic writing practice invitation shows on the Dashboard until day +2, and the Nursing study group invitation until 09:30 on a database started before then.
- **Idris**: two invitations. He can join Nursing reading club. If he does, accepting the Database revision invitation shows the overlap error.
- **Sara**: an invitation that lasts four days, and the Database revision chat as a member. She organises Academic writing practice, with Miya as a pending invitee.
- **Alex**: an invitation, and the organiser's Members and Chat tabs on Nursing reading club.
- **Jonas**: member of four bookings, with chat in Group project.

### Messages

Example text, sent by members of each booking:

- **Database revision**: Sara "Hi all! I'll bring the week 2 exercise sheet." Jonas "I'll bring my notes on normalisation." Miya "Great. A-204 is ours until 16:00." Sara "See you at 14:00."
- **Exam preparation**: Miya "Bring two past exam papers each." Jonas "Will do. I'll print last year's paper."
- **Web development practice**: Miya "Let's finish the form validation exercise." Jonas "I've pushed my version to the course repository." Miya "Thanks, see you in A-206."
- **Group project**: Alex "Agenda: split the report into sections." Jonas "I'll take the method section."
- **Nursing reading club**: Alex "Welcome! Bring one article you'd like to discuss."

Messages follow [D14](chat-messages-review.md#d14): trimmed, never blank and at most 500 characters.

### Backend work

- **Where**: a new step in `DBInit`, after the sample owners are mapped, because members and senders need Student IDs.
- **When**: new databases only, in the same first run that seeds the rooms and bookings. Existing databases get the data after a reset. On an existing database, demo students may already have joined other bookings at the same times, and the seed does not go through the joining rules, so it could give them overlapping memberships. Their samples may also have ended already.
- **How**: direct EF Core inserts of `BookingParticipant` and `Message` rows, like the existing owner mapping, with one `SaveChanges` per booking so each booking gets all of its rows or none. The participation services cannot do this, because they refuse joins on bookings that have started or ended. So the table above must be checked against the joining rules by hand, and a seed check should confirm no overlaps and no booking over capacity.
- **Times**: `JoinedUtc` and `InvitedUtc` are the time of the run. Messages are five minutes apart, the last one five minutes before the earlier of the run and the booking's start, so none is in the future or after its booking started. Skip an invitation whose booking has already started: the plan's invitations are sent before the start and expire at it, while one sent after the start would last until the end ([D13](invitations-joining-review.md#d13)).
- **No attendance records** are seeded. Samples keep `AttendanceRulesApply = false`, so none is released at the deadline.
- **No migration**: the schema does not change.

### Decisions

@Bhavan approved the proposal and answered the four choices:

1. **Owner**: @Bhavan, as a new spec 02 task, [S02T07](../../specs/phase-02/02-data-foundation.md#s02t07).
2. **Existing databases**: new databases only, as described under When above.
3. **Miya's invitation**: add one future sample booking. Because only new databases are seeded, day 0 is always the first run, so a database started after 09:30 skips the Nursing study group invitation and Miya has none. The new booking is Private, on day +2 or +3, organised by Sara or Alex, with Miya invited (2 seats used). S02T07 added Academic writing practice in B-105, 13:00–14:30 on day +2, organised by Sara Adams, with no programme or course. It must keep the overlap and capacity rules above, and the seed check covers it too.
4. **Message text**: the examples above are confirmed.
