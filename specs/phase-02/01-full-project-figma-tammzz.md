# Task 01 — Shared full-app Figma design

Owner: @Tammzz

Status: In progress

Branches: Design implementation branch not created. Planning: `docs/phase-02-planning`. Workspace organisation: `chore/project-organisation`.

Integration: Planning merged to `main` at `977629e`. Workspace organisation is implemented.

Outstanding: Access/profile review and adoption, remaining journey decisions and designs, MVC handoff and independent owner review. See [Steps and evidence](#work).

## Scope

Design the full app for [Phase 02 MVC](../../docs/planning/phase-02.md) and [Phase 03 React/API](../../docs/planning/phase-03.md). This task ends with approved designs and an MVC handoff.

The [allocation](../../docs/planning/phase-02.md#task-allocation) separates screen design and ERD work under this spec.

For each journey: agree behaviour → explore → review and approve → move vetted sources to master/shared component pages → compose linked walkthroughs → verify all widths. Keep proposals, draft source components, notes and prototypes on Explorations until vetted. Branding follows wireframes/behaviour. Views follow design approval.

Edit masters rather than screen instances. Instances may override content and prototype links only. Use variables/styles, DM Sans, shared icons, whole-pixel layout and the established 390/768/1440 widths. Document every changed component. List obsolete components for approval before removing them when unused. Preserve the Phase 01 basic app as a reference and check existing consumers after shared changes.

## Requirements and contracts

- Follow the [auth spec](05-authentication-authorisation-tara-tammzz.md#requirements-and-contracts) for fields, access, destinations, booking continuation and session rules. Use the [auth review](../../docs/reviews/authentication-review.md) for proposed demo profiles. Landing and expiry-dialog screens remain optional.
- Membership and organiser permission are distinct. Only the organiser can manually end the session. Participants check out individually after checking in. A check-out that leaves one attendee ends the session automatically.
- Early ending preserves history, frees the remaining interval and makes chat read-only. Show scheduled versus actual ending clearly where relevant.
- Ending fills missing check-out times for attendees with the effective session end. Distinguish automatic closure from a participant's manual check-out in the display. Confirm how the one-attendee ending rule applies during the initial check-in window.
- Join opens from Dashboard/navigation, lists public bookings with filters, then opens a limited preview. Course/programme describes the activity, not the organiser's studies. Successful membership grants the detailed overview and authorised chat.
- Profile scope is own profile only: name, study programme, optional graduation year and displayed account email, plus the agreed deletion journey.
- @Tammzz designs confirmation dialogs. Explain End booking and allow cancellation. Evaluate leave/delete/check-out confirmations per journey. Define focus, keyboard cancellation and the MVC no-JavaScript fallback. Dismissal saves nothing.
- The proposed Student/Booking/Message model and participant attendance fields need backend validation. Do not draw an approved ERD or promise persistence from these proposals.

### Current structure

File: `ATUGcwwUfPj8JXYPEdyhM9`

Full-app pages serve both final architectures. Phase 01 pages are labelled as the basic app. The [README](../../README.md#figma-pages) links to each page.

| Area                           | Evidence                                                                                                                                                           | Treatment                                                                                                                       |
| ------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------- |
| Full-app documentation         | Page `286:5112`; guide `1255:4523`, booking journey `23:187`, shared journey map `93:519`, sitemap `23:185`                                              | Scope notes reflect current decisions. Open contracts remain labelled. Screen redesign and adoption are still pending.          |
| Legacy wireframes              | Board `23:188` on Explorations, labelled Archived and not approved                                                                                               | Reference only. Deferred features do not become requirements.                                                                   |
| Mobile walkthrough             | Page `106:2001`, 62 legacy frames at 408px                                                                                                                       | Replace through approved 390px masters. Keep original frames and links until replacements are reviewed.                         |
| Full-app screen masters        | Page `1247:27675`, currently its guide only                                                                                                                      | Reserved for vetted sources. No full-app journey has been adopted yet.                                                          |
| Unvetted sources               | Explorations: account sources `1191:21199`, headers `1191:21202`, notes `1194:58247`; archived legacy group `609:4135` and three room-summary alternatives | Keep here until vetted. No component deletions approved.                                                                        |
| Shared assets                  | Page `286:5113`: tokens, approved controls and generic model cards                                                                                               | Generic model cards are not an approved ERD.                                                                                    |
| Basic-app screen foundation    | Page `1247:27674`: mobile/tablet group `609:4133`, desktop group `759:12842`                                                                                 | Preserve the Phase 01 reference. Its former canvas specimens now sit beside the device walkthroughs, pending duplicate cleanup. |
| Full-app coverage still needed | Draft account screens cover 390/768/1440px. Other journeys need redesign. No full-app tablet/desktop walkthrough pages yet.                                        | Add walkthrough pages when approved journeys are ready. Do not copy the design for React/API.                                   |

Diagrams now state that confirmation reserves immediately. Waitlists, notifications, contact sharing and Book again are deferred. QR entry is not approved. The three-reservation limit and organiser-transfer rules in legacy examples still need agreement.

#### Reusable library pieces

| Family                       | Existing components                                                                                                                                              |
| ---------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Controls and navigation      | Button `794:20271`, Input field `799:39816`, Tabs `746:13697`, Website header `37:203`, desktop header `436:1357`, navigation link `806:40187`       |
| Feedback and confirmation    | Banner `791:38505`, success toast `181:4131`, message panel `780:38243`, modal overlay `780:39293`                                                       |
| Booking and room display     | Booking card `979:17558`, Overview `1047:28602`, Ticket `1063:62346`, Date and time `1063:62742`, Room summary `559:3809`, timeline event `434:1333` |
| Existing full-app candidates | Visibility `446:11998`, editable member row `446:11999`, chat message `446:11996`, chat composer `436:1556`, attendance card `436:1517`                |

Check candidate components against tokens and agreed behaviour before reuse.

Collections found: Wireframe tokens (81 variables, including five viewport values), Wireframe density (5), Wireframe font (1), Icon text spacing (1), Icon text dividers (1), Responsive (16), Icon colour (1). Responsive has Mobile/Desktop modes. Existing alternative font modes do not change the DM Sans decision.

### Access/profile exploration

Assign seed booking owners after the screens are settled, before implementing ownership.

- Review board `1191:22540`, draft source components `1191:21199`, headers `1191:21202`, notes `1194:58247` and prototype frames all remain on Explorations, labelled In progress. Move vetted sources to the master/shared component pages only after explicit approval.
- 26 linked screen compositions cover sign-in, invalid credentials, registration, invalid email, account-created feedback, own profile, profile editing, saved feedback and compact navigation. The eight content states have 390/768/1440 versions; navigation has mobile/tablet versions and uses the full header on desktop.
- Reused Input field, Button, Banner, Success toast, navigation links, icons and header foundations. Four proposed guest/member headers remain with the account exploration. Basic-app designs are unchanged. Five viewport geometry variables were added to Wireframe tokens, using existing typography, colours, spacing and radii.
- Top-level prototype entry frames: mobile `1194:23180`, tablet `1194:23216`, desktop `1194:23252`. Fields are static; buttons demonstrate example outcomes. Sign-in opens My profile for review only. Other journeys' navigation destinations are not connected yet.
- Registration success still returns to sign-in with a toast. Change this to automatic sign-in and Dashboard, or the selected booking form when continuing a booking, before adoption. Guest/member navigation and signed-in discovery also need reconciliation with the auth spec. Scope notes are updated, but screen behaviour is unchanged. Account deletion follows agreement on future membership/invitation effects. Replace profile placeholders with the review's planned demo data before adoption.
- Implementation handoff: associated labels, suitable email/password autocomplete, server validation, retained non-sensitive input, cleared passwords after errors, focus on the error summary and announced success. Runtime accessibility remains untested.

Owner approval is pending. Keep the proposal on Explorations.

## Work

- [X] Record the basic-app milestone and the start of full-app design within Phase 02.
- [X] Inspect all three full-project pages and inventory the library components/token collections.
- [X] Create the first access/profile exploration and its library usage note at all three widths.
- [X] Separate shared assets, basic/full screen masters, documentation and walkthroughs. Organise Explorations by status and update scope diagrams without adopting draft screens.
- [ ] Agree each journey's state map and its unresolved contracts.
- [ ] Prepare and document component extensions as journeys need them.
- [ ] Access, registration, password changes, shared navigation and own profile.
- [ ] Room discovery, booking details/invitations, review and confirmation.
- [ ] Join a room, filters, public preview, join outcome and member overview.
- [ ] My bookings, invitation responses, editing, leaving and cancellation/deletion.
- [ ] Chat, own-message editing/deletion and read-only history.
- [ ] Early arrival, check-in progress, check-out, automatic release and organiser ending.
- [ ] Account/profile deletion and its agreed consequences.
- [ ] Reconcile sitemap, flow diagrams and connected walkthroughs.
- [ ] Update the full-app ERD with the backend owners after agreeing account, Student, participation and Message relationships.
- [ ] Complete design verification and prepare the MVC handoff.
- [ ] Independent review by @Tammzz.

## Checks

Record each journey's node IDs, approval, states, masters/consumers, layouts at 390/768/1440, contrast and prototype checks. Check wording, clipping, overlaps and board layout. Specify labels, focus and announcements. Runtime keyboard/screen-reader/200% zoom checks need code.

Match existing rooms/bookings to the seed and label new-feature examples as proposed. Track design-to-code gaps. Handoff includes screens/states, routes/forms, permissions, validation copy, tokens/assets and campus-time/UTC mapping. Repository internals and restructuring are separate tasks.

### Recorded results

- Documentation checks: 216 local links/anchors across 24 shared Markdown files passed after the spec-template and prose review. Shared-reference and whitespace checks passed.
- No application code changed. Builds and runtime tests were not run for this organisation task.
- Inspected screenshots of all nine exploration rows at their applicable widths and the library specimen. No visible overlap or clipped content found. The longer invalid-registration screen uses vertical scrolling in the prototype.
- Structural checks: all 26 review instances link to their proposed masters; checked frame/instance/text bounds found no horizontal overflow; all 70 prototype navigation actions resolve to existing top-level frames. This is destination inspection, not an executed click-through test.
- Organisation checks: the 38 mobile/tablet, 38 desktop and 47 legacy component/set identities are unchanged, as are all 30 draft screen/header component keys. The draft prototype retains all 70 recorded interactions. Former canvas desktop specimens retain all 46 recorded interactions. Unvetted source components remain on Explorations.
- Organisation visual checks: guides, diagrams, usage notes and sign-in samples at 390/768/1440px were inspected. Corrected sitemap copy that overflowed its card. New guide text measures 14.07:1 on white and warning text 12.67:1 on its background. All 26 draft frames retain their original widths, linked sources and horizontal containment. The 408px legacy walkthrough is unchanged. Click-through execution and independent review remain open.
- Measured token contrast: ink/white 14.07:1, muted/white 7.16:1, muted/panel 6.39:1, control outline/white 3.67:1, error/white 6.51:1, error/error background 5.83:1, focus/white 6.21:1 and focus/panel 5.54:1. These meet the relevant AA text/control thresholds; runtime accessibility is not claimed.
- Next: frontend-owner review of this exploration and agreement on the remaining access/profile contracts before adoption.

## Open decisions

| Journey             | Resolve before adopting its design                                                                                                                                                                                                                                                                                   |
| ------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Access/profile      | Update the proposal to spec 05, including password changes, validation and retry feedback. Review before adoption.                                                                                                                                                                                                   |
| Booking/invitations | Activity course/programme options and input/filter rules. Meaning is settled. Agree invitation lookup, acceptance, seat counts/conflicts and organiser edits after others join.                                                                                                                                      |
| Joining             | Agree the joining cutoff, full/conflicting outcomes and activity course/programme inputs/filters. Reference screenshots are still pending.                                                                                                                                                                           |
| Attendance          | Earliest arrival, the initial two-member check-in test, late arrivals, re-entry and automatic-ending behaviour during the initial 15-minute window. The second-last attendee's check-out ends the session. Decide how to show automatically filled check-out times. Early occupancy must be covered by availability. |
| History/deletion    | Agree retained foreign keys, future membership/invitation effects and cancellation versus deletion. Follow spec 05 for the settled deletion and chat-access rules.                                                                                                                                                   |
| Team                | Account/Student and authentication integration between @Tara and @Tammzz, plus backend contract acceptance. Views/controllers belong to @Tammzz under the shared Phase 02 allocation.                                                                                                                                |

Resolve open decisions before adopting the affected journey.
