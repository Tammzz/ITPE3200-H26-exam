# Spec 09: Colour palette

Owner: @Tammzz — [S09T01](#s09t01)–[S09T03](#s09t03)

Status: Implemented

Branches: `docs/phase-03-planning` (@Tammzz) records the Figma work ([S09T01](#s09t01), [S09T02](#s09t02)). The client took the palette on `feature/client` ([S09T03](#s09t03))

Integration: The Figma exploration ([S09T01](#s09t01)) and the masters ([S09T02](#s09t02)) are recorded on `main` through PR #53, and the client's palette ([S09T03](#s09t03), numbered S09T04 in PR #54) merged through PR #54. Subapp 1 keeps the grayscale colours

Outstanding: None in this spec

## Scope

Replace the grayscale wireframe colours with a brand palette in Figma and Subapp 2. Subapp 1 keeps the grayscale colours: the team decided that the two apps side by side show the before and after of the colour pass. Only colour changes: layout, flow, wording, type (DM Sans), spacing and radii stay as built. The palette is Pine, Lime and Catkin with their tonal steps, agreed by the team. Visual decisions belong to @Tammzz as frontend owner ([DESIGN.md](../../docs/design/DESIGN.md)).

## Requirements and contracts

### Palette

Each colour has tonal steps from deep to pale. Solid fills only, with no gradient blends. The contrast figures are measured.

| Token                 | Value     | Role                                                                                                                      |
| --------------------- | --------- | ------------------------------------------------------------------------------------------------------------------------- |
| `color-pine`          | `#0f3d30` | Header bar and Select room. White text on it is 12.14:1                                                                   |
| `color-pine-ink`      | `#15241e` | Text and icons in place of today's ink. 16.12:1 on white                                                                  |
| `color-on-pine-muted` | `#c4d3cc` | Nav links on the header bar that are not current. 7.82:1 on Pine                                                          |
| `color-lime`          | `#c9f26c` | Primary button fill only, with a Pine Ink label and edge. 1.28:1 on white, so never without the edge                      |
| `color-pine-hover`    | `#0c3127` | Select room and Create an account fill on hover: Pine a step darker, the same hue. White text on it is 14.15:1            |
| `color-lime-hover`    | `#b4e04c` | Primary button fill on hover                                                                                              |
| `color-lime-pale`     | `#e8f9c1` | Fill of the Selected block on the timeline                                                                                |
| `color-catkin-deep`   | `#2c1a4f` | What is current or chosen: the current calendar day, ticked controls, the current tab line. White text on it is 15.35:1   |
| `color-catkin-strong` | `#8b7cf6` | Not placed. White text fails on it (3.33:1) and it reads as blue to red-green colour-blind users, so never the focus ring |
| `color-catkin-bright` | `#b9a9ff` | Not placed. It was the header underline until the owner chose white. 5.88:1 on Pine                                       |
| `color-catkin-soft`   | `#cfc6fb` | Border of an icon tile                                                                                                    |
| `color-catkin-pale`   | `#ece8fe` | Icon tile fill and the secondary hover fill. Too close to the information banner fill for panels or banners               |

The neutral greys stay part of the palette, with today's values. They carry most surfaces, edges and secondary text, while Pine, Lime and Catkin mark the header, the primary action and what is current or chosen. Pine Ink takes over body text from Neutral 800.

| Token               | Value     | Role                                                                                                                                |
| ------------------- | --------- | ----------------------------------------------------------------------------------------------------------------------------------- |
| `color-neutral-0`   | `#ffffff` | White: page and card fills, and text on Pine and Catkin Deep                                                                        |
| `color-neutral-50`  | `#f1f2f3` | Panels, the desktop page background, other people's chat messages, booked and unavailable blocks, the selection bar, disabled fills |
| `color-neutral-100` | `#e5e6e8` | Subtle fills, avatars, your own chat messages and the timeline grid lines                                                           |
| `color-neutral-200` | `#d7d9dd` | Borders and card edges                                                                                                              |
| `color-neutral-400` | `#999fa7` | Disabled text                                                                                                                       |
| `color-neutral-500` | `#80868f` | Field and control outlines. 3.67:1 on white and 3.27:1 on a panel                                                                   |
| `color-neutral-600` | `#535860` | Muted text and the secondary button edge. 7.16:1 on white                                                                           |
| `color-neutral-800` | `#272c32` | Secondary button text and calendar text. 14.07:1 on white                                                                           |

The status colours (information, success, warning, error) and the blue focus ring stay as they are. On the Pine header the focus ring is a lighter shade of the same blue. The success badge becomes an icon tile, and the ticket time takes Lime Pale.

### Figma

[S09T01](#s09t01) added the palette as variables and tried it on copies of the key screens on Explorations, at 390, 768 and 1440px. The owner approved the exploration. [S09T02](#s09t02) then moved it onto the shared variables and master components, so every screen and prototype in the working file shows the palette. The grayscale design is kept in a separate Figma file, Design system · Grayscale · archive, which the owner duplicated before the change.

#### Variables

- The 12 colours are `palette/*` variables in the Wireframe tokens collection, such as `palette/pine`. Like the neutrals, they have no scopes and are not bound to layers directly.
- `color/ink` now points to Pine Ink, `color/action-primary-hover` to Lime Hover and `color/action-secondary-hover` to Catkin Pale. The collection has one mode again: the Palette mode used for the exploration was removed.
- Role tokens place the palette, so a later colour change is a token edit:

| Figma token                 | Points to               | Used for                                                                                        |
| --------------------------- | ----------------------- | ----------------------------------------------------------------------------------------------- |
| `color/header-bar`          | `palette/pine`          | Header bar fill and its bottom edge                                                             |
| `color/on-header`           | `color/white`           | Brand, logo, icons and the current link on the bar                                              |
| `color/on-header-muted`     | `palette/on-pine-muted` | Header links that are not current                                                               |
| `color/header-current-line` | `color/white`           | Current header link underline (12.14:1 on Pine)                                                 |
| `color/focus-ring-on-pine`  | `#7893d9`               | Focus ring on the bar, a lighter shade of the focus blue (4.03:1 on Pine)                       |
| `color/action-primary`      | `palette/lime`          | Primary button fill. Its label and edge use `color/ink`                                         |
| `color/action-select`       | `palette/pine`          | Select room fill and edge, with a white label                                                   |
| `color/action-select-hover` | `palette/pine-hover`    | Select room and Create an account fill and edge under the pointer, with a white label (14.15:1) |
| `color/current`             | `palette/catkin-deep`   | Current calendar day, chosen option, ticked checkbox, switch on, tab line                       |
| `color/chosen-time`         | `palette/lime-pale`     | Selected timeline block and the ticket time                                                     |
| `color/chosen-time-edge`    | `palette/lime`          | Ticket time pill edge, a stronger tint of its fill (decorative)                                 |
| `color/icon-tile`           | `palette/catkin-pale`   | Icon tile fill: equipment icons and the success badge                                           |
| `color/icon-tile-edge`      | `palette/catkin-soft`   | Icon tile edge (decorative)                                                                     |
| `color/ink-neutral`         | `neutral/800`           | Secondary button and calendar text                                                              |

In CSS, `palette/pine` becomes `--color-pine` and `color/header-bar` becomes `--color-header-bar`.

#### Components and masters

- Every header component has the Pine bar: Header / Desktop (member and guest), Header / mobile (member and guest), and the older Website header and Navigation / Desktop header that the basic app and the guest-booking masters use. Navigation / Link takes the on-header colours, so it always sits on Pine.
- The shared components carry the roles in the table, including their hover and focus states and the Members and Chat booking tabs.
- **Icon tiles (owner request).** On Book a room, equipment icons sit alone in 32px tiles, without labels or the separator dot. The tile has a 1px edge, the 10px `radius/control` and 6px padding (`space/6`), with 8px between tiles. The tiles are on Room / Timeline header (desktop Book a room and the room page) and Room / Compact result (mobile and tablet cards). They are styled frames inside those components, not a separate component, so each room keeps its own equipment. This changes sizes and wording: the desktop room headers and each room card grow 8px.
- **Selected timeline block (owner request).** Its Pine Ink outline is 1px, down from 2px. It still measures 16.12:1 on white and 11.40:1 against the Booked edge.
- **Receipt outline (owner request).** Booking / Ticket has a 1px `color/muted` outline (Neutral 600, the Secondary button edge) in both variants, and the notches carry the same edge, so they read as bites out of the outline. It measures 7.16:1 on white and 6.39:1 on Panel. The time pill inside it takes a Lime edge (`color/chosen-time-edge`) on its Lime Pale fill, like the icon tiles.
- On both Book a room desktop masters (member and guest), A-204's room header used the Selected state with a Primary button swapped in at screen level. It now uses the Available state, so its Select room is Pine like the others. The switch dropped the prototype link on that button. It is restored on all five desktop Book a room prototype screens, guest and member, and opens the room screen as before.
- **Prototype check.** No link on the Mobile, Tablet or Desktop pages points to a missing screen or another page. The chat message box now opens chat-typed in sections 05 and 06 at every width. Before, nothing led to that screen, so Send could not be reached. These buttons are still unlinked: Find available rooms (mobile and tablet), Apply filters (desktop), Find activities, and Select room for B-103 and B-105, which have no room screen.
- **New masters.** `Guest booking / rooms-none-free` at 390, 768 and 1440px shows Book a room when no room is free, with the code's wording: "No rooms are free at this time" and "Try another time or day." Mobile and tablet show the empty state in place of the room list. Desktop has Vacant only on and the empty state in place of the room columns, legend and pager.
- The basic-app pages use the same components, so they show the palette too. Their grayscale record is the archive file.
- Shared · Design system › Colour foundations documents the palette and the roles, with their values.
- **Hover states (owner decision).** A ticked checkbox, a chosen radio and a switch that is on keep `color/current` under the pointer, as in their Default variants, because a white tick on Lime Hover measures 1.53:1. Button has a new `Style=Select` in Default and Hover, at both sizes: `color/action-select`, then `color/action-select-hover` (`palette/pine-hover`) under the pointer, with a white regular-weight label, as `.btn-select` in the code. The Select room and Create an account instances on the screens keep their current base, so no screen changes.
- On Explorations, the drafts and copies were deleted. A compact "Adopted · S09 · Colour palette" note remains.

#### Notes for the code

Agreed for [S09T03](#s09t03):

- Use the role tokens above, so the CSS matches Figma by name.
- Each equipment icon needs an accessible name, such as visually hidden text, because the labels are gone.
- Every control that can take focus on the header bar, such as the brand link and the menu button, uses `color/focus-ring-on-pine`. Figma has a focus state only for the header links.
- The Selected block's Lime Pale fill has the same lightness as the Booked fill (1.00:1). Keep its Pine Ink edge, which sets it apart (11.40:1 against the Booked edge).

### Code

[S09T03](#s09t03) gives the Subapp 2 client the palette. Subapp 1's `Styles/site.css` keeps the grayscale tokens, so the two copies of `site.css` now differ in colour.

What [S09T03](#s09t03) changed in the client's `src/styles/site.css`:

- **Tokens.** The 11 palette colours as `--color-pine` and the rest, and the role tokens under their Figma names (`--color-header-bar`, `--color-action-primary`, `--color-current` and the others). `--color-ink` now points to Pine Ink, the hovers to Lime Hover and Catkin Pale, and `--color-ink-neutral` keeps Neutral 800 for the Secondary button and calendar text.
- **Header.** The Pine bar and edge, the light brand, icons and current link with its white underline, the muted links, and `--color-focus-ring-on-pine` for every control on the bar.
- **Controls.** Primary is Lime with an ink label and edge. Select room has its own `.btn-select` in Pine with a white label. The current calendar day, ticked checkbox, chosen radio, switch and tab lines are Catkin Deep. Ticked controls stay Catkin Deep under the pointer, by owner decision, because a white tick on Lime Hover measures 1.53:1. Select room and Create an account darken to Pine Hover under the pointer (`--color-action-select-hover`, white label 14.15:1).
- **Booking pieces.** The Selected block is Lime Pale with a 1px ink edge, the ticket has the 1px muted outline and notches and the Lime-edged time pill, and the success badge is an icon tile.
- **Icon tiles.** On Book a room, the room cards and the desktop room headers show each equipment icon in its tile (`.equipment-tiles`), with the name as visually hidden text and a tooltip.
- **Floor plans.** The client's copies of the maps in `public/maps` take Pine Ink for the highlighted room and the labels, as the Figma maps do (`color/ink`).

PR #55 added two rules that aren't about colour: `button.chat-bubble` and `button.menu-item` ([spec 05](05-chat.md#what-the-chat-tab-does)). Subapp 1 uses links there and doesn't need them.

PR #56 let two rows wrap when they don't fit, which happens at 200% zoom on a phone (320px): the tabs (`.tabs` has `flex-wrap: wrap` and a minimum height in place of its fixed height), and Review invitation and Decline on the invitation card (`.invitation-card-actions`). Nothing changes at 390px and wider. Subapp 1 has the same rules since the interface audit below.

**Interface audit (owner request, with the landing page work).** Subapp 1 and the client should differ only in colour. A headless Edge audit compared every page of both apps at 390, 768 and 1440px, signed out and signed in as the same student, on identical throwaway databases. It covered every guest and member page, the open menus, the Cancel booking and Delete account dialogs, the room page with a chosen time, the review and Room reserved pages, and the tabs and invitation cards at 320px. For each page it compared the text, position, size, font size, weight, line height, radius and edge width of every visible text, control and icon. It found that Subapp 1 had missed the parts of the palette pass that are not colour. Subapp 1 now has them, each in its grayscale colours through the same role tokens (`--color-icon-tile` and `--color-icon-tile-edge` point to Panel and Border, `--color-chosen-time` to White and `--color-chosen-time-edge` to Border):

- The icon tiles on Book a room, on the room cards and the desktop room headers (`.equipment-tiles` in `_RoomResult` and `_RoomTimeline`), in place of the labelled list with dots.
- The Selected block's 1px edge, down from 2px.
- The ticket's 1px muted outline and notch edges at every width, and the success badge and ticket time on the tile and chosen-time tokens.
- The tabs and invitation card actions that wrap at 320px.

The client's `MessagePanel` now writes dialog detail lines with the same markup as Subapp 1. After these changes every compared page matched: the same items, with no difference over 1px. Not compared: the activity preview while an activity is open (both public seed bookings had ended at the time, so the ended page was compared), and states that need a specific moment, such as an attendance card at check-in time.

## Work

- [X] <a id="s09t01"></a> 🟢 **S09T01** — Add the palette to Figma as variables and apply it to the key screens on Explorations at 390, 768 and 1440px
- [X] <a id="s09t02"></a> 🟢 **S09T02** — Apply the approved palette to the shared variables and master components, and record it in DESIGN.md (depends on [S09T01](#s09t01))
- [X] <a id="s09t03"></a> 🟢 **S09T03** — Apply the palette to the Subapp 2 client's tokens (depends on [S09T02](#s09t02), [S01T03](01-foundation.md#s01t03))

## Checks

- [X] Every text, control edge, focus ring and meaningful icon meets WCAG 2.2 AA on its background, measured: text 4.5:1, large text and non-text 3:1. Figma result (S09T01): text measures 6.39:1 (muted text on Panel) to 16.12:1. The header links measure 7.82:1 on Pine. Control edges and meaningful icons measure 3.27:1 (the unchanged field outline on Panel) to 16.12:1, and the current header underline 12.14:1 on Pine (white, by owner choice). Icons on Catkin Pale tiles measure 13.46:1. Lime (1.28:1 on white) and Lime Pale (1.12:1) always have a Pine Ink edge (16.12:1). The focus ring measures 6.21:1 on white and 5.54:1 on Panel. On Pine, `color/focus-ring-on-pine` measures 4.03:1. The masters (S09T02) use the same pairs. Client result (S09T03), measured from the CSS values: Primary label 12.59:1 on Lime and 10.52:1 on Lime Hover, white on Pine 12.14:1, header links 7.82:1, the focus ring on Pine 4.03:1 (headless Edge showed `#7893d9` on a focused header link), white on Catkin Deep 15.35:1, icons on the tiles 13.46:1, ink on Lime Pale 14.39:1 and the ticket outline 7.16:1. One state fails: a ticked checkbox, chosen radio or switch under the pointer is Lime Hover, as Figma has it, and its white tick and its edge against white measure 1.53:1. Subapp 1 not done yet. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] Current and chosen states still differ from their neighbours in lightness, not only in hue. Figma result (S09T01): Catkin Deep measures 15.35:1 against the other calendar days and 10.86:1 against the tab rule. Radio and switch measure 4.19:1 on against off. The current header link is white against On Pine Muted (1.55:1), bold and with the underline. The Selected block fill has the same lightness as Booked (1.00:1), and only its edge sets it apart (11.40:1). The masters (S09T02) use the same pairs. The client uses the same tokens, so the pairs are the same. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] Only colours change: screens match their Figma masters in layout, wording and spacing at 390, 768 and 1440px. Figma result (S09T02): the masters changed colour only, except for the owner-requested icon tiles. These make the desktop room headers and the mobile and tablet room cards 8px taller and remove the cards' equipment labels. The new `rooms-none-free` masters follow the code. Client result (S09T03): Book a room, the room page, the booking form, Check your booking, Room reserved, the booking page, Edit booking, the Cancel booking dialog, My bookings and the Dashboard matched their Figma frames side by side at 390, 768 and 1440px, with the icon tiles. Subapp 1: matches the client in everything but colour, see the interface audit under Code. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] Figma and the client use the same token values, and no screen or component keeps a raw colour. Figma result (S09T02): an audit of both screen-master pages found no raw colours in any screen. The only raw colours on the full-app page are Figma's 7 default section outlines. All 514 header instances have light text and icons on Pine, with no dark text left. The client's `site.css` has the same 11 palette values and role names as Figma, and its rules use the roles. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] Independent owner review, testing and debugging. Result: @Tammzz reviewed, tested and debugged the palette in Figma and the client by hand
