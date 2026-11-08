# My bookings search

Status: Approved

Specs: [04: Booking management](../../specs/phase-02/04-booking-management.md)

Decision: [P02-D10](README.md#p02-d10)

<a id="d10"></a>

## D10 · Description search

Concerns: @Bhavan

### Current behaviour

My bookings has one search field, labelled “Search bookings”. `BookingRepository.GetBookings` matches the text against the booking title or the room name, ignoring surrounding spaces. It uses SQLite `LIKE` with escaped wildcards, which ignores case for A–Z only (not æ, ø or å). The search combines with the Upcoming/Past tab and the date range. The search state lives in the address, so Back, refresh and bookmarks keep it.

Descriptions are optional free text of up to 300 characters. Booking cards do not show them. In the full app, a pending invitee's limited preview also leaves out the description ([spec 05](../../specs/phase-02/05-participation-attendance.md#requirements-and-contracts)).

### Outcome

Search matches what the booking card shows. It does not match descriptions ([S04T06](../../specs/phase-02/04-booking-management.md#s04t06)).

- Results make sense. A card that matched on hidden text gives no clue why it appeared. Title and room are visible on every card.
- No hidden text leaks. My bookings will also list pending invitations. Matching descriptions would let an invitee find out what a description contains by searching for words, although their preview hides it.
- Fewer noisy matches. Common words in long free text would match many bookings, while titles are short and chosen to identify a booking.

Once [S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01) adds activity labels to the cards, search also matches the course code shown there, such as IT2100 ([S04T06](../../specs/phase-02/04-booking-management.md#s04t06)). Programme names are long and shared by many bookings, so they stay out of search.

### Backend work

- `BookingListQuery.Search` keeps its meaning: title or room name, plus course code once that field exists. When S04T06 replaces the organiser name with the signed-in StudentId, the search filter stays the same and applies to every list it loads, including invitations.
- No new fields, migration or index. Search is read-only, so repeated or simultaneous requests need no extra handling. Blank or space-only search text returns the unfiltered list, as now.
- The A–Z-only case matching is unchanged. Making æ, ø and å case-insensitive would need a separate change to how SQLite compares text.
