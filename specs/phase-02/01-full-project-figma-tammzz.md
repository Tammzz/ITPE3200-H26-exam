# Spec 01: Shared full-app Figma design

Owner: @Tammzz

Status: In progress

Branches: Planning and design-status documentation use `docs/phase-02-planning`. Figma changes live in the design file. Workspace organisation: `chore/project-organisation`.

Integration: Planning merged to `main` at `977629e`. Workspace organisation merged at `2f22177`. Authentication, profile and guest-booking wireframes are adopted. Application implementation remains pending.

Outstanding: Remaining journey designs and their device prototypes, sitemap/flow updates, MVC handoff. See [Work](#work).

## Scope

Design the full app for [Phase 02 MVC](../../docs/planning/phase-02.md) and [Phase 03 React/API](../../docs/planning/phase-03.md). This task ends with approved designs and an MVC handoff.

The [allocation](../../docs/planning/phase-02.md#task-allocation) separates screen design and ERD work under this spec.

Explore each journey on Explorations. After review and approval, move its sources to the master/shared component pages, link the device prototypes and check all widths. Build views after design approval. Branding follows the wireframes.

Edit masters rather than screen instances. Instances may override content and prototype links only. Use variables/styles, DM Sans, shared icons, whole-pixel layout and the established 390/768/1440 widths. Document every changed component. List obsolete components for approval before removing them when unused. Preserve the Phase 01 basic app as a reference and check existing consumers after shared changes.

Status labels belong on Explorations. Omit Approved/Adopted prefixes and repeated approval wording from official Figma pages, headings and journey labels.

New pages use `#12161D` for the canvas background. Match the basic-app prototype layout: main journeys left to right, variations/errors below and transparent section backgrounds.

## Requirements and contracts

- Follow the [auth spec](05-authentication-authorisation-tammzz.md#requirements-and-contracts) for fields, access, destinations, booking continuation and session rules. Use the [auth review](../../docs/reviews/authentication-review.md) for demo profiles. Landing and expiry-dialog screens are deferred.
- Use [D01 duplicate-email feedback](../../docs/reviews/authentication-review.md#d01) in registration: the field message, Sign in link, retained entries and cleared password. Check the exact copy during S01T14 design verification.
- Use the [phase attendance/ending contracts](../../docs/planning/phase-02.md#remaining-feature-decisions) for S01T10. Show scheduled versus actual ending and automatic versus manual check-out. Initial-window and re-entry choices remain D06/D07 before design adoption.
- Join opens from Dashboard/navigation, lists public bookings with filters, then opens a limited preview. Course/programme describes the activity, not the organiser's studies. Successful membership grants the detailed overview and authorised chat.
- Use the [invitation/joining contract](../../docs/reviews/invitations-joining-review.md) for reserved seats, responses, expiry, conflicts and repeated-Join states in S01T06/S01T07/S01T08.
- Use [D04 · Course options](../../docs/reviews/activity-search-review.md#d04) in activity forms and filters, and [D05 · Sample booking titles](../../docs/reviews/sample-booking-titles-review.md#d05) for the six renamed examples. Carry these into S01T06/S01T07/S01T08 without changing the existing room/time/owner mappings.
- Profile scope is own profile only: name, study programme, optional graduation year and displayed account email, plus account deletion.
- @Tammzz designs confirmation dialogs. Explain End booking and allow cancellation. Evaluate leave/delete/check-out confirmations per journey. Define focus, keyboard cancellation and the MVC no-JavaScript fallback. Dismissal saves nothing.
- The proposed Student/Booking/Message model and participant attendance fields need backend validation. Do not draw an approved ERD or promise persistence from these proposals.

### Dashboard reference

Reuse the basic-app dashboard layout: personal greeting, action-card layout and Next booking section. For the full app, the cards are Book a room and Join a room. My bookings remains in the navigation. Keep its responsive spacing and content width, with the full-app navigation. Auth establishes the destination without redesigning this page.

After registration, show the greeting, account-created feedback and action cards. Show the booking summary only for ongoing/upcoming bookings, and invitations only when pending invitations exist. Hide empty summaries, including their headings and View all links. Keep empty states in the dedicated bookings/invitations views and keep those views accessible through navigation. Do not assign sample bookings to a new account.

Hide summaries only after a successful load confirms no relevant records. Failed loads need an error and retry. After declining the last invitation, show and announce confirmation before removing its section. Invitation and loading-feedback screens remain to design with those journeys.

Both dashboard previews reuse the basic-app layouts at all three widths, with full-app navigation. The new-account preview hides empty booking sections. Its desktop success banner matches the action cards' combined 416px width. Mobile/tablet retain their content widths. The sign-in dashboard shows Invitations (1): Group study in A-206, today 10:00–11:30. The slot matches the seed and Alex its future owner. Invitation actions remain layout-only. Booking examples are fixed previews until seeding and ownership are implemented.

### Current structure

File: `ATUGcwwUfPj8JXYPEdyhM9`

Full-app pages serve both final architectures. Phase 01 pages are labelled as the basic app. The [README](../../README.md#figma-pages) links to each page.

| Area                           | Evidence                                                                                                                                                           | Treatment                                                                                                                       |
| ------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------- |
| Full-app documentation         | Page `286:5112`; guide `1255:4523`, booking journey `23:187`, shared journey map `93:519`, sitemap `23:185`                                              | Scope notes reflect current decisions. Open contracts remain labelled. Auth wireframes adopted; remaining feature designs are pending.          |
| Legacy wireframes              | Board `23:188` on Explorations, labelled Archived and not approved                                                                                               | Reference only. Deferred features do not become requirements.                                                                   |
| Archived mobile walkthrough | Explorations section `1412:40004`: all 62 legacy 408px frames, labels and guide | Historical reference only. The former mobile page now holds the approved 390px prototype. |
| Full-app screen masters        | Page `1247:27675`, approved auth sources and usage notes                                                                                                                      | Auth wireframes adopted. Remaining feature journeys need approval.                                                          |
| Unvetted sources               | Explorations archive: legacy group `609:4135` and three room-summary alternatives | Keep here until vetted. No component deletions approved.                                                                        |
| Shared assets                  | Page `286:5113`: tokens, approved controls and generic model cards                                                                                               | Generic model cards are not an approved ERD.                                                                                    |
| Basic-app screen foundation    | Page `1247:27674`: mobile/tablet group `609:4133`, desktop group `759:12842`                                                                                 | Preserve the Phase 01 reference. Its former canvas specimens now sit beside the device walkthroughs, pending duplicate cleanup. |
| Full-app device prototypes | Mobile `106:2001`, tablet `1412:40005`, desktop `1412:40006` | Adopted account/profile and guest-booking journeys. Add remaining journeys after review. The same design serves MVC and React/API. |

Diagrams state that confirmation reserves immediately. Waitlists, notifications, contact sharing and Book again are deferred. QR entry is not approved. Legacy reservation-limit and organiser-transfer ideas are parked in the [backlog](../../docs/planning/FULL_PROJECT_CHECKLIST.md#design), not current requirements.

#### Reusable library pieces

| Family                       | Existing components                                                                                                                                              |
| ---------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Controls and navigation      | Button `794:20271`, Input field `799:39816`, Tabs `746:13697`, Website header `37:203`, desktop header `436:1357`, navigation link `806:40187`       |
| Feedback and confirmation    | Banner `791:38505`, success toast `181:4131`, message panel `780:38243`, modal overlay `780:39293`                                                       |
| Booking and room display     | Booking card `979:17558`, Overview `1047:28602`, Ticket `1063:62346`, Date and time `1063:62742`, Room summary `559:3809`, timeline event `434:1333` |
| Existing full-app candidates | Visibility `446:11998`, editable member row `446:11999`, chat message `446:11996`, chat composer `436:1556`, attendance card `436:1517`                |

Check candidate components against tokens and agreed behaviour before reuse.

Collections found: Wireframe tokens (81 variables, including five viewport values), Wireframe density (5), Wireframe font (1), Icon text spacing (1), Icon text dividers (1), Responsive (16), Icon colour (1). Responsive has Mobile/Desktop modes. Existing alternative font modes do not change the DM Sans decision.

### Authentication, profile and guest-booking wireframes

Authentication, profile and guest-booking wireframes are adopted. Guest sources `1364:24368` and usage notes `1404:13101` are on Full app · Screen masters. Runnable prototypes are on the device pages. Explorations keeps compact adoption notes and superseded forms in `1371:30525`.

| Journey | Adoption note on Explorations | Coverage |
| --- | --- | --- |
| Registration and sign-in | `1339:30488` | Required fields, optional year, invalid email/credentials, lockout, submission limits, failed creation and Dashboard destinations. |
| Profile and password | `1339:30489` | Miya's demo profile, read-only email, omitted year, edit/save failures, password change and re-sign-in. |
| Guest booking and access | `1339:30490` | Basic-app room browsing, retained selection through auth, booking details/review/confirmation and recovery states. |

Each device page has the same three journey sections. Use Present and select Guest booking, Sign-in and registration, or Profile and password. All screen instances remain linked to the full-app masters.

| Device | Prototype page | Screens |
| --- | --- | --- |
| Mobile, 390px | `106:2001` | 49 |
| Tablet, 768px | `1412:40005` | 49 |
| Desktop, 1440px | `1412:40006` | 47 |

There are 49 state rows and 145 linked compositions. Compact navigation and date/time editing use mobile/tablet layouts. Account sources are in `1191:21199`, headers in `1191:21202`, and usage notes in `1194:58247`. Guest sources reuse basic-app components, DM Sans and tokens.

### Guest-booking flow

- Mobile/tablet: room results → View room → room details and availability → Sign in to book room. Signed-in students see Continue to booking
- Desktop: browse the timeline → Select room → bottom selection bar with Sign in to book room. Signed-in students see Continue to booking
- Both guest actions open sign-in, with registration available from there. Keep room/date/time through authentication and return to the booking form without saving a booking

The prototype uses A-204, Thu 1 Oct 2026, 14:00–16:00 from the basic app. One room is connected as a fixed example; other room controls and filters are illustrative. Guest results omit the Dashboard back link. Compact room details keep the Book a room back link.

After auth, Add booking details → Check your booking → Room reserved reuses the basic-app masters. Mobile/tablet stack the form and summaries, with separate date/time editing. Desktop puts the form beside the room summary. Back, Change room, View booking and My bookings connect the steps. Full-app activity fields, visibility and invitations remain under S01T06; these examples do not complete that task or S01T08.

Ordinary login opens Dashboard. Registration signs in automatically. Both interrupted-booking paths return to the retained selection without saving a booking. Logout opens guest Book a room. Password-change success returns to sign-in. Form failures retain non-sensitive examples and clear passwords.

Fields and dropdowns are static. The notes list programme/year options. Failure screens are fixed examples, not outcomes calculated from typed input. Join a room, invitation responses and booking-management actions remain outside this prototype. Account-deletion design remains under S01T11; implementation remains under specs 05–06. D01 duplicate-email feedback is defined; exact-copy verification remains under S01T14.

Figma follow-up: align name validation with the 200-character limit and deletion confirmations with invitation removal, freed places and retained history. Design changes and review remain pending.

ERD follow-up: use spec 04's BookingParticipantId primary key, unique BookingId/StudentId index and nullable Student links. Diagram update/review remains pending.

Entry frames: sign-in `1194:23180` / `1194:23216` / `1194:23252`; guest room selection `1285:22618` / `1285:22662` / `1285:22706`. Order: mobile/tablet/desktop. Apply the approved seed owner mapping before ownership implementation.

### Auth audit fixes

- Mobile/tablet menus now connect Dashboard, Book a room and My profile.
- A profile without a year opens a blank-year edit form. Clear year changes only the form. Saving removes the year, while cancelling preserves the original profile.
- Registration and password changes show required-field, length and common-password errors. The length message covers both fewer than 15 and more than 128 characters. Password fields remain blank after errors.
- Booking sign-in/registration errors retain A-204 and the selected date/time. Retrying or switching forms keeps that context. The same retention contract applies to lockout, request-limit and save failures.
- Missing Student links show a signed-out recovery screen. Invalid date/time examples retain the valid room and ask for a new slot. Invalid/external return examples send both login and registration to Book a room, including when switching between them.

Review anchors: required registration fields `1317:28517`, blank-year editing `1317:26822`, password validation `1317:30309`, booking retry `1317:31991`, unavailable account `1317:33155` and safe-return fallback `1317:34127`.

These fixed scenarios show the recovery behaviour. Runtime validation and persistence remain implementation work under specs 05–06.
## Work

- [X] <a id="s01t01"></a> **S01T01** — Inventory the reusable components and design tokens
- [X] <a id="s01t02"></a> **S01T02** — Design registration and sign-in at mobile, tablet and desktop widths (depends on [S01T01](#s01t01), [S05T01](05-authentication-authorisation-tammzz.md#s05t01))
- [X] <a id="s01t03"></a> **S01T03** — Design profile viewing, editing and password changes at mobile, tablet and desktop widths (depends on [S01T01](#s01t01), [S05T01](05-authentication-authorisation-tammzz.md#s05t01))
- [X] <a id="s01t04"></a> **S01T04** — Design guest booking using the basic-app room layouts and sign-in entry points (depends on [S01T01](#s01t01), [S05T01](05-authentication-authorisation-tammzz.md#s05t01))
- [X] <a id="s01t05"></a> **S01T05** — Organise the Figma workspace (depends on [S01T01](#s01t01))
- [ ] <a id="s01t06"></a> **S01T06** — Design booking creation and confirmation (depends on [S01T01](#s01t01) · decisions [D15](../../docs/reviews/README.md#p02-d15))
- [ ] <a id="s01t07"></a> **S01T07** — Design activity discovery and joining (depends on [S01T01](#s01t01))
- [ ] <a id="s01t08"></a> **S01T08** — Design My bookings and invitation responses (depends on [S01T01](#s01t01) · decisions [D08](../../docs/reviews/README.md#p02-d08), [D09](../../docs/reviews/README.md#p02-d09))
- [ ] <a id="s01t09"></a> **S01T09** — Design chat and message management (depends on [S01T01](#s01t01) · decisions [D14](../../docs/reviews/README.md#p02-d14))
- [ ] <a id="s01t10"></a> **S01T10** — Design attendance and session ending (depends on [S01T01](#s01t01) · decisions [D06](../../docs/reviews/README.md#p02-d06), [D07](../../docs/reviews/README.md#p02-d07))
- [ ] <a id="s01t11"></a> **S01T11** — Design account/profile deletion (depends on [S01T03](#s01t03))
- [ ] <a id="s01t12"></a> **S01T12** — Maintain the sitemap, user flows and device walkthroughs (updated with each journey)
- [ ] <a id="s01t13"></a> **S01T13** — Design the full-app ERD (model inputs [S04T02](04-message-and-participants-bhavan.md#s04t02), [S06T01](06-student-profile-backend-tara.md#s06t01), [S07T01](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t01) · decisions [D15](../../docs/reviews/README.md#p02-d15))
- [ ] <a id="s01t14"></a> **S01T14** — Verify the designs and prepare the MVC handoff (final handoff needs [S01T02](#s01t02), [S01T03](#s01t03), [S01T04](#s01t04), [S01T05](#s01t05), [S01T06](#s01t06), [S01T07](#s01t07), [S01T08](#s01t08), [S01T09](#s01t09), [S01T10](#s01t10), [S01T11](#s01t11), [S01T12](#s01t12), [S01T13](#s01t13))

## Checks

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

## Open decisions

Decision IDs and proposals are listed in the [review guide](../../docs/reviews/README.md). Resolve each question before adopting the affected journey. Questions marked Needs proposal do not have review documents yet.

| Journey             | Resolve before adopting its design                                                                                                                                                                                                                                                                                   |
| ------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Booking/invitations | [D08 · Organiser edits after joining](../../docs/reviews/README.md#p02-d08) remains open. [D15 · Activity fields and existing-booking defaults](../../docs/reviews/README.md#p02-d15) must define required/optional fields and migration defaults. |
| Attendance          | [D06 · Check-in timing](../../docs/reviews/README.md#p02-d06) and [D07 · Ending/release](../../docs/reviews/README.md#p02-d07) need proposals for the remaining edge cases. The second-last attendee's check-out ends the session. |
| History/deletion    | [D09 · Booking cancellation versus deletion](../../docs/reviews/booking-deletion-review.md#d09) is open. Deleting before the start is agreed. @Tammzz and @Tara still need to confirm what other members see and the early-ending field. Account deletion, retained Student links, future memberships and pending invitations are defined in specs 04–06. |
