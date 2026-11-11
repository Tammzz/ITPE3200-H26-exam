# Spec 01: Shared design

Owner: @Tammzz — [S01T01](#s01t01)–[S01T14](#s01t14)

Status: In progress

Branches: `docs/phase-02-planning` for planning/evidence. `chore/project-organisation` for workspace organisation. Designs live in Figma

Integration: Planning merged at `977629e`, organisation at `2f22177`. Auth, profile, guest-booking and Join a room designs are adopted. Join a room includes invitation responses, the My bookings tabs, chat and the Book a room date picker

Outstanding: Remaining journeys, ERD, sitemap/flows and MVC handoff. See Work

## Scope

Design the shared full product for Phase 02 MVC and Phase 03 React/API. Branding/dark mode follows wireframes. Legacy QR entry is not approved. Follow [Design](../../docs/design/DESIGN.md), [page roles](../../docs/design/DESIGN_REFERENCES.md) and the [phase allocation](../../docs/planning/phase-02.md#task-allocation). Reuse basic-app layouts and linked library masters. Proposals stay on Explorations until reviewed.

## Requirements and contracts

- Use DM Sans, shared variables/styles, whole pixels and 390/768/1440px frames. New page canvases use `#12161D`. Main journeys run left to right with variations below and transparent sections
- Images and vector illustrations retain their native proportions. Responsive containers adapt to the asset rather than stretching it to a fixed width and height
- Screen overrides are limited to text/prototype links. Document changed sources, check their consumers and obtain approval before deleting replaced components
- Feature rules live in [accounts](03-accounts-profiles.md), [booking management](04-booking-management.md), [participation/attendance](05-participation-attendance.md) and [chat](06-booking-chat.md). Include their required empty/error/validation/success states
- Keep auth's D01 duplicate-email copy, optional year, password feedback, safe returns and retained guest room/date/time selection. Room browsing and Add booking details/review/confirmation reuse basic-app layouts
- Reuse the basic-app Dashboard greeting and action cards, with Book a room and Join a room. Show booking/invitation summaries only after a successful load finds records. Failures need retry. Declining the last invitation needs confirmation before its section disappears
- Use Cancel booking for D09's before-start deletion, Check out for both roles and End booking for the current organiser. Design former-member details/read-only chat, Rejoin and automatic organiser handover under D06
- Label activity programme/course independently of the organiser's studies. Members see pending invitees' names/status. Non-members and pending invitees retain limited previews
- The ERD must match the actual EF Core entity classes and DbContext configuration: entities, primary and foreign keys, data types, cardinality and delete behaviour. Fields that are approved but not built yet are left out or clearly marked as planned. Generic model cards and legacy screens do not establish approved behaviour

### Current structure

Figma file: `ATUGcwwUfPj8JXYPEdyhM9`. Official pages are linked from [Design](../../docs/design/DESIGN.md#figma-pages). Approval labels stay on Explorations.

| Area                   | Current reference                                                                                                                                                                                                                       | State                                                                                                    |
| ---------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------- |
| Shared library         | `286:5113`                                                                                                                                                                                                                              | Approved controls/tokens. Inspect candidates before adoption                                             |
| Basic-app masters      | `1247:27674`. Compact `609:4133`, desktop `759:12842`                                                                                                                                                                                   | Milestone foundation. Preserve it                                                                        |
| Full-app documentation | `286:5112`. Guide `1255:4523`, journey `23:187`, map `93:519`, sitemap `23:185`                                                                                                                                                         | Update with adopted journeys                                                                             |
| Full-app masters       | `1247:27675`. Accounts `1191:21199`, headers `1191:21202`, usage `1194:58247`. Guest sources `1364:24368`, usage `1404:13101`. Join a room components `1445:20196`, screens `1445:20197` (390), `1445:20199` (768), `1445:20201` (1440) | Auth/profile/guest and Join a room sources adopted                                                       |
| Device pages           | Mobile `106:2001` (114 screens), tablet `1412:40005` (114), desktop `1412:40006` (107)                                                                                                                                                  | 335 linked compositions and 1,210 link actions, none broken or cross-page. 19, 19 and 18 starting points |
| Explorations archive   | Legacy board `23:188`, mobile archive `1412:40004`, unvetted group `609:4135`, superseded forms `1371:30525`                                                                                                                            | 62 legacy 408px frames. Alternatives remain unvetted                                                     |
| Adoption notes         | Auth `1339:30488`, profile `1339:30489`, guest booking `1339:30490`, Join a room `1703:81646`                                                                                                                                           | Account/profile, guest-booking and Join a room adoption recorded. S01T07 proposal notes archived         |

<details>
<summary>Reusable sources and recovery anchors</summary>

| Family                       | Existing components                                                                                                                                                                                                                                |
| ---------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Controls and navigation      | Button `794:20271`, Input field `799:39816`, Tabs `746:13697`, Website header `37:203`, desktop header `436:1357`, navigation link `806:40187`                                                                                                     |
| Feedback and confirmation    | Banner `791:38505`, success toast `181:4131`, message panel `780:38243`, modal overlay `780:39293`                                                                                                                                                 |
| Booking and room display     | Booking card `979:17558`, Overview `1047:28602`, Ticket `1063:62346`, Date and time `1063:62742`, Room summary `559:3809`, timeline event `434:1333`                                                                                               |
| Existing full-app candidates | Visibility `446:11998`, editable member row `446:11999`, chat message `446:11996`, chat composer `436:1556`, attendance card `436:1517`                                                                                                            |
| Added with Join a room       | Menu `1683:4767` and Menu / Item `1683:4766`, Calendar / Month `1681:6237` (Inline and Popover), Timeline / Hour line `1673:111434`, Divider `1678:58998`. Icons Send `1649:4454`, Edit `1653:11317`, Delete `1653:11321`, Dropdown up `1687:4771` |

Check candidate components against tokens and agreed behaviour before reuse.

Collections found: Wireframe tokens (87 variables, including five viewport values), Wireframe density (5), Wireframe font (1), Icon text spacing (1), Icon text dividers (1), Responsive (18), Icon colour (1). Responsive has Mobile/Desktop modes. Existing alternative font modes do not change the DM Sans decision. Tokens added with Join a room: `radius/full`, `radius/small`, `radius/focus-ring`, `radius/focus-ring-small`, `size/menu-width`, the responsive `layout/page-bottom` (24px mobile/tablet, 32px desktop) and the responsive `color/message-other` (grey mobile/tablet, white desktop).

Entry frames (mobile/tablet/desktop): sign-in `1194:23180` / `1194:23216` / `1194:23252`. Guest selection `1285:22618` / `1285:22662` / `1285:22706`.

Recovery anchors: registration fields `1317:28517`, blank-year editing `1317:26822`, passwords `1317:30309`, retained booking retry `1317:31991`, unavailable account `1317:33155`, safe return `1317:34127`.

</details>

### Join a room adoption

@Tammzz inspected the full prototype and approved the exploration, so it is adopted in one step. It covers discovery and joining ([S01T07](#s01t07)), invitation responses and the My bookings tabs ([S01T08](#s01t08)), and chat ([S01T09](#s01t09)). The Book a room date picker from [S01T06](#s01t06) was adopted with it. S01T08 stays open for the [D08](../../docs/reviews/booking-edits-review.md#d08) edit-form states: locked room, date and times, and the refused-change message. S01T09 stays open for the D14 validation states. S01T06 still needs booking creation and confirmation.

| Width  | Prototype section (device page)      | Screen masters (Full app · Screen masters) | Main entry   |
| ------ | ------------------------------------ | ------------------------------------------ | ------------ |
| 390px  | `1445:20198` on Mobile `106:2001`    | `1445:20197`                               | `1449:30563` |
| 768px  | `1445:20200` on Tablet `1412:40005`  | `1445:20199`                               | `1449:32714` |
| 1440px | `1445:20202` on Desktop `1412:40006` | `1445:20201`                               | `1449:34984` |

Each device page has section 04 · Join a room, invitations and chat, with a Join a room starting point and Join · starting points for chosen filters (filtered results on desktop), sign-in boundary, save failure, organiser members, invitation responses, expired invitation, My bookings, no invitations and each chat state. Components and usage notes are in `1445:20196`, renamed from Exploration / Join / … to Join a room / …. The date picker screens are in Guest booking (`1364:24368`) and section 03 on the mobile and tablet pages, with a Guest booking · Date picker starting point.

Agreed design decisions:

- **Invitation responses:** the Dashboard invitation card opens a limited preview with Accept and Decline. Every decline asks for confirmation (“Decline invitation?”, Decline invitation / Keep invitation) and then shows “Invitation declined”. Accepting shows “You accepted the invitation to Nursing reading club.” Overlap and expired states are shown on the preview only. Expired invitations do not appear in lists. Declining the last invitation hides the Dashboard section.
- **Invitation card:** same icon rows as the booking card (room and campus left, time and date right), with right-aligned Review invitation (trailing arrow) and Decline buttons sized like View booking.
- **My bookings:** Upcoming · Past · Invitations tabs, with a bell icon for Invitations. The full app has no date range filter, because tabs and search are enough.
- **Chat:** message list, composer with a 44px field and an icon-only Send button, and empty, editing, edited, delete-confirm, deleted, send-failure, load-failure, read-only and ended states. Edit and Delete appear only in a menu that opens when you select your own message. On the grey desktop page, other people's bubbles and the message box are white and your own bubble stays grey. Mobile and tablet keep grey bubbles on the white page. Validation states follow [D14](../../docs/reviews/chat-messages-review.md#d14) and are not designed yet. The send-failure state is dropped by D11 (see Figma changes below).
- **Date picker (mobile/tablet):** date fields show a calendar icon before the date. Opening one shows the Popover calendar 8px below the field and flips the caret up. Every full-app date field uses the icon. Desktop Book a room keeps the inline calendar.
- **Shared changes:** dialogs use the 520px desktop width from tablet up. Booking and invitation cards, room results and activity cards use `layout/card-padding` (16px mobile/tablet, 24px desktop). Booking card times are regular weight. No screen shows a result-count line (“2 activities”, “3 bookings”, “1 of 5 rooms match your filters.”). Check your booking no longer shows “Availability is checked when you confirm.”

Booking information now uses four compact text rows beneath the title: programme, course, combined date/time, and room number/type. The public-booking badge is hidden. Master `1496:34283` reuses linked list `221:5007` and rows `633:8047` from the archived room layout, with icons hidden and dividers off. The block has no enclosing horizontal lines. All values retain regular Body 16/24 styling. Fields and access rules are unchanged.

Use “seat” and “seats” for capacity and reservations throughout this journey. The join confirmation reads “You joined Nursing reading club.” Search introduces it as “Find a public activity with an available seat.”

Activity cards now show a person icon with “4/8 seats reserved” instead of availability text, following layout approval. Count active Joined members and unexpired invitations, with the organiser once, against Room.Capacity as Spec 05 already defines. “Reserved” avoids implying physical attendance. The examples show 4/8 for A-206, 5/8 after joining, and 4/6 for B-105. Programme/course, room, campus, date, time and the count use regular Body small 14/20. The metadata block has 16px above and below it. This uses existing capacity data and adds no backend behaviour.

The adopted guest example is A-204, Thu 1 Oct 2026, 14:00–16:00. One fixed room is connected and other controls are illustrative.

The adopted journey has 57 screen masters at 390px and 768px and 55 at 1440px, and 63, 63 and 60 linked prototype frames. The two separate desktop filter screens and their sources stay archived in `1600:35711`.

Compact search reuses the basic-app stacked layout and separate filters. Desktop groups the calendar, Start/End, remaining filters, Clear filters and final Find activities action in the left sidebar. There is no desktop date dropdown or separate Apply filters action. Results use two equal columns with a 16px gap. A single result keeps one column's width; empty/error messages use the full results area. Details place four booking-information rows below the title, followed by Overview/Members/Chat tabs. Section headings in Overview and Members use Heading 3 18/24, including Joined, Invitations and Directions. Headers reserve a 44px content row (85px compact, 68px desktop). Standard buttons are 44px, text-only actions 24px. The sizing token still needs MVC implementation. Join save failures read “We couldn’t add you to this activity. Please try again.”

Alex joining Sara's Nursing reading club, with three Joined and two pending invitees reserving five of eight seats, is a UI-only example. Ownership/times/course fixtures do not define runtime seeding. Programme/course controls and server outcomes are static. The organiser list is an isolated Present entry point with unwired navigation. D07/D15/D16 define the behaviour.

Design-to-code differences for the MVC tasks:

- Add `send`, `edit`, `delete` and `dropdown-up` symbols to `Subapp-1/wwwroot/icons/sprite.svg`, exported from the Figma icons.
- Send is an icon-only button with the accessible name “Send”. The composer field needs a visually hidden “Message” label and a 44px minimum height.
- Your own message is a button (`aria-haspopup="menu"`, `aria-expanded`) that opens a two-item menu. Escape and an outside click close it and return focus to the message.
- Date fields on mobile/tablet open a calendar popover. Arrow keys move between days, Enter selects and Escape closes it, returning focus to the field. The caret follows `aria-expanded`.
- Page bottom spacing is 24px on mobile/tablet and 32px on desktop. Card padding is 16px on mobile/tablet and 24px on desktop. Booking card times are regular weight.
- Add CSS custom properties for the new radius tokens where the styles need them.
- Result counts are shown to screen readers only, and Check your booking drops the availability note. Done in the MVC views through PR #19.
- "Nothing is reserved yet." is removed from new bookings: Book a room, the room page, the selection bar and Add booking details. Only an edited booking keeps its note, "Your current booking stays reserved until changes are saved." Done in the MVC views on `fix/reserve-note` (pull request pending).

Remaining design gaps: Send is not linked (a sent-message state and D14 validation are not designed), selecting your edited message does not open the menu yet, picking another day in the date picker is not prototyped, and popovers and menus have no shadow because the file has no effect styles.

Figma changes needed after [D11](../../docs/reviews/README.md#p02-d11): unexpected failures now show the Something went wrong page instead of inline states. Remove the Join save-failure screen and the chat send-failure state from section 04 on each device page, with their prototype links. Something went wrong (screen 14) needs the second description, “We couldn't confirm whether your change was saved. Check before you try again.”, for failed form posts. Its other description becomes “We couldn't finish your request. Try again in a moment.” The MVC page already uses both.

## Work

- [X] <a id="s01t01"></a> 🟢 **S01T01** — Inventory the reusable components and design tokens
- [X] <a id="s01t02"></a> 🟢 **S01T02** — Design registration and sign-in at mobile, tablet and desktop widths (depends on [S01T01](#s01t01), [S03T02](03-accounts-profiles.md#s03t02))
- [X] <a id="s01t03"></a> 🟢 **S01T03** — Design profile viewing, editing and password changes at mobile, tablet and desktop widths (depends on [S01T01](#s01t01), [S03T02](03-accounts-profiles.md#s03t02))
- [X] <a id="s01t04"></a> 🟢 **S01T04** — Design guest booking using the basic-app room layouts and sign-in entry points (depends on [S01T01](#s01t01), [S03T02](03-accounts-profiles.md#s03t02))
- [X] <a id="s01t05"></a> 🟢 **S01T05** — Organise the Figma workspace (depends on [S01T01](#s01t01))
- [ ] <a id="s01t06"></a> 🟢 **S01T06** — Design booking creation and confirmation (depends on [S01T01](#s01t01) · decisions [D15](../../docs/reviews/README.md#p02-d15))
- [X] <a id="s01t07"></a> 🟢 **S01T07** — Design activity discovery and joining (depends on [S01T01](#s01t01) · decision [D16](../../docs/reviews/README.md#p02-d16))
- [ ] <a id="s01t08"></a> 🟢 **S01T08** — Design My bookings and invitation responses (depends on [S01T01](#s01t01) · decision [D08](../../docs/reviews/README.md#p02-d08))
- [ ] <a id="s01t09"></a> 🟢 **S01T09** — Design chat and message management (depends on [S01T01](#s01t01) · decisions [D14](../../docs/reviews/README.md#p02-d14))
- [ ] <a id="s01t10"></a> 🟢 **S01T10** — Design attendance and session ending (depends on [S01T01](#s01t01) · decision [D07](../../docs/reviews/README.md#p02-d07))
- [ ] <a id="s01t11"></a> 🟢 **S01T11** — Design account/profile deletion (depends on [S01T03](#s01t03))
- [ ] <a id="s01t12"></a> 🟢 **S01T12** — Maintain the sitemap, user flows and device walkthroughs (updated with each journey)
- [ ] <a id="s01t13"></a> 🟢 **S01T13** — Design the full-app ERD (model inputs [S02T05](02-data-foundation.md#s02t05), [S03T01](03-accounts-profiles.md#s03t01), [S05T01](05-participation-attendance.md#s05t01), [S05T02](05-participation-attendance.md#s05t02) · decisions [D15](../../docs/reviews/README.md#p02-d15), [D18](../../docs/reviews/README.md#p02-d18))
- [ ] <a id="s01t14"></a> 🟠 **S01T14** — Verify the designs and prepare the MVC handoff (final handoff needs [S01T02](#s01t02), [S01T03](#s01t03), [S01T04](#s01t04), [S01T05](#s01t05), [S01T06](#s01t06), [S01T07](#s01t07), [S01T08](#s01t08), [S01T09](#s01t09), [S01T10](#s01t10), [S01T11](#s01t11), [S01T12](#s01t12), [S01T13](#s01t13))

## Checks

- [ ] Verify each remaining journey's states, source/consumer links, clipping/overlap and prototype destinations at 390/768/1440px. Compare changed asset proportions and internal shapes against their masters in sources and prototypes. Record structural checks separately from visual inspection
- [ ] Record contrast, labels, focus and announcements. Keyboard/screen-reader/200% zoom execution belongs to the running implementation
- [ ] Verify D01's exact copy, name validation, cancellation and D06 re-entry/handover designs before final handoff
- [ ] Handoff includes screens, routes/forms, permissions, errors, tokens/assets and UTC/campus-time mapping. Update the ERD from the current feature contracts
- [X] Owner click-through and adoption for S01T07. Independent implementation review remains separate

<details>
<summary>Recorded verification history</summary>

The following results retain their original scope and counts. Structural link checks are not executed click-through or runtime accessibility tests.

Record each journey's node IDs, approval, states, masters/consumers, layouts at 390/768/1440, contrast and prototype checks. Check wording, clipping, overlaps and board layout. Specify labels, focus and announcements. Runtime keyboard/screen-reader/200% zoom checks need code.

Match existing rooms/bookings to the seed and label new-feature examples as proposed. Track design-to-code gaps. Handoff includes screens/states, routes/forms, permissions, validation copy, tokens/assets and campus-time/UTC mapping. Repository internals and restructuring are separate tasks.

### Organisation baseline (before auth redesign)

- Documentation checks: 216 local links/anchors across 24 shared Markdown files passed after the spec-template and prose review. Shared-reference and whitespace checks passed.
- No application code changed. Builds and runtime tests were not run for this organisation task.
- Inspected screenshots of all nine exploration rows at their applicable widths and the library specimen. No visible overlap or clipped content found. The longer invalid-registration screen uses vertical scrolling in the prototype.
- Structural checks: all 26 review instances link to their proposed masters; checked frame/instance/text bounds found no horizontal overflow; all 70 prototype navigation actions resolve to existing top-level frames. This is destination inspection, not an executed click-through test.
- Organisation checks: the 38 mobile/tablet, 38 desktop and 47 legacy component/set identities are unchanged, as are all 30 draft screen/header component keys. The draft prototype retains all 70 recorded interactions. Former canvas desktop specimens retain all 46 recorded interactions. Unvetted source components remain on Explorations.
- Organisation visual checks: guides, diagrams, usage notes and sign-in samples at 390/768/1440px were inspected. Corrected sitemap copy that overflowed its card. New guide text measures 14.07:1 on white and warning text 12.67:1 on its background. All 26 draft frames retain their original widths, linked sources and horizontal containment. The 408px legacy walkthrough is unchanged. Click-through execution and independent review remain open.
- Measured token contrast: ink/white 14.07:1, muted/white 7.16:1, muted/panel 6.39:1, control outline/white 3.67:1, error/white 6.51:1, error/error background 5.83:1, focus/white 6.21:1 and focus/panel 5.54:1. These meet the relevant AA text/control thresholds; runtime accessibility is not claimed.
- At this baseline, registration feedback was unresolved. D01 now records its outcome; Work tracks the remaining journeys and handoff.

### Auth proposal checks

- Invitation preview: draft component `1306:24097` reuses `32:333`, with three linked instances. Inspected all widths and corrected View all labels. Horizontal bounds pass. Mobile/tablet prototypes scroll to fit the longer dashboard. Invitation actions are not connected.

- Inspected the original 27 review rows, then all 15 added audit rows and the revised edit form at their applicable widths. No clipped content or horizontal overflow found. Long mobile forms scroll within the prototype viewport.
- Earlier auth checks covered 125 compositions. The current guest-booking adoption checks below cover the expanded prototype.
- Dashboard correction: reused basic-app populated/empty layouts and action cards in six source components. Inspected both rows at 390/768/1440px, with no horizontal overflow. Reconnected room actions and navigation. The secondary card now uses Join a room and the existing join icon across all six sources. New-account screens now hide the empty booking section. Checked all three widths visually. Basic-app masters are unchanged.
- Checked all 351 prototype navigation destinations, with no broken targets. Also checked 99 required control/destination pairs across the applicable widths, covering menu links, blank-year save/cancel, validation retries and safe returns. This is structural inspection, not an executed click-through test.
- Measured contrast: ink/white 14.07:1, muted/white 7.16:1, outline/white 3.67:1, error/error background 5.83:1, information/information background 5.62:1 and focus/white 6.21:1.
- Reused existing tokens and controls. No application code changed or runtime tests ran. Keyboard, screen-reader, 200% zoom and independent implementation review remain pending. The owner has approved the wireframes.

### Guest-booking adoption checks

- Inspected the reused browsing and booking-form layouts at 390/768/1440px. Basic-app masters are unchanged
- @Tammzz completed the prototype click-through and reported that it works as intended, then approved adoption
- Moved all 47 guest/continuation components to the full-app masters page. Their IDs/keys, all 145 screen compositions and all 445 navigation destinations are unchanged after the move. Destination and frame-overlap checks pass
- Added usage notes and nine named prototype entry points. Superseded forms remain archived. The device-page organisation is recorded below; runtime implementation checks remain outstanding
- Documentation checks: 296 local file links and all 33 Phase 02 task states/anchors pass

### Device prototype pages

- Archived all 123 roots from the old mobile page, including 62 legacy 408px screens, in Explorations section `1412:40004`
- Moved the 145 adopted screens to separate device pages without duplicating them. Their IDs and master connections are unchanged
- Restored connections dropped during the page move. All 445 control/destination pairs match the saved pre-move map, with no broken or cross-device targets. Each page has three starting points
- Checked section spacing and screenshots at all three widths. The owner's successful click-through preceded this move; the post-move checks were structural and visual
- Explorations keeps compact adoption notes linking to the official pages. Remaining journey prototypes and sitemap/flow work stay under S01T12
- Canvas layout follows the basic-app reference: main paths run horizontally, with variations/errors below. All three page backgrounds are exactly `#12161D`, with transparent sections. Visual/overlap checks pass. All 145 frame dimensions/master connections and 445 destinations match the pre-layout records
- Documentation checks: 296 local file links and all 33 Phase 02 task states/anchors pass

### Join a room adoption checks

- @Tammzz inspected the full prototype at all three widths, reported no remaining corrections and approved adoption.
- Moved the four source sections to Full app · Screen masters and the three prototype sections to the device pages without duplicating them. Renamed 193 components from Exploration / Join / … to Join a room / …. Explorations keeps adoption note `1703:81646` and the archived proposal notes.
- After the move, the device pages hold 114, 114 and 107 frames with 379, 359 and 472 link actions. None are broken and none point to another page. Masters-page, device-page and Explorations overlap checks pass.
- Invitation responses: 24 masters and 27 frames, then 9 decline follow-up masters per width so every Decline is linked. Every decline has a confirmation. Screenshots covered every mobile state and the main tablet and desktop states.
- My bookings: 6 masters per width. The three tabs need 377px at 390px, so compact masters use an 8px tab inset to keep the first icon on the 24px content edge.
- Chat: 11 masters per width, including the message menu. Measured ink on own bubble 11.27:1, ink on other bubble 12.55:1 and muted caption on white 7.16:1.
- Tablet dialogs switched from the stretched mobile overlay to the 520px desktop dialog in all 10 tablet dialog screens, with unchanged text.
- Changing the invitation card's properties wiped values on 12 nested cards. They were restored from their titles; their dates were chosen per screen (Today on dashboards, full date on My bookings).
- File-wide audits: turned clipping off on 647 containers within 4px of a focusable control whose content already fits, so focus rings are not cut. Bound about 13,000 unlinked spacing values to the matching `space/` token, plus white prototype backgrounds and exception radii (radios, switches, avatars, checkboxes, focus rings). No visible change.
- Bottom spacing now uses `layout/page-bottom` on 145 full-app, 75 basic-app and 139 Join masters. Before, it ranged from 16px to 94px.
- 36 Join desktop masters were rendering mobile responsive values (smaller headings, card padding and card details). They now use the Desktop mode. Text overflow checks pass, and search and members were inspected at 1440px.
- Replaced 1,005 plain timeline lines with Timeline / Hour line instances on both screen-master pages. The availability panel on desktop Book a room now draws its border inside, aligning with the calendar card.
- Back links: 46 Back link and Back row instances (14 full-app, 32 basic-app) had a fixed 180px width or a stretched label, which pushed the label away from the chevron. They now hug their content, so every visible back link has its label 8px after the 20px icon. The MVC `.back-link` style already uses the same gap.
- Removed every result-count line from the screen masters: 30 Join, 3 full-app and 18 basic-app lines. Empty-state headings stay. 0 remain on any page.
- Date picker: Calendar / Month has Inline (296×266) and Popover (296×290) variants with 32×32 day cells. Input field gained Leading icon, Icon and Caret properties; existing fields look unchanged with them off. The icon is on in 15 full-app masters, 2 shared components and 10 Join fields.

### S01T07 exploration checks

- Desktop filter-flow cleanup: archived both separate desktop filter screens and their linked sources, preserving the components as reference. Removed the redundant empty-state Change filters action and redirected the desktop Chosen filters entry to the existing filtered-results view. Mobile/tablet retain their four filter frames. Verified all 67 active source placements, 81 prototype frames and 296 targets, with no incoming links to the archive. Inspected the updated empty state and archive layout. No app code changed.
- Desktop active underline: shortened it from the full 215px tab width to the label plus 16px on each side, giving 106px for Overview/Members. Updated both tab masters; all eight source/prototype consumers match. Tab hit areas and row height are unchanged. Inspected both states and the Overview layout. All 307 prototype targets remain valid.
- Desktop tab dividers: changed the four desktop detail/member source bands to hug their 680px tab component, aligning both rules with the booking-content edges. All eight source/prototype bands match. Inspected Overview and Members. The 16 mobile/tablet bands retain their existing widths. This supersedes the earlier full-width divider treatment for desktop.
- Desktop search consolidation: added linked tools master `1574:35540` to five screen masters and their prototypes. Verified sidebar order, one final Find activities action and no date dropdown. Three result grids and their prototypes use two 520px columns with a 16px gap. Inspected all five desktop states. Long selected values now truncate with a 12px caret gap; all 80 input values pass bounds checks. Ten compact source layouts retain their controls. All 69 source-board placements and 307 targets across 83 frames pass. Consolidating duplicate submit actions removed four targets; the grid preserved the remaining links. Sources remain on Explorations. No app code changed.
- Detail heading consistency: applied shared Heading 3 18/24 to About, Room information, Directions, Members, Joined and Invitations. Upcoming attendance already used that style. Verified all 84 section headings across source/prototype detail views, with no text overflow. Inspected Overview and Members at 390/768/1440px. Body text and tab controls retain their existing styles. This supersedes earlier section-heading size selections below.
- Member-group headings: removed the Pending prefix and numeric counts, leaving “Joined” and “Invitations” in all six member/organiser sources. All 24 source/prototype headings match. Inspected the three widths; row statuses and spacing are unchanged.
- Pending-invitation copy: removed the explanatory sentence from all six member/organiser source layouts and their linked prototypes. The heading now leads directly into the rows with a 12px gap. Inspected Members at 390/768/1440px and confirmed no copies of the sentence remain on Explorations.
- Card type alignment: matched programme/course and reserved-seat count to the middle details using regular Body small 14/20. Verified all 180 supporting fields across 30 source/prototype cards. Inspected 390/768/1440px search screens; wrapping and text bounds pass. Title and button styles are unchanged. This supersedes the earlier 16/24 treatment for the two supporting fields.
- Card count and spacing: replaced availability text in both draft card masters with linked information row `633:8047` and person icon `229:5070`. All 30 source/prototype cards retain their intended counts: twelve 4/8, twelve 4/6 and six 5/8. Room capacities match DBInit: A-206 has eight seats and B-105 six. Programme/course now matches the count's regular Body 16/24 style. Added space/8 padding above and below the metadata block, giving 16px separation from surrounding text. Inspected search at 390/768/1440px. Text bounds, all 69 source-board placements and 311 targets across 83 prototype frames pass. Long content remains inside vertically scrolling viewports. No app code changed.
- Card readability: changed room, campus, date and time from Card detail 12/16 to the existing regular Body small 14/20 style in both draft card masters. Availability now uses regular Body 16/24. Verified 120 detail labels and 30 availability labels across 30 source/prototype card instances, with no text overflow. Inspected search at 390/768/1440px. The capacity-count alternative above remains proposed.
- Seat terminology: updated availability, full-activity feedback, invited/joined confirmations, member totals and pending invitation labels in the draft sources and linked prototypes. No “place” or “places” text remains in the active journey or its component notes. Checked text bounds across all 69 source masters and prototype copies. Inspected search and Members at 390/768/1440px and compact feedback wrapping. No overflow found. Earlier wording records below are historical. No app code changed.
- Title-spacing follow-up: grouped the title and booking information in the existing content frame, using the 16px spacing token between them. The gap before the tabs stays 24px. Verified all 24 source/prototype copies and inspected 390/768/1440px screenshots. All 311 prototype targets remain valid.
- Join-confirmation copy: changed the message to “You joined Nursing reading club. Your place is reserved.” in all three screen masters. All six source/prototype copies match. Inspected the feedback at 390/768/1440px; the message wraps cleanly on mobile and fits on one line at larger widths.
- Badge removal: hid the public-booking badge in the draft booking-header master. All 24 linked headers inherit the change without leaving an empty row. Inspected 390/768/1440px screenshots and verified all 12 affected screen masters retain 24px above and below the booking-information rows. This supersedes the earlier badge-placement refinement. No app code changed.
- Booking-information refinement: replaced the When/Where split with four linked text rows. After review, hid the icons in the draft master and removed enclosing rules from all 12 affected screen masters. Removed the extra 16px top/bottom padding that added to the parent gap, leaving 24px above and below the rows at every width. Inspected 390/768/1440px screenshots. All 24 source/prototype summary instances inherit the change, with regular DM Sans text and no horizontal overflow. All 83 prototype frames retain 311 valid targets. The earlier full-width summary-divider treatment below is superseded; tab dividers remain. No app code changed.
- Floor-plan correction: inspected archived layout `56:496`, the proportional basic-app reference and the highlighted A-206 master `921:24899` (350×280px). Reset the draft Directions map to that linked master and locked its native 5:4 ratio. Available width now determines height: 280×224px on mobile and 530×424px on tablet/desktop. Verified all 12 source/prototype consumers, including uniform child geometry within 0.001px and no width/height/max-width variable bindings on scaled instances. Screenshots at 390/768/1440px show undistorted labels and pin. The earlier fixed mobile height was incorrect and is superseded by this correction. All 311 prototype targets remain valid. Selected-label contrast is 14.07:1, ink/panel 12.55:1 and muted/panel 6.39:1. No application code changed.
- Member-group refinement: separated Joined and Pending invitations in all three member-list masters and added three organiser-list sources. After the visibility decision, both roles show pending invitees' names and status. Reused linked member rows, with Pending/Place reserved text overrides and no profile links. Both examples show three Joined and two pending invitees, reserving five of eight places. Inspected member/organiser layouts at all three widths. The six list sources pass bounds/overlap checks and have identical content across widths for each role. All 83 prototype frames remain linked: 28 mobile, 28 tablet and 27 desktop. All 311 targets remain valid. Organiser examples are isolated Present entry points to avoid switching the signed-in identity through the main journey.
- Earlier Directions refinement: added a linked draft source based on the existing Directions component. All six overview sources inherit Body emphasis 16/24 and a 20px pin centred vertically in its 24px heading row, with the existing 8px gap. The heading/icon alignment and bounds passed inspection, but retaining a fixed 424px map height distorted the mobile illustration. The floor-plan correction above replaces that sizing and its earlier visual-verification claim. The shared library source is unchanged. All 311 prototype targets remained valid. Source boards were restacked.
- Heading-style selection: applied the user's selected Body emphasis 16px/24px style to the About/Room masters and their tablet variants, replacing the temporary Caption/Heading 3 treatments. All twelve headings across six overview sources inherit the same style. Cleared the superseded manual heading override so it inherits the master. Inspected the rendered result at 390/768/1440px. All six overview layouts pass bounds/overlap checks; all 311 prototype targets remain valid. Spacing tokens and copy are unchanged. Source boards were restacked.
- Full-width divider refinement: the nine joined/already-joined/member masters now place When/Where and tabs inside full-width bands. All 18 bands start at x=0 and span the screen at 390/768/1440px. Their inner content remains 342/600/680px wide, preserving the title/body alignment. Added separate draft schedule and compact tab sources so screens remain linked. Inspected all three widths. Bounds/overlap checks pass, and all 311 prototype targets remain valid after reconnecting tabs. Source boards were restacked.
- Overview spacing refinement: restored the legacy 12px/16px Caption style for About this booking and Room information after review of the larger headings. Retained the 12px heading-to-body gap and removed legacy divider lines. The six overview masters separate sections by 24px and group feedback/attendance with a 16px gap. Inspected the compact headings at all three widths. Bounds/overlap checks pass. Draft source boards were restacked. The earlier spacing change also verified all 311 prototype targets.
- Badge refinement: moved the public badge directly below the title on the left in the draft booking-header master. All 18 linked header instances inherit the change. Inspected 390/768/1440px headers, checked the nine affected detail/member sources for overflow and overlaps, and restacked their source boards. All 311 prototype targets remain valid.
- Booking-details refinement: adapted the legacy booking header, attendance, about/room sections and tabs after plan approval. Visually inspected Overview and Members at 390/768/1440px. The nine joined/already-joined/member sources have identical content across widths. All 66 draft masters pass transformed horizontal-bounds and auto-layout overlap checks. The 80 linked prototype frames contain 311 valid targets within their device journey, preserving all previous 292 targets. Members tabs open the corresponding member list, whose Overview tab opens existing-member details. Chat remains unwired. Source/component boards pass overlap and containment checks after restacking. Measured ink/panel contrast is 12.55:1; the existing muted/panel and outline/panel values below still pass. Prototype links were inspected structurally; owner click-through remains pending.
- Layout audit: checked all 63 draft masters for header/back-row geometry, padding, heading/section gaps, horizontal overflow, overlapping auto-layout children and source-button heights. Fixed the guest header's 14px height difference and 106 buttons expanded to 46px by Hug sizing. The final audit reports no mismatches or overlaps. The three recovery actions align at y=322/298/248 on mobile/tablet/desktop respectively, using shared layout values.
- Checked 121 existing guest-header consumers across full-app sources and device pages, including one usage specimen. No header/text overflow or clipped source content was found. Existing device journeys retain all 445 valid navigation targets. The S01T07 prototype retains all 292 valid targets across 77 linked frames. Visually inspected the recovery/failure screens and existing sign-in sources at all three widths.
- Added `size/control-height` (`VariableID:1463:13101`), a 44px sizing alias with `WIDTH_HEIGHT` scope and WEB syntax. Header brand rows reserve that height. Standard draft buttons use fixed 44px sizing. The header source group keeps its existing 24px auto-layout gap.
- Sepia pass replaced the join-failure message in the three source masters. Their linked screens inherit the revised copy. Failure behaviour is unchanged.

- Navigation refinement: restored the basic-app back-row/inline-link structure and heading spacing in all 63 draft masters. All 292 prototype links remain intact. Inspected search, preview and joined details at all three widths. The UI-only public journey shows Alex joining Sara's Nursing reading club. No seed data changed.

- Card refinement: changed both draft card masters. All 30 linked card consumers inherit programme/course below the title and regular-weight time. Inspected the cards at 390/768/1440px.

- Inspected all 21 source states at 390/768/1440px and the source-board layouts. All 63 masters use DM Sans and pass horizontal-bounds checks. Preview, detail, filter and recovery copy matches across widths. Long compositions use vertical scrolling in the prototype.
- Initial exploration: all 77 prototype frames contained a linked source instance: 26 mobile, 26 tablet and 25 desktop. All 292 navigation targets existed within their device journey. Main and repeated-Join routes were inspected structurally, not executed as a click-through test. The booking-details refinement above records the current totals.
- Non-member states disclose no participant names or public-profile links. Invited previews retain the limited summary. The hidden-record example gives non-disclosing not-found feedback. Successful member examples reserve five places, including the organiser once.
- The initial exploration reused six draft component sources, existing styles and variables without adding variables/styles or deleting existing components. The later layout audit adds the sizing token recorded above. Source/prototype sections are transparent, the canvas remains `#12161D`, and main routes run left to right with variations below. Board and source/screen overlap checks pass. Historical root IDs and dimensions are preserved after restacking.
- Measured contrast: ink/white 14.07:1, muted/white 7.16:1, muted/panel 6.39:1, outline/white 3.67:1, outline/panel 3.27:1, error/error background 5.83:1, information/information background 5.62:1, focus/white 6.21:1 and focus/panel 5.54:1. These pass the relevant AA text/control thresholds.
- Exploration notes specify reading order, associated labels, results/detail heading focus, success announcements, error-summary feedback and retained filters. Keyboard, screen-reader and 200% zoom execution remain pending with MVC implementation. No runtime or backend tests ran.
- Owner prototype click-through and design adoption are recorded under Join a room adoption checks above.

</details>

