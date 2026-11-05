# Spec 03: Views and forms: Subapp 1 · basic app

Owner: @Tammzz

Status: Implemented

Branches: `feature/views-and-forms`.

Integration: Merged to `main` through PRs #1 and #4.

Outstanding: Real Safari/iPhone and the deferred checks in the [full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md#checks-that-were-not-run).

Full step-by-step evidence is in Git history: `specs/03-views-and-forms-tammzz.md` at commit `edd3d2f`.

## Scope

Build the Phase 01 basic-app screens from Figma as server-rendered Razor views on the [spec 02](02-backend-bhavan-tammzz.md) repositories, at mobile, tablet and desktop widths.

This records the basic-app implementation and checks. Full-app changes belong to Phase 02.

- [X] Controllers and routes for the dashboard, rooms and bookings
- [X] Connecting the views to the repositories: mapping, campus time, saves, result handling, redirects
- [X] View models, Data Annotations, server-side validation, antiforgery, retained input
- [X] Layout, partials, styles from the Figma tokens, icons, and the 404 and 500 pages

Not in this task: repository internals (@Bhavan), exception middleware and logging (@Tara, [spec 04](04-qa-reliability-tara.md)), branding, accounts and the full-app screens for Phases 02 and 03.

## Requirements and contracts

1. **One codebase:** Every page is one Razor view; only the layout changes between widths.
2. **Figma is the source:** Every colour, space, radius and text size comes from a token. No invented sizes.
3. **The prototypes show examples:** The app shows live data and starts from the default state.
4. **Comments:** one short comment per class, method, Razor section and CSS block.

### Breakpoints

| Range   | Width         | Layout                                                                                |
| ------- | ------------- | ------------------------------------------------------------------------------------- |
| Mobile  | 0 to 767px    | Mobile screens, 24px side padding.                                                    |
| Tablet  | 768 to 1023px | The mobile screens with the content capped at 600px.                                  |
| Desktop | 1024px and up | Top nav, content columns of 1040px or 680px, Book a room with a sidebar and timeline. |

Mobile-first CSS. No horizontal scroll at any width from 320 to 1920px.

### Screen map - figma to codebase

Each screen's Figma frame is on the walkthrough pages linked in the [README](../../README.md#figma-pages).

| Screen                                                               | Route                                               | View                               |
| -------------------------------------------------------------------- | --------------------------------------------------- | ---------------------------------- |
| Dashboard, with and without an upcoming booking                      | `GET /`                                           | `Home/Index`                     |
| Book a room: search, filters, another day, no matches, room selected | `GET /Rooms?…`                                   | `Rooms/Index`                    |
| Filter rooms (mobile, tablet)                                        | `GET /Rooms/Filters`                              | `Rooms/Filters`                  |
| Room page (mobile, tablet), with its time errors                     | `GET /Rooms/Details/{id}`                         | `Rooms/Details`                  |
| Add booking details, with its validation states                      | `GET /Bookings/Create`, `POST /Bookings/Review` | `Bookings/Create`                |
| Check your booking                                                   | `POST /Bookings/Review`                           | `Bookings/Review`                |
| Room unavailable                                                     | `POST /Bookings/Create` (clash)                   | `Bookings/Create`                |
| Room reserved                                                        | `GET /Bookings/Confirmation/{id}`                 | `Bookings/Confirmation`          |
| My bookings: Upcoming, Past, search, filter, empty states            | `GET /Bookings?tab=&search=&range=`               | `Bookings/Index`                 |
| Booking details                                                      | `GET /Bookings/Details/{id}`                      | `Bookings/Details`               |
| Edit booking, with its recovery states                               | `GET` and `POST /Bookings/Edit/{id}`            | `Bookings/Edit`                  |
| Delete confirmation                                                  | `GET /Bookings/Delete/{id}`, the `POST` deletes | `Bookings/Details` with a dialog |
| Booking draft unavailable                                            | `GET /Bookings/DraftUnavailable`                  | `Bookings/DraftUnavailable`      |
| Page not found                                                       | any 404                                             | `Shared/NotFound`                |
| Something went wrong                                                 | an exception or another error status                | `Shared/Error`                   |

### How it's built

- **Controllers call repositories through their interfaces.** They map entities to view models; views never receive an entity.
- **Forms bind `BookingFormInput`** (room, title, description, date, start, end). The organiser's name and the booking type are set on the server.
- **Every POST checks the antiforgery token.** A successful save redirects, so a refresh does not save twice.
- **Three pages, one save.** `Review` checks the values and shows the summary. `Create` checks them again and saves.
- **Search state lives in the address.** The room search and My bookings are GET forms, so Back, refresh and bookmarks work.
- **Typed values survive leaving the form.** Change room carries them as an encrypted draft in the address, valid for two hours (`Helpers/BookingDraft.cs`).
- **Own bookings only.** Every booking page answers 404 for a booking that is not the demo student's (`DemoStudent.Owns`).
- **Times** are stored in UTC and shown in campus time through `Helpers/CampusTimeConversion.cs`. Options run from 08:00 to 22:00 in 30-minute steps.
- **Without JavaScript** every journey still works. Scripts only add conveniences (menu toggle, Escape in the dialog, dependent dropdowns, focus).

### Shared pieces

Each Figma component is built once in `Views/Shared/` and reused.

| Kind       | Files                                                                                                                                                                                                       |
| ---------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Page frame | `_Layout`, `_Header`, `_Logo`, `_BackLink`, `_Icon` (one SVG sprite)                                                                                                                              |
| Forms      | `EditorTemplates/Field` (label, control, message), `_DateTimeSection`, `_Banner`                                                                                                                      |
| Feedback   | `_Toast`, `_MessagePanel` (empty states, dialog, error pages)                                                                                                                                           |
| Bookings   | `_BookingCard`, `_BookingOverview`, `_BookingTicket`, `_BookingTabs`, `_BookingFilters`, `_InfoList`, `_FloorPlan`                                                                            |
| Rooms      | `_RoomResult`, `_RoomSummary`, `_RoomFilters`, `_RoomTimeline`, `_TimelineGrid`, `_TimelineEvent`, `_TimelineLegend`, `_MonthCalendar`, `_DateStepper`, `_RoomPager`, `_SelectionBar` |

**Styles.** The Figma variables are the `@theme` block in [Styles/site.css](../../Subapp-1/Styles/site.css), under the same names. Sizes are in rem with the Figma pixel value in a comment; lines and the focus ring stay in px. Typeface: DM Sans, self-hosted.

### Validation

All checks run on the server. On an error the same view is shown again with the submitted values. Date and time rules are in `Helpers/BookingTimeValidator.cs`, used by the room page and by every booking POST, so the messages are the same everywhere.

| Rule                                             | Message under the field                                           | Banner                                                                               |
| ------------------------------------------------ | ----------------------------------------------------------------- | ------------------------------------------------------------------------------------ |
| Title missing                                    | "Enter a booking title."                                          | the same                                                                             |
| Title over 80 or description over 300 characters | "Use 80 characters or fewer." / "Use 300 characters or fewer."    | "Check the highlighted fields."                                                      |
| Date, start or end missing                       | "Choose a date." / "Choose a start time." / "Choose an end time." | With a missing title: "Enter a title and select a date, start time and end time."    |
| End not after start                              | "Choose an end time after {start}."                               | "The end time must be later than the start time."                                    |
| Date in the past                                 | "Choose today or a future date."                                  | "The selected date is in the past."                                                  |
| Time outside 08:00 to 22:00                      | "Choose a time between 08:00 and 22:00."                          | the same                                                                             |
| Start already passed today                       | "Choose a start time later than now."                             | the same                                                                             |
| Room taken when saving                           | none                                                              | "This room is unavailable for your selected time. Choose another time or room."      |
| Edit: room taken at the new time                 | none                                                              | "Your changes were not saved because this time is unavailable; choose another time." |
| Several different errors                         | each field's message                                              | "Check the highlighted fields."                                                      |

On Edit booking, a rule about the past only applies to a value the student changed, so a booking that has started can still be edited.

### Error hand-off (@Tara)

- [X] **Views:** `Shared/NotFound` and `Shared/Error`, with `HomeController.StatusPage` and `HomeController.Error` to show them. Each answers with the real status code
- [X] **Try again** leads back to the page the student came from, only when it is a page on this site (`Helpers/ReturnAddress.cs`)
- [X] **Wiring (@Tara):** `UseStatusCodePagesWithReExecute` in `Program.cs`, Serilog behind `ILogger<T>`, and log lines in both actions
- [X] **Checked (@Tara):** unknown addresses and ids show the 404 page with status 404; a POST without the antiforgery token shows the error page with status 400; a repository failure in a Production run shows the 500 page and is logged

Good to know:

- Neither error action has `[HttpGet]`. A failed POST is run again with its own method and must reach them.
- A GET to a POST-only address (for example `/Bookings/Review`) shows Page not found.
- The 500 page says "nothing was saved". That holds for a failure before or during a save.

## Work

Each step ended with a clean build (0 warnings, 0 errors) and a check against Figma at 390, 768 and 1440px.

- [X] <a id="s03t01"></a> **S03T01** — **1. Foundation:** Tailwind with the tokens, DM Sans, layout, header and menu, back link, logo, icon sprite
- [X] <a id="s03t02"></a> **S03T02** — **2. Shared partials:** buttons, the field template, banner, toast, message panel, info list, room summary, booking card
- [X] <a id="s03t03"></a> **S03T03** — **3. Dashboard:** both states
- [X] <a id="s03t04"></a> **S03T04** — **4. Book a room:** search, filters, calendar, date stepper, timeline, selection bar, results list, dependent dropdowns
- [X] <a id="s03t05"></a> **S03T05** — **5. Room page:** the one-room timeline and its errors on Continue to booking
- [X] <a id="s03t06"></a> **S03T06** — **6. Create booking:** the form, validation, Check your booking, Room unavailable, Room reserved. 303 browser checks
- [X] <a id="s03t07"></a> **S03T07** — **7. My bookings:** tabs, search, This week filter, empty states, toast
- [X] <a id="s03t08"></a> **S03T08** — **8. Details, edit, delete:** ownership, Edit booking, Change room from Edit, the delete dialog. 626 browser checks
- [X] <a id="s03t09"></a> **S03T09** — **9. Error pages:** both views, the two actions and the Try again rule. 739 browser checks
- [X] <a id="s03t10"></a> **S03T10** — **10. Final pass:** every screen in Chromium, Firefox and WebKit, with JavaScript on and off

## Checks

Run with Playwright against the running app on throwaway databases; `BookingRoom.db` was never used.

- [X] Every screen and state at 390, 768 and 1440px against its Figma frame, and at the breakpoint edges
- [X] The full journey: dashboard, booking, review, confirmation, edit, delete. With JavaScript on and off
- [X] Every validation rule and banner, with the typed values kept. A POST without the antiforgery token is refused
- [X] A clash before confirmation, a lost draft, another student's booking id (404), refreshes and toasts
- [X] Keyboard: every control reachable with a visible focus ring; the menu and the dialog. No accessibility violations reported by axe
- [X] Contrast: control outlines at least 3:1 on white, the focus ring 6.21:1
- [X] A screen reader and 200% zoom (by the developer)
- [ ] Real Safari on a Mac and an iPhone. Deferred

What was not run is listed in the [full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md#checks-that-were-not-run).

### Recorded decisions

1. **Styling:** Tailwind CSS v4 with the standalone CLI. Bootstrap is out of the layout; jQuery and the validation scripts stay in `wwwroot/lib`.
2. **Typeface:** DM Sans in Figma and in the app.
3. **Booking flow:** Add booking details, Check your booking, Room reserved. Nothing is saved until Confirm booking.
4. **Time options:** 30-minute steps from 08:00 to 22:00, so the shortest booking is 30 minutes.
5. **Floor plans:** one exported SVG per sample room, with the room highlighted.
6. **Limits:** title 80 characters, description 300.

## References

- [Spec 02](02-backend-bhavan-tammzz.md): repository methods and sample data.
- [Design decisions](../../docs/design/DESIGN.md), [Figma references](../../docs/design/DESIGN_REFERENCES.md), [Phase 01](../../docs/planning/phase-01.md).
