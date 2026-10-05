# Task 03 — Views and forms: Figma to code for Subapp 1

Author: @Tammzz

Status: **complete, merged to `main`.** Steps 1–10 are built, checked and committed; each has a record below. The remaining manual check and the error wiring are Tara's (step 10 and the Error hand-off).

## Goal and boundary
Build every Subapp 1 screen in Figma as server-rendered Razor views on the spec 02 repositories, matching the designs pixel for pixel at mobile, tablet and desktop widths.

In scope:
- Controllers and routes for the dashboard, rooms and bookings.
- Connecting the views to the repositories: mapping, campus-time conversion, saves, result handling and redirects. Repository internals and database checks stay with @Bhavan2001.
- View models, Data Annotations and server-side validation, antiforgery, retained input.
- Razor layout, partials, styles from the Figma tokens, icons and the 404/500 page markup.

Out of scope:
- Exception middleware and logging. Tara wires these to the views this task provides (see Error hand-off).
- Unit and integration tests and the final whole-codebase QA (Tara, QA & Reliability). This task still tests its own screens (Checks for completion).
- Branding (final colours and type). v1 uses the current grayscale tokens.
- Full-project screens, accounts and anything listed as later scope in PRODUCT.md.

## Ground rules
1. **One codebase, responsive layouts.** Every page is one Razor view. Mobile, tablet and desktop render the same content and wording; only the layout changes, through CSS breakpoints. Intended content differences: (a) Vacant only: mobile and tablet list free rooms only, desktop has the toggle. (b) Add booking details: on mobile and tablet the date and time are chosen on the room page, so the form shows them in a "Date & time" section (with Edit to change the date, start and end) instead of Date, Start and End fields; desktop goes straight from Book a room to the form, so its form keeps those fields.
2. **Pixel-perfect from Figma.** Before building a screen, open its nodes (table below) and read the values. Every colour, space, radius and text size comes from a token. Do not invent sizes; if a value has no token, stop and add it to Figma first.
3. **The prototypes are journey examples.** The app shows live data in the same layouts, so values can differ (for example, the seeded Database revision already occupies A-204 14:00–16:00, which the journey shows as the selection). Screens also show example states, not defaults: a frame may have a room selected, filters chosen or a field filled in to show how that looks. A real visit starts from the default state (for example, a first visit to Book a room has nothing selected and no selection bar), so build defaults from the rules in this spec, not from what a frame happens to show.
4. **Comments:** one short comment per class, method, Razor section and CSS block. No line-by-line comments.
5. **The browser address bar is not built.** The bar at the top of the mobile and tablet frames (campus.alderwick.edu with the reload icon) only shows the screens are a website in a phone browser, not a native app. The page starts at the website header below it; measure from there.

## Breakpoints and frames
Mobile-first: base styles are the phone layout; `min-width` media queries add layout as the screen widens.

| Range | Width | Figma frame | Layout |
|---|---|---|---|
| Mobile | 0–767px | 390 × 844 | Mobile screens. Content has 24px side padding (screen padding). |
| Tablet | 768–1023px | 768 × 1024 | The mobile screens, with the page content capped at 600px and centred. Header, back row and the mobile menu stay full width. |
| Desktop | 1024px and up | 1440 × 900 | Desktop screens: top nav, content columns of 1040px (lists, forms, dashboard) or 680px (details, confirmation, errors), Book a room with a 296px sidebar and the timeline grid. |

Test at the range edges too: 360, 767, 768, 1023, 1024, 1280 and 1920px. No horizontal scroll at any width.

**Rules that change with the breakpoint**
- **Tabs (Upcoming/Past):** on mobile the bar's divider runs edge to edge and the first tab starts at the 24px content edge. From 768px the bar is exactly the content width and the first tab starts at the content edge (Figma tablet frames show this with a "Tabs row" padding override).
- **Search summary:** on every breakpoint, the page heading holds only the title. The count ("3 bookings", "1 booking matches “exam”", "2 bookings this week (…)") and its link (Clear search, Clear filters) sit directly below the search bar: count left, link right, wrapping to a new line when space runs out. On desktop the search bar and summary stack in the right column.
- **Back row:** mobile and tablet show it as a full-width row with a divider; desktop shows the same link as a back link above the page title.
- **Booking cards:** card padding is panel padding (12) on mobile and tablet, 24 on desktop (`layout/card-padding`).
- **Viewport tokens:** the Figma "Responsive" variables (Mobile and Desktop modes) hold everything that changes at 64rem: heading sizes, the card detail size, `layout/card-padding` and `layout/tabs-inset`. In code they are redefined inside the desktop media query.
- **Floor plan:** the SVG scales to the card width inside a 6px inset, up to 530px.
- **Book a room:** mobile and tablet use the list → room page → form flow; desktop uses the filter sidebar, timeline grid and fixed selection bar.

## Screen map
Figma file `ATUGcwwUfPj8JXYPEdyhM9`. Open a node with `https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=<id with - instead of :>`. Tablet frames are on the **Subapp 1 · Tablet walkthrough** page and use the mobile nodes.

| # | Screen | Mobile node | Desktop node | Route | View |
|---|---|---|---|---|---|
| 00 | Dashboard | 876:17381 | 876:17634 | `GET /` | `Home/Index` |
| 00b | Dashboard, no upcoming bookings | 876:17553 | 876:17795 | `GET /` | `Home/Index` |
| 01 | Book a room | 207:4929 | 761:18450 | `GET /Rooms` | `Rooms/Index` |
| 01 | Vacant only on | (always vacant only) | 761:19259 | `GET /Rooms?vacantOnly=true` | `Rooms/Index` |
| 01b | Filters chosen | 747:36696 (filter page) | 747:18430 | `GET /Rooms?…` | `Rooms/Index`, `Rooms/Filters` |
| 01c | Filtered results | 741:10863 | 747:19162 | `GET /Rooms?…` | `Rooms/Index` |
| 01d | No matching rooms | 741:10970 | 747:19845 | `GET /Rooms?…` | `Rooms/Index` |
| 01e | Another day | (date field) | 747:20468 | `GET /Rooms?date=…` | `Rooms/Index` |
| 01f/g | Room selected | 207:4930 (room page) | 747:21274, 747:22089 | `GET /Rooms?roomId=…`, `GET /Rooms/Details/{id}` | `Rooms/Index`, `Rooms/Details` |
| — | Filter rooms (mobile) | 747:36532 | (sidebar) | `GET /Rooms/Filters` | `Rooms/Filters` |
| 02 | Add booking details | 207:4931 | 761:19785 | `GET /Bookings/Create` | `Bookings/Create` |
| — | Validation: empty, required | 671:9012, 671:9077 | 674:8217, 674:8483 | `POST /Bookings/Review` | `Bookings/Create` |
| — | Validation: time, past date | 671:9169, 671:9241 (room page) | 674:8737, 674:8988 (booking form) | mobile: `GET /Rooms/Details/{id}` → Continue to booking; desktop: `POST /Bookings/Review` | `Rooms/Details`, `Bookings/Create` |
| — | Add booking details · editing date and time | 1063:62803 | — (desktop form has the fields) | `GET /Bookings/Create` (Edit) | `Bookings/Create` |
| 02b | Check your booking | 1047:28774 | 1047:54749 | `POST /Bookings/Review` | `Bookings/Review` |
| 03 | Room reserved | 207:4932 | 761:20007 | `GET /Bookings/Confirmation/{id}` | `Bookings/Confirmation` |
| 04 | Booking details | 207:4934 | 761:20214 | `GET /Bookings/Details/{id}` | `Bookings/Details` |
| 05 | My bookings (Upcoming) | 207:4933 | 761:20464 | `GET /Bookings` | `Bookings/Index` |
| 05b | Past | 738:25226 | 747:22662 | `GET /Bookings?tab=past` | `Bookings/Index` |
| 05c | Search results | 741:27219 | 747:22809 | `GET /Bookings?search=…` | `Bookings/Index` |
| 05d | No matches | 741:27308 | 747:22928 | `GET /Bookings?search=…` | `Bookings/Index` |
| 05e | Filters open | 659:9082 | 747:23127 | `GET /Bookings?filters=open` | `Bookings/Index` |
| 05f | Filter chosen | 741:27525 | 747:23436 | `GET /Bookings?filters=open`, with This week picked in the panel and not applied yet (`range` in the address always means applied) | `Bookings/Index` |
| 05g | Filtered results | 741:27401 | 747:23700 | `GET /Bookings?range=week` | `Bookings/Index` |
| 06 | Edit booking | 207:4935 | 761:20729 | `GET/POST /Bookings/Edit/{id}` | `Bookings/Edit` |
| — | Edit recovery: invalid, conflict, corrected | 717:9314, 717:9406, 717:9486 | 717:9663, 717:9805, 717:9935 | `POST /Bookings/Edit/{id}` | `Bookings/Edit` |
| 07 | Changes saved | 207:4946, 717:9557 | 761:20963, 717:10045 | redirect to `Details/{id}` with toast | `Bookings/Details` |
| 08 | Delete confirmation | 207:4936 | 761:21189 | `GET /Bookings/Delete/{id}` | `Bookings/Details` (with the dialog) |
| 09 | Booking deleted | 207:4953 | 761:21417 | redirect to `/Bookings` with toast | `Bookings/Index` |
| 10 | No bookings | 207:4937 | 761:21576 | `GET /Bookings` (empty) | `Bookings/Index` |
| 11 | Room unavailable | 207:4938 | 761:21750 | `POST /Bookings/Create` (clash) | `Bookings/Create` |
| 12 | After deletion | 857:41269 | 761:21988 | `/Bookings` after the toast is dismissed | `Bookings/Index` |
| 13 | Page not found | 863:43907 | 863:43966 | any 404 (`/Home/StatusPage?code=404`) | `Shared/NotFound` |
| 14 | Something went wrong | 863:44014 | 863:44073 | unhandled exception (`/Home/Error`), any other error status (`/Home/StatusPage?code=…`) | `Shared/Error` |
| — | Mobile menu | 659:9071 | (top nav) | — | `_Header` |

Remove the template Privacy page and its links.

**Navigation**
- Top nav (desktop) and menu (mobile, tablet): Dashboard, Book a room, My bookings, in that order. Icons: Icon / Dashboard (911:48530), Icon / Calendar (234:5116), Icon / Calendar check (899:24352).
- The active item matches the current section; the Dashboard screens highlight Dashboard; 404 and 500 highlight nothing.
- The logo links to the Dashboard on every page.
- Book a room and My bookings have a back link "Dashboard". Deeper pages link back to the page before them by its name (for example "My bookings", "Booking details"). Add booking details links back to the room page ("Room A-204") on mobile and tablet, and to "Book a room" on desktop, which has no room page. Check your booking links back to "Add booking details" with the entered values kept.

## Controllers and actions
Controllers call the spec 02 repositories through their interfaces. Times arrive and are displayed in campus time (Europe/Oslo); convert with `CampusTimeConversion` in the controller, never in the view.

**HomeController**
| Action | Repository calls | Notes |
|---|---|---|
| `Index` (Dashboard) | `GetBookings` (Upcoming, `DemoStudent.Name`) | Greeting "Hi, Miya Cruz", the two actions, "Next booking" = the first upcoming booking, "View all (n)" = upcoming count. No upcoming → the 00b empty state. |
| `Error` | — | Something went wrong (14) with status 500. The exception handler runs a failed request again here. "Try again" comes from `ReturnAddress` (step 9 record). |
| `StatusPage(code)` | — | The page for an error status that has no page of its own: 404 → Page not found (13), any other error status → Something went wrong, each with its status kept. A `code` outside 400–599 counts as 404. |

Neither error action has `[HttpGet]`: both middlewares run the request again with its original method, so a failed POST must reach them too.

**RoomsController**
| Action | Repository calls | Notes |
|---|---|---|
| `Index(RoomSearchInput q)` | `GetCampuses`, `GetBuildings`, `GetFloors`, `GetRoomsWithBookings(day, search)` | One query for every layout. The view model marks each room `IsFreeAtSelection` for the chosen start/end. Desktop shows all rooms, or free rooms only with `VacantOnly`, 5 room columns per page (`Page`, with the room pager); the mobile/tablet list shows free rooms only, all on one page. Default time: the next half hour, two hours long, clamped to 08:00–22:00. |
| `Filters(RoomSearchInput q)` | dropdown options | Mobile/tablet filter page; submits `GET /Rooms` with the same fields. |
| `Details(int id, RoomPageInput q)` | `GetRoomWithBookings` | Mobile/tablet room page, one GET form. Unknown id → 404. Continue to booking (`continue=true`) runs the shared validator (missing, past date, 08:00–22:00, 30-minute steps, end after start, start passed today), then checks that the room is free at that time, and shows the errors here. When valid and free it redirects to `Create` with the room, date and times, or to `Edit/{bookingId}` with the same values while a booking's room is being changed. A visit without `continue` cleans the date and times up like `Index` and shows no error (step 5 record). |
| `Buildings(campus)`, `Floors(campus, building)` | dropdown options | Small JSON endpoints for the dependent dropdowns (site.js). Without JS, Apply filters re-renders with the options enabled. |

**BookingsController**
| Action | Repository calls | Result handling |
|---|---|---|
| `Index(tab, search, range, filters)` | `GetBookings` with `Organiser = DemoStudent.Name` | Always send both range bounds or neither (spec 02 note). The list state lives in the address; unknown values fall back to Upcoming and Any time (step 7 record). Shows the TempData toast when present. |
| `Create` GET (`roomId, date, start, end`, optional `draft`, `draftReturn`) | `GetById` | Unknown room → 404. A draft brings back the typed values after Change room, Edit or Back (step 6 record). |
| `Navigate` POST (optional `bookingId` from Edit booking) | `GetById`, `FindBookingById` | Change room, and Edit without JavaScript: keeps the typed values in a draft and opens Book a room or the room page. Saves nothing. From Edit booking it is Change room only, and the booking id goes into the draft and the address. |
| `Review` POST | `GetById` | From Add booking details (Review booking). Runs the shared date/time validator and the title rule. Invalid → `Create` view with errors. Valid → `Review` view (Check your booking) with every value in hidden fields. Nothing is saved. |
| `Create` POST | `Create` | From Check your booking (Confirm booking). Re-validates the hidden fields. `Success` → `Confirmation/{id}`. `Clash` → `Create` view with the Room unavailable banner (11). `NotFoundRoom` → 404. `InvalidTimeRange` → field error on End. |
| `Confirmation(int id)` | `FindBookingById` | Not found, or not the demo student's → 404. |
| `Details(int id)` | `FindBookingById` | Not found, or not the demo student's → 404. Shows the TempData toast when present. |
| `Edit` GET (`id`; optional `roomId`, `date`, `start`, `end`, `draft`, `draftReturn` from Change room) | `FindBookingById`, `GetById` | Not found, or not the demo student's → 404. Unknown room → 404. The address values fill in the form; an unusable date or time shows its message (step 8 record). |
| `Edit` POST | `FindBookingById`, `GetById`, `Update` | Runs the title rule and the edit time rules (`ValidateEdit`). `Success` → `Details/{id}` with toast "Changes saved". `Clash` → edit conflict banner. `BookingNotFound`/`NotFoundRoom` → 404. `InvalidTimeRange` → field error on End. |
| `Delete` GET | `FindBookingById` | Details page with the dialog over it (08). Not found, or not the demo student's → 404. |
| `Delete` POST | `FindBookingById`, `Delete` | `true` → `/Bookings` with toast "Booking deleted" (`?tab=past` for a booking that had ended). `false`, or not the demo student's → 404. |

All POST actions use `[ValidateAntiForgeryToken]`. A successful save redirects (Post/Redirect/Get); Review, errors and clashes render their view. Confirmation, Details, Edit and Delete only serve the demo student's own bookings: the name is `DemoStudent.Name` and the type is StudentBooking (`DemoStudent.Owns`). Any other booking id answers 404. Subapp 1 has no accounts, so this is a check on the booking, not on a signed-in user.

**Change room:** from Create it opens `/Rooms` with the date, times and a draft of the typed values; Continue to booking returns to `Create` with the new room, and Cancel returns to the form unchanged. From Edit it works the same way with `bookingId` added, in the address and inside the draft: Book a room and the room page leave that booking out of the free check and the timeline, and Continue to booking and Cancel return to `Edit/{bookingId}` (step 8 record).

## View models
In `ViewModels/`. Forms bind input models only; display models are built by the controller.

| Model | Fields |
|---|---|
| `DashboardViewModel` | `string StudentName`, `BookingCardModel? NextBooking`, `int UpcomingCount`. |
| `BookingFormInput` | `int RoomId`, `string Title`, `string? Description`, `DateOnly? Date`, `TimeOnly? Start`, `TimeOnly? End`. No `Name`, `Type` or `BookingId` (the id comes from the route). |
| `BookingFormViewModel` | `BookingFormInput Input`, `RoomSummaryModel Room`, `bool IsEdit`, `int? BookingId`, `BannerModel? Banner`, time options. |
| `RoomSearchInput` | `DateOnly? Date`, `TimeOnly? Start`, `TimeOnly? End`, `string? Campus`, `string? Building`, `int? Floor`, `int? MinSeats`, `List<string> Equipment`, `bool VacantOnly`, `int? RoomId` (desktop selection), `int? BookingId` (edit mode), `int Page` (desktop room page, default 1). |
| `RoomSearchViewModel` | the input, dropdown options, `List<RoomTimelineModel> Rooms`, `int TotalRooms`, `int MatchCount`, `SelectionModel? Selection`, `int ActiveFilterCount` for "Filters (n)", `int Page`, `int PageCount`, `string? CancelHref` (back to the booking form while a room is being changed). |
| `RoomTimelineModel` | room fields, `bool IsFreeAtSelection`, `RoomAvailability State` (Available/Selected/Unavailable), `string? SelectHref`, `List<TimelineBlockModel> Blocks`, `string? BlocksLabel` (the name of the room's block list for screen readers). |
| `TimelineBlockModel` | `TimelineBlockKind Kind` (Booked/Unavailable/Selected), `string Label`, `string TimeText`, `decimal OffsetHours` (after 08:00), `decimal LengthHours`. Every student booking → Booked, label "Booked", the demo student's own included. `Type != StudentBooking` → Unavailable, label = Title. The selection → Selected. |
| `TimelineGridModel` | `List<RoomTimelineModel> Rooms`, `int ColumnCount` (columns after the last room stay empty), `bool Dividers` (the line at each column's left edge; off on the room page). |
| `RoomPageInput` | `DateOnly? Date`, `TimeOnly? Start`, `TimeOnly? End`, `int? BookingId` (edit mode), `bool Continue` (set by the Continue to booking button). The room id comes from the route. |
| `RoomPageViewModel` | `int RoomId`, `string Title` ("Room A-204"), `BackLinkModel Back`, `BannerModel? Banner`, `InfoListModel Location`, `InfoListModel? Equipment` (null when the room has none), the input, the Date, Start and End options, `TimelineGridModel Timeline`, `string ReserveNote`, `string? CancelHref`. |
| `SelectionModel` | `string Text` ("B-103 · Thu, 1 Oct 2026 · 14:00–16:00"), `string ContinueHref`, `string Note` ("Nothing is reserved yet.", or the edit note). |
| `BookingListViewModel` | `BookingTab Tab`, `string? Search`, `string Range` (`any`/`week`), `bool FiltersOpen`, `List<BookingCardModel> Items`, `string CountText`, `BookingTabsModel Tabs`, the Date range options, `FiltersHref`, `ClearSearchHref`, `ClearFiltersHref`, `MessagePanelModel? Empty`. |
| `BookingDetailsModel` | `int BookingId`, `BackLinkModel Back`, `InfoListModel Info` (the booking title as its heading; organiser, room, location, date and time, and the description when there is one), `FloorPlanModel Directions`, `EditHref`, `DeleteHref`, `MessagePanelModel? DeleteDialog` with `KeepHref`, `bool ShowDeleteDialog`. |
| `ErrorPageModel` | `string TryAgainHref` (the referring page on this site, otherwise My bookings). |
| `BannerModel`, `MessagePanelModel`, `ToastModel` | text, type and actions for the shared partials. |

## Components → code
Build each Figma component once and reuse it. Partials live in `Views/Shared/` as `_Name.cshtml` with a typed model (`Views/Shared/Components/` is reserved for View Components); the form field is an editor template in `Views/Shared/EditorTemplates/`; styling-only components are classes.

| Figma component (node) | Code | Notes |
|---|---|---|
| Button (794:20271) | button classes: Primary / Secondary / Text, Compact, icon Leading / Trailing / Only / **Top** | Top = icon above the label (dashboard actions). Only Text buttons (containerless links: View all, Clear filters, Clear search, Cancel) are underlined (Body link); Primary and Secondary buttons never are. Discard changes on Edit booking is a Secondary button. Clear filters is a Text button in a count line and on Book a room, and a Secondary button inside the My bookings filter panel. Primary labels are Body emphasis (Compact: Body small emphasis), Secondary Body (Compact: Body small). Icons use `currentColor`, so they always match the label (white on Primary). States via `:hover`, `:focus-visible`, `[disabled]`. Compact hugs its label unless its container stretches it. |
| Input field (799:39816), Multiline (436:1566) | `Field` editor template (`@Html.EditorFor(m => m.Input.Title, "Field")`): label, input/select/textarea, validation message | States: default, hover, focus, error, disabled (Multiline reuses them). Description is a three-line textarea at every width. |
| Input / Time (436:1467) | `<select>` of times | 30-minute steps: Start 08:00–21:30, End 08:30–22:00. The shortest booking is 30 minutes. |
| Input / Booking search (979:49998) | search form, placeholder "Search bookings" | `GET /Bookings?search=`. State=Placeholder shows the muted placeholder; State=Filled shows the typed term in ink. It fills the row on mobile and tablet and is 320 wide on desktop (`size/booking-search-width`). |
| Feedback / Banner (791:38505) | `_Banner` (Error/Warning/Information) | Form summary and Room unavailable; `role="alert"` on Error only, no role on Warning and Information. |
| Feedback / Success toast (181:4131) | `_Toast` from `TempData["Toast"]` | Dismiss hides it (site.js); TempData is read once, so it never repeats. Sits at the top of the page content: under the back row on mobile and tablet (in the content column), right after the back link on desktop. It is a `role="status"` region; site.js adds the message to it once more as hidden text just after load, so screen readers announce it, and removes that copy again. |
| Panel / Message (780:38243) | `_MessagePanel` (Status/Empty state/Dialog) | Empty states, no matches, 404, 500, delete dialog. |
| Panel / Modal overlay (780:39293) | overlay in `Bookings/Details`, through the layout's `Overlay` section | `role="dialog"` with `aria-modal`; the header and the page behind are `inert` and do not scroll; focus moves to the dialog heading. The dialog fills the width inside the screen padding on mobile and tablet and is 520 wide on desktop (`size/dialog-width`). |
| Booking / Booking card (979:17558), Surface=Outlined | `_BookingCard` | Used on the Dashboard and My bookings: white with a border, padding `layout/card-padding`. All text in ink, including room, campus, time (bold) and date. (Surface=Panel is the Full project card.) |
| Booking / Room summary (559:3809), Layout=Plain | `_RoomSummary` | "Your selected room" with Change room, inside the form, confirmation and details cards: no surface, H2 room title. Show date and Show time are off on Add booking details (mobile and tablet use the Date & time section; desktop and Edit booking have their own fields). Equipment shows the room's own items in `EquipmentOptions.All` order with a dot between items. |
| Booking / Date and time (1063:62742), State=Read / Editing | `_DateTimeSection` | Mobile and tablet Add booking details only: H2 "Date & time", date and time rows, Edit (secondary). Editing shows Date, Start and End dropdowns (the same options as the room page) and a Cancel link; no-JS fallback: Edit links to the room page. Changed values go through the shared validator on Review booking, with errors on the Date/Start/End fields. Edit booking uses the partial for its fields only: no heading, summary, Edit or Cancel. |
| Information / Icon + text list (221:5007) / row (633:8047) | `_InfoList` / `_InfoRow` | Booking details rows; `_InfoRow` also builds the desktop room headers. |
| Booking / Directions / Mock floor plan (477:1825); Map / Building A / Floor 2 (921:24923: A-204, A-206); Map / Building B / Floor 1 (924:24720: B-101, B-103, B-105) | `_FloorPlan` (`FloorPlanModel`) | On Room reserved and Booking details. The Figma-exported SVG of the room's floor with the room highlighted (`wwwroot/maps/`, one per seeded room), shown as an image. "Directions" is Heading 2. `width: 100%; max-width: 530px`. |
| Booking / Overview (1047:28602) | `_BookingOverview` | Check your booking summary: Title, Description (hidden when empty), Room, then "Date & time": the date and the time with its duration in brackets. |
| Booking / Ticket (1063:62346), Surface=Panel / Outlined; Feedback / Success badge (1047:28746) | `_BookingTicket`, success mark | Panel (grey ticket, white notches) on white pages: mobile and tablet. Outlined (white ticket with the card border, notches in page grey with a border arc) on the grey desktop page, matching the directions card below it. Room reserved: badge, then the ticket (room, location, time pill with duration; perforated edge; booking title, description when present, booked by), then `_FloorPlan`, then View booking and My bookings. |
| Calendar / Month (436:1426), Calendar / Day (836:40291) | `_MonthCalendar` | Days are links to `/Rooms?date=`; past days use Disabled. |
| Navigation / Date stepper (582:3624) | `_DateStepper` | Previous/next day and Today. |
| Navigation / Room pager (963:24135) | `_RoomPager` | Desktop only, at the right end of the date and time toolbar. Previous/next links to `/Rooms?page=n` keeping the other query values; a side with no more rooms is a disabled button. `aria-label` "Previous rooms" / "Next rooms". Hidden when no rooms match. Five rooms per page; a page with fewer rooms keeps the column width and the remaining columns stay empty. |
| Filter / Checkbox row (739:13364) | equipment checkboxes in `_RoomFilters` | Values from `EquipmentOptions`. Checkbox, the equipment icon (decorative, `aria-hidden`), then the label, 6px apart; two equal columns. |
| Filter / Vacant only (587:5947) | checkbox styled as a switch, `role="switch"` | Desktop only. |
| Room / Timeline header (446:11995), Timeline / Event (434:1333), Timeline / Legend (436:1481) | `_RoomTimeline` (header row), `_TimelineGrid` (hours and columns), `_TimelineEvent` (one block), `_TimelineLegend` | Room header: room name, icon + text rows (`_InfoRow`, compact, no dividers) for building and floor and seats ("6 seats"), then the equipment as icons only, separated by a dot, in `EquipmentOptions.All` order (each icon has a `title` and `aria-label` with the name), then the select button. All headers in a row share the tallest height. 08:00–22:00, 64px per hour (`layout/timeline-hour`), 12px padding above the first mark and below the last. Hour labels (Caption) are right-aligned in a 50px gutter, 6 from the first column, and centred on their line. Each hour line is a 1px `color/subtle` line in the 1px row just above its mark. Inside the desktop frame the grid ends on the last mark (22:00) with no padding below it: the frame's bottom line lies where the 22:00 hour line would be and closes the day, so the mark's own label and line are not drawn and the end time is implied. A block ending at 22:00 is then as clear of that line as of any hour line. Blocks: top = 12 + minutes since 08:00 × 64/60 + 3, height = duration × 64/60 − 7, 6px clear of the column dividers. 30-minute blocks show the title only (`Show time` off); the time stays in the markup for screen readers. Unavailable blocks carry the hatch (Hatch · 45° · 10 px step: 1px `color/border` lines, 10 apart along the top edge, the same at any block height); the legend swatch has it with lines 7 apart. Desktop room columns have a 1px `color/subtle` left divider from the header down through the grid. The header row sticks to the top of the window while the page scrolls. The legend shows only while there are room columns. |
| Booking / Selection bar (436:1507) | `_SelectionBar` | Desktop only, once a room is selected: fixed 16 above the window bottom, as wide as the card's content. Room, date and time, "Nothing is reserved yet." (while a booking's room is being changed: "Your current booking stays reserved until changes are saved."), and Continue to booking (224 wide), which opens `Bookings/Create`, or `Bookings/Edit/{bookingId}` while a booking's room is being changed, with the room, date and times. |
| Room / Compact result (176:4162), Room / Identity (436:1349), Room / Mobile filters (570:3533) | `_RoomResult`, room page header, `Rooms/Filters` | Room result rows (all text in ink): building and floor, seats ("6 seats"), then equipment on its own row with an icon per item and a dot between items (the same equipment row as `_RoomSummary`; only the room's own equipment is shown). Equipment is always listed in `EquipmentOptions.All` order (Whiteboard, Display, Power outlets, Blackboard, Projector), the same order as the filter checkboxes. |
| Booking / Filter panel (749:33513) | `_BookingFilters` | Date range dropdown (Any time, This week), Apply filters (Primary), Clear filters (Secondary). 296 wide (`size/book-sidebar`). Mobile and tablet: in the page under the count line. Desktop: over the page, 8 below the search row and right-aligned with the filter button. |
| Tabs / Icon (823:20749), Navigation / Icon tab (823:20748) | `_BookingTabs` | Upcoming/Past links with `aria-current`; breakpoint rule above. Left inset is `layout/tabs-inset`; tabs have no background. |
| Navigation / Desktop header (436:1357), Navigation / Desktop (806:40220), Navigation / Link (806:40187) | `_Header` (desktop) | Active: Dashboard, Book a room, My bookings or None. |
| Website header (37:203), mobile menu (659:9071) | `_Header` (mobile/tablet) | Hamburger opens the menu; `aria-expanded`. Subapp 1 has no notifications (Show notifications off). |
| Navigation / Back link (436:1600), Navigation / Back row (169:4004) | `_BackLink` (label, href) | Label = destination page name. |
| Brand / Alderwick logo (541:2290) | `_Logo` inline SVG + "Alderwick Study Spaces" | Links to the Dashboard. |
| Icons (`Icon / …`) | SVG sprite `wwwroot/icons/sprite.svg`, `<use href>` through the `_Icon` partial | Export from the library, then compare each icon with its Figma render: Figma's SVG export can leave out a sub-path (it dropped the location pin's inner circle). `aria-hidden="true"` unless the icon is the only label. |
| Browser address bar (37:204) | not built | See ground rule 5. |

## Tokens → styles
These values are the current Figma variables. They become the Tailwind `@theme` block, with names that mirror Figma so a value is changed in one place.

**Units.** Figma is in px; code uses rem (px ÷ 16), so the layout scales with the reader's browser text size and matches Figma at the default size. The full conversion table is in the library: [DS · Foundations · px to rem](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=957-17717).
- rem: font sizes, spacing, padding and gaps, layout widths, control and icon sizes, radii, breakpoints. Define them as rem in `@theme` with the Figma px value in a comment.
- px: hairlines and borders (1), the active tab underline (3), the focus ring (2 wide, 2 offset), shadows, SVG stroke widths, the switch pill.
- Icons use `currentColor`, so an icon takes its button's text colour (white on primary, disabled grey when disabled). Figma does the same with the `icon/color` variable and its Default, On dark and Disabled modes.
- Line height: rem, per style from the Responsive variables (every line height is on a 4px grid).
- Timeline: hour = `4rem`; gaps and hairlines stay px, so block height = `calc(hours × 4rem − 7px)`.
- Don't set `html { font-size: 62.5% }`, and don't type raw rem values; use the token names.
- Figma layout values are whole pixels. Half pixels only appear where Figma computes them (centring around odd-width text, scaled previews, the vector art inside the logo, icons and floor plans); the browser rounds these the same way.

**Colour**
| Name | Figma variable | Value |
|---|---|---|
| neutral-0 … neutral-800 | neutral/0, 50, 100, 200, 400, 500, 600, 800 | #FFFFFF, #F1F2F3, #E5E6E8, #D7D9DD, #999FA7, #80868F, #535860, #272C32 |
| ink, muted | color/ink, color/muted | neutral-800, neutral-600 |
| white, panel, subtle | color/white, color/panel, color/subtle | neutral-0, neutral-50, neutral-100 |
| border, outline | color/border, color/outline | neutral-200, neutral-500 |
| error, error-bg | color/error, color/error-background | #AC312A, #FFEFED |
| warning, warning-bg | color/warning, color/warning-background | #8E5300, #FEF1E4 |
| info, info-bg | color/information, color/information-background | #355BBD, #EEF4FF |
| focus-ring | color/focus-ring | = info |
| focus-ring-on-dark | color/focus-ring-on-dark | = white |
| action-primary-hover, action-secondary-hover | | neutral-600, neutral-50 |
| disabled-bg, disabled-text, disabled-border | | neutral-50, neutral-400, neutral-200 |
| field-border-hover | | neutral-600 |
| backdrop | color/backdrop | rgb(0 0 0 / 40%) |

**Space, radius, layout**
- Space scale (px): 0, 3, 4, 6, 8, 10, 12, 14, 15, 16, 18, 20, 24, 28, 32, 40, 44.
- Density (Standard): screen padding 24, panel padding 12, section gap 24, item gap 16, control vertical padding 10, page-title gap 24, info row padding 8 (Comfortable) / 0 (Compact).
- Radius: control 10, card 10; focus ring radius = control radius + 4.
- Layout: breakpoints 768 and 1024; tablet content max 600; desktop columns 1040 and 680; desktop page content starts 40 below the header; Book a room sidebar 296 with a 24 gap; desktop Dashboard actions 200 wide each (`size/dashboard-action-width`). Guide sizes are the Figma `size/*` variables. Timeline: `layout/timeline-hour` 64 per hour, hour-label gutter 50 (so the five room columns are whole pixels, 198 at 1440). There are always five columns; with fewer rooms the remaining columns stay empty. Start and End dropdowns in the desktop toolbar are 104 wide (`size/time-input-width`); Continue to booking is 224 wide (`size/selection-action-width`), and so are Discard changes and Save changes on the desktop edit form; the desktop booking search is 320 wide (`size/booking-search-width`). Start and End on the desktop booking forms are 152 wide (`size/booking-time-width`) and Date takes the rest of the row (310 at 1440). The desktop delete dialog is 520 wide (`size/dialog-width`).

**Typography** (DM Sans; Figma text styles bound to the "Responsive" variables)
| Element | Figma style | Mobile + tablet (size / line height) | Desktop, 64rem and up |
|---|---|---|---|
| h1 | Heading 1 | 28 / 36 | 32 / 40 |
| h2 | Heading 2 | 22 / 28 | 24 / 32 |
| h3 | Heading 3 | 18 / 24 | 20 / 28 |
| body, controls (buttons, inputs, tabs, nav, links) | Body | 16 / 24 | same |
| small text | Body small | 14 / 20 | same |
| caption, small labels, timeline events | Caption | 12 / 16 | same |
| text buttons (links) | Body link (Body, underlined) | 16 / 24 | same |
| booking card details (room, campus, date, time) | Card detail (+ emphasis) | 12 / 16 | 16 / 24 |

Headings are 700 and the rest 400; each has an emphasis variant at 700 (Body emphasis, Body small emphasis, Caption emphasis, Card detail emphasis). Only the heading and card detail tokens change at the desktop breakpoint. Controls are 16px so iPhone Safari doesn't zoom in on focus.

**Deliberate exceptions** (build these on purpose)
- Checkbox and legend swatch radius 3; hatch inside the legend swatch radius 2; checkbox focus ring radius 7; the switch is a full pill.
- The hatch is a pattern in px (1px lines, 10 apart on blocks and 7 apart on the legend swatch), like an SVG stroke.
- Book a room desktop bottom padding = the usual 32 + the selection bar's height (62) while the bar shows, so the last hour can scroll clear of the fixed bar and the card ends 16 above it.
- Focus ring: 2px focus-ring colour with a 2px gap, on `:focus-visible` only. On dark surfaces (the toast's Dismiss) the ring is `focus-ring-on-dark`.

### Step 6 design decisions
- Room reserved has no back link on any viewport; View booking and My bookings sit below the directions.
- Room unavailable has one action, "Choose another room", in Your selected room. "Try again" goes back through Check your booking, so Confirm booking is pressed again before anything is saved.
- New size variables: `size/selected-room-width` (320, the desktop form's room column) and `size/success-badge` (56). The ticket reuses existing spacing tokens; its 6/4 dash is SVG geometry.
- The form grows with its content; the frame's 850 height is not a fixed height.

## Copy and validation
All text comes from Figma; do not reword in code. Dates `ddd, d MMM yyyy` (Thu, 1 Oct 2026); times `HH:mm`; both formatted with `InvariantCulture`, so day and month names are the same three-letter English names on every machine (en-GB shortens September to "Sept"); ranges with an en dash (14:00–16:00).

Booking form fields: Booking title, Description (optional), Date, Start, End. On Add booking details and Edit booking the order is: any banner, Booking title, Description, then Your selected room, then the date and time (mobile and tablet: one column; desktop: the form column on the left, the selected room on the right).

Booking steps and buttons: "Add booking details" (sections "Your selected room" and "Date & time" with "Edit"/"Cancel"; button "Review booking") → "Check your booking" ("Make sure everything is right. Nothing is reserved until you confirm.", note "Availability is checked when you confirm.", button "Confirm booking") → "Room reserved". The form keeps "Nothing is reserved yet.". Durations in brackets after a time range: "(30 minutes)", "(1 hour)", "(1 hour 30 minutes)", "(2 hours)"; the ticket pill reads "Thu, 1 Oct · 14:00–16:00 (2 hours)".

| Rule | Field message | Banner |
|---|---|---|
| Title missing | "Enter a booking title." | "Enter a booking title." |
| Date, start or end missing (an unreadable date or a time off the lists counts as missing), with or without the title | "Choose a date." / "Choose a start time." / "Choose an end time." (and "Enter a booking title.") | Title also missing: "Enter a title and select a date, start time and end time." Otherwise the date and time banner. |
| End not after start | "Choose an end time after {start}." | "The end time must be later than the start time." |
| Date in the past | "Choose today or a future date." | "The selected date is in the past." |
| Edit: title missing and end not after start | both field messages | "Enter a booking title and choose an end time after the start time." |
| Room taken (Create → Clash, and the room page's Continue to booking) | — | "This room is unavailable for your selected time. Choose another time or room." |
| Edit conflict (Update → Clash) | — | "Your changes were not saved because this time is unavailable; choose another time." |
| Several different errors at once | field messages | "Check the highlighted fields." |
| Time outside 08:00–22:00 | "Choose a time between 08:00 and 22:00." | same as field |
| Start already passed today | "Choose a start time later than now." | same as field |
| Time that doesn't exist (clock change) | "This time doesn't exist on that date. Choose another time." | same as field |
| Title longer than 80 characters | "Use 80 characters or fewer." | — |
| Description longer than 300 characters (about 2–3 sentences) | "Use 300 characters or fewer." | — |

My bookings count line: "3 bookings", "1 booking matches “exam”", "2 bookings this week (28 Sep – 4 Oct)", and both together: "1 booking matches “exam” this week (28 Sep – 4 Oct)". My bookings with nothing to list: no search or filter, "No bookings to show" / "Book a room for your group." with Book a room (both tabs); a search, "No bookings match “lab”" / "Check the spelling, or search by booking title or room." with Clear search; This week, "No bookings match your filters" / "Try another date range." with Clear filters; both, "No bookings match your search and filters" / "Try another search or date range." with Clear search and Clear filters.

Toasts: "Changes saved", "Booking deleted". Delete dialog: "Delete booking?", the booking line, "This deletes the booking and releases the room.", Delete booking / Keep booking. Empty, no-match, 404 and 500 texts: exactly as on screens 00b, 10, 05d, 01d, 13 and 14. Book a room has two empty states: no room passes the filters, "No rooms match your filters" / "Try fewer filters." (the panel has no button; Clear filters is in the summary line above it, and in the sidebar on desktop); rooms pass (or no filter is chosen) but none is free at the chosen time, also with Vacant only on, "No rooms are free at this time" / "Try another time or day."

Booking details: "Booking details" / "Review your reservation, make changes or delete the booking."; the booking title as the list heading, then "Booked by {name}", "Room {name}", campus · building · floor, date · time, and the description when there is one (line breaks kept); Edit booking and Delete booking.

Edit booking: "Edit booking" / "Update your booking details, then save your changes."; notes "Availability is checked when you save. If the room is no longer free, you can choose another time." and "Your current booking stays reserved until changes are saved."; Save changes and Discard changes. The second note also takes the place of "Nothing is reserved yet." on Book a room and the room page while a booking's room is being changed. A lost edit draft: "Booking draft unavailable" / "Your unsaved changes are unavailable or have expired. Your booking has not changed." with Booking details.

On Edit booking a rule about the past only judges a value the student changed: the past-date rule applies when the date changed, and the start-passed rule when the date or the start changed (`BookingTimeValidator.ValidateEdit`). A booking that has started or ended can still have its title, description, room or end changed.

Validation is server-side (Data Annotations, ModelState and controller checks for end-after-start, past date and university hours). The date and time checks live in one shared validator (for example `Helpers/BookingTimeValidator.cs`) used by both the room page's Continue to booking (`Rooms/Details`) and every booking POST (`Review`, `Create`, `Edit`), so the rules and messages are identical everywhere; `Review` and `Create` re-check every submitted value, including the hidden fields from Check your booking. On mobile and tablet a date or time error opens the Date & time controls. Client validation is a convenience only. On any error, re-render the same view with the submitted values.

The room page has no title field, so a missing date or time there uses its field message as the banner (several missing values: "Check the highlighted fields."). This only happens with a typed address, because the dropdowns always send a value.

## Error hand-off (Tara)
The two error pages, middleware and Serilog wiring are complete. Tara's in-scope checks are recorded below and in [spec 04](04-qa-reliability-tara.md); Safari/iPhone checks are deferred.

**What is ready**
1. **Page not found** (`Views/Shared/NotFound.cshtml`) and **Something went wrong** (`Views/Shared/Error.cshtml`), as designed in Figma, on the normal layout with no nav item highlighted.
2. Two actions in `HomeController` that show them:
   - `/Home/Error` shows Something went wrong and answers 500.
   - `/Home/StatusPage?code=404` shows Page not found and answers 404. Any other error code (`?code=400`, `?code=503`) shows Something went wrong and answers with that code.
3. Both pages also work directly; status-code middleware now re-executes error responses through `StatusPage`.
4. "Try again" leads back to the page the student came from (the `Referer` header), but only when that page is on our own site. Otherwise it leads to My bookings. The rule is one function, `ReturnAddress.FromReferrer` in `Helpers/ReturnAddress.cs`. It takes plain strings, so it can be unit tested without a web request.
5. Controllers return `NotFound()` for unknown ids and not-found results. Expected results (a clash, a validation error) never throw. Every controller already takes an `ILogger<T>`.

**Wiring**
1. `Program.cs` adds this line after the environment-specific blocks and before `app.UseRouting()`, outside the `if`, so it runs in every environment:
   `app.UseStatusCodePagesWithReExecute("/Home/StatusPage", "?code={0}");`
2. Leave `app.UseExceptionHandler("/Home/Error");` as it is. Outside Development an exception already shows Something went wrong. In Development you still get the developer exception page, which is what we want while developing.
3. Serilog is configured as the provider behind `ILogger<T>`. `Error()` logs the exception and original path from `IExceptionHandlerPathFeature`; `StatusPage` logs the status, method and original path from `IStatusCodeReExecuteFeature`. Query strings are not included in these events.
4. Do not add `[HttpGet]` to `Error` or `StatusPage`. The middleware runs a failed request again with its original method, so a failed POST has to reach them too.

**How to check it**
1. Run the app as usual and open `/Bookings/Details/999` and `/nope`. Each should show Page not found. In the browser's Network tab the status should be 404, not 200.
2. Post a form without its antiforgery token (delete the hidden `__RequestVerificationToken` field in the developer tools, then submit). It should show Something went wrong with status 400.
3. To see the 500 page from a real exception, add `throw new InvalidOperationException("test");` as the first line of an action (for example `RoomsController.Index`) and run outside Development:
   `dotnet run --project Subapp-1/RoomBooking.csproj --launch-profile http -- --environment Production`
   The terminal should say `Hosting environment: Production`. Open the Dashboard and click Book a room: you get Something went wrong with status 500, and Try again leads back to the Dashboard. Type the same address straight into the address bar instead and Try again leads to My bookings. Remove the `throw` afterwards.
4. In that Production run the page can show without its styling, because `dotnet run` is not a published build. That is the run, not the page. For the real look, publish and run the published copy: `dotnet publish Subapp-1/RoomBooking.csproj -o <folder>`, then `dotnet RoomBooking.dll` inside that folder. It runs as Production and starts with its own new database.
5. **Deferred:** real Safari on a Mac and iPhone, including keyboard focus, form submission, dialog, sticky room headers, selection bar and iPhone input zoom. Revisit after the full project; do not count this as a passed Subapp 1 check.

**Things to know**
1. **“Nothing was saved” check:** Tara reports checking whether an exception after a successful save can lead to this page. See [spec 04](04-qa-reliability-tara.md) for the QA status and hand-off; any copy change remains the view owner's decision.
2. **A GET to an address that only accepts POST** (for example `/Bookings/Review` typed into the address bar) answers 404 with Page not found when run with `dotnet run`, and 405 with Something went wrong from a published build.
3. A missing file under `wwwroot` also gets the Page not found page.
4. "Try again" never points at Check your booking or at a booking form that was shown again after an error. Those pages only exist as the answer to a form post, so a link cannot open them. They lead to My bookings instead. If you add an action that only accepts POST, add its address to the list in `ReturnAddress`.

**Tara implementation and verification (5 Oct 2026)**
- `Serilog.AspNetCore`, the configuration package, and console/file sinks are installed. `appsettings.json` sets Information as the default level, suppresses routine ASP.NET Core and EF Core command logs below Warning, and writes console logs plus daily rolling files under `Logs/` with 14 files retained. `UseSerilogRequestLogging()` records request method, path, status and duration.
- Build passed with 0 warnings and 0 errors. Runtime checks used isolated temporary SQLite databases: unknown routes and unknown booking ids rendered the 404 page with status 404; a POST without an antiforgery token rendered the error page with status 400; the 503 status page preserved status 503.
- A Production run with the `Bookings` table removed from its throwaway database caused a repository exception. The app rendered the 500 page, returned status 500, and the rolling log contained the SQLite exception and original `GET /Home` path. The database and server were temporary.
- Direct POST checks confirmed server-side title/description length, missing date/time, past-date and invalid-range messages, and retained submitted values. An invalid direct `Create` POST did not change the booking count. These rules were already implemented; the checks exercised server validation, not client-side JavaScript behavior.
- Unit/integration tests are not required for Subapp 1. The post-save wording check is complete; real Safari/iPhone checks are deferred until the full project.

## Build steps
Each step ends with a build, a check at 390, 768 and 1440px against the Figma nodes, and a short record in this spec. The developer commits after each step.

Status: 🟢 done · 🟠 pending. Update the dot when a step is built, checked and committed.

1. 🟢 **Foundation:** Tailwind CLI setup with the tokens, DM Sans, base type and focus styles, `_Layout`, `_Header` (desktop nav and mobile/tablet menu), `_BackLink`, `_Logo`, icon sprite. Remove the template Privacy page.
2. 🟢 **Shared partials:** buttons (all icon positions), `_Field`, `_Banner`, `_Toast`, `_MessagePanel`, `_InfoList`, `_RoomSummary`, `_BookingCard`.
3. 🟢 **Dashboard:** `HomeController.Index`, both states.
4. 🟢 **Book a room:** `Rooms/Index` and `Rooms/Filters`, filters, calendar, date stepper, timeline, selection bar, results list, no-match state, dependent dropdowns.
5. 🟢 **Room page (mobile/tablet):** `Rooms/Details` with the one-room timeline, and its time and past-date errors on Continue to booking.
6. 🟢 **Create booking:** Add booking details, validation states, Check your booking, Room unavailable, Room reserved (ticket and `_FloorPlan`).
7. 🟢 **My bookings:** tabs, search, filters, empty and no-match states, toasts. Extra check for this step: confirm a screen reader announces the toast on page load.
8. 🟢 **Details, edit, delete:** recovery states, Change room, delete dialog, deleted and after-deletion states.
9. 🟢 **Error pages:** NotFound and Error; hand over to Tara.
10. 🟢 **Final pass:** keyboard, labels, contrast, focus, no horizontal scroll, the checks below. Extra checks for this step: on Book a room, Enter in a field never opens Filters in Firefox or Safari. Arrow keys on a closed dropdown reload the page on desktop Book a room (Start, End) and on the room page (Date, Start, End), because a change submits the form; check how that behaves with the keyboard in Chrome, Firefox and Safari. Enter in a field submits Add booking details and Edit booking in Firefox and Safari (their first submit button is hidden visually).

### Step 1 record (Foundation)
**Built**
- `Styles/site.css` is the Tailwind input. The standalone CLI (v4.3.3, in `Subapp-1/tools/`, Git-ignored) builds the committed `wwwroot/css/site.css`; `dotnet build` runs it only where the CLI exists. Tailwind's default theme is cleared, so `@theme` holds only the Figma tokens under their Figma names (`--color-ink`, `--spacing-24`, `--radius-control`, `--text-heading-1`) and the px to rem guide sizes (`--spacing-nav-link-width`, `--spacing-icon`, `--spacing-icon-small`, `--spacing-logo-width`, `--spacing-logo-height`, `--container-tablet-content-max`, `--container-desktop-column-wide`, `--container-desktop-column-narrow`). The breakpoints are the `tablet:` and `desktop:` variants.
- `_Layout`, `_Header`, `_Logo`, `_BackLink` and `_Icon` in `Views/Shared/`, `ViewModels/BackLinkModel`, and `wwwroot/icons/sprite.svg` with the 31 library icons.
- Bootstrap is out of the layout (its files stay in `wwwroot/lib`). The template footer and the Privacy page are removed.

**For the next steps**
- Active nav item: taken from the controller; `ViewData["ActiveNav"]` (`Home`, `Rooms`, `Bookings` or `None`) overrides it.
- Desktop column: wide by default; `ViewData["PageWidth"] = "narrow"` gives the 680px column.
- A view renders `_BackLink` first when it has one, then its content inside `.page-content`.
- Icons: `<partial name="_Icon" model='"calendar"' />`. The ids are the library names in kebab case.
- Menu: site.js toggles `.menu-open` on `<html>`. Without JavaScript the menu button links to `#site-menu` and `:target` opens the panel. While the menu is open the content of `<main>` is hidden.
- `.btn` and `.btn-secondary` exist for the menu; step 2 adds the other styles, sizes and states.
- The nav links to `/Rooms` and `/Bookings` return 404 until steps 4 and 7.
- Font: DM Sans is self-hosted (`wwwroot/fonts`, Latin and Latin Extended variable files, `OFL.txt`); the Latin file is preloaded. No request goes to Google or another third party.
- CSS build: the CLI runs with `--optimize`, which rewrites nesting and media ranges for the supported browsers (Chrome and Edge 111+, Safari 16.4+, Firefox 128+) without minifying. The build target picks `tools/tailwindcss.exe` on Windows and `tools/tailwindcss` on macOS and Linux.
- Guide sizes still to add to the theme with their steps: Book a room sidebar (296), timeline label gutter (50), floor plan max width (530).

**Checks run** (headless Chromium through Playwright, against the running app)
- Clean build: 0 warnings, 0 errors, with the CLI and without it.
- At 390, 767, 768, 1024 and 1440px: the computed sizes, spacing, colours and type of the header, nav, menu, back link and page shell equal the Figma values; no console or network errors; no horizontal scroll; tab order and a focus ring on every stop; the menu by keyboard (Enter, Space, Escape, focus into the panel and back to the button); axe reports no violations with the menu closed and open. Screenshots were compared with the Figma frames by eye.
- The back link and the narrow column were checked through a temporary view, because no page uses them yet. The view was removed afterwards.
- At 360, 1023, 1280 and 1920px: the same checks on the placeholder page.
- With JavaScript off (390 and 768px): the menu opens and closes.

- Follow-up check (font and build change): the `--optimize` output renders identically to the previous build at 390, 768 and 1440px in Chromium (same box sizes, type and colours); both font files load from the site with no external requests; the built CSS uses no feature outside the supported browsers (doiuse against the list above; only Tailwind's own reset rules are partly supported, with fallbacks).

- The developer built it and ran it in Edge and Chrome: clean.

**Not tested:** Firefox, Safari and real devices (checked by feature support only); a screen reader; 200% zoom and larger browser text; a pixel overlay against Figma.

### Step 2 record (Shared partials)
**Built**
- Buttons in `Styles/site.css`: `.btn` with `.btn-primary` or `.btn-secondary`; `.btn-compact`, `.btn-icon` (icon only) and `.btn-top` (icon above the label); `.btn-text` for the underlined text button. Leading and trailing icons are just the icon before or after the label. Disabled works on `<button disabled>` and on links with `aria-disabled="true"`. `w-full` makes a button fill its container.
- Form field: `Views/Shared/EditorTemplates/Field.cshtml`, text input by default, `FieldKind = "textarea"` or `"select"` (with `FieldOptions`), `FieldDisabled = true`. It is an editor template because `<partial for>` was tried first and lost the property's metadata: the label came out empty and there were no `data-val-*` attributes. The template gives the right `name`, `id`, label `for`, label text from `[Display(Name)]`, `data-val-*` and `maxlength`, and ties the message to the control with `aria-describedby`.
- Partials in `Views/Shared/`: `_Banner`, `_Toast`, `_MessagePanel`, `_InfoList`, `_InfoRow`, `_RoomSummary`, `_BookingCard`, and `_Heading` (a real h1, h2 or h3 from the model's level, styled by class). Models in `ViewModels/`: `BannerModel`, `ToastModel`, `MessagePanelModel` with `MessageActionModel`, `InfoListModel` with `InfoRowModel`, `RoomSummaryModel`, `BookingCardModel`, `HeadingModel`.
- `EquipmentOptions.IconId(name)` gives the sprite id for an equipment name. site.js removes a dismissed toast and moves focus to `<main>`.
- Accessibility details: the banner has `role="alert"` for Error only. The info list rows and the equipment list carry `role="list"`, because Safari with VoiceOver drops list semantics once the list style is reset. The toast's Dismiss shows the white `focus-ring-on-dark` ring, rounded with the control radius so it stays inside the toast's corners.

**For the next steps**
- Mapping from `Room` and `Booking` to these models (campus time, date and time text, equipment in `EquipmentOptions.All` order) comes with the controllers.
- Toast: the view reads `TempData["Toast"]` and renders `_Toast` as the first element of `.page-content`. Without JavaScript, Dismiss reloads the page.
- Message panel: the first action is the primary button, the second the secondary. `IsPost` turns an action into a form with the antiforgery token (Delete booking). `Details` holds the lines above the description (the booking in the delete dialog).
- Info list: `Compact` and `Dividers` are the two Figma modes.
- Room summary: the page adds the "Your selected room" heading and Change room; the room name is an h3 by default.
- Not built: the booking card's role and status badges and actions menu (off in Subapp 1), and the room summary's Card layout.
- The CSS build target has no inputs or outputs, so it runs on every build where the CLI exists. A deleted view therefore drops its classes from the built CSS on the next build. The CLI leaves the file untouched when the result is the same.

**Checks run** (headless Chromium through Playwright, against the running app; the components were shown on a temporary showcase page with sample data, removed afterwards)
- Clean build: 0 warnings, 0 errors.
- At 390, 767, 768, 1024 and 1440px: the computed sizes, spacing, colours and type of every component equal the Figma values, including button hover and disabled, field hover, focus, error and disabled, the three banner types, the three panel types, both list modes, the desktop card padding and detail size; no console or network errors; no horizontal scroll; a focus ring on every keyboard stop and disabled controls skipped; toast dismiss by keyboard; client validation shows the error state without a reload; axe reports no violations. Component heights match the Figma instances (field 70, multiline field 120, toast 56, icon-top button 86, booking card 170 and 206, room summary 156 and 160, five-row list 242 and 246). Screenshots were compared with the Figma components by eye.
- At 360, 1023, 1280 and 1920px: the same checks.
- With JavaScript off (390 and 1440px): the server-side error state shows both messages and keeps the typed description; the toast's Dismiss is a link to the same page. A POST without the antiforgery token returns 400.
- Regression: the step 1 checks pass on the final build at the five widths.
- After the review fixes (banner roles, list roles, the white ring on Dismiss, the build target): all of the above rerun at the nine widths, with added checks for the three banner roles, `role="list"` on the lists and the ring colour on Dismiss; axe still reports no violations. Build target: after the showcase view was deleted, `dotnet build` alone removed its classes from the built CSS; a build without the CLI still passes; a repeat build leaves the built file unchanged.

- The developer built it after the review fixes and ran it: clean.

**Not tested:** Firefox, Safari and real devices; a screen reader (so the banner and toast announcements and the `role="list"` fix in VoiceOver are unconfirmed); 200% zoom and larger browser text; a pixel overlay against Figma; the components inside real pages (they arrive from step 3).

### Step 3 record (Dashboard)
**Built**
- `HomeController.Index` asks `GetBookings` for the demo student's upcoming bookings (soonest first, a booking in progress included) and builds `DashboardViewModel`: the first one as a `BookingCardModel`, and the count for "View all (n)".
- `Helpers/BookingDisplay`: `DateText`, `TimeRangeText` and `ToCard` (Booking → `BookingCardModel`, UTC to campus time). Dates and times use `InvariantCulture` (see Copy and validation).
- `Home/Index`: greeting, the two icon-top actions, "Next booking" with the text button, then `_BookingCard` or the 00b `_MessagePanel`. The card and panel titles are h3 under the "Next booking" h2.
- Styles: `.page-heading` and `.page-lead` (h1 with one muted line), `.section-header` (h2 with a text button on the right), `.dashboard`, `.dashboard-intro`, `.dashboard-actions`, `.dashboard-next`. New guide size `--spacing-dashboard-action-width` (Figma `size/dashboard-action-width`, 200).
- "View all" reads "View all upcoming bookings (n)" to screen readers; the visible text is "View all (n)". With no upcoming booking it is "View all" ("View all bookings" to screen readers), as on 00b.

**For the next steps**
- The Dashboard links to `/Rooms`, `/Bookings` and `/Bookings/Details/{id}` are written out and return 404 until steps 4, 7 and 8. Switch them to `asp-controller`/`asp-action` (or `Url.Action`) once those actions exist.
- My bookings (step 7) maps its cards with `BookingDisplay.ToCard`; other pages reuse `DateText` and `TimeRangeText`.
- `.page-heading` with `.page-lead` and `.section-header` are shared classes for later pages.

**Checks run** (headless Chromium through Playwright, against the running app on scratch databases: one freshly seeded, one with the demo student's upcoming bookings removed; the project's own `BookingRoom.db` was not used)
- Clean build: 0 warnings, 0 errors.
- Both states at 390, 768 and 1440px, then 360, 767, 1023, 1024, 1280 and 1920px: computed sizes, spacing, colours and type equal the Figma values (heading 24 under the header on mobile and tablet, 40 on desktop; heading to actions 24; actions 86 high, 16 apart, half the column each below desktop and 200 wide on desktop; actions to Next booking 32 below desktop and 24 on desktop; heading row to card 16; card 170 and 206 high; empty panel 146 and 150 high); hover on both actions; heading order h1, h2, h3; Dashboard active in the nav and the menu; no console or network errors; no horizontal scroll; tab order and a focus ring on every stop; axe reports no violations. Screenshots at 390, 768 and 1440px were compared with the four Figma nodes by eye.
- Live data: the seeded card showed the booking in progress (Database revision, 14:00–16:00, checked at 14:09 campus time) with "View all (3)".
- The menu opens over the Dashboard and Escape closes it (390 and 768px). With JavaScript off (390 and 1440px) both states render the same content.
- The built CSS only gained rules (67 lines added, none removed).
- Icon fix and audit: the location pin (`campus-and-area`) had no inner circle, because Figma's SVG export of that master leaves the second sub-path out. The circle is now in the sprite, taken from the layer's vector path. All 31 sprite icons were then compared with the Figma icon set (node 229:5067 rendered at 4x, the sprite rendered at the same size in Chromium): no icon has ink the other render lacks within half a Figma pixel, and each master's vector layers have the same shapes as the sprite. The same comparison on the previous sprite flagged the pin and nothing else.

- The developer built it after the icon fix, ran it and tested it: clean.

**Not tested:** Firefox, Safari and real devices; a screen reader (the "View all" wording was read from the markup); 200% zoom and larger browser text; a pixel overlay of the pages against Figma; the tablet walkthrough frame was not opened, so tablet was checked against the breakpoint rule (mobile layout in the 600px column); the step 1 and 2 scripts were not rerun; the skill's rendered detector was not run.

### Step 4 record (Book a room)
Built in four parts, each reviewed by the developer, and committed once at the end of the step: (1) search and the mobile and tablet list, (2) filters, (3) desktop frame, (4) timeline. All four are built, checked and reviewed.

**Rules agreed for this step**
- **Default state:** a first visit has no room selected, so no Selected block and no selection bar. "Selected" is a status label, not a link. A selected room is dropped when it is taken at the chosen time, filtered out or unknown.
- **Default time:** campus now rounded down to the half hour plus 30 minutes, two hours long. Before 08:00 it is 08:00–10:00 today; a late start ends at 22:00 (20:30–22:00); from 21:30 it is 08:00–10:00 tomorrow. A later day with no times in the address starts at 08:00–10:00.
- **Address values:** a past or unreadable date becomes today. A start or end that is not on the 30-minute lists counts as missing, and both times then come from the default. An unknown campus, building, floor, minimum seats or equipment value is ignored (with everything below it for campus and building); it is not a "no match".
- **Free at the chosen time:** no booking of the room that day overlaps the chosen start and end (`StartUtc < end && EndUtc > start`, the repository's rule). Student bookings and campus blocks both count. It is checked on the one query result, not with `RoomSearch.VacantOnly`, because the match count needs the taken rooms too. A start that has already passed is not checked here.
- **Counts:** `TotalRooms` is every room, `MatchCount` the rooms that pass the filters, `FreeCount` those that are also free. Mobile and tablet show `FreeCount`; desktop shows `MatchCount`, or `FreeCount` with Vacant only. Each describes what is listed. The count line shows only while a filter is chosen.
- **Filters (n):** campus, building, floor and minimum seats count one each, and every equipment item counts one. Clear filters removes them all and keeps the date and times. Minimum seats offers 2, 4, 6, 8, 10 and 12 "or more".
- **Empty states:** no room passes the filters: "No rooms match your filters" / "Try fewer filters.", with no button. Rooms pass but none is free: "No rooms are free at this time" / "Try another time or day."; desktop shows it only when it has no column to show (Vacant only with nothing free).
- **End not after Start:** the field message under End ("Choose an end time after {start}."), and nothing is listed on any layout. This is the only check on Book a room; `Helpers/BookingTimeValidator` starts with this rule.
- **Mobile Date options:** today and the next 13 days, plus the chosen date when it lies further ahead.
- **Desktop page:** full width, back link 40 below the header. Start, End and Vacant only submit on change with JavaScript; without it, Apply filters submits them.
- **Calendar:** the month arrows change a view-only `month` value, not the chosen date. Previous month is disabled on the current month; days that have passed are disabled.
- **Room pager and columns:** five rooms per page. There are always five columns: with fewer rooms (a short last page, filters, Vacant only) the rooms keep their width and the remaining columns stay empty with their grid lines. A page number past the end becomes the last page. A new search or another day starts on the first page.
- **Narrow desktop:** at 1024px the Select room label wraps inside its column; from about 1130px it fits on one line. The toolbar wraps to a second row below about 1280px.
- **Timeline:** the whole day (08:00–22:00) is laid out and the page scrolls; the room header row sticks to the top of the window. Figma's frame clips the day at 892 high; the code's frame is 184 + 908. No line is drawn under the stuck header row (kept after the developer's review). Inside the frame the day ends on the 22:00 mark (the developer's decisions after seeing the end of the day, which Figma's clipped frame never shows): no padding below the mark, no 22:00 label and no 22:00 hour line. The frame's bottom line takes the hour line's place, so a block or selection that ends at 22:00 has the same clearance as one that ends on any other hour, and the end time is implied. A grid without the frame, such as the room page's, keeps the 12px, the label and the line.
- **Blocks:** every student booking shows as "Booked" with no title or name, the demo student's own included (so the seeded Database revision is a Booked block on A-204). A campus block shows its title with the hatch. The Selected block is the chosen time on the selected room. A booking that reaches outside 08:00–22:00 is drawn for the part inside the grid and keeps its real times in the text; one wholly outside is left out. The app itself cannot make such bookings.
- **Block positions:** two CSS custom properties in a `style` attribute (hours after 08:00 and length in hours), the one inline-style exception. They are written with `InvariantCulture`, so the decimal point is the same on every machine.
- **Selection bar:** shows once a room is selected and stays while the student pages through the room columns. Continue to booking is a plain link; the booking form checks the date and times. While the bar shows, the page ends 62 lower.
- **Edit mode:** `bookingId` is carried in links only. Leaving the edited booking out of the free check and the blocks waits for step 8, and so does whether Continue to booking carries a changed date and time to the edit form.
- **Scroll position:** Select room, another day and the pager reload the page at the top. Left as is after the developer's review.

**Built**
- Theme: `--spacing-book-sidebar` (296), `--spacing-timeline-gutter` (50), `--spacing-time-input-width` (104) and `--spacing-selection-action-width` (224), named after the Figma `size/*` variables. Part 4 needed no new token. `size/time-input-width` was raised from 96 to 104 in Figma and the theme, because the widest time ("09:00") did not fit.
- `RoomsController`: `Index` (one query for every layout), `Filters`, and `Buildings` and `Floors` (JSON arrays of names and floor numbers only). All campus time conversion happens in the controller through `CampusTimeConversion`.
- Helpers: `BookingTimeOptions` (time lists, `HourMarks`, `DefaultSelection`), `BookingTimeValidator` (end after start) and `RoomSearchBuilder` (defaults, filter clean-up, `IsFree`, `ToBlocks`, paging, query fields, dropdown options, the calendar). The rules take "now" or the day as a parameter, so they can be unit tested.
- Models: `RoomSearchInput` (with `Month` and `Copy()`), `RoomSearchViewModel`, `RoomFiltersModel`, `RoomTimelineModel` (with the `RoomAvailability` state, `SelectHref`, `Blocks` and `BlocksLabel`), `TimelineBlockModel` with the `TimelineBlockKind` enum, `TimelineGridModel`, `SelectionModel`, `MonthCalendarModel`, `DateStepperModel`, `RoomPagerModel`.
- Views: `Rooms/Index`, `Rooms/Filters`, and the partials `_RoomResult`, `_RoomFilters`, `_MonthCalendar`, `_DateStepper`, `_RoomPager`, `_RoomTimeline` (the sticky room header row, then the grid), `_TimelineGrid` (hour labels and lines, one column of blocks per room, empty columns up to five), `_TimelineEvent` (one block), `_TimelineLegend` and `_SelectionBar`.
- Timeline styles: `.timeline-grid`, `.timeline-hours`, `.timeline-column`, `.timeline-event` (Booked; `.timeline-event-selected` and the shared `.hatch` for the other two), `.timeline-legend`, `.selection-bar`. Only the rooms on the shown page of columns get their blocks.
- Screen readers: the hour scale is hidden; each room column is a list named after the room and date ("A-204, Thu, 1 Oct 2026"), and a room with no blocks has no list; a 30-minute block keeps its time as hidden text; the legend is a list; the bar is a section named "Your selection".
- `Rooms/Index` is one GET form for both layouts. The sidebar (calendar and filters) is hidden below desktop, where its controls still travel with the form; `desktop:hidden` and `max-desktop:hidden` pick the pieces of each layout. `roomId`, `bookingId` and `month` travel as hidden fields.
- `_Layout`: `ViewData["PageWidth"] = "full"` gives the full-width desktop page.
- Shared classes changed: `.icon-text` and `.equipment-list` take their text size from the component (Body small in `.room-summary`, Body in `.room-result`). New shared pieces: `.field-row`, `.segmented` with `.segment`, `.switch`, `.checkbox-row` with `.checkbox`, `.btn-static`, `.icon-flip`.
- `site.js`: the dependent dropdowns (fetch, reset the children, fall back to Apply filters when a fetch fails) and the desktop submit-on-change.
- The Dashboard and header links to Book a room use the Rooms action.

**For the next steps**
- The dropdowns read ModelState before the model, so the controller resets ModelState to the values the page uses. Fields get short query names through `EditorFor`'s third argument.
- Links that keep the search come from `RoomSearchBuilder.Fields` through the controller's `LinkWith`.
- The card, the columns frame, the column dividers and the hour lines are 0.5px inset shadows, so they take no space and the columns are exactly 198 wide at 1440px. The frame's hairline is on an overlay so the stuck header row does not cover it.
- Room page (step 5): `_TimelineGrid` takes any number of rooms and columns, so the one-room timeline is `new TimelineGridModel([room], 1)` with the room's blocks from `RoomSearchBuilder.ToBlocks`. `_TimelineLegend` and `_TimelineEvent` are ready to reuse. The selection bar is desktop only (`max-desktop:hidden` is in the partial).
- Chosen here because Figma does not draw them: Previous day is a disabled button on today's date; stepper and pager segments use the secondary button's hover colour; equipment icons carry their name as a tooltip and as screen-reader text; a block title longer than its block ends in an ellipsis.
- An unchosen dropdown leaves an empty name in the address after Apply filters (`minSeats=`); the page ignores it. Left as is.
- Written-out addresses that return 404 until their step: "View room" (`/Rooms/Details/{id}`, step 5), Continue to booking (`/Bookings/Create`, step 6, and `/Bookings/Edit/{bookingId}`, step 8).
- The legend swatch keeps Figma's 7px hatch step (Timeline / Legend); the blocks use the Timeline / Event master's 10px step. One CSS pattern (`.hatch`) draws both.

**Checks run** (headless Chromium through Playwright against the app on scratch databases: one freshly seeded, one copy with twelve rooms and, for part 4, one copy with edge-case blocks; the project's own `BookingRoom.db` was not opened. For parts 1 to 3 the developer's app was running, so the builds went to a separate output folder; part 4 was built in place.)
- Build: 0 warnings, 0 errors.
- Part 1: behaviour by address (default time, free rooms, both empty states, End not after Start, bad or past values, later days); the form keeps the search across a submit, also with JavaScript off; layout at 390px against 207:4929 and 741:10970 and the 600 column at 768px. The time rules were run against the built assembly at twelve clock times, including before 08:00, 20:10, 21:30 and 23:50.
- Part 2: 01, 01b, 01c, 01d and Clear filters at 390 and 768px with and without JavaScript; filters survive Filters ↔ Book a room; a blocked fetch falls back to Apply filters; eight unfitting address values; layout at 390px against 747:36532, 747:36696 and 741:10863.
- Part 3: first visit, selection, calendar, stepper, submit on change, Vacant only, counts and empty states, sidebar filters, the pager on twelve rooms (pages 1 to 3, a page past the end, Vacant only), desktop without JavaScript; layout at 1440px against 761:18450, 747:19162 and 747:19845; nothing leaves its column or the card at 1024, 1130, 1280, 1440 and 1920px.
- Parts 1 to 3: no horizontal scroll at 360, 390, 767, 768, 1023, 1024, 1280, 1440 and 1920px; no console errors or failed requests; tab order with a focus ring on every stop; the room summary (156 and 160 high) and the Dashboard booking card (170 and 206) are unchanged.
- Parts 1 to 3, axe 4.10.2 (the script file was downloaded to a scratch folder, nothing installed): no violations on eight states of Book a room and Filter rooms at 390, 768 and 1440px.
- The developer ran parts 1 to 3: compiles clean. For part 1 the developer also reported their own screen reader, zoom and responsive checks as passed.
- The developer ran and reviewed part 4, asked for the end of the day at 22:00 to be changed (the Timeline rule above), and then reported that everything looks good and all checks come out clean.
- Part 4, at 1440px against 747:21274 and the Timeline / Event, Timeline / Legend and Selection bar masters (63 checks, all pass):
  - Legend 8 under the toolbar, 16px swatches, 24 between items; the frame at y 340, header row 184, grid 908.
  - Hour labels at 4 + 64n in the 50px gutter; each hour line a 1px row ending on its mark with the 0.5px hairline; no label or line at 22:00, where the grid ends; five columns of 198.
  - Every seeded block at its Figma position and size (for example A-204 Booked 09:00–10:30 at 6, 79, 186 × 89 and the Selected block at 6, 399, 186 × 121), with the title at 7, 4 (8, 5 in Selected); the three block styles and the hatch.
  - Selection bar at 360, 822, 1040 × 62, 16 above the window bottom, text at 17, 9, button 224 × 44; the page ends 94 below the card, and at the end of the page the card ends 16 above the bar with the end of the day clear of it.
  - The header row stays at the top while scrolling and covers the blocks passing under it.
- Part 4, behaviour: first visit (no Selected block, no bar, 32 at the page end); Select room, another day and the pager keep the selection (the bar also shows on a page of columns without the selected room); a taken, filtered-out or invalid-time selection is dropped; Continue to booking addresses with and without `bookingId`; two filtered rooms and Vacant only keep five columns with the hour lines through the empty ones; no legend or grid in the no-match, none-free and End-not-after-Start states.
- Part 4, edge-case rows added to a scratch database: a 30-minute block (25 high, title only, time kept as hidden text), a block from 06:00 that is drawn from 08:00, one to 23:30 that stops at 22:00, one wholly after 22:00 that is left out, a whole-day block (889 high) and a long title (ellipsis). A block or selection ending at 22:00 sits 3 below its start mark and 4 above the frame's bottom edge, the same as a block between two hour lines.
- Part 4, every width (360, 390, 767, 768, 1023, 1024, 1130, 1280, 1440, 1920): no horizontal scroll; legend, grid and bar on desktop only; the bar 16 inside the card on both sides; blocks 6 inside equal columns. Keyboard at 1440: the grid adds no stops, Continue to booking is the last stop after the last Select room, every stop shows the focus ring and none is covered by the bar or the header row. JavaScript off at 1440: the same blocks, legend and bar, and Select room works. No console errors, failed requests or error responses.
- Part 4, axe 4.10.2: no violations on five states (first visit, selected, filtered, edge-case blocks, second page of rooms) at 390, 768 and 1440px.
- Part 4, regression: the part 2 script passes (95). The part 3 script passes 91 of 94; the three differences are the intended part 4 changes (the frame is now 1104 high and 24 lower under the legend, and Continue to booking is a new last keyboard stop). The part 1 script was written before part 3 changed the markup (two count spans, sidebar filters instead of hidden fields) and was not adapted, so it gives no usable result; the part 3 and part 4 scripts cover the mobile and tablet layout.
- Part 4, the design skill's rendered detector (two desktop states): its findings follow the approved Figma design (DM Sans, bordered buttons and blocks inside the card, 14px checkbox labels, the disabled filter labels' contrast); nothing new to act on.
- Screenshots at 390, 768, 1024, 1280, 1440 and 1920px were compared by eye with the six Figma desktop frames; they differ only in live data (the date, and A-204's 14:00–16:00 being the seeded booking instead of the selection).

**Not tested:** Firefox, Safari and real devices (sticky headers and the fixed bar were only run in Chromium); a screen reader and 200% zoom by the assistant; the tablet walkthrough frame; a pixel overlay against Figma; the room summary inside a real page (its markup was injected into a page to measure the changed classes); a machine with a Norwegian number format (the block values are written with `InvariantCulture`, checked by reading the code).

### Step 5 record (Room page)
Built in one part. Figma was changed before the build: the room page's timeline now uses the library grid (gutter 50, 16-high hour labels, lines from 50, blocks 6 inside the column), and the two error frames no longer show a Selected block.

**Rules agreed for this step**
- **One GET form.** `GET /Rooms/Details/{id}` with `date`, `start`, `end` and `bookingId`. Nothing is saved, so there is no POST and no antiforgery token. Continue to booking is the form's submit button and adds `continue=true`.
- **Errors show after Continue to booking only.** The page is rendered again with the banner at the top of the content, the message under the field and the sent values kept. A visit without `continue` never shows an error.
- **Valid and free:** a redirect to `/Bookings/Create?roomId=…&date=…&start=…&end=…`, or to `/Bookings/Edit/{bookingId}?roomId=…&date=…&start=…&end=…` while a booking's room is being changed. The room page sends the date and times to the edit form too, because they can be changed here; step 8 decides whether Edit reads them. The desktop selection bar still sends only `roomId` in edit mode.
- **Taken at a valid time:** Continue to booking stays on the page with the banner "This room is unavailable for your selected time. Choose another time or room." and no field message. The check uses the day's bookings the page already loaded, with the same overlap rule as Book a room (touching ends are free). It stops the student early; the repository's check when the booking is saved stays the real one.
- **Start already passed today** is checked on Continue to booking ("Choose a start time later than now."). Book a room still does not check it, so a room page can open on a passed start and show its Selected block until Continue.
- **Selected block:** drawn only when the chosen time passed the checks, is a real range and is free. Otherwise the timeline shows the day's blocks without it.
- **Values in the address, plain visit:** the same clean-up as Book a room (now `BookingTimeOptions.Resolve`): a missing, unreadable or past date becomes today; a start or end that is missing or off the 30-minute lists gives the default times; end not after start is kept, with no Selected block and no message.
- **Values in the address, with `continue=true`:** validated as sent. A past date stays in the Date dropdown as an extra first option (as in 671:9241; the real path is a page left open past midnight). A time outside 08:00–22:00 stays as an extra option with the hours message. A missing or unreadable value, or a time inside the hours but off the lists, counts as missing: blank option, "Choose a date." / "Choose a start time." / "Choose an end time.". Without a usable date the timeline shows today.
- **A date too far ahead to work with** counts as unreadable, on Book a room and on the room page: a visit falls back to today, and Continue to booking answers "Choose a date." with the blank option. The pages need the day and the month after the chosen date, so the last usable date is 30 Nov 9999 (`BookingTimeOptions.LatestDate`); the calendar's `month` value has the same limit. No new rule or copy.
- **Unknown room id** (also missing or not a number): `NotFound()`, whatever else was sent.
- **Reload on change:** with JavaScript a changed Date, Start or End submits the form without `continue`, so the timeline and the Selected block follow the dropdowns. That reload opens at the Availability heading (the form's `#availability` fragment); Continue to booking has its own address without the fragment, so an error page opens at the top, where the banner is. Without JavaScript the timeline stays as it is until Continue to booking, which checks the new values.
- **Not on the page:** the timeline legend (the frames have none; every block has its own label).
- **Desktop:** no design and no link leads here, but the address works at any width. It shows the same content in the narrow 680 column.
- **Headings:** "Equipment" and "Availability" are h2 elements at Heading 3 size.

**Built**
- `RoomsController.Details`, with `RoomPageInput` and `RoomPageViewModel`. "View room" on Book a room now uses `Url.Action`. `BookingHref` builds the Continue to booking address for the desktop selection bar and the room page.
- `BookingTimeValidator`: `Validate(date, start, end, campusNow)` returns the errors in field order, each with its field (`BookingTimeField`), rule (`BookingTimeRule`: Missing, PastDate, OutsideHours, EndNotAfterStart, StartPassed) and message. `Banner(errors)` gives the banner: one rule its own sentence, different rules "Check the highlighted fields.". `RoomUnavailable` holds the taken-room sentence. `EndAfterStartError` stays for Book a room. A field never gets two messages; a passed start and an end before it are both reported.
- `BookingTimeOptions.Resolve` (the date and time defaults, moved out of `RoomSearchBuilder.ApplyDefaults` with the same behaviour), `IsInsideHours`, and `LatestDate` with `Readable` for the far-date rule. `Resolve`, `Validate`, `Details` and `RoomSearchBuilder.ShownMonth` use them.
- `RoomSearchBuilder`: `DateOptions` also keeps a past date as the first option; `TimeOptions(times, submitted)` and `WithBlank` build the dropdowns for the error state.
- `Rooms/Details.cshtml`: back link "Book a room" (date, times and `bookingId` kept), banner, room identity (`_InfoList`, compact, no dividers), Equipment (`_InfoList` with dividers; left out when the room has none), Availability (Date, Start, End, `_TimelineGrid` with one column), Continue to booking, "Nothing is reserved yet.".
- `TimelineGridModel.Dividers` and `.timeline-grid-plain`: the room page's one column has no line at its left edge. Nothing else in `_TimelineGrid` changed.
- Styles: `.room-page`, `.room-booking`, `.room-identity`, `.room-availability`, `.room-availability-title`. `.selection-bar-note` became the shared `.reserve-note` (selection bar and room page). No new token.
- `site.js`: the room page's reload on change.

**For the next steps**
- Step 6: `Review`, `Create` POST and (step 8) `Edit` POST call `BookingTimeValidator.Validate(input.Date, input.Start, input.End, campusNow)` and add each error with `ModelState.AddModelError("Input." + error.Field, error.Message)`. `error.Rule` lets the form build the banners that include the title ("Enter a title and select a date, start time and end time.", "Enter a booking title and choose an end time after the start time."). `BookingTimeValidator.RoomUnavailable` is the banner for `Create` → `Clash`.
- The clock-change rule ("This time doesn't exist on that date.") is not in the validator: a time inside 08:00–22:00 always exists in campus time. Step 6 decides whether it needs it when it converts to UTC.
- Step 6's mobile form links back to the room page ("Room A-204") with `Url.Action("Details", "Rooms", new { id })` plus `date`, `start` and `end`; its Edit fallback without JavaScript goes to the same address.
- Step 8: leaving the edited booking out of the room page's taken check and blocks, and whether Edit reads the date and times the room page sends.
- `RoomSearchBuilder.TimeOptions(times, submitted)` and `WithBlank` are ready for the booking form's Start and End dropdowns; the desktop form's empty state (674:8217) shows blank Date, Start and End.
- Continue to booking returns 404 until steps 6 (`Bookings/Create`) and 8 (`Bookings/Edit`).

**Settled after the developer's review**
- **Hour label colour:** the room page frames had muted hour labels and the desktop grid ink. Figma is aligned: the room page labels now use `color/ink`, as the code already showed. No code change.
- **Far dates in a typed address:** `date=9999-12-31` gave a 500 on the room page, and any date in December 9999 or `month=9999-12` gave one on Book a room (already so in step 4). Fixed with the far-date rule above.
- **Edit mode** (which values the edit form reads, and leaving the edited booking out of the taken check) stays with step 8.

**Checks run** (headless Chromium through Playwright against the built app on scratch databases: one freshly seeded, one copy where B-105 has no equipment and A-206 has a 30-minute booking; the project's own `BookingRoom.db` was not opened and the seed was not changed)
- Build: 0 warnings, 0 errors.
- Rules, run against the built assembly with fixed clock times (06:30, 12:00, 12:10, 20:10, 21:30, 23:50): 26 `Validate` and `Banner` cases (each rule alone, both times outside the hours, off-step times, a start of 22:00 and an end of 08:00, everything missing, a passed start with and without an end before it, a past date with a bad range) and 11 `Resolve` cases. All 37 pass. The first run found that a passed start hid the end-before-start error; fixed.
- Browser script, 149 checks, all pass (166 with the far-date checks below):
  - 390px against 207:4930 (A-204 with today's seeded blocks and a free selection): identity at 24 (132 high), Equipment at 180 (119), Availability at 323 (1120), Date at 359, Start and End at 441 (165 wide, 12 apart), timeline at 523 (920), labels ending at 44 and 16 high at 4 + 64n, lines from 50 and 292 wide on 12 + 64n, one column with no divider, blocks at 56 and 280 wide at their Figma tops and heights, Continue to booking at 1467, the note at 1535, content 1575 high.
  - 390px against 671:9169 and 671:9241: banner 66 and 46 high, the End field 108 and the Date field 92 with their messages, the sections 90 and 70 lower, content 1703 and 1667 high, no Selected block, `role="alert"`, `aria-invalid` and the message tied to its field.
  - Continue to booking with JavaScript on and off: a free slot to `Bookings/Create` and, with `bookingId`, to `Bookings/Edit/{bookingId}`; a taken slot (B-103 tomorrow against the seeded Project planning, 10:00–11:30) with the banner, the values kept and no field message, then corrected and continued; End before Start through the dropdowns. With JavaScript the changed dropdown reloads without `continue`, at `#availability`, 24 below the window top; without it nothing changes until Continue.
  - Overlap edges on B-103 tomorrow by address: 10:00–11:00, 11:00–12:00, 09:00–10:30 and 09:00–12:00 taken; 09:00–10:00 and 11:30–12:00 free.
  - Start passed today (run at about 20:45 campus time): banner and Start message on Continue; a plain visit shows no error.
  - Address values with `continue=true`: times outside the hours, an off-step start, nothing sent, unreadable values, a past date with a bad range. Plain visits: no values (the same default as Book a room), a past or unreadable date, a later day without times, end before start, a date 40 days ahead, a taken time.
  - 404 for ids 999, 0, -1, `abc`, a missing id, and an unknown id with valid values and `continue=true`.
  - Book a room → View room → back keeps the date, times and `bookingId`.
  - The variant database: no Equipment section for a room without equipment; a 30-minute block 25 high with the title only and its time kept for screen readers.
  - Widths 360, 390, 767, 768, 1023, 1024, 1280, 1440 and 1920, default and error state: no horizontal scroll, nothing outside its column; the 600 column at 768 with the back row full width; the 680 column on desktop with the 32/40 h1 and 20px section titles.
  - Keyboard at 390: logo, menu, back link, Date, Start, End, Continue to booking, each with a focus ring.
  - axe 4.10.2: no violations on five states (default, time error, past date, taken, everything missing) at 390, 768 and 1440px.
  - No console errors, failed requests or error responses other than the expected 404 from the booking form's address.
- Screenshots at 390, 768 and 1440px were compared by eye with the three Figma frames; they differed in live data and in the hour label colour, which Figma has since aligned.
- Regression on Book a room, with the step 4 scripts: part 2 passes (95), part 4 passes (63, with the renamed note class), part 3 passes 91 of 94 with the same three intended differences as in the step 4 record.
- The design skill's rendered detector on the time error state: two findings, both from the approved design (DM Sans, the 14px and 16px type steps); nothing to act on.
- The developer reviewed, built, ran and tested the step: clean.
- After the far-date fix (built into a separate output folder, because the developer's app was running; 0 warnings, 0 errors):
  - Before the fix six of nine probed addresses gave a 500 (Book a room with 1, 30 and 31 Dec 9999 and with `month=9999-12`; the room page with 31 Dec 9999, with and without `continue`); after it none does.
  - Rules: nine more cases (9999-12-01, -30 and -31 count as missing, 9999-11-30 is still usable, `Resolve` falls back to today). All 46 pass.
  - Browser script, 17 more checks for `9999-12-30` and `9999-12-31`: Book a room shows today with the times kept (mobile list and desktop stepper); a room page visit shows today with no error; Continue to booking shows "Choose a date." as banner and field message with the blank option, the times kept and today's timeline; `date=9999-12-01`, `month=9999-12` and Filter rooms answer 200; `9999-11-30` still goes on to the booking form. All 166 pass.
  - Regression rerun: part 2 passes (95), part 4 passes (63), part 3 passes 91 of 94 with the same three intended differences.

**Not tested:** Firefox, Safari and real devices (so the reload on change with arrow keys and the fragment were only run in Chromium); a screen reader and 200% zoom; the tablet walkthrough frame (tablet was checked against the breakpoint rule); a pixel overlay against Figma; the past date through a page really left open past midnight (checked by address); a machine set to another time zone than the campus one.

### Step 6 record (Create booking)
Built in one part, after the design decisions above were made in Figma.

**Rules agreed for this step**
- **Three pages, one save.** Add booking details posts to `Review`, which checks the values and shows Check your booking; nothing is saved. Confirm booking posts the same values to `Create`, which checks them again (they arrive as hidden fields) and saves once through the repository. Success redirects to `Confirmation/{id}`, which reads the saved booking.
- **Clash:** the form again with every value, the Room unavailable banner and "Choose another room"; "Try again" goes through Check your booking. `NotFoundRoom` → 404; `InvalidTimeRange` → the End message.
- **Typed values survive leaving the form.** Change room, Edit without JavaScript and the back link from Check your booking carry a draft of the form in the address, encrypted with ASP.NET Core Data Protection and valid for two hours (no session, no database). Book a room and the room page pass it on; Continue to booking applies the new room or times, Cancel brings the form back as it was. Each tab has its own draft. A missing, altered or expired draft shows "Booking draft unavailable" with a link to Book a room, never an empty form.
- **Date & time on mobile and tablet:** one set of Date, Start and End controls for every width, collapsed behind the summary below desktop. With JavaScript, Edit opens them and Cancel puts the previous values back; without it, Edit goes to the room page. A date or time error opens them.
- **Validation:** title required (up to 80 characters), description optional (up to 300); date and times through `BookingTimeValidator`, checked again on Confirm against the current time. Banners follow the copy table. Times convert to UTC with `CampusTimeConversion` before saving, and back for the confirmation.
- **Saved fields:** title, description, room, start and end from the form; the name (`DemoStudent.Name`) and type (StudentBooking) from the server.

**Built**
- `BookingsController`: `Create` GET, `Navigate`, `Review`, `Create` POST, `Confirmation`, `DraftUnavailable`. Models: `BookingFormInput`, `BookingNavigationInput`, `BookingFormViewModel`, `BookingReviewViewModel`, `BookingReceiptModel`.
- `Helpers/BookingDraft.cs`: the draft and its protector (registered in `Program.cs`). `RoomsController` and the room views carry the draft and show Cancel while one is set.
- Views `Bookings/Create`, `Review`, `Confirmation` and `DraftUnavailable`; partials `_DateTimeSection`, `_BookingOverview`, `_BookingTicket` and `_FloorPlan`; `wwwroot/js/booking-form.js` (Edit and Cancel); the five floor plans in `wwwroot/maps/`.
- Theme: `--spacing-selected-room-width` (320) and `--spacing-success-badge` (56).

**For the next steps**
- Step 7: the confirmation's My bookings link starts working.
- Step 8: Edit reuses `BookingTimeValidator`, `BookingFormViewModel` and `_DateTimeSection`; its Change room uses `bookingId` rather than a draft. The confirmation's View booking link starts working.

**Checks run** (headless Chromium through Playwright, against throwaway databases; `BookingRoom.db` and the seed were not changed)
- Clean build: 0 warnings, 0 errors.
- 303 browser checks: both journeys with JavaScript on and off; every validation rule and banner; unreadable and altered values; antiforgery; Review saving nothing; a real save and a refresh of the confirmation; a clash and Try again; a booking made by someone else between Review and Confirm; summer and winter times; drafts through Change room, Edit, Back and separate tabs; missing and altered drafts.
- A small test harness for the draft (round trip, tampering, expiry) and the save results.
- Layout from 360 to 1920px, long text, keyboard order and focus.
- The developer built and tested it: clean.

**Not tested:** Firefox, Safari and real devices; a screen reader; 200% zoom; a pixel overlay against Figma; a page left open past midnight or across the clock change; two saves at the same moment.

### Step 7 record (My bookings)
Built in one part, after Figma was updated: `size/booking-search-width` (320), the count line's 8 column gap, 16 under the tabs and between the cards on every mobile frame, 44-high tab bars, and the desktop filter panel 8 below the search row, right-aligned with the filter button.

**Rules agreed for this step**
- **The list state lives in the address:** `tab` (`past`, otherwise Upcoming), `search` (trimmed), `range` (`week`, otherwise Any time) and `filters=open`. `range` always means the applied range. Links never write a default, and an unknown value falls back to the default. A submitted form can leave `search=` or `range=any` in the address; the page reads them as the defaults.
- **One GET form** holds the search field, the tab and the range. Enter in the search field and Apply filters send the same form, and the panel closes. The filter button is a link that toggles `filters=open`: as a submit button it would be the form's default, and Enter in the search field would open the filters.
- **What each link keeps:** Clear search removes the search and keeps the tab and the range. Clear filters removes the range and keeps the tab and the search. The tabs keep the search and the range. Every link except the filter button closes the panel.
- **This week:** Monday 00:00 to the next Monday 00:00 in campus time, end exclusive, sent as `FromUtc` and `ToUtc`; Any time sends neither. One clock reading sets `NowUtc` and the week. The label reads "(5 Oct – 11 Oct)".
- **Count line and empty states:** the texts are under Copy and validation. The Clear links show beside a count of one or more; with nothing listed, the panel has the buttons. Both tabs use the same empty state.
- **Toast:** the view reads `TempData["Toast"]` once and renders `_Toast` first in the content. Only "Booking deleted" lands on this page; "Changes saved" goes to Booking details (step 8).
- **Tabs between 649 and 767px,** where the window is wider than the content column: the divider still runs edge to edge, and the first tab starts at the column's edge.

**Built**
- `BookingsController.Index` and `Helpers/BookingListBuilder` (address clean-up, week bounds, count text, address values for links, empty states; "today" is a parameter). Models: `BookingListViewModel`, `BookingTabsModel`.
- `Bookings/Index`, `_BookingTabs` and `_BookingFilters`. The page is three rows of the page shell: the content above the tabs, the tabs, the list.
- Styles: `.bookings-top`, `.bookings-heading`, `.booking-controls`, `.booking-search`, `.booking-filters`, `.tabs` with `.tab`, `.booking-list` and `.search-summary-row`. Theme: `--spacing-booking-search-width`. `.message-panel-title` now breaks a long word.
- `site.js`: the toast announcement. The Dashboard, header and confirmation links to My bookings use the Index action.
- Step 6 follow-ups: `Helpers/FloorPlans` holds the floor-plan lookup, and the booking title is trimmed before saving.
- Chosen here because Figma does not draw them: the tab hover (as the desktop nav link), the search field's hover and focus (as the form field), and 16 between two Clear links.

**For the next steps**
- Step 8: Delete sets `TempData["Toast"]` to "Booking deleted" and redirects to `/Bookings`; Edit sets "Changes saved" and redirects to Details, which renders the toast the same way. The View booking links are still written out in `HomeController`, `BookingsController.Index` and `Confirmation`.
- `Controllers/ToastPreviewController.cs` was a temporary, Development-only way to show the toast before step 8. It was deleted after the screen reader check and never committed.
- Open: whether Booking details links back to plain `/Bookings` or to the list state the student came from.

**Checks run** (headless Chromium through Playwright against the built app on throwaway databases: one freshly seeded, one without the demo student's bookings, one with only her past booking and one with edge rows; `BookingRoom.db` and the seed were not changed)
- Build: 0 warnings, 0 errors. The built CSS only gained rules.
- Rules against the built assembly, 73 checks, all pass: the week for every weekday, both clock-change weeks (167 and 169 hours) and the year end; address clean-up; count text; address values; the four empty states; the floor-plan lookup.
- Browser script, 531 checks, all pass:
  - Every state by address: Upcoming, Past, search by title and by room, no match, This week, search and week together, panel open, unknown values. The search, filter and tab journeys with JavaScript on and off.
  - Edge rows: a booking in progress is Upcoming and comes first; one that ended at midnight is Past; the week takes in Monday 00:00 and Sunday 21:30 and leaves out the next Monday; other students' bookings and campus blocks never show; `%`, `_` and markup in a search or a title are read as text.
  - Toast, through the preview address: shown once, gone on reload, Dismiss with and without JavaScript, and the message added to the live region after load. The preview answers 404 outside Development.
  - Layout at 390, 768 and 1440px against the frames: the title, search, count line, panel (296 × 256, and 260 on desktop), tabs, cards, empty panels (146, 166 and 150 high) and toast. No horizontal scroll and nothing outside the column at 360, 390, 767, 768, 1023, 1024, 1280, 1440 and 1920px, also with a 200-character search.
  - Keyboard order with a focus ring on every stop; axe 4.13 reports no violations on eight states at 390, 768 and 1440px; no console errors or failed requests.
  - A real save on a throwaway database: the title is stored without the spaces around it, and the confirmation shows the room's floor plan.
- Screenshots at 390, 768 and 1440px were compared by eye with the Figma frames; they differ only in live data.
- The first run found two faults, both fixed: the tab divider stopped at the content column between 649 and 767px, and a long search term widened the no-match panel.

- The developer checked both toasts with a screen reader through the preview address: both are announced on page load.

**Not tested:** Firefox, Safari and real devices; 200% zoom; a pixel overlay against Figma; the tablet walkthrough frames (tablet was checked against the breakpoint rules); a page left open across midnight on Sunday.

### Step 8 record (Details, edit, delete)
Built in four parts: (1) Booking details and ownership, (2) Edit booking, (3) Change room from Edit, (4) Delete. Figma was updated along the way: `size/dialog-width` (520), `size/booking-time-width` (152), the Edit buttons bound to `size/selection-action-width`, the Edit note ("when you save") and "Nothing is reserved yet." as Caption everywhere.

**Rules agreed for this step**
- **Own bookings only.** A booking is the demo student's when its name is `DemoStudent.Name` and its type is StudentBooking. Every booking page, and Book a room and the room page with `bookingId`, answer 404 for anything else.
- **Booking details:** no description row when there is none; line breaks kept. The back link and the redirect after a delete go to `/Bookings`, or `?tab=past` once the booking has ended.
- **Edit booking:** one POST, no review step. Success → Booking details with "Changes saved"; a clash shows the conflict banner with the values kept.
- **Edit time rules:** as on Create, except the past-date rule only applies when the date changed, and the start-passed rule only when the date or start changed, so a started or ended booking can still be edited.
- **Change room from Edit:** carries the typed values in the two-hour draft, which now holds the booking id; a draft only returns to its own form, otherwise Booking draft unavailable. In edit mode Book a room and the room page leave the edited booking out, so its own slot is free; the note reads "Your current booking stays reserved until changes are saved."; Cancel returns to the edit form.
- **What Edit reads from the address:** `roomId`, `date`, `start` and `end` fill in the form; missing values come from the draft or the saved booking; an unusable date or time shows its message; an unknown room answers 404.
- **Delete dialog:** `GET /Bookings/Delete/{id}` shows Booking details with the dialog over it, so it works without JavaScript. The page behind is `inert` and does not scroll; the title takes focus. Delete booking is a POST with the antiforgery token. Keep booking and Escape return focus to Delete booking; the backdrop does nothing. After a delete, My bookings opens with the "Booking deleted" toast.
- **Buttons and Enter:** Discard changes is Secondary, and the markup order matches the screen at each width. A visually hidden first submit button makes Enter submit both booking forms.
- **Step 6 corrections:** "Your selected room" and "Directions" are Heading 2; Date, Start and End are 310, 152 and 152 on desktop.

**Built**
- `BookingsController`: `Details`, `Edit`, `Delete` and `FindOwnBooking`. `RoomsController` handles edit mode. Helpers: `DemoStudent.Owns`, `BookingTimeValidator.ValidateEdit`, `RoomSearchBuilder.LeaveOut`, the booking id in `BookingDraft`.
- Views `Bookings/Details` (with the dialog, through the layout's new `Overlay` section) and `Bookings/Edit`; `_DateTimeSection` edit mode; `BookingDetailsModel` and `FloorPlanModel`.
- Theme: `--container-dialog-width` and `--spacing-booking-time-width`. `site.js`: the dialog's Escape and focus.

**For the next steps**
- Step 9: every `NotFound()` is an empty page until the error pages and Tara's status-code handling are in.
- Step 10: in Firefox and Safari, check Enter on both booking forms, `inert` and `autofocus` in the dialog, and focus after Keep booking.

**Checks run** (headless Chromium through Playwright, on throwaway databases; `BookingRoom.db` and the seed were not changed)
- Build: 0 warnings, 0 errors.
- 59 rule checks: the edit time rules at fixed times, leaving the edited booking out, the draft with a booking id, ownership.
- 626 browser checks: Booking details, every Edit rule and banner, a real save and a conflict, both Change room journeys with Cancel, draft mismatches, the dialog's keyboard path, a real delete, the 404s and missing antiforgery tokens, JavaScript off, layout at 390, 768 and 1440 against the frames, nine widths, keyboard and axe.

**Not tested:** Firefox, Safari and real devices; a screen reader; 200% zoom; a pixel overlay against Figma; the tablet walkthrough frames; a started booking in the browser; a draft expiring; two saves or deletes at the same moment.

### Step 9 record (Error pages)
Built in one part. Figma was updated first: the mobile 404 and 500 content starts 24 below the header like every other page, the four frame descriptions were corrected, and the nav layer in the desktop header is named "Primary navigation".

**Rules agreed for this step**
- **Who does what:** the views, the two actions and the "Try again" rule are part of this task. Tara adds the status-code line in `Program.cs`, the logging and the tests (Error hand-off).
- **Addresses:** `/Home/Error` for an unhandled exception; `/Home/StatusPage?code={status}` for an error status without a page.
- **Which page:** 404 shows Page not found. Any other error status (400 from a missing antiforgery token, 405, 503) shows Something went wrong.
- **Status:** each page answers with the real status, also on a direct visit: `/Home/Error` answers 500, and a `code` outside 400–599 counts as 404.
- **Try again:** the `Referer` header, used only when its scheme, host and port are the current request's. Only the path and query are kept. The error addresses, `/Bookings/Review`, `/Bookings/Navigate` and `/Bookings/Create` without a query (pages that only exist as the answer to a form post) give My bookings, and so does a missing or unreadable header. The view checks the address with `Url.IsLocalUrl` once more.
- **The wording "nothing was saved"** stays as approved. It cannot be promised for an exception thrown after a save; that case is on Tara's list.

**Built**
- Views `Shared/NotFound` and `Shared/Error` (the template's page is replaced): one `_MessagePanel` (Empty state) with its title as the h1, in the 680 column, nav state None, no back link. No new styles.
- `HomeController`: `Error`, `StatusPage` and the shared `ErrorPage`. `Helpers/ReturnAddress.cs`. `ViewModels/ErrorPageModel`; the template's `Models/ErrorViewModel.cs` is deleted.
- `Program.cs` is unchanged.

**For the next steps**
- Until Tara adds the status-code line, every `NotFound()` is still an empty page. Outside Development an exception already shows the 500 page through the template's `UseExceptionHandler("/Home/Error")`.
- Step 10: the header's menu panel has its own h1 ("Menu"), so every page has two h1 elements in the markup. It is hidden while the menu is closed, and axe reports nothing. Decide whether it stays an h1.

**Checks run** (headless Chromium through Playwright, on throwaway databases; `BookingRoom.db` and the seed were not changed. The pages were reached through a temporary status-code line in `Program.cs` and a temporary preview controller; both were deleted before staging.)
- Build: 0 warnings, 0 errors. The built CSS did not change.
- 739 browser checks, all pass, run twice: against the build in Development and against a published build in Production.
  - Status and content for 404s (unknown addresses, unknown booking and room ids, a missing static file), an exception, and statuses 400, 405, 503 and 599, each by GET, and an exception, a 404 and a missing antiforgery token by POST. A form field named `code` does not change the page.
  - Texts, document title, one visible h1, button order and addresses, no active nav item, no-store.
  - Try again: followed in the browser from a link and a form, and 34 `Referer` values (missing, unreadable, other site, other scheme, port or host, look-alike hosts, `//`, the error addresses, the POST-only pages, query kept, markup in the query). The view's own check with seven addresses and without a model.
  - Layout at 390, 768 and 1440px against the frames: the panel at 24 below the header on mobile and tablet (342 × 242 and 342 × 222 at 390) and 40 below it on desktop (680 × 206), type, colours, gaps and button sizes. No horizontal scroll and nothing outside the window at ten widths from 320 to 1920px.
  - Keyboard order with a focus ring on every stop and Enter on the primary link; axe 4.10 reports no violations on both pages at the three widths; the mobile menu opens; JavaScript off; no console errors or failed requests.
- Screenshots at 390, 768 and 1440px were compared by eye with the Figma frames; the line breaks match.
- After the temporary code was deleted: the build is clean, `/Home/Error` answers 500 and `/Home/StatusPage?code=404` answers 404 with their pages, and the preview addresses answer 404.
- The first run found no fault in the pages. It found two things about the runs: a Production run of an unpublished build served the stylesheet, script and icon sprite empty to a browser (0 bytes with `Accept-Encoding: gzip`, from a build in a separate folder), so the pages were unstyled there; and a GET to `/Bookings/Review` answers 404 from a build and 405 from a published build. Both are in the hand-off.

**Not tested:** Firefox, Safari and real devices; a screen reader; 200% zoom; a pixel overlay against Figma; the tablet walkthrough frames; an exception from the real repositories or after a save; the logging calls named in the hand-off; a Production `dotnet run` from the project's own `bin` folder (the developer's app was running from it).

### Step 10 record (Final pass)
**Checks run**
- Clean build: 0 warnings and 0 errors. All checks used fresh throwaway databases and copies for extra states. `BookingRoom.db` was not opened or changed.
- Chromium, Firefox and WebKit (Playwright, Windows): screens and states from steps 1–9 at 390, 768 and 1440px, compared with their Figma nodes. Labels, headings, focus, contrast and horizontal overflow checked, including breakpoint edges, long inputs, empty lists, past-only bookings and twelve-room paging.
- Dashboard through booking, review, confirmation, editing and deleting passed with JavaScript on and off. Room changes, retained input, clashes before confirmation, validation rules, missing antiforgery tokens, ownership checks, refreshes and toasts passed. Both error pages were opened directly.
- Enter on Book a room did not open Filters. Enter submitted Add booking details and Edit booking. Closed dropdown arrows changed one option and reloaded the page, leaving focus on the document; this interaction is unchanged.
- The menu exposed exactly one h1 when closed, open and opened through `:target`. The delete dialog kept the page behind it inert, focused its title and returned focus to Delete booking after Keep. Escape worked with JavaScript. Full Tab traversal passed in Chromium and Firefox. WebKit skipped plain links in both the app and an isolated page.
- Timeline dimensions were compared before and after the line changes at device scales 1, 1.25, 1.5 and 2 in all three engines. The lines remained visible; fractional scales can soften their edges differently.
- Contrast on white: outline 3.67:1, focus ring 6.21:1, checked controls and active underline 14.07:1, placeholder 7.16:1, decorative border 1.41:1. Outline on the grey panel is 3.27:1. Disabled text on that panel is 2.38:1 and is exempt.
- Tablet Figma frame limits: the frames reuse mobile screens. Two Filter rooms frames show a wider column; the delete frame shows a mobile-width page behind the dialog. The app keeps the specified 600px column and responsive background.
- Fixed-time validation checks passed for started and ended bookings. A blocked font, larger default text and another browser locale/time zone were also checked.

**Fixed**
- The review note uses the existing 14px/20px style.
- Outline uses neutral-500 (`#80868F`), matching the Figma token.
- All former 0.5px lines are 1px. Timeline hours and column dividers use subtle; card and frame edges use border. Painted lines take no layout space. This replaces the earlier 0.5px descriptions; timeline and booking-block sizes are unchanged.
- Button-style links now accept Space without scrolling. Text links, native buttons and checkboxes keep their existing keys.
- Same-page navigation now restores focus once, with a visible ring and fallbacks for removed controls. Different-page navigation starts at the top. Both fixes passed in all three engines at 390 and 1440px.

**Not tested**
- Real Safari on a Mac or iPhone, and full link Tab traversal in WebKit. Figma comparisons were visual, without pixel overlays.
- Live sessions crossing a booking start, midnight, Sunday, a clock change or draft expiry; simultaneous saves/deletes; host locale/time-zone changes; real repository failures or exceptions after saving; logging and Production startup. These remain separate from the fixed-time and browser simulations.

By hand:
- [x] A screen reader, including menu, dialog, errors and toast announcements (the developer).
- [x] 200% zoom across the screens and booking journey (the developer).
- [ ] Real Safari on a Mac or iPhone: handed to Tara (Error hand-off, How to check it).

## Checks for completion
On a fresh database (a throwaway one through the connection string, or delete `BookingRoom.db*` first):
- Build with 0 warnings and 0 errors.
- Every screen at 390, 768 and 1440px matches its Figma node, apart from live data.
- The mobile and desktop journeys run from Dashboard through booking, editing and deleting.
- With client scripts off, each validation rule shows its messages and keeps the typed values; a POST without the antiforgery token is rejected.
- Keyboard: every control reachable with visible focus; the menu and delete dialog work.

Record what was run. Don't mark anything verified that wasn't run.

## Decisions
1. **Styling:** Tailwind CSS v4 with the standalone CLI (no Node install). Tokens go in `@theme`; the CLI builds `wwwroot/css/site.css`. Bootstrap is removed; jQuery and the validation scripts stay.
2. **Typeface:** DM Sans in Figma and in the app.
3. **Booking flow:** Add booking details → Check your booking → Room reserved, on every viewport. Nothing is saved until Confirm booking.
4. **Time options:** 30-minute steps from 08:00 to 22:00. Bookings start and end on :00 or :30, so the shortest booking is 30 minutes.
5. **Floor plans:** Map / Building A / Floor 2 (A-204, A-206) and Map / Building B / Floor 1 (B-101, B-103, B-105; B-102, B-104 and B-106 shown as neighbours), each with a Highlighted room option.
6. **Copy without a Figma screen:** approved as listed in the validation table. Description limit 300 characters (about 2–3 sentences).

## Open questions for the team
- Do we need to check a published build (`dotnet publish`) before delivery? Subapp 1 is run with `dotnet run`, so it isn't part of this spec. If we do: check that the published `site.css` and its compressed copies match the built file (one Production run in step 7 served a gzip copy one build behind), and if not, run the Tailwind build before the static files are compressed.

## References
- [Spec 02](02-backend-alignment-tammzz.md): repository methods, sample data and notes for the views task.
- [Design decisions](../docs/DESIGN.md), [Figma references](../docs/DESIGN_REFERENCES.md), [Phase 01](../docs/phases/phase-01.md).
- Course patterns: [MVC starter](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/Introduction/FirstMVC), [input validation](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/4-ErrorHandling-Logging/Demo-ErrorHandlingLogging-3-InputValidation).
