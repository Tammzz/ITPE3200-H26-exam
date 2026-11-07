# Web accessibility

Accessibility work and checks for Phase 01 — Subapp 1 · basic app, the early MVC progress delivery. The target is WCAG 2.2 level AA.

These results describe the basic screens. Phase 02's full MVC journeys and Phase 03's React/API implementation need their own runtime checks. The original Lighthouse PDFs are retained as evidence of the basic-app audit, not proof that the final apps have passed.

## What we did

**Structure**

- Semantic HTML: `header`, `nav`, `main`, headings in order, and real lists, buttons and links.
- The page language is set (`lang="en"`), and every page has its own title.

**Keyboard**

- Everything can be reached and used with Tab, Shift+Tab, Enter and Space.
- Every focused control shows a 2px focus ring.
- Escape closes the menu and the delete dialog.
- After a page reload, focus returns to the control the student was using.

**Screen readers**

- Every form field has a label, and its error message is tied to it (`aria-describedby`, `aria-invalid`).
- Error banners are announced when the page loads (`role="alert"`); the success toast is announced as a status (`role="status"`).
- Icon-only buttons have a text label (`aria-label`); decorative icons are hidden.
- Links that repeat, such as "View booking", are tied to their card's title so they can be told apart.
- The current page is marked in the navigation (`aria-current`).
- While the delete dialog is open, the page behind it is `inert` and focus starts on the dialog's title.

**Visual**

- Text has at least 4.5:1 contrast; control outlines, focus rings and icons have at least 3:1.
- Sizes are in rem, so the layout follows the browser's text size and works at 200% zoom.
- The layout is responsive at mobile, tablet and desktop widths (390, 768 and 1440px).
- Status is never shown by colour alone: errors have an icon and text, and unavailable times have a hatch pattern.

**Forms**

- Validation runs on the server, and submitted values are kept when there is an error.
- Errors show in a banner at the top and under the field they belong to.
- The main flows work without JavaScript.

## How we checked

| Tool                          | What it checked                                                                                   |
| ----------------------------- | ------------------------------------------------------------------------------------------------- |
| Keyboard only                 | Tab order, focus ring, Enter and Space on every control, Escape, where focus lands after a reload |
| NVDA (screen reader)          | Labels, headings, error and toast announcements, the delete dialog                                |
| Lighthouse (browser DevTools) | Automated accessibility audit of the Dashboard, Book a room, My bookings and Add booking details  |
| Browser zoom at 200%          | No lost or overlapping content                                                                    |
| Contrast measurement          | Colour tokens against their backgrounds                                                           |

**Result:** Lighthouse scored 100 for accessibility on all four pages. The reports: [Dashboard](lighthouse/Dashboard.pdf), [Book a room](lighthouse/Rooms.pdf), [My bookings](lighthouse/Bookings.pdf) and [Add booking details](lighthouse/Create%20Booking.pdf).

Lighthouse only finds what can be tested automatically, so the keyboard and NVDA checks were done by hand on every page.

## Known gaps

- There is no "Skip to content" link.
- Safari with VoiceOver on a Mac and an iPhone has not been tested yet.
