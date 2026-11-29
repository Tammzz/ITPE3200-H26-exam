---
name: campus-room-booking
status: evolving
---
# Design

Shared design record for the website. Frontend design and tooling decisions belong to the frontend owner (@Tammzz) and are recorded here.

## Decisions

- A responsive task-based website. Prioritise easy room discovery, clear booking details and understandable forms.
- **Typeface: DM Sans**, in Figma and in the app.
- **Colour: Pine, Lime and Catkin with the neutral greys** ([spec 09](../../specs/phase-03/09-colour-palette.md)). Pine marks the header bar and Select room. Lime is the primary button fill, always with a Pine Ink label and edge. Catkin Deep marks what is current or chosen, and Catkin Pale fills the icon tiles. The neutrals carry surfaces, edges and secondary text, and Pine Ink is the text colour. Status colours and the blue focus ring are unchanged. On the Pine bar the ring is a lighter shade of the same blue (`color/focus-ring-on-pine`). Layers bind role tokens such as `color/header-bar` and `color/action-primary`, never `palette/…` or `neutral/…` steps.
- **Figma is the source of truth.** Approved screens and shared library variables define the layout, colour, spacing, radius and type. The basic-app screens record Phase 01. The full-app design is shared by the final MVC app in Phase 02 and React/API app in Phase 03. Legacy frames await redesign and approval.
- **MVC styling: Tailwind CSS v4** with the standalone CLI (no Node install for the current MVC app). Figma variables are copied into the Tailwind theme under the same names. Bootstrap is removed from the layout, and its files from `wwwroot/lib`. jQuery and the validation scripts stay. The Subapp 2 client uses Tailwind CSS v4 through its Vite plugin, built with the app, from a copy of Subapp 1's `Styles/site.css` with the same tokens and component classes. A token or component change in one copy belongs in the other as well.
- **Responsive:** mobile-first, breakpoints at 768px (tablet) and 1024px (desktop). Design frames are 390, 768 and 1440px wide. Tablet uses the mobile layout with content capped at 600px, and dialogs use the 520px desktop width from tablet up. Each width has its own sizes: desktop screens use the Responsive collection's Desktop mode for type, card padding and page spacing, and are never copies of the mobile values.
- **Header/control sizing:** standard controls are 44px high. Figma's `size/control-height` also sets the minimum header content-row height, aligning guest/member headers at 85px on compact layouts and 68px on desktop. On mobile and tablet the header and the back-link row line up with the page content: their content is capped at 600px and centred on tablet, and the menu and close icons sit at the right of their 44px touch area. The desktop header has five links for members and four for guests (Book a room, Join a room, Sign in and Register), On desktop the header bar is 32 in from each side (`space/32`), the same as full-width pages such as Book a room, so the brand and the last link line up with the page content. Each link hugs its icon and label, and the links are 32 apart (`space/32`), so they look evenly spaced whatever the label length. Between 1024 and 1279px the gap is 16, so the five member links fit beside the brand. The fixed 160px links (`size/nav-link-width`) were dropped because their centred labels left uneven gaps. The basic-app header still uses them. Text-only actions use their existing 24px variant. The sizing token still needs carrying into MVC styles during implementation.
- **Reuse:** repeated information, controls and icons share components. The MVC app uses Razor partials and shared classes. The Subapp 2 client's React components follow the same design and use the class names of Subapp 1's partials. Icons come from the library as one SVG sprite.
- **Images and illustrations:** inspect the original asset or linked master and preserve its native aspect ratio. Scale uniformly from one dimension and adapt the container. Never unlock the ratio to retain an old height or force width and height independently. Compare the rendered shapes with the source at each affected breakpoint; bounds checks alone do not establish visual fidelity.

The basic app's Figma-to-code mapping is in [Phase 01 spec 03](../../specs/phase-01/03-views-and-forms-tammzz.md). V1 in older notes means the basic app. V2 means the full MVC app, not a separate delivery after Phase 02.

## Figma pages

All designs are in one Figma file. [Design references](DESIGN_REFERENCES.md) explains each page's role.

- [Shared · Design system & components](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5113): tokens, typography, icons and approved reusable controls. Unvetted components stay on Explorations.
- Full app, shared by Phase 02 MVC and Phase 03 React/API: [screen masters](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1247-27675), [documentation and project guide](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5112), [sitemap](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=23-185) and [prototype flow list](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=23-187). The [mobile](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=106-2001), [tablet](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1412-40005) and [desktop](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1412-40006) prototype pages contain every adopted journey. The Full app flow (section 06) walks through the whole app as one student. The documentation page also holds the full-app ERD.
- [Explorations · Proposals](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1254-16969): proposals, draft source components, review notes and prototypes stay here until vetted. Now contains active work and Parked is added when needed. Adoption notes link to the adopted sources. Move sources to master/shared component pages only after explicit approval.
- Basic app (Phase 01): [screen masters](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1247-27674), [documentation and ERD](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=0-1), and [mobile](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=211-4918), [tablet](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=876-45862) and [desktop](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=459-1909) walkthroughs. Former canvas state specimens are retained beside the walkthroughs pending duplicate cleanup.

Use Present on a device page and choose a journey to run its prototype.

## Design work within Phase 02

Follow the [Figma spec](../../specs/phase-02/01-shared-design.md). Reuse masters/tokens and approve each journey at 390, 768 and 1440px. Confirmation dialogs are frontend design work. Keep proposals, draft source components, notes and prototypes on Explorations until vetted. After explicit approval, move sources to the relevant master/shared component page and mark the exploration Adopted.

The workspace separates shared components, basic/full screen masters, documentation and device prototypes. Full-app mobile, tablet and desktop pages contain adopted journeys linked to the masters. Explorations holds proposals and compact adoption notes. See [Design references](DESIGN_REFERENCES.md) for page roles.

Settle wireframes and behaviour before branding/dark mode. Track design-to-code differences until implementation. Phase 02 ends with a built and verified app. The [MVC handoff](../../specs/phase-02/mvc-handoff.md) maps each full-app screen to its masters, route, access rules and service results, and lists the tokens, icons and code changes still to build.

Spec 01 owns the Figma journeys. Implementation belongs to [accounts/profiles](../../specs/phase-02/03-accounts-profiles.md), [booking management](../../specs/phase-02/04-booking-management.md), [participation/attendance](../../specs/phase-02/05-participation-attendance.md) and [chat](../../specs/phase-02/06-booking-chat.md).

Registration/sign-in, profile, guest-booking, Join a room and section 05 wireframes are adopted on Full app · Screen masters. The [Figma spec](../../specs/phase-02/01-shared-design.md) records screen coverage and remaining journeys; [spec 03](../../specs/phase-02/03-accounts-profiles.md) defines form and access behaviour.

Booking course/programme describes the activity, not the organiser's studies. The adopted Join a room screens follow this rule.

Invitation/joining designs follow the [participation contract](../../specs/phase-02/05-participation-attendance.md#participant-operations), including reserved-seat, expiry and conflict states. Figma implementation remains under spec 01.

The Join a room journey is adopted at all three widths, with invitation responses, the My bookings tabs, chat and the Book a room date picker. It reuses basic-app search/detail layouts, with booking cards beside the desktop filter sidebar. The [Figma spec](../../specs/phase-02/01-shared-design.md#join-a-room-adoption) records its sources, states, behaviour and design-to-code differences. Screens show no result-count line. Action menus and select lists share the Menu component, and date fields open a calendar popover on mobile and tablet.

Section 05 adds booking creation, booking edits and cancellation, chat checks and sending, attendance and ending, and account deletion at all three widths. The booking steps show a "Step N of 3" counter, the attendance card holds the page's only Primary action, member counts use digits, and the chat message box scrolls after about 5 lines. The [Figma spec](../../specs/phase-02/01-shared-design.md#section-05-adoption) records its sources, states, copy and design-to-code differences.

The sitemap shows every page a student can reach, grouped as before sign-in, member navigation, the shared booking page and other pages. The prototype flow list describes each Present flow. Section 06 · Full app journey reuses adopted frames to walk one student through every main feature. See the [Figma spec](../../specs/phase-02/01-shared-design.md#sitemap-prototype-flows-and-full-app-journey).

## Current implementation — basic-app screens

Every agreed Phase 01 screen is built (spec 03). Migrations and the booking service are later backend changes. The full-app screens are designed. The account and profile pages (S03T08), the booking pages (S04T07), the booking Chat tab (S06T03), Join a room with the invitation pages (S05T08) and the attendance card with check-in, check-out, rejoining and End booking (S05T09) are built. The [MVC handoff](../../specs/phase-02/mvc-handoff.md) lists what each view still needs. The theme holds Figma tokens in rem. DM Sans is self-hosted in `wwwroot/fonts` (variable, weights 100–1000, SIL Open Font License, no third-party requests) at optical size 14. Supported browsers: current Chrome, Edge, Firefox and Safari (Tailwind v4 baseline). Lines are 1px, and control outlines have at least 3:1 contrast on white.

Source: [site.css](../../Subapp-1/Styles/site.css) (the built file is `wwwroot/css/site.css`) and [shared layout](../../Subapp-1/Views/Shared/_Layout.cshtml).

### Building the CSS

MVC styles use Tailwind CSS v4 through its standalone CLI, so no Node.js install is needed.

- Edit `Subapp-1/Styles/site.css`. Never edit `wwwroot/css/site.css`: it is the built file, and it is committed so the app runs without the CLI.
- The CLI is only needed when you change styles or add class names. Download v4.3.3 from the [Tailwind releases](https://github.com/tailwindlabs/tailwindcss/releases/tag/v4.3.3) into `Subapp-1/tools/` and save it as `tailwindcss.exe` (Windows) or `tailwindcss` (macOS and Linux, then `chmod +x`).
- `dotnet build` rebuilds the CSS when the CLI is there and skips that step when it is not.

## Later decisions

Figma has the colour palette on every master and shared component, including the basic-app pages, which use the same components. The Subapp 2 client has it too (S09T03). Subapp 1 keeps the grayscale wireframe colours, so the two apps show the before and after of the colour pass ([spec 09](../../specs/phase-03/09-colour-palette.md)). Its colours match the grayscale design, which is kept in a separate Figma file, Design system · Grayscale · archive. Apart from the icon tiles on Book a room, layout, wording and type stay as they are. Both apps have the same interface, the icon tiles included, and differ only in colour. An audit of every page at 390, 768 and 1440px confirmed it (spec 09 › Code).

Signed-out visitors get a landing page at `/`: the Dashboard's heading block and tiles, with a sign-in prompt in place of the personal sections ([Phase 03 spec 10](../../specs/phase-03/10-landing-page.md)). On desktop it sits in the narrow column, centred like Sign in, and the tiles fill it. The signed-in Dashboard keeps the wide column. The guest header shows Book a room, Join a room, Sign in and Register on desktop, and the menu button on mobile and tablet. Create an account in the prompt has the Select room fill. Subapp 1 shows the same page in grayscale, where Create an account is Ink.

Both apps use the tree shield from the header logo as their favicon (the small icon on the browser tab), in place of the .NET template's default icon. Subapp 1's shield is Ink (Neutral 800) and the client's is Pine, each matching its app's colours. `favicon.svg` turns the shield white on a dark browser theme, and `favicon.ico` (16, 32 and 48 px) covers browsers that don't read SVG icons. The files are in `Subapp-1/wwwroot` and `Subapp-2/client/public`.

Page headings take focus from script, so a screen reader starts at the new page: in Subapp 2 after every page change, and in Subapp 1 after a same-page reload whose control has gone. A heading is not a control, so it shows no focus ring, as the dialog titles already did. Controls keep the ring.
Every filled button darkens under the pointer, a step darker in the same hue, and white buttons take a pale fill (owner decision). In the client, Lime turns Lime Hover and Pine turns Pine Hover. In Subapp 1 every ink button turns Ink Hover. A ticked checkbox, a chosen radio and a switch that is on do not change under the pointer, in either app.

## States and verification

Check semantic structure, labels, keyboard focus, readable contrast and the required empty, invalid, error and success states. Forms keep submitted values on validation errors. Compare each page with its Figma frame at 390, 768 and 1440px and record the evidence in the task spec.

## Across phases

Carry these decisions forward unless deliberately revised. Update this document when the implemented system changes.
