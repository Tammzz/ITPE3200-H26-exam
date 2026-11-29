# Spec 10: Landing page for visitors

Owner: @Tammzz — [S10T01](#s10t01)–[S10T06](#s10t06)

Status: Implemented

Branches: `docs/phase-03-planning` (@Tammzz) records the Figma work ([S10T01](#s10t01), [S10T04](#s10t04)). The client ([S10T02](#s10t02)) and Subapp 1 ([S10T03](#s10t03)) were both built on `feature/client`, so they share one pull request. The narrow column in both apps ([S10T05](#s10t05), [S10T06](#s10t06)) was built on `docs/phase-03-planning` with the Figma record

Integration: The Figma design ([S10T01](#s10t01)) and this spec merged to `main` at `198af38` without a pull request, and the client ([S10T02](#s10t02)) and Subapp 1 ([S10T03](#s10t03)) through PR #57. The narrow column in Figma ([S10T04](#s10t04)), the client ([S10T05](#s10t05)) and Subapp 1 ([S10T06](#s10t06)) merged through PR #59 at `5daa6ae`

Outstanding: Create an account darkens under the pointer in both apps, by owner decision, a step darker in the same hue, as Lime Hover is to Lime: Pine Hover (`#0c3127`) in the client, with Select room, and Ink Hover (`#1e2227`) in Subapp 1. Figma's Button set has it as `Style=Select` ([spec 09](09-colour-palette.md#components-and-masters)). See [Notes for the code](#notes-for-the-code)

## Scope

Today both apps send a signed-out visitor at `/` to Sign in, because `/` is the Dashboard. This spec adds a landing page at `/` that every signed-out visitor sees. Signed-in students still get the Dashboard at the same address. The guest header gets Book a room, Join a room, Sign in and Register, so visitors can reach every open page from any page.

Alderwick is a tool, so the page reuses the Dashboard's layout and wording instead of a marketing page. Both apps get it. The client uses the palette ([spec 09](09-colour-palette.md)), and Subapp 1 uses its grayscale colours. The team approved the design.

## Requirements and contracts

### The page

The landing page is the Dashboard without the personal sections:

- Heading "Alderwick Study Spaces" and the lead "Book a room or join a study session.", the lead the Sign in page uses.
- The Dashboard's two tiles: Book a room (Primary) and Join a room (Secondary). Join a room keeps today's behaviour for guests: "Sign in to join a room" at the same address.
- Where Next booking and Invitations would be, the sign-in prompt: the heading "Sign in to see your bookings", the text "Your next booking and invitations appear here.", a Sign in button (Secondary) and a Create an account button.
- Create an account has the Select room fill (`color/action-select`) with a white label, and the Secondary button's size and label weight.
- The prompt follows the profile page container. On desktop it is a white card with `space/24` padding, `space/16` between items, `radius/card` and no edge, and it is as wide as the Sign in and Register cards (`size/desktop-column-narrow`, 680px), so its buttons are the same size as theirs (632×44). On mobile and tablet it has no card and sits on the page with the screen padding, as the profile does.

### The guest header

| Width             | Visitors see                                                                                                                                                                                              |
| ----------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Desktop           | Book a room, Join a room, Sign in (Lock icon) and Register (Student icon), at the right where members have their five links. Each link hugs its icon and label, 32px apart (16px between 1024 and 1279px) |
| Mobile and tablet | The menu button, as for members. The menu has the heading "Navigation", Secondary buttons for Book a room, Join a room, Sign in and Register, then Close menu. It has no Sign out                         |

On desktop the current link follows the page's section, as for members:

| Current     | Pages                                                                                     |
| ----------- | ----------------------------------------------------------------------------------------- |
| Book a room | Book a room and the room page                                                             |
| Join a room | Sign in to join a room                                                                    |
| Sign in     | Sign in and its states, including sign-in during a booking                                |
| Register    | Create account and its states, including registration during a booking                    |
| None        | The landing page, Account unavailable, Account deleted, Password saved and Page not found |

The header link says "Register", and the page it opens keeps its heading "Create your account". The prompt button and the link on Sign in keep "Create an account".

### Figma

[S10T01](#s10t01) explored three directions on Explorations. The team approved the first, and it was then adopted:

- **Shared · Design system.** `Header / Desktop` has the guest navigation on `Access=Guest, Current=None` and four new variants: `Access=Guest` with Current Book a room, Join a room, Sign in and Register. `Header / mobile / guest` has the menu button, with Show hamburger and Show close as on the member header. The new `Dashboard / Sign in prompt` has `Width=Compact` and `Width=Desktop` variants, in Organisms.
- **Full app · Screen masters.** `Account / landing` at 390, 768 and 1440px (Masters / landing) and `Account / guest-menu` at 390 and 768px (Masters / guest-menu). All 27 desktop guest screens show their current link. The eight guest-booking mobile and tablet masters (rooms, room and the date picker states) use `Header / mobile / guest` in place of the older `Website header`, so their header content now lines up with the page on tablet, as on the other screens.
- **Mobile, Tablet and Desktop pages.** Section 03 has Landing · Signed out, and Guest navigation on mobile and tablet, with a Landing page flow. The tiles, the prompt buttons, the guest menu and every guest header link to Book a room, Sign in to join a room, Sign in and Create account. Each guest menu button links to the guest menu, and Close menu goes back.
- **Full app · Documentation.** The sitemap's Before sign-in band starts with the landing page, and the 03 flows start with Landing page.
- **Explorations.** The drafts were deleted. An "Adopted · S10 · Landing page for visitors" note remains.

### Desktop layout in the narrow column

On desktop the landing page used the Dashboard's wide column (`size/desktop-column-wide`, 1040px), but its content was only 680px wide, so it leaned to the left with empty space beside it. Sign in, Create account, Sign in to join a room and Check your booking use the narrow column (`size/desktop-column-narrow`, 680px), centred on the page. [S10T04](#s10t04) explored the landing page in the narrow column on Explorations. The team approved it, and it was adopted on `Account / landing / desktop` (Masters / landing):

- On desktop, `Landing / Content` uses `size/desktop-column-narrow`, so the page starts 380px from the left edge, like Sign in.
- The heading block, the tiles and the prompt fill the column. Each tile is 332px wide instead of 200px, as the tiles already fill the width on mobile and tablet. The prompt keeps its card, padding and 680px width.
- Mobile and tablet do not change, because they already use the centred content frame (`size/content-frame-max`).
- The signed-in Dashboard keeps the wide column, because Next booking and Invitations sit side by side there.
- The Desktop page's landing screen is an instance of the master, so it follows the change and keeps its prototype links. On Explorations the draft was deleted, and an "Adopted · S10T04 · Landing page in the narrow column" note sits beside the S10 note.

What [S10T05](#s10t05) and [S10T06](#s10t06) built, the same in both apps:

- The landing page asks for the narrow column on desktop, as the Join a room status pages do: `usePageWidth('narrow')` in `home/LandingPage.tsx`, and `ViewData["PageWidth"] = "narrow"` in `Views/Home/Landing.cshtml`. The Dashboard at the same address keeps the wide column. In the client the width goes back when the landing page goes, so signing in from it shows the wide Dashboard.
- A new `.dashboard-actions-fill` keeps the two tiles sharing the row on desktop. The Dashboard's tiles keep the 200px width (`--spacing-dashboard-action-width`).
- `.landing-prompt` lost its desktop width, because the column now sets it. Subapp 1's `wwwroot/css/site.css` was rebuilt with the Tailwind CLI.

### Notes for the code

For [S10T02](#s10t02) and [S10T03](#s10t03):

- `/` shows the landing page to a signed-out visitor and the Dashboard to a signed-in student, with no redirect. Sign in from the landing page has no return address, so it ends on the Dashboard as today.
- The prompt heading is an `h2` under the page's `h1`. Sign in and Create an account are links styled as buttons, to Sign in and Create account.
- The brand links to `/` for everyone: the Dashboard when signed in, the landing page for a guest. Before, it sent guests to Book a room, because `/` sent them to Sign in.
- The guest header uses the member header's markup: the desktop `nav` with `aria-current` on the current link, and the same menu panel with its focus handling, Escape and closing at the desktop width.
- **Client.** Move the index route out of `ProtectedRoute` and choose the page by `isSignedIn`. Create an account is `btn btn-select`, without `btn-primary`, so the label keeps the regular weight. `.btn-select` darkens to `--color-action-select-hover` under the pointer, by owner decision, a step darker in the same hue, as Lime Hover is to Lime: Pine Hover (`#0c3127`) in the client, with Select room, and Ink Hover (`#1e2227`) in Subapp 1. Figma's Button set has it as `Style=Select`.
- **Subapp 1, grayscale.** `HomeController.Index` stops requiring sign-in and returns the landing view to guests. Subapp 1 has no separate Select room colour: its Select room is `.btn-primary` (Ink, bold white label). Add `--color-action-select` pointing to Ink and a `.btn-select` rule as in the client, so Create an account is Ink with a regular white label. `_Header.cshtml` gets the guest links and menu, and the active-section helper gets Sign in and Register.
- Both apps: update the README's access line once the page is built.

What [S10T02](#s10t02) built in the client:

- `home/LandingPage.tsx` holds the page and `HomeRoute`, which shows the Dashboard or the landing page at `/`. The index route moved out of `ProtectedRoute`. A student whose session ends on the Dashboard now stays at `/` and sees the landing page, as a signed-out visitor would.
- The page reuses the Dashboard's `.dashboard`, `.page-heading` and `.dashboard-actions`. The prompt is a `section` on the profile's `.account-content`, with `.account-note` for its text, so it has the profile card's spacing. `.landing-prompt` adds the desktop width (`--container-desktop-column-narrow`, as the Sign in and Register cards) and the Heading 3 size for its `h2`.
- The browser tab shows "Alderwick Study Spaces" once, as the heading is the site name.
- `Header.tsx` renders the nav and the menu panel for everyone, from `memberItems` or `guestItems`. Sign out shows for members only.
- After S10T03, both apps' desktop links hug their icon and label and sit 16px apart from 1024px and 32px from 1280px, so they look evenly spaced (owner request). This covers the member header too.

What [S10T03](#s10t03) built in Subapp 1:

- `HomeController.Index` no longer requires sign-in. A guest gets the new `Views/Home/Landing.cshtml` at `/`, with no redirect.
- The landing view has the client's markup and classes. `_Header.cshtml` shows the nav, the menu button and the menu panel to everyone, with the guest items for visitors. Sign out shows for members only.
- Sign in and Register set `ActiveNav` to `SignIn` and `Register`, and "Sign in to join a room" to `Activities`, so the guest header marks them.
- `_Layout.cshtml` shows only the site name in the browser tab when a page sets no title, as on the landing page.
- `Styles/site.css` adds `--color-action-select` (Ink), `.btn-select` and `.landing-prompt`, as in the client. In grayscale, Create an account is Ink like the Book a room tile, and only the label weight differs. `wwwroot/css/site.css` was rebuilt with the Tailwind CLI.

## Work

- [X] <a id="s10t01"></a> 🟢 **S10T01** — Design the landing page and the guest header on Explorations at 390, 768 and 1440px, then adopt them on the shared components, screen masters and device pages
- [X] <a id="s10t02"></a> 🟢 **S10T02** — Build the landing page, the guest header and the guest menu in the Subapp 2 client (depends on [S10T01](#s10t01))
- [X] <a id="s10t03"></a> 🟢 **S10T03** — Build the landing page, the guest header and the guest menu in Subapp 1, in its grayscale colours (depends on [S10T01](#s10t01))
- [X] <a id="s10t04"></a> 🟢 **S10T04** — Explore the desktop landing page in the narrow column on Explorations, then adopt it on the landing master and the Desktop page once the team approves
- [X] <a id="s10t05"></a> 🟢 **S10T05** — Put the desktop landing page in the narrow column in the Subapp 2 client (depends on [S10T04](#s10t04))
- [X] <a id="s10t06"></a> 🟢 **S10T06** — Put the desktop landing page in the narrow column in Subapp 1 (depends on [S10T04](#s10t04))

## Checks

- [X] Every text, control edge and meaningful icon meets WCAG 2.2 AA on its background, measured. Figma result (S10T01), measured on the rendered fills: text 6.39:1 (the lead on Panel) to 16.12:1, header links 7.82:1 on Pine, the Primary tile label 12.59:1 on Lime, the Sign in edge 7.16:1, Create an account's label 12.14:1 on Pine and its Pine edge 12.14:1 on white. Client result (S10T02), measured from the computed colours in headless Edge at 390, 768, 1440 and 320px: text 6.39:1 (the lead on the desktop page) to 16.12:1, header links 7.82:1 on Pine and Create an account 12.14:1. Subapp 1 result (S10T03), measured the same way: text 6.39:1 to 16.12:1, header links 7.16:1 on the white bar and Create an account 14.07:1 (white on Ink, and the Ink edge on white). @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] No raw values: every colour, spacing and radius binds a token. Figma result (S10T01): the audit found no unbound colours and no unbound spacing in the new screens and components. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left. Narrow column (S10T04): the master's `Landing / Content` width binds `size/desktop-column-narrow`, and the heading block, tiles and prompt use Fill, so no width is a raw value. No colour changed
- [X] The landing page, the guest header and the guest menu match their Figma masters at 390, 768 and 1440px. Client result (S10T02): screenshots matched the masters side by side. The prompt measured 342×180 at 390, 600×180 at 768 and 416×232 at 1440, 32px below the tiles on mobile and tablet and 24px on desktop, with 24px padding and a 10px radius on desktop only. The desktop links were 160px each, then changed to hug their labels, see below. Subapp 1 result (S10T03): the same sizes and gaps at every width, in grayscale. Even spacing (owner request, after S10T03): the fixed 160px links left uneven gaps between labels of different lengths, in the guest and the member header. Figma: every `Header / Desktop` variant has hugging links `space/32` apart, and all 342 instances follow. Both apps: the links hug, with gaps of 16px from 1024px and 32px from 1280px (`--breakpoint-wide`), and `--spacing-nav-link-width` was removed. Measured in headless Edge at 1024, 1279, 1280 and 1440px, guest and member, in both apps: every gap is 16px or 32px as expected, nothing overflows, and the member nav keeps 50px beside the brand at 1024px. Alignment (owner request, after S10T03): the desktop header was 24px in from each side while full-width pages are 32px in, so the brand and the nav sat 8px outside the page content. `Header / Desktop` now uses `space/32` for its side padding in every variant, and both apps use `--spacing-32`. Measured in headless Edge on Book a room at 1024 and 1440px, guest and member: the logo and the content both start at 32px and the last link ends where the content does. The member nav keeps 35px beside the brand at 1024px. Prompt and brand (owner request, after S10T03): the desktop prompt was 416px wide, so its buttons (368px) were narrower than the Sign in and Register buttons (632px). Figma and both apps now give it the narrow column width (680px). The brand sent guests to Book a room, and now links to `/` in both apps, and to the landing page from every guest header on the Mobile, Tablet and Desktop prototype pages. Measured in headless Edge in both apps: the prompt buttons are 632×44 on desktop like Sign in and Register, mobile is unchanged, and the brand on Book a room opens the landing page for a guest. Sign in to join a room (owner request): in the client it filled the window on desktop, because it shows at /activities, which is full width for the search, while Subapp 1 shows it in the narrow column. The client's Join a room status pages now ask for the narrow column through a new `usePageWidth` hook in `Layout`, as a Subapp 1 view sets PageWidth. Measured in headless Edge: the heading and Sign in button start at 380px and are 680px wide in both apps at 1440px, and 342px at 390px. The search at /activities stays full width when signed in, and the width goes back when a guest moves on. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left. Narrow column (S10T04, Figma): on the desktop master the content starts at 380px and is 680px wide, as on Sign in, the tiles are 332×86 and the prompt 680px. The Desktop page instance measures the same. Both apps (S10T05, S10T06), measured in headless Edge: at 1440px the heading starts at 380px and is 680px wide, as on Sign in, the tiles are 332×86 and the prompt 680×232 with 632×44 buttons, 24px below the tiles. At 1024px everything starts at 172px, as on Sign in. Mobile and tablet are unchanged (342 and 600px), and nothing scrolls sideways at 320px. The markup changed only by a class, so the tab order is the same (inspection)
- [X] Keyboard: Tab, Shift+Tab, Enter and Space reach and use every link and the menu. The focus ring shows on Pine (`color/focus-ring-on-pine`) and on the page. 200% zoom loses no content. Screen readers announce the current link and the menu state. Client result (S10T02), in headless Edge: Tab goes brand, Book a room, Join a room, Sign in, Register, then the tiles, Sign in and Create an account. The ring is `#7893d9` on Pine (4.03:1) and the standard blue on the page (5.54:1 on Panel, 6.21:1 on white). Enter on the menu button opens the guest menu with focus on the panel and the page content hidden, and Escape closes it and returns focus to the button. At 320px nothing scrolls sideways. `aria-current="page"` marks Book a room on /rooms and the room page, Join a room on /activities, Sign in on /login and Register on /register. Not tested: a real screen reader, and browser zoom itself (320px stands in for 200% on a phone). Subapp 1 result (S10T03): the same tab order, with the standard blue ring on the white bar (6.21:1) and on the page (5.54:1 on Panel). The menu opens with Enter, with focus on the panel, and Escape closes it and returns focus to the button. Nothing scrolls sideways at 320px, and `aria-current="page"` marks the same links. Account unavailable marks none. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] A signed-in student at `/` gets the Dashboard, and a signed-out visitor gets the landing page, in both apps. Client result (S10T02): signed out, `/` showed the landing page. After signing in as student-01 on a throwaway API, `/` showed "Hi, Miya Cruz" with the five member links and no prompt. Subapp 1 result (S10T03): the same, after signing in through the form on a throwaway database. The Dashboard's tab title stays "Dashboard – Alderwick Study Spaces". Narrow column (S10T05, S10T06): signing in as student-01 from the landing page at 1440px, on a throwaway API and database, showed the Dashboard in the wide column in both apps, with a 1040px heading and 200px tiles. @Tammzz then checked the rest by hand, including what is listed above as not yet tested, and found no faults left
- [X] Independent owner review, testing and debugging. Result: @Tammzz reviewed, tested and debugged the landing page in Figma and both apps by hand, the narrow column (S10T04 to S10T06) included
