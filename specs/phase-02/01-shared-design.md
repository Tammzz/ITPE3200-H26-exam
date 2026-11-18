# Spec 01: Shared design

Owner: @Tammzz — [S01T01](#s01t01)–[S01T14](#s01t14)

Status: Implemented

Branches: `docs/phase-02-planning` for planning/evidence. `chore/project-organisation` for workspace organisation. Designs live in Figma

Integration: Planning merged at `977629e`, organisation at `2f22177`. Auth, profile, guest-booking and Join a room designs are adopted. Join a room includes invitation responses, the My bookings tabs, chat and the Book a room date picker. Booking creation, booking edits and cancellation, chat checks, attendance and account deletion are adopted as section 05. The sitemap and prototype flow list are rebuilt, and section 06 adds a Full app journey on each device page. The owner approved the Full app journey, the flow list and the full-app ERD

Outstanding: None. Implementation checks belong to the MVC tasks in specs 03–06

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

| Area                   | Current reference                                                                                                                                                                                                                | State                                                                                    |
| ---------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------- |
| Shared library         | `286:5113`                                                                                                                                                                                                                       | Approved controls/tokens. Inspect candidates before adoption                             |
| Basic-app masters      | `1247:27674`. Compact `609:4133`, desktop `759:12842`                                                                                                                                                                            | Milestone foundation. Preserve it                                                        |
| Full-app documentation | `286:5112`. Guide `1255:4523`, prototype flows `23:187`, sitemap `23:185`, ERD `1713:21489`                                                                                                                                      | Flows and sitemap cover all adopted journeys. ERD drawn from the code on `main` (S01T13) |
| Full-app masters       | `1247:27675`. Accounts `1191:21199`. Guest sources `1364:24368`. Join a room screens `1445:20197` (390), `1445:20199` (768), `1445:20201` (1440). Section 05 screens `1811:92766` (390), `1811:92767` (768), `1811:92768` (1440) | Screens only. Their reusable parts are on Shared                                         |
| Device pages           | Mobile `106:2001` (202 screens), tablet `1412:40005` (202), desktop `1412:40006` (192)                                                                                                                                           | Linked compositions with no broken or cross-page links. 32, 32 and 31 starting points    |
| Adoption notes         | Explorations `955:48820`. Auth `1339:30488`, profile `1339:30489`, guest booking `1339:30490`, Join a room `1703:81646`, section 05 `1811:109824`, sitemap components `1825:21960`. S01T14 handoff gaps `1927:4732`              | Explorations holds only proposals and adoption notes. No exploration is in progress      |

<details>
<summary>Reusable sources and recovery anchors</summary>

| Family                        | Existing components                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| ----------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Controls and navigation       | Button `794:20271`, Input field `799:39816`, Tabs `746:13697`, Website header `37:203`, desktop header `436:1357`, navigation link `806:40187`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| Feedback and confirmation     | Banner `791:38505`, success toast `181:4131`, message panel `780:38243`, modal overlay `780:39293`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| Booking and room display      | Booking card `979:17558`, Overview `1047:28602`, Ticket `1063:62346`, Date and time `1063:62742`, Room summary `559:3809`, timeline event `434:1333`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| Existing full-app candidates  | Visibility `446:11998`, editable member row `446:11999`, chat message `446:11996`, attendance card `436:1517`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| Added with Join a room        | Menu `1683:4767` and Menu / Item `1683:4766`, Calendar / Month `1681:6237` (Inline and Popover), Timeline / Hour line `1673:111434`, Divider `1678:58998`. Icons Send `1649:4454`, Edit `1653:11317`, Delete `1653:11321`, Dropdown up `1687:4771`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| Added with section 05         | Book / Overview `1728:58183`, Book / Step counter `1747:29491`, Menu / Student option `1777:35163`, Booking / Attendance status `1782:36154`, Chat / Message composer `1788:68862`. Input field State=Placeholder `1748:29505`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| Added with the sitemap        | Sitemap / Page `1825:21975` (Access Open or Signed in), Sitemap / Link `1825:21984` (Down or Across), beside the ERD components                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| Added with the full-app audit | Header / Desktop `1901:42489` (Access, Current), replacing seven separate desktop headers. Token `size/content-frame-max` (648px). Manage / edit-date `1883:61878` (390) and `1883:62051` (768)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| Added with S01T14             | Join a room / Directions · Building B `1924:42507`. Join a room / invite-accepted-study `1923:112137` (390), `1923:112317` (768), `1923:112489` (1440). Book / date-edit `1924:110136` (390) and `1924:110337` (768). Account / register-email-registered and edit-name-long (accounts masters, three widths). Join a room / organiser-members-invite-error and -invite-sent (three widths). Manage / chat, chat-typed, chat-sent and organiser-members (desktop only). Icon / Programme `1952:5246` (graduation cap), used by Join a room / Booking information. Its programme, date and room rows have icons. The course row keeps an empty icon slot, so its text lines up with the programme. Information / Icon + text row aligns its icon with the first line of text, using the new token `layout/icon-line-offset` (2px). Join a room / Directions and its Building B version have the "Directions" heading above the card in Heading 3 with no icon, like Room information |
| Added with S03T08             | Account / signin-invalid `1980:5380` (390), `1980:5393` (768), `1980:5406` (1440) and Account / signin-required `1980:5520` (390), `1980:5533` (768), `1980:5546` (1440), on the accounts masters board after not-found                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |

Check candidate components against tokens and agreed behaviour before reuse.

Collections found: Wireframe tokens (87 variables, including five viewport values), Wireframe density (5), Wireframe font (1), Icon text spacing (1), Icon text dividers (1), Responsive (18), Icon colour (1). Responsive has Mobile/Desktop modes. Existing alternative font modes do not change the DM Sans decision. Tokens added with Join a room: `radius/full`, `radius/small`, `radius/focus-ring`, `radius/focus-ring-small`, `size/menu-width`, the responsive `layout/page-bottom` (24px mobile/tablet, 32px desktop) and the responsive `color/message-other` (grey mobile/tablet, white desktop). Added with section 05: `layout/field-label-offset` (26px), `layout/card-actions-gap` (16px), `size/composer-max-height` (144px) and the text style Typography/Caption caps (DM Sans Bold 12/16, upper case, 8% letter spacing).

Entry frames (mobile/tablet/desktop): sign-in `1194:23180` / `1194:23216` / `1194:23252`. Guest selection `1285:22618` / `1285:22662` / `1285:22706`.

Recovery anchors: registration fields `1317:28517`, blank-year editing `1317:26822`, passwords `1317:30309`, retained booking retry `1317:31991`, unavailable account `1317:33155`, safe return `1317:34127`.

</details>

### Join a room adoption

Adopted as one journey. It covers discovery and joining ([S01T07](#s01t07)), invitation responses and the My bookings tabs ([S01T08](#s01t08)), and chat ([S01T09](#s01t09)). The Book a room date picker from [S01T06](#s01t06) was adopted with it. The [D08](../../docs/reviews/booking-edits-review.md#d08) edit-form states, the D14 validation states and booking creation were adopted later with [section 05](#section-05-adoption).

| Width  | Prototype section (device page)      | Screen masters (Full app · Screen masters) | Main entry   |
| ------ | ------------------------------------ | ------------------------------------------ | ------------ |
| 390px  | `1445:20198` on Mobile `106:2001`    | `1445:20197`                               | `1449:30563` |
| 768px  | `1445:20200` on Tablet `1412:40005`  | `1445:20199`                               | `1449:32714` |
| 1440px | `1445:20202` on Desktop `1412:40006` | `1445:20201`                               | `1449:34984` |

Each device page has section 04 · Join a room, invitations and chat, with a Join a room starting point and Join · starting points for chosen filters (filtered results on desktop), sign-in boundary, organiser members, invitation responses, expired invitation, My bookings, no invitations and each chat state. Its reusable parts are on Shared. The date picker screens are in Guest booking (`1364:24368`) and section 03 on the mobile and tablet pages, with a Guest booking · Date picker starting point.

Agreed design decisions:

- **Invitation responses:** the Dashboard invitation card opens a limited preview with Accept and Decline. Every decline asks for confirmation (“Decline invitation?”, Decline invitation / Keep invitation) and then shows “Invitation declined”. Accepting shows “You accepted the invitation to Nursing reading club.” Overlap and expired states are shown on the preview only. Expired invitations do not appear in lists. Declining the last invitation hides the Dashboard section.
- **Invitation card:** same icon rows as the booking card (room and campus left, time and date right), with right-aligned Review invitation (trailing arrow) and Decline buttons sized like View booking.
- **My bookings:** Upcoming · Past · Invitations tabs, with a bell icon for Invitations. The full app has no date range filter, because tabs and search are enough, so the filter button is removed too. On desktop the search field is 320px wide (`size/booking-search-width`).
- **Chat:** message list, composer with a 44px field and an icon-only Send button, and empty, editing, edited, delete-confirm, deleted, load-failure, read-only and ended states. Edit and Delete appear only in a menu that opens when you select your own message. On the grey desktop page, other people's bubbles and the message box are white and your own bubble stays grey. Mobile and tablet keep grey bubbles on the white page. Validation states follow [D14](../../docs/reviews/chat-messages-review.md#d14) and are in section 05.
- **Date picker (mobile/tablet):** date fields show a calendar icon before the date. Opening one shows the Popover calendar 8px below the field and flips the caret up. Every full-app date field uses the icon. Desktop Book a room keeps the inline calendar.
- **Shared changes:** dialogs use the 520px desktop width from tablet up. Booking and invitation cards, room results and activity cards use `layout/card-padding` (16px mobile/tablet, 24px desktop). Booking card times are regular weight. No screen shows a result-count line (“2 activities”, “3 bookings”, “1 of 5 rooms match your filters.”). Check your booking no longer shows “Availability is checked when you confirm.”

Booking information uses four compact text rows beneath the title: programme, course, combined date/time, and room number/type. The public-booking badge is hidden. Master `1496:34283` reuses linked list `221:5007` and rows `633:8047` from the archived room layout, with icons hidden and dividers off. The block has no enclosing horizontal lines. All values retain regular Body 16/24 styling. Fields and access rules are unchanged.

Use “seat” and “seats” for capacity and reservations throughout this journey. The join confirmation reads “You joined Nursing reading club.” Search introduces it as “Find a public activity with an available seat.”

Activity cards show a person icon with “4/8 seats reserved”. Count active Joined members and unexpired invitations, with the organiser once, against Room.Capacity as Spec 05 already defines. “Reserved” avoids implying physical attendance. The examples show 4/8 for A-206, 5/8 after joining, and 4/6 for B-105. Programme/course, room, campus, date, time and the count use regular Body small 14/20. The metadata block has 16px above and below it. This uses existing capacity data and adds no backend behaviour.

The adopted guest example is A-204, Thu 1 Oct 2026, 14:00–16:00. One fixed room is connected and other controls are illustrative.

The adopted journey has 55 screen masters at 390px and 768px and 53 at 1440px, and 63, 63 and 60 linked prototype frames.

Compact search reuses the basic-app stacked layout and separate filters. Desktop groups the calendar, Start/End, remaining filters, Clear filters and final Find activities action in the left sidebar. There is no desktop date dropdown or separate Apply filters action. Results use two equal columns with a 16px gap. A single result keeps one column's width; empty/error messages use the full results area. Details place four booking-information rows below the title, followed by Overview/Members/Chat tabs. Section headings in Overview and Members use Heading 3 18/24, including Joined, Invitations and Directions. Headers reserve a 44px content row (85px compact, 68px desktop). Standard buttons are 44px, text-only actions 24px. The sizing token still needs MVC implementation.

Alex joining Sara's Nursing reading club, with three Joined and two pending invitees reserving five of eight seats, is a UI-only example. Ownership/times/course fixtures do not define runtime seeding. Programme/course controls and server outcomes are static. The organiser list is an isolated Present entry point with unwired navigation. D07/D15/D16 define the behaviour.

Design-to-code differences for the MVC tasks:

- Add `send`, `edit`, `delete` and `dropdown-up` symbols to `Subapp-1/wwwroot/icons/sprite.svg`, exported from the Figma icons. `send`, `edit` and `delete` were added with the [chat pages](06-booking-chat.md#chat-pages-s06t03) ([S06T03](06-booking-chat.md#s06t03)). `dropdown-up` is still missing.
- Send is an icon-only button with the accessible name “Send”. The composer field needs a visually hidden “Message” label and a 44px minimum height. Done in S06T03.
- Your own message is a button (`aria-haspopup="menu"`, `aria-expanded`) that opens a two-item menu. Escape and an outside click close it and return focus to the message. Done in S06T03, where the message is a link to its menu without JavaScript.
- Date fields on mobile/tablet open a calendar popover. Arrow keys move between days, Enter selects and Escape closes it, returning focus to the field. The caret follows `aria-expanded`.
- Page bottom spacing is 24px on mobile/tablet and 32px on desktop. Card padding is 16px on mobile/tablet and 24px on desktop. Booking card times are regular weight.
- Add CSS custom properties for the new radius tokens where the styles need them.
- My bookings drops the filter button, the This week filter and the `range` parameter. Search and the tabs stay.
- Result counts are shown to screen readers only, and Check your booking drops the availability note. Done in the MVC views through PR #19.
- "Nothing is reserved yet." is removed from new bookings: Book a room, the room page, the selection bar and Add booking details. Only an edited booking keeps its note, "Your current booking stays reserved until changes are saved." Done in the MVC views at `92f1346`.
- Account pages (S03T08): the member header and menu left out Join a room until S05T08 built it, and the Dashboard kept its Book a room and My bookings buttons. S05T08 added Join a room to the header and menu, and the Dashboard now shows Book a room and Join a room, as in the `registered` and `dashboard` masters.
- Join a room (S05T08): the pages follow the masters, with the differences listed in [spec 05](05-participation-attendance.md#discovery-joining-and-invitation-pages-s05t08). Three shared fixes came with it: the desktop header's five links are 160px wide and 8 apart (they narrow between 1024 and about 1180px, which Figma does not draw), the tabs row starts 8 in on mobile and tablet (`layout/tabs-inset`), and Book a room and Join a room have 32px side margins on desktop.
- Attendance and ending (S05T09): the pages follow the Attend masters, with the decisions listed in [spec 05](05-participation-attendance.md#attendance-and-ending-pages-s05t09). Edit booking is Primary when the attendance card has no action and Secondary beside Check in, Check out or Rejoin. A member's back button only appears while the card has no action.
- The guest header's brand links to Book a room, because the Dashboard needs sign-in. Figma does not show where it leads.
- S03T08 visual check: the `Account / menu` masters now show the header's close icon while the menu is open, as the app does. `Header / mobile / guest` and `member` now wrap their content in a "Header content" frame capped at `size/tablet-content-max` and centred, and the menu frame right-aligns its icon, so the brand and icon line up with the page content at 390 and 768px. `Navigation / Back row` got the same capped "Back row content" frame. The app's header and back row follow the same rule. The app follows the masters for the 404 page, the Dashboard banner width and hidden empty Next booking section, and the 520px dialog width on tablet. Results are in [spec 03's S03T08 checks](03-accounts-profiles.md#s03t08-checks).
- Sign in and Create your account with a booking selection (`booking-signin`, `booking-register`) keep the selection in the return address. The "Sign in to continue with A-204, … Nothing is reserved yet." banner was built with the booking steps in S04T07.
- `Account / profile-error` ("Your changes were not saved. Try again.") has no matching service result, so the page never shows it. An unexpected failure shows Something went wrong instead.

Remaining design gaps: picking another day in the date picker is not prototyped, and popovers and menus have no shadow because the file has no effect styles.

Under [D11](../../docs/reviews/README.md#p02-d11), unexpected failures show the Something went wrong page instead of inline states. It reads “We couldn't confirm whether your change was saved. Check before you try again.” after a failed form post and “We couldn't finish your request. Try again in a moment.” otherwise.
### Section 05 adoption

Adopted as section 05 · Bookings, attendance, chat and deletion. It covers booking creation ([S01T06](#s01t06)), editing and cancelling a booking ([S01T08](#s01t08), D08), chat checks and sending ([S01T09](#s01t09), D14), attendance and ending ([S01T10](#s01t10), D07) and account deletion ([S01T11](#s01t11)).

| Width  | Prototype section (device page)      | Screen masters (Full app · Screen masters) | Main entry   |
| ------ | ------------------------------------ | ------------------------------------------ | ------------ |
| 390px  | `1810:25112` on Mobile `106:2001`    | `1811:92766`                               | `1730:23099` |
| 768px  | `1811:23493` on Tablet `1412:40005`  | `1811:92767`                               | `1730:24672` |
| 1440px | `1811:55481` on Desktop `1412:40006` | `1811:92768`                               | `1730:26222` |

Each width has 36 screen masters and 43 prototype frames, plus the edit-date master and frame on mobile and tablet, in four groups: Book and manage, Attend, Chat checks and Account deletion. Starting points: Book a room, Book · Something went wrong, Manage · Refused change, Manage · Locked room and time, Attend · Check in, Attend · Room still in use, Attend · Checked in, Attend · Released automatically, Chat · Message checks, Chat · Message too long, Account · Delete account, Account · Deletion blocked · Organiser, Account · Deletion blocked · Checked in and Account · Deleted user in chat. The example is Miya Cruz organising Database revision in A-204, Thu 1 Oct 2026, 14:00–16:00. Chat checks keep the adopted Nursing reading club example.

Agreed design decisions:

- **Booking creation:** a Step N of 3 counter (Caption caps, muted) sits above the title on Book a room, the room page, Add booking details and Check your booking. Add booking details adds Who can join, optional programme and course, and Invite students. The student field has a search icon, the placeholder “Find student by email” and no visible label. Typing opens a menu of matching students (name, then email, with the match in bold), placed 8px below the field. Invited students are listed with a line above the first row and under each row. The invite error reads “No student uses this email.” On desktop the form actions sit outside the white card, and Confirm booking is left-aligned on Check your booking.
- **Editing and cancelling:** Edit booking and Cancel booking live on the Overview tab of the booking details. The edit form drops Invite students, because the Members tab manages invitations. Save changes then Discard changes, left-aligned outside the card on desktop. Saving shows “Changes saved”. On mobile and tablet, Edit in the Date & time card opens the date, start and end fields in place, and Cancel closes them (`Manage / edit-date`). Desktop shows these fields open on the form. The date and time can change only before the start and while nobody has checked in. A refused change shows “We couldn't change the room or time. Check that the room is free and fits everyone, then try again.” After the start the room and time are locked, with “The booking has started, so the room and time can't change. To finish early, use End booking.” The cancel dialog reads “Cancel booking?” and explains that the booking and its chat are removed for everyone.
- **Attendance:** Booking / Attendance status replaces the upcoming-attendance card. Its action is the only Primary button on the page: Check in and Rejoin are Primary, Check out is Secondary. Once the booking starts, the organiser sees Edit booking and End booking and Cancel booking is hidden. States: check-in open, room still in use, waiting for a second member, checked in, check-out with handover, check-out that ends the booking, End booking, ended, released automatically, checked out, rejoined and checked in as a member. Member counts use digits: “2 members must check in by 14:15 to keep the room.” “Checked out automatically” appears only on the student's own released card, because no screen lists other members' departures.
- **Chat checks:** Chat / Message composer replaces Chat / Composer. Its Error state shows “Write a message before sending.” or “Use 500 characters or fewer.” under the row and keeps the typed text. The message box grows to about 5 lines (`size/composer-max-height`) and then scrolls. An emptied edit shows the same blank-message error. Send opens a sent state with the new message at the bottom, and selecting your edited message opens its menu.
- **Account deletion:** My profile ends with a divider, the note “Deleting your account signs you out on every device and can't be undone.” and a Secondary Delete account button. The dialog “Delete your account?” explains the sign-out, the left bookings and removed invitations, and that history stays as Deleted user. When deletion is blocked, an error banner gives one reason, with My bookings as a link inside the sentence. A checked-in student is told to check out first. This reason comes first, because checking out can end the booking or hand it over. A student who organises an unfinished booking is told to cancel or end it first. After deletion the sign-in page shows “Your account was deleted.” Messages from a deleted account show “Deleted user”.

Every screen uses Booking / Attendance status for the attendance card and Chat / Message composer for the composer. The components they replaced are deleted.

Design-to-code differences for section 05:

- Step counter: `<p>` with “Step 1 of 3” above the page title, styled as Caption caps.
- Student field: visually hidden “Student email” label, search icon and placeholder. The suggestion menu uses a student search by the start of the email, which returns names and emails ([S05T12](05-participation-attendance.md#s05t12), [S05T13](05-participation-attendance.md#s05t13)). Use a combobox with a listbox and `aria-activedescendant`.
- Attendance card and actions follow the copy above. Hide Cancel booking once the booking starts. Done in S05T09.
- Composer: `maxlength="500"`, the D14 messages under the row, and `max-height` with `overflow-y: auto` on the textarea. Done in S06T03.
- Profile: Delete account section and confirmation. The blocked banner puts an `<a>` to My bookings inside the alert text.

### Sitemap, prototype flows and Full app journey

[S01T12](#s01t12) brings the documentation and walkthroughs up to date with every adopted journey.

- **Sitemap** (`23:185`, approved): rebuilt in DM Sans from Sitemap / Page and Sitemap / Link. Four bands: Before sign-in, Member navigation (one column per menu item), Booking page (Overview, Members and Chat tabs, organiser actions and confirmation dialogs) and Other pages. Grey boxes are open to guests and white boxes need sign-in. Each box names its device sections and where its main actions lead. Labels and button names come from the adopted screens.
- **Prototype flows** (`23:187`): replaces the Student booking journey board. One box per starting point on the device pages, grouped by section, with Full app first. Desktop has Join · Filtered results instead of Join · Chosen filters, and no date-picker flow, because the calendar sits on the page.
- **Removed:** the old Student booking journey and Journey connections boards, together with the rest of the Explorations archive.
- **ERD:** moved from Explorations to this page, to the right of the sitemap. S01T13 continues there.
- **Full app journey:** section 06 on each device page, with the starting point Full app.

| Width  | Section 06 (device page)             | Frames |
| ------ | ------------------------------------ | ------ |
| 390px  | `1834:31561` on Mobile `106:2001`    | 42     |
| 768px  | `1837:31561` on Tablet `1412:40005`  | 42     |
| 1440px | `1838:37651` on Desktop `1412:40006` | 40     |

The frames are copies of adopted frames from sections 02–05, so they stay linked to the same masters. Desktop has no menu frame, because its header holds the navigation. Groups: Guest booking, Dashboard and editing, Attend and chat, Invitation and Join a room, Account, and Booking members and rejoining. The route covers guest browsing, sign-in with the selection kept, the three booking steps with an invited student, Room reserved, editing (with the date and time opened on mobile and tablet), check-in, the Members tab, chat, check-out, rejoin and checking in again as a member. It continues with accepting an invitation, joining a public activity, the My bookings tabs, editing the profile, changing the password and blocked account deletion. The header links (desktop) and the menu (mobile and tablet) work from every signed-in frame, and every link stays inside section 06. Edit booking opens the edit form from every Database revision page except the check-out dialog.

To keep one student, Miya Cruz, the copies change text only:

- The Dashboard invitation and the accepted booking show Nursing study group (Sara Adams, B-105, 09:30–12:00).
- Nursing reading club moves to 16:30–18:00, so joining it doesn't clash with Database revision (14:00–16:00).
- Miya replaces Alex Chen as "You" in the Join a room Members tab and chat.
- Database revision has its own Members tab, copied from the organiser Members state: Miya organises, Jonas Larsen and Sara Adams have joined, and two invitations are pending (5 of 6 seats). Its chat, copied from the section 05 chat checks, shows Database revision messages with Miya as "You".
- The My bookings card shows Database revision.

Prototype shortcuts:

- View booking in My bookings opens the check-in state, as if it were later in the day.
- The waiting state moves to checked in after 3 seconds, standing in for another member checking in.

The accepted Nursing study group page uses its own master, `Join a room / invite-accepted-study`, so its directions show the Building B plan with B-105.

Not linked, because they belong to other flows in sections 01–05: Decline, cancelling or ending a booking, deleting the account, the message menu, sending a blank message, checking out as the last member, checking out after rejoining, creating an account from sign-in, clearing the graduation year, and the Members and Chat tabs of the accepted Nursing study group.

### MVC handoff and visual pass

[S01T14](#s01t14) produced the [MVC handoff](mvc-handoff.md). It maps each screen to its masters, route, access rules and service results, and lists the missing tokens and icons, the time rules, the accessibility markup and the remaining code changes for each MVC task.

The visual pass covered every screen master at 390, 768 and 1440px and every device frame that overrides its master. Most findings were fixed on the masters, so the device pages inherit them:

- Section 03's guest journey now runs through the section 05 booking pages, with a new `Book / date-edit` master for mobile and tablet.
- The older profile masters end with the Delete account section.
- Copy: the released card, the check-out-and-end dialog and Access denied.
- The account Dashboard uses Group project, and invitation cards show the date instead of "Today".
- Account deleted uses the information banner on Sign in.
- Empty states and Something went wrong are white cards on desktop.
- Join a room's Filters button has its icon, and the untouched year field shows "Select year".
- The edit forms show "Your current booking stays reserved until changes are saved."
- Desktop booking pages opened from the Dashboard highlight Dashboard in the header.
- The ERD no longer marks `EarlyEndedUtc` and `AttendanceRulesApply` as planned.

The owner approved the three proposals. They moved to Full app · Screen masters, with device frames in sections 01, 02 and 04: the D01 duplicate-email state (`Account / register-email-registered`, with a Sign in link under Email), a name-too-long message (`Account / edit-name-long`), and inviting from the organiser's Members tab. The Invite students block is now part of `Join a room / organiser-members`, with `organiser-members-invite-error` and `-invite-sent` states. Explorations keeps a compact adoption note (`1927:4732`). The full list, with outcomes, is in the handoff's [design items](mvc-handoff.md#design-items-from-the-visual-pass).

The 14 `Booking continuation` form, review, details, list and date-edit masters, unused after the section 03 change, were deleted with the owner's approval. Four desktop-only `Manage` masters (chat, chat-typed, chat-sent and organiser-members) let the section 06 Database revision Chat and Members frames highlight My bookings in the header.

A library audit after the handoff tidied the file:

- The 31 reusable parts on Full app · Screen masters moved to Shared as 18 library specimens under Atoms, Molecules and Organisms. These were the headers, the Join a room parts, the Book and Chat parts, Divider and the Dashboard invitation preview. Instances stay linked, and the masters page now holds screens only.
- Deleted with the owner's approval: 11 unused Shared components that newer parts replaced, the personal-work annotation variable and 37 unused text styles.
- Every adopted master and every moved component has a description of what it shows. The old Proposed, Draft and Unapproved labels are gone.
- The `Join a room / organiser-members` masters now end in mobile, tablet and desktop, like the other masters.

### Sign-in field checks

Added with the owner's approval during [S03T08](03-accounts-profiles.md#s03t08). Spec 03 allows specific field-format errors on sign-in, but the adopted sign-in states had only the generic banner. Both new masters are copies of `signin-error` that change only component properties:

- `Account / signin-invalid`: Email in its Error state with `not-an-email` and “Enter a valid email address.”, under the banner “Check the highlighted field and try again.”
- `Account / signin-required`: Email and Password empty in their Error state, with “Enter your email address.” and “Enter your password.”, under “Complete the required fields below.”

A wrong email and password pair still gets only the generic `signin-error` banner. Each device page has two new frames in section 01, Sign in · Invalid email and Sign in · Missing fields, with the same Sign in and Create an account links as Sign in · Invalid credentials. The device pages now have 204, 204 and 194 frames with 644, 623 and 818 links, no broken links and no overlaps in section 01. Explorations keeps a compact adoption note (`1980:5369`).

### Organiser already in another booking

Added with the owner's approval for [D20](../../docs/reviews/booking-overlap-review.md#d20) during [S04T07](04-booking-management.md#s04t07). `Book / organiser-busy` is Add booking details after Review booking or Confirm booking finds that the organiser is already in another booking at that time:

- Mobile (`1994:5360`) and tablet (`1994:5437`) are copies of `Book / date-edit`, so the Date & time card is open, with Cancel. Desktop (`1994:5514`) is a copy of `Book / create-form`.
- A `Feedback / Banner` in its Error type tops the form, as on `Manage / edit-refused`: “You're already in another booking at this time. Choose another time.” Every entry stays filled in.

Each device page has a new `organiser-busy` frame in section 05, with no incoming link, like the other error states. Review booking leads to `review`, Add to `invite-error` and the email field to `invite-search`. On mobile and tablet, Cancel leads back to `create-form`. Explorations keeps a compact adoption note (`1994:5350`).

## Work

- [X] <a id="s01t01"></a> 🟢 **S01T01** — Inventory the reusable components and design tokens
- [X] <a id="s01t02"></a> 🟢 **S01T02** — Design registration and sign-in at mobile, tablet and desktop widths (depends on [S01T01](#s01t01), [S03T02](03-accounts-profiles.md#s03t02))
- [X] <a id="s01t03"></a> 🟢 **S01T03** — Design profile viewing, editing and password changes at mobile, tablet and desktop widths (depends on [S01T01](#s01t01), [S03T02](03-accounts-profiles.md#s03t02))
- [X] <a id="s01t04"></a> 🟢 **S01T04** — Design guest booking using the basic-app room layouts and sign-in entry points (depends on [S01T01](#s01t01), [S03T02](03-accounts-profiles.md#s03t02))
- [X] <a id="s01t05"></a> 🟢 **S01T05** — Organise the Figma workspace (depends on [S01T01](#s01t01))
- [X] <a id="s01t06"></a> 🟢 **S01T06** — Design booking creation and confirmation (depends on [S01T01](#s01t01) · decisions [D15](../../docs/reviews/README.md#p02-d15))
- [X] <a id="s01t07"></a> 🟢 **S01T07** — Design activity discovery and joining (depends on [S01T01](#s01t01) · decision [D16](../../docs/reviews/README.md#p02-d16))
- [X] <a id="s01t08"></a> 🟢 **S01T08** — Design My bookings and invitation responses (depends on [S01T01](#s01t01) · decision [D08](../../docs/reviews/README.md#p02-d08))
- [X] <a id="s01t09"></a> 🟢 **S01T09** — Design chat and message management (depends on [S01T01](#s01t01) · decisions [D14](../../docs/reviews/README.md#p02-d14))
- [X] <a id="s01t10"></a> 🟢 **S01T10** — Design attendance and session ending (depends on [S01T01](#s01t01) · decision [D07](../../docs/reviews/README.md#p02-d07))
- [X] <a id="s01t11"></a> 🟢 **S01T11** — Design account/profile deletion (depends on [S01T03](#s01t03))
- [X] <a id="s01t12"></a> 🟢 **S01T12** — Maintain the sitemap, user flows and device walkthroughs (updated with each journey)
- [X] <a id="s01t13"></a> 🟢 **S01T13** — Design the full-app ERD (model inputs [S02T05](02-data-foundation.md#s02t05), [S03T01](03-accounts-profiles.md#s03t01), [S05T01](05-participation-attendance.md#s05t01), [S05T02](05-participation-attendance.md#s05t02) · decisions [D15](../../docs/reviews/README.md#p02-d15), [D18](../../docs/reviews/README.md#p02-d18))
- [X] <a id="s01t14"></a> 🟢 **S01T14** — Verify the designs and prepare the MVC handoff (final handoff needs [S01T02](#s01t02), [S01T03](#s01t03), [S01T04](#s01t04), [S01T05](#s01t05), [S01T06](#s01t06), [S01T07](#s01t07), [S01T08](#s01t08), [S01T09](#s01t09), [S01T10](#s01t10), [S01T11](#s01t11), [S01T12](#s01t12), [S01T13](#s01t13))

## Checks

- [X] Verify each remaining journey's states, source/consumer links, clipping/overlap and prototype destinations at 390/768/1440px. Compare changed asset proportions and internal shapes against their masters in sources and prototypes. Record structural checks separately from visual inspection
- [X] Record contrast, labels, focus and announcements. Keyboard/screen-reader/200% zoom execution belongs to the running implementation
- [X] Verify D01's exact copy, name validation, cancellation and D06 re-entry/handover designs before final handoff. Result: the D01 state uses `AccountFields.EmailRegistered` word for word, the name limit shows "Use 200 characters or fewer.", and cancellation and the D06 check-out, handover, rejoin and member check-in screens match specs 04 and 05
- [X] Handoff includes screens, routes/forms, permissions, errors, tokens/assets and UTC/campus-time mapping. Update the ERD from the current feature contracts
- [X] Owner click-through and adoption for S01T07. Independent implementation review remains separate
- [X] Owner review and adoption for S01T06 and S01T08–S01T11 (section 05). Independent implementation review remains separate
- [X] Owner approval of the rebuilt sitemap (S01T12)
- [X] Owner click-through of the Full app journey and review of the prototype flow list at 390/768/1440px (S01T12)
- [X] Owner review of the full-app ERD (S01T13)

### Verification summary

- Every adopted journey has linked screen masters at 390, 768 and 1440px and its own prototype section on the device pages. Prototype links were checked structurally: none are broken and none point to another page. These checks inspect the links. They are not a click-through.
- Screen masters, prototypes and documentation boards were checked for overflow, overlap and clipping and inspected at all three widths. Layout frames do not clip, so focus rings stay visible. Colours, spacing and radii are bound to variables, and text uses DM Sans styles.
- Measured contrast: ink on white 14.07:1, muted on white 7.16:1, muted on panel 6.39:1, control outline on white 3.67:1 and on panel 3.27:1, error 5.83:1, information 5.62:1, focus ring on white 6.21:1 and on panel 5.54:1, and chat text on bubbles 11.27:1 and 12.55:1. Each meets WCAG 2.2 AA for its use.
- Labels, focus order and announcements are specified in the design-to-code notes. Keyboard, screen-reader and 200% zoom checks need the running MVC app.
- The ERD matches the entity classes, `RoomBookingDbContext` and the model snapshot on `main`: entities, keys, types, nullability, delete rules and indexes. Rechecked for S01T14 after the S05T07 ending fields merged. Their Planned tags and the Planned legend are removed, and the notes describe when `EarlyEndedUtc` is set.
- Full-app audit, structural (scripted): Shared, Full app · Screen masters, Documentation and the three device pages.
  - Colours, spacing, radii and text are bound to variables and DM Sans styles in screen masters, prototypes and documentation boards. Desktop attendance and booking cards override their fill to white on the grey page, as agreed for desktop, using colour variables.
  - Consistency per width, measured on every screen master: titles start at 24px (mobile), 84px (tablet) and at the page column on desktop (380px forms and details, 200px wide pages, 32px full-width pages). The back link sits 24px above the title, except where a step counter (48px) or success message (104px) sits between them. The title-to-subtitle gap is 8px on every page.
  - Device pages: 198, 198 and 188 frames, with 625, 605 and 820 links and 32, 32 and 31 starting points. Rechecked after the checked-in deletion blocker and the attendance and composer swaps. None has standalone elements or overrides beyond text and links. None overlaps another frame or sits outside its section. No link is broken and every starting point resolves. Links between sections stay within sections 01–03, for sign-in, account and booking. Screens taller than the viewport scroll vertically. The section 06 chat and accepted-invitation frames are shorter than their masters because they hug the journey's own messages.
  - Icons: none of the 3,748 icon instances on the masters page or the 469 on Shared is stretched against its master.
  - Clipping: turned off on 2,243 layout frames on the masters page and 749 on Shared. Clipping stays on for deliberate crops: the timeline, the floor plan, the hatching, the ticket perforation, small controls with rotated chevrons and the message field, which scrolls. No content sits outside the message field.
  - Unbound zero paddings and one map radius are now bound.
- Full-app audit fixes, applied to the masters so the device pages inherit them:
  - Tablet account and profile pages use the same 648px content frame as other tablet pages, so titles start at 84px and full-width buttons are 600px.
  - Desktop booking pages have 24px between the back link and the title, as on every desktop page.
  - Desktop full-width pages (Book a room, Join a room search) both use 32px side margins.
  - Book a room columns, booking tabs and the Booking header sit on whole pixels.
  - Shared board labels use DM Sans styles, and the ERD entity card radius uses `radius/card`.
  - Seven desktop header components are merged into `Header / Desktop` `1901:42489` (Access, Current). Instances and desktop links are unchanged.
  - The 648px content-frame width uses the new token `size/content-frame-max`.
- Full-app audit, visual: spot checks of the changed masters (tablet profile and edit form, desktop joined, preview and Book a room, the header set and the Shared boards).
- S01T14 visual pass: every screen master (422) was inspected in screenshots at 390, 768 and 1440px, along with the sitemap, flow list and ERD boards. All 584 device frames hold one linked screen instance. The 42 frames that override text or component properties were inspected in their 844px or 900px viewport, and a script found no text running past its container in the part that scrolls. The other frames render exactly like their masters. Findings and outcomes are in the handoff's [design items](mvc-handoff.md#design-items-from-the-visual-pass). Every changed master was inspected again at each width after the fix.
- S01T14 structural recheck after the fixes and the adopted proposals: 202, 202 and 192 frames, with 640, 619 and 813 links and 32, 32 and 31 starting points. The device sections were restacked 320px apart after they grew. No link is broken, no link leaves its allowed sections, and no frame overrides more than text, component properties and links. The section 06 desktop Database revision Members frame now carries link overrides only. The desktop count dropped from 820 because the replaced continuation frames had extra internal links. The new section 03 flow is complete.
- Library documentation: every component added or changed in S01T14 has a Figma description that says what it shows, where it is used and which data is only an example. This covers the new masters, `Join a room / Directions · Building B`, the three `organiser-members` masters with the Invite students block, and `Panel / Message`.
- Sample data: examples follow the seed for rooms, owners and titles. The Dashboard invitation now uses the seed title Group project. One agreed exception: Nursing study group is Private in the seed but appears in Join a room results as example data.
- Added contrast measurements: ink on the error, information and warning backgrounds 12.61, 12.74 and 12.67:1, white on ink 14.07:1, field error text on white 6.51:1, and status icons on their backgrounds 5.83, 5.62 and 5.58:1. The handoff records labels, focus and announcements for each pattern.
- Explorations holds only proposals and adoption notes. Archived, rejected and superseded items were removed after checking that nothing used them, and names on the official pages carry no draft or exploration labels.
