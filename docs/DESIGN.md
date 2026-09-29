---
name: campus-room-booking
status: evolving
---

# Design

Shared design record. Approved choices, scaffold styles and proposals are distinguished below; proposals still require a decision. Only implemented CSS tokens belong in machine-checked token groups in this frontmatter.

## Approved direction

- A responsive task-based website. Prioritise easy room discovery, clear booking details and understandable forms.
- **DM Sans for website headings and body**, revisable by explicit decision. Lato belongs to the wireframes.
- Use the current phase's Figma screens, shared library and agreed flows as the structural reference. Full-project screens are future context during Subapp 1.
- Repeated information, controls and icons should look like a consistent set. Reuse shared components and styles across states and pages.

## Observed implementation baseline

The current scaffold imports Google Fonts' upright variable DM Sans range, 100–1000, with display=swap. CSS uses a single `--font-family-ui` variable with system fallbacks, regular body text, bold headings and the same family for form controls.

Bootstrap is included in the standard MVC layout. Its current navigation, colours, widths, spacing and focus styling are scaffold defaults, not an approved final design system. The custom product views have not been established by this document.

Source: [site.css](../Subapp-1/wwwroot/css/site.css) and [shared layout](../Subapp-1/Views/Shared/_Layout.cshtml).

## Decisions still needed

Confirm colour roles, type scale, spacing, corner radii, page widths and responsive behaviour. Decide whether to customise the existing Bootstrap foundation or use a lighter plain-CSS approach. Do not add another UI framework just for exploration.

Use the latest Figma component values as evidence. Earlier equipment-row choices included 14px text, 10px vertical padding, a 12px heading/list gap and single thin dividers; verify the current source before adopting them as website-wide rules. Form input sizing needs its own readability and browser check.

## Proposed implementation approach

Start with two or three focused treatments of room details and a booking form. Keep the font and agreed interactions fixed. Compare desktop and mobile, including invalid input, before the frontend owner chooses the direction.

Then define CSS custom properties for repeated colours, typography, spacing, radii and layout widths. Reuse the Razor layout and typed partials for navigation, buttons, fields, equipment/details rows, room/booking summaries and feedback. Share SVG icons and explicit variants rather than copying a new version per page. Add abstraction only where it helps actual reuse.

## States and verification

Check semantic structure, labels, keyboard focus, readable contrast and the required empty, invalid, error and success states. Forms must preserve submitted values on validation errors. Preview success must not imply database persistence.

Inspect the rendered app at mobile and desktop widths. AI-assisted checks supplement each member's independent reading, testing and debugging. Record evidence in the task spec. Changes affecting another member's interface contract require coordination.

## Across phases

Carry approved decisions forward unless deliberately revised. Update this document when the implemented system changes, separating proposals from approved and implemented values. Revisit components and verification tools when a later course brief changes the stack; do not automatically redesign the whole product.
