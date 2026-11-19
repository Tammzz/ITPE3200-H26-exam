# Student suggestions under Invite students

Status: Approved

Specs: [05: Participation and attendance](../../specs/phase-02/05-participation-attendance.md), [01: Shared design](../../specs/phase-02/01-shared-design.md)

Decision: [P02-D21](README.md#p02-d21)

Proposed by @Bhavan after the discovery, joining and invitation pages left the suggestions out. Approved by @Tammzz, who owns those pages.

<a id="d21"></a>

## D21 · Suggesting students by the start of their email

Concerns: @Bhavan, @Tammzz

### Current behaviour

The Invite students field on Add booking details and on the Members tab takes a full email. The organiser only learns whether a student uses it after pressing Add. The approved design draws a suggestion menu under the field, with the matching students' names and emails ([spec 01](../../specs/phase-02/01-shared-design.md)). The booking pages ([S04T07](../../specs/phase-02/04-booking-management.md#s04t07)) and the invitation pages ([S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)) left it out, because the backend can only find a student by the whole email.

### Proposed rules

- The menu suggests registered students whose email starts with the typed text, ignoring letter case, as the invitation lookup does. Names are not searched: the field says "Find student by email".
- The search starts at 3 characters, after removing spaces at both ends. With fewer, nothing is searched and the field works as now.
- The menu shows at most 5 students, sorted by email, each with name and email only.
- It leaves out the organiser. On the Members tab it also leaves out the students an invitation would refuse: joined and checked-out members, and pending invitations that have not expired. A student whose invitation expired can be suggested again. On Add booking details it leaves out the emails already on the list.
- On the Members tab it works only for the organiser, while the booking has not ended, as Invite students does.
- Choosing a suggestion only fills in the email. Add and Invite check the student again when they save, so a suggestion never reserves a seat.
- Without JavaScript, or when the search fails, no menu opens and the field still takes a full email.
- Accepted risk: a signed-in student who guesses the first 3 characters of an email can learn that student's name. The 3-character start, the 5-student limit and the rate limit make listing every student slow, and every account is a campus account.

### Backend work

[S05T10](../../specs/phase-02/05-participation-attendance.md#s05t10), owned by @Bhavan, who owns the student lookup ([S05T03](../../specs/phase-02/05-participation-attendance.md#s05t03)) and invitations ([S05T05](../../specs/phase-02/05-participation-attendance.md#s05t05)).

- No new fields or migrations.
- `IParticipationService.SuggestInvitees` takes the signed-in student's ID, the booking when there is one, the typed text, the emails already on the list and the current time. It applies the rules above and returns names and emails. For a booking the student does not organise, or one that has ended, it returns nothing.
- The student search matches the start of the normalised email in the database, so only the students it returns are loaded. `%` and `_` in the typed text count as ordinary characters.
- It only reads. A booking whose release is due but not yet saved can still get suggestions. Invite then refuses it, as now.

### Booking and invitation pages

[S05T11](../../specs/phase-02/05-participation-attendance.md#s05t11), owned by @Tammzz, who owns the booking pages ([S04T07](../../specs/phase-02/04-booking-management.md#s04t07)) and the invitation pages ([S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)):

- A GET action returns the menu as a partial view built from a ViewModel, so data still reaches the views through ViewModels. The typed text goes in the query string, which the request log leaves out. The action logs counts only, never the text.
- A booking the student does not organise gets the same answers as Invite students: 404 when it is hidden from them, 403 otherwise. A signed-out request gets 401 instead of the Sign in page, because the script expects the menu.
- A rate limit of 30 searches a minute, counted per signed-in account rather than per network address, because many students share the campus network. Above it the menu stays closed.
- The script waits for a short pause in typing, about 300 ms, and does not search again for longer text once a search has found nobody. It follows the combobox pattern in the [MVC handoff](../../specs/phase-02/mvc-handoff.md): the arrow keys move through the students, Enter chooses one and Escape closes the menu.

Subapp 2 can add its own API endpoint returning a DTO that calls the same service method.

### Decisions

@Tammzz approved the proposal:

1. **Ownership**: as in [D20](booking-overlap-review.md#d20), the service and the search are @Bhavan's, and the action, partial view, script and rate limit are @Tammzz's.
2. **Rate limit**: the review left it unanswered, so the proposed 30 searches a minute per account applies.
