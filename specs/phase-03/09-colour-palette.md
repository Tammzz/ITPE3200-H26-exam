# Spec 09: Colour palette

Owner: @Tammzz — [S09T01](#s09t01)–[S09T04](#s09t04)

Status: Planned

Branches: Not created. Planned: `feature/mvc-pages` (Subapp 1) and `feature/client` (Subapp 2)

Integration: Not merged to `main`

## Scope

Replace the grayscale wireframe colours with a brand palette in Figma, Subapp 1 and Subapp 2. Only colour changes: layout, flow, wording, type (DM Sans), spacing and radii stay as built. The palette is Pine, Lime and Catkin with their tonal steps, agreed by the team. Visual decisions belong to @Tammzz as frontend owner ([DESIGN.md](../../docs/design/DESIGN.md)).

## Requirements and contracts

### Palette

Each colour has tonal steps from deep to pale. Solid fills only, with no gradient blends. The contrast figures are measured.

| Token                 | Value     | Role                                                                                                                      |
| --------------------- | --------- | ------------------------------------------------------------------------------------------------------------------------- |
| `color-pine`          | `#0f3d30` | Header bar and Select room. White text on it is 12.14:1                                                                   |
| `color-pine-ink`      | `#15241e` | Text and icons in place of today's ink. 16.12:1 on white                                                                  |
| `color-on-pine-muted` | `#c4d3cc` | Nav links on the header bar that are not current. 7.82:1 on Pine                                                          |
| `color-lime`          | `#c9f26c` | Primary button fill only, with a Pine Ink label and edge. 1.28:1 on white, so never without the edge                      |
| `color-lime-hover`    | `#b4e04c` | Primary button fill on hover                                                                                              |
| `color-lime-pale`     | `#e8f9c1` | Fill of the Selected block on the timeline                                                                                |
| `color-catkin-deep`   | `#2c1a4f` | What is current or chosen: the current calendar day, ticked controls, the current tab line. White text on it is 15.35:1   |
| `color-catkin-strong` | `#8b7cf6` | Not placed. White text fails on it (3.33:1) and it reads as blue to red-green colour-blind users, so never the focus ring |
| `color-catkin-bright` | `#b9a9ff` | Current nav underline on the header bar. 5.88:1 on Pine                                                                   |
| `color-catkin-soft`   | `#cfc6fb` | Border of an icon tile                                                                                                    |
| `color-catkin-pale`   | `#ece8fe` | Icon tile fill and the secondary hover fill. Too close to the information banner fill for panels or banners               |

The neutral greys stay part of the palette, with today's values. They carry most surfaces, edges and secondary text, while Pine, Lime and Catkin mark the header, the primary action and what is current or chosen. Pine Ink takes over body text from Neutral 800.

| Token               | Value     | Role                                                                                                             |
| ------------------- | --------- | ---------------------------------------------------------------------------------------------------------------- |
| `color-neutral-0`   | `#ffffff` | White: page and card fills, and text on Pine and Catkin Deep                                                     |
| `color-neutral-50`  | `#f1f2f3` | Panels, the desktop page background, other people's chat messages, booked and unavailable blocks, disabled fills |
| `color-neutral-100` | `#e5e6e8` | Subtle fills, avatars, your own chat messages and the timeline grid lines                                        |
| `color-neutral-200` | `#d7d9dd` | Borders and card edges                                                                                           |
| `color-neutral-400` | `#999fa7` | Disabled text                                                                                                    |
| `color-neutral-500` | `#80868f` | Field and control outlines. 3.67:1 on white and 3.27:1 on a panel                                                |
| `color-neutral-600` | `#535860` | Muted text and the secondary button edge. 7.16:1 on white                                                        |
| `color-neutral-800` | `#272c32` | Secondary button text, calendar text and the selection bar fill. 14.07:1 on white                                |

The status colours (information, success, warning, error) and the blue focus ring stay as they are. The success badge and the ticket time keep today's colours or take a shade from the palette, decided in [S09T01](#s09t01).

### Figma

[S09T01](#s09t01) adds the palette as colour variables and applies it to a copy of the key screens on Explorations, at 390, 768 and 1440px: Book a room (with and without free rooms), the booking form, Room reserved, My bookings, the booking page and the header with its menu. After approval, [S09T02](#s09t02) changes the shared variables and the master components, so every screen and prototype inherits the palette, and records it in DESIGN.md.

### Code

[S09T03](#s09t03) changes the colour tokens in `Subapp-1/Styles/site.css` and the colour-only rules that place them, then regenerates `wwwroot/css/site.css`. [S09T04](#s09t04) gives the Subapp 2 client the same tokens. If the client is set up after S09T03, [S01T03](01-foundation.md#s01t03) takes them directly.

## Work

- [ ] <a id="s09t01"></a> 🟢 **S09T01** — Add the palette to Figma as variables and apply it to the key screens on Explorations at 390, 768 and 1440px
- [ ] <a id="s09t02"></a> 🟠 **S09T02** — Apply the approved palette to the shared variables and master components, and record it in DESIGN.md (depends on [S09T01](#s09t01))
- [ ] <a id="s09t03"></a> 🟠 **S09T03** — Apply the palette to Subapp 1's tokens and colour rules (depends on [S09T02](#s09t02))
- [ ] <a id="s09t04"></a> 🟠 **S09T04** — Apply the palette to the Subapp 2 client's tokens (depends on [S09T02](#s09t02), [S01T03](01-foundation.md#s01t03))

## Checks

- [ ] Every text, control edge, focus ring and meaningful icon meets WCAG 2.2 AA on its background, measured: text 4.5:1, large text and non-text 3:1
- [ ] Current and chosen states still differ from their neighbours in lightness, not only in hue
- [ ] Only colours change: screens match their Figma masters in layout, wording and spacing at 390, 768 and 1440px
- [ ] Figma and both apps use the same token values, and no screen or component keeps a raw colour
- [ ] Independent owner review, testing and debugging
