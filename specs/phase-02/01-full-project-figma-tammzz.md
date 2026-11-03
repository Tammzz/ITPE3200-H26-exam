# Task 01 — Shared full-app Figma design

Owner: @Tammzz

Status: In progress.

Branches: Not created. This design task will use a dedicated branch.

Integration: Not merged to `main`. The audit is recorded. The first access/profile exploration is ready for review, not adopted.

Outstanding: Access/profile review and adoption, remaining journey decisions and designs, MVC handoff and independent owner review. See [Steps and evidence](#steps-and-evidence).

## Goal and workflow

Design the full app for [Phase 02 MVC](../../docs/planning/phase-02.md) and [Phase 03 React/API](../../docs/planning/phase-03.md). This task ends with approved designs and an MVC handoff.

The [allocation](../../docs/planning/phase-02.md#task-allocation) separates screen design and ERD work under this spec.

For each journey: agree behaviour → explore → approve → update masters → compose linked screens → verify all widths. Branding follows wireframes/behaviour. Views follow design approval.

Edit masters rather than screen instances. Instances may override content and prototype links only. Use variables/styles, DM Sans, shared icons, whole-pixel layout and the established 390/768/1440 widths. Document every changed component. List obsolete components for approval before removing them when unused. Preserve the Phase 01 basic app as a reference and check existing consumers after shared changes.

## Steps and evidence

- [X] Record the basic-app milestone and the start of full-app design within Phase 02.
- [X] Inspect all three full-project pages and inventory the library components/token collections.
- [X] Create the first access/profile exploration and its library usage note at all three widths.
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

## Structural audit

File: `ATUGcwwUfPj8JXYPEdyhM9`. This audit used live metadata and a read-only component/variable inspection. It did not change the canvas, test prototype interactions or measure contrast.

Figma still uses “Subapp 1” for the Phase 01 basic app and “Full project” for the design shared by both full apps.

| Area                              | Evidence                                                                                                                                                                    | Treatment                                                                                                                                                                                                              |
| --------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Full-project wireframes and flows | Page `286:5112`; screen board `23:188`, booking journey `23:187`, shared journey map `93:519`                                                                       | Revise all retained journeys. Existing mobile instances are 408px wide. Recompose from current library patterns at 390px.                                                                                              |
| Mobile walkthrough                | Page `106:2001`; includes booking, invitations, member/organiser, chat, attendance and dialog states                                                                      | Replace legacy compositions through masters and reconnect after each approved journey.                                                                                                                                 |
| Sitemap                           | Page `286:5114`, board `23:185`                                                                                                                                         | Replace outdated scope: management areas, notifications, other students' profiles, statistics and Book again are not in this phase. Add registration/account deletion and clarify public preview versus member access. |
| Full-project screen masters       | Library section `609:4135`                                                                                                                                                | Revise/replace the old 408px masters. No deletions approved yet.                                                                                                                                                       |
| Basic-app screen foundation              | Mobile section `609:4133`; desktop section `759:12842`                                                                                                                  | Reuse structure and nested components, preserving the Phase 01 basic-app reference.                                                                                                                                           |
| Missing full-project coverage     | No full-project tablet/desktop pages in file inventory; no dedicated registration, sign-in, own-profile or Join discovery/preview screen masters found in library inventory | Create these journeys using existing controls and containers after their behaviour is agreed.                                                                                                                          |

Correct the diagram that waits for invitation acceptance: confirmation reserves immediately. Legacy waitlist, contact-sharing and QR notes do not add requirements.

### Reusable library pieces

| Family                       | Existing components                                                                                                                                              |
| ---------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Controls and navigation      | Button `794:20271`, Input field `799:39816`, Tabs `746:13697`, Website header `37:203`, desktop header `436:1357`, navigation link `806:40187`       |
| Feedback and confirmation    | Banner `791:38505`, success toast `181:4131`, message panel `780:38243`, modal overlay `780:39293`                                                       |
| Booking and room display     | Booking card `979:17558`, Overview `1047:28602`, Ticket `1063:62346`, Date and time `1063:62742`, Room summary `559:3809`, timeline event `434:1333` |
| Existing full-app candidates | Visibility `446:11998`, editable member row `446:11999`, chat message `446:11996`, chat composer `436:1556`, attendance card `436:1517`                |

Check candidate components against tokens and agreed behaviour before reuse.

Collections found: Wireframe tokens (76 variables), Wireframe density (5), Wireframe font (1), Icon text spacing (1), Icon text dividers (1), Responsive (16), Icon colour (1). Responsive has Mobile/Desktop modes. Existing alternative font modes do not change the DM Sans decision.

## Behaviour carried into the design

- Guests may browse rooms and availability without activity or student details. Activity discovery and public-booking previews require sign-in. Public bookings are discoverable by signed-in students, while private bookings are excluded from discovery. Detailed participation requires the relevant booking permissions.
- Preserve a guest's room/date/time selection through sign-in or registration and return to the booking form. Authentication saves no booking. Successful registration signs the student in. See the [auth spec](05-authentication-authorisation-tara-tammzz.md) for the shared access boundary and remaining contracts.
- Ordinary login and registration open Dashboard, unless continuing an interrupted booking. Logout opens Book a room. Keep account email read-only without a school-domain restriction. The [auth review](../../docs/reviews/authentication-review.md) supplies five demo profiles, sample bookings to assign and the security baseline. Leave inactivity timeouts out of the MVP. The eight-hour sign-in limit remains. A login-expiry dialog and public landing page are proposals, not screen requirements.
- Membership and organiser permission are distinct. Only the organiser can manually end the session. Participants check out individually after checking in. A check-out that leaves one attendee ends the session automatically.
- Early ending preserves history, frees the remaining interval and makes chat read-only. Show scheduled versus actual ending clearly where relevant.
- Ending fills missing check-out times for attendees with the effective session end. Distinguish automatic closure from a participant's manual check-out in the display. Confirm how the one-attendee ending rule applies during the initial check-in window.
- Join opens from Dashboard/navigation, lists public bookings with filters, then opens a limited preview. Course/programme describes the activity, not the organiser's studies. Successful membership grants the detailed overview and authorised chat.
- Profile scope is own profile only: name, study programme, optional graduation year and displayed account email, plus the agreed deletion journey.
- @Tammzz designs confirmation dialogs. Explain End booking and allow cancellation. Evaluate leave/delete/check-out confirmations per journey. Define focus, keyboard cancellation and the MVC no-JavaScript fallback. Dismissal saves nothing.
- The proposed Student/Booking/Message model and participant attendance fields need backend validation. Do not draw an approved ERD or promise persistence from these proposals.

## Decisions needed before the affected journey

| Journey             | Resolve before adopting its design                                                                                                                                                                     |
| ------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Access/profile | Reconcile prototypes with the agreed fields, options and journeys. Name, email, password and programme are required; graduation year is optional. Use the complete programme/year options in the auth review. Ordinary login and registration go to Dashboard, logout to Book a room, and interrupted bookings return to their form. No school-domain restriction, no email delivery and read-only account email are settled. Specify validation and rate-limit feedback before adoption. |
| Booking/invitations | Activity course/programme options and input/filter rules. Meaning is settled. Agree invitation lookup, acceptance, seat counts/conflicts and organiser edits after others join. |
| Joining | Joining cutoff, full/conflicting outcomes and the input/filter contract for the activity's course/programme. Its meaning is agreed. Preview fields are title, room, time, course/programme and remaining places. Participant details/chat require membership. User-provided reference screenshots remain pending. |
| Attendance          | Earliest arrival, the initial two-member check-in test, late arrivals, re-entry and automatic-ending behaviour during the initial 15-minute window. The second-last attendee's check-out ends the session. Decide how to show automatically filled check-out times. Early occupancy must be covered by availability. |
| History/deletion | Require check-out and resolution of future/ongoing organised bookings before account deletion. Delete the account/personal profile and retain shared booking/chat/attendance history labelled “Deleted user”. Agree retained foreign keys and future membership/invitation effects. Leaving or losing membership removes chat access. Retained members can read ended conversations without writing. Cancellation versus deletion still needs agreement. |
| Team                | Account/Student and authentication integration between @Tara and @Tammzz, plus backend contract acceptance. Views/controllers belong to @Tammzz under the shared Phase 02 allocation. |

Resolve each gate before adopting that journey. Unrelated work can continue. Discussion proposals need approval.

## Verification and handoff

Record each journey's node IDs, approval, states, masters/consumers, layouts at 390/768/1440, contrast and prototype checks. Check wording, clipping, overlaps and board layout. Specify labels, focus and announcements. Runtime keyboard/screen-reader/200% zoom checks need code.

Match existing rooms/bookings to the seed and label new-feature examples as proposed. Track design-to-code gaps. Handoff includes screens/states, routes/forms, permissions, validation copy, tokens/assets and campus-time/UTC mapping. Repository internals and restructuring are separate tasks.

## Access/profile exploration

Registration uses name, email, password, programme and optional graduation year. Use the review's agreed lists, allow a blank year and accept any valid email domain. Remove school-email wording and verification/recovery journeys before adoption. Assign seed booking owners after the screens are settled, before ownership implementation.

- Review board: `1191:22540`; proposed masters: `1191:21199`, both on Explorations. Library usage/specimen: `1194:58247`.
- 26 linked screen compositions cover sign-in, invalid credentials, registration, invalid email, account-created feedback, own profile, profile editing, saved feedback and compact navigation. The eight content states have 390/768/1440 versions; navigation has mobile/tablet versions and uses the full header on desktop.
- Reused Input field, Button, Banner, Success toast, navigation links, icons and header foundations. Proposed guest/member headers remain on Explorations; basic-app masters are unchanged. Five viewport geometry variables were added to Wireframe tokens, using existing typography, colours, spacing and radii.
- Top-level prototype entry frames: mobile `1194:23180`, tablet `1194:23216`, desktop `1194:23252`. Fields are static; buttons demonstrate example outcomes. Sign-in opens My profile for review only. Other journeys' navigation destinations are not connected yet.
- Registration success currently returns to sign-in with a toast. Change this to automatic sign-in and Dashboard, or the selected booking form when continuing a booking, before adoption. Guest/member navigation and signed-in activity discovery also need reconciliation with the auth spec. No Figma edits have been made for these decisions. Account deletion and its confirmation follow once future membership/invitation effects are agreed. Profile values without agreed seed data are labelled placeholders, not new seed facts.
- Implementation handoff: associated labels, suitable email/password autocomplete, server validation, retained non-sensitive input, cleared passwords after errors, focus on the error summary and announced success. Runtime accessibility remains untested.

Approval is pending. Do not adopt these masters, replace legacy screens or mark the access/profile journey complete yet.

## Current verification record

- Initial documentation audit: local links passed across nine changed files.
- Whitespace/diff checks passed. No application code changed; builds and runtime tests were not run for this documentation/audit milestone.
- Inspected screenshots of all nine exploration rows at their applicable widths and the library specimen. No visible overlap or clipped content found. The longer invalid-registration screen uses vertical scrolling in the prototype.
- Structural checks: all 26 review instances link to their proposed masters; checked frame/instance/text bounds found no horizontal overflow; all 70 prototype navigation actions resolve to existing top-level frames. This is destination inspection, not an executed click-through test.
- Measured token contrast: ink/white 14.07:1, muted/white 7.16:1, muted/panel 6.39:1, control outline/white 3.67:1, error/white 6.51:1, error/error background 5.83:1, focus/white 6.21:1 and focus/panel 5.54:1. These meet the relevant AA text/control thresholds; runtime accessibility is not claimed.
- Next: frontend-owner review of this exploration and agreement on the remaining access/profile contracts before adoption.
