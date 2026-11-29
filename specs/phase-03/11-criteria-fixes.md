# Spec 11: Course criteria and delivery fixes

Owner: @Tammzz — [S11T01](#s11t01)–[S11T03](#s11t03)

Status: Implemented

Branches: `feature/mvc-pages` (@Tammzz) holds the client-side validation ([S11T01](#s11t01)), the README for the examiner ([S11T02](#s11t02)) and the Figma fixes ([S11T03](#s11t03))

Integration: The client-side validation, the README for the examiner and the Figma fixes merged to `main` through PR #60

Outstanding: None in this spec

## Scope

Gaps found against the course brief and the final submission, fixed before delivery. Each task closes one gap. Add a task here when another gap turns up, instead of starting a new spec.

| Task              | Gap                                                                                                                                                    |
| ----------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------ |
| [S11T01](#s11t01) | Both subapps are graded on client and server validation. Subapp 1 checks its forms on the server only                                                  |
| [S11T02](#s11t02) | The README goes in the submission zip, but it is written for the team: phases, task links and links to `docs/` and `specs/`, which stay out of the zip |
| [S11T03](#s11t03) | Screens that differ from their Figma masters, found in the final checks                                                                                |

## Requirements and contracts

### Client-side validation in Subapp 1 (S11T01)

The Subapp 2 client checks its forms in the browser. Subapp 1 checks them only on the server: every form posts, and the errors come back on the reloaded page. This task adds browser checks to Subapp 1's forms, so a student sees a missing or too-long value before the form is sent. The server checks stay and remain the authority. The Phase 01 basic app asked for server-side validation only, so this was carried over to the full app ([full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md)).

#### How it works

- Use the course's way: jQuery Validation with the unobtrusive adapter, loaded through `_ValidationScriptsPartial` in a `Scripts` section on the pages that have forms. The script files are already in `wwwroot/lib`.
- jQuery moves from the layout into that partial, so pages without a form no longer load it.
- The field template (`Views/Shared/EditorTemplates/Field.cshtml`) already writes the browser-check attributes (`data-val-*`) from a property's validation annotations. Keep using it, so every field gets the same behaviour.
- The forms keep `novalidate`, so the browser's own pop-up bubbles never show. The unobtrusive script shows the messages in the field's own error line instead, in the same place and style as a server error.

#### Decision: the account rules move into annotations

The account input models (`LoginInput`, `RegisterInput`, `ProfileInput`, `PasswordChangeInput`) had no validation annotations. Their controllers and services checked the fields and added the errors themselves. The owner chose to put the fixed-limit rules into annotations on those models, as the booking form already does and as the course demo does.

As built:

- The annotations take their limits and messages from the shared constants in `AccountFields` and `StudentProfileValidator`, so the browser and the server can't drift apart. The name and programme messages became constants in `StudentProfileValidator` for this, in Subapp 1 and in the Subapp 2 API's copy, so the two backends stay the same.
- The server checks stay where they were. The services, and the Subapp 2 API's copy of them, use the same shared checks, so removing them would break Subapp 2.
- Create account, Edit profile and Change password already cleared the model state before their own checks. Sign in now does too. So the annotations' own server errors are dropped, and a post never shows two messages for one field.
- The Members tab's "Enter the student’s email address." became the constant `InvitationDisplay.EmailRequired`, used by the controller and the form.

#### Which rules run in the browser

Only rules with a fixed limit, which the browser can check without the server:

| Form                                 | Field            | Browser check and message                                                                                                                             |
| ------------------------------------ | ---------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------- |
| Sign in                              | Email            | Required: "Enter your email address." Format: "Enter a valid email address."                                                                          |
| Sign in                              | Password         | Required: "Enter your password."                                                                                                                      |
| Create account                       | Name             | Required and the maximum length, with the server's messages                                                                                           |
| Create account                       | Email            | Required and format, as on Sign in                                                                                                                    |
| Create account                       | Password         | Required: "Enter a password." Length: "Use 15–128 characters."                                                                                        |
| Create account and Edit profile      | Study programme  | Required, with the server's message                                                                                                                   |
| Create account and Edit profile      | Graduation year  | A whole number in the allowed range, with the server's message. Optional                                                                              |
| Edit profile                         | Name             | Required and the maximum length, as on Create account                                                                                                 |
| Change password                      | Current password | Required: "Enter your current password."                                                                                                              |
| Change password                      | New password     | Required: "Enter a new password." Length: "Use 15–128 characters."                                                                                    |
| Add booking details and Edit booking | Booking title    | Required: "Enter a booking title." Length: "Use 80 characters or fewer." The field also has `maxlength="80"`, so the browser stops the 81st character |
| Add booking details and Edit booking | Description      | Length: "Use 300 characters or fewer." Optional                                                                                                       |
| Invite students on the Members tab   | Student email    | Required: "Enter the student’s email address." Format: "Enter a valid email address."                                                                 |
| Chat                                 | Message          | Required: the server's blank-message text. The length stays on the server, as `ChatMessageInput` explains                                             |

The messages are word for word the server's. Name, programme and graduation year take theirs from the profile rules in the services. Graduation year is a select of the allowed years, so the browser has nothing to check there. Add under Invite students on Add booking details skips the browser checks (`formnovalidate`), so a missing title never blocks it, and the server checks its email.

Rules that need the database, the clock or a list stay on the server only: a taken email, a common password, a wrong password, the booking time range and its relation to now, a room clash, a busy organiser, an invitee who isn't registered or can't be invited, and the seats.

#### Known problems to solve

From the [full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md):

- **Back controls on Add booking details.** They sit outside the form and submit it (`form="booking-form"`), so newly typed text survives the trip. The validator would stop them on an empty title. They need `formnovalidate` or the validator's `cancel` class, so going back never asks for a title. The same goes for Cancel, Add and Remove under Invite students, and every other button that posts the form without saving it.
- **The error line's id.** The field template gives its error line the id `<field id>-error`, which is the same id jQuery Validation creates for its own error label. Keep one element: let the unobtrusive script fill the template's line (`data-valmsg-for`), and make sure the validator doesn't add a second.

Both are solved in `wwwroot/js/validation.js`, which `_ValidationScriptsPartial` loads after the libraries:

- A click handler sets the validator's `cancelSubmit` for a submit button outside its form (`form="…"`) with `formnovalidate`. The validator only sees buttons inside the form. Buttons inside it with `formnovalidate` (Add, Remove, Change room, Edit time, Clear year) were already skipped.
- The unobtrusive adapter's `errorPlacement` hook removes the id from the validator's inner element, so the page has one `-error` id per field and `aria-describedby` reads the message once.
- The highlight hooks set and remove `aria-invalid`, which the validator only sets when it checks one field at a time.
- A field is checked when it leaves only after the form has been sent once, so nobody sees an error while still filling the form in.

The chat composer and edit box now always render their error line, empty and hidden until it has a message, so the browser has somewhere to write.

#### Accessibility

- A field with an error gets `aria-invalid="true"`, and loses it once the value is fixed. The error line stays tied to the field through `aria-describedby`, as it is now.
- On submit, focus goes to the first field with an error, so a screen reader reads the field and its message.
- Errors appear on submit, then update as the student fixes a field. They don't appear while the student is still typing a field for the first time.
- The same field error style as now, from the Figma Input field error state. No new design.

#### Without JavaScript

Everything still works: the form posts, and the server shows the same messages as before.

### README for the examiner (S11T02)

The submission zip holds `Subapp-1/`, `Subapp-1.Tests/`, `Subapp-2/`, `README.md` and the documentation PDF ([Phase 03 plan, Final submission](../../docs/planning/phase-03.md#final-submission)). The README is the examiner's first page, so it reads as a finished project's guide, not as the team's working notes.

#### What the README keeps

- The product in a paragraph, and the two subapps: Subapp 1 as ASP.NET Core MVC with Razor views, Subapp 2 as a React client with a separate ASP.NET Web API. They run independently.
- Prerequisites, then how to run Subapp 1, its unit tests, the Subapp 2 API (with the signing key it needs) and the Subapp 2 client, each tested from a fresh copy.
- The default accounts.
- How to view the apps at phone, tablet and desktop widths: the browser's device toolbar, or a VS Code forwarded port on a real device. For Subapp 2 this needs Vite to accept the forwarded address (`allowedHosts` in `vite.config.ts`, for the dev server only) and the API's port set to public, because the client sends its token in a header that a private tunnel would refuse.
- The project structure, showing only the folders in the zip.

#### What leaves the README

- Deliveries and status, the phase checklists and the task and spec links.
- Every link to `docs/` and `specs/`, and any mention of the team's workflow, branches, Figma pages or tooling.

The team's material moves to the [documentation guide](../../docs/README.md), which becomes the team's starting page: every shared document is reached through its links, and the README links to none of them.

### Figma fixes (S11T03)

Differences from Figma found while checking the apps before delivery. Figma wins, so the code changes to match, unless Figma itself is inconsistent.

A side-by-side check of 18 main screens at 1440px (the client against the desktop masters) found no other differences in layout, wording or colour: Landing, Sign in, Create account, Dashboard, My profile, Edit profile, Change password, Book a room, Add booking details, Check your booking, Room reserved, the booking page's Overview, Members and Chat tabs, My bookings and Join a room. Not compared: the room page and an open activity preview, and the mobile and tablet widths. Subapp 1 shares the client's markup and differs only in colour.

| Screen        | Difference                                                                                                                                                                                                                                                             | Fix                                                                                                                                                                                                                  |
| ------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Room reserved | The pin beside "Directions" sat at the top of the heading line. The Figma component (Booking / Directions / Mock floor plan) centres it, with a 20px icon and an 8px gap                                                                                               | Removed `.booking-directions h2 { align-items: flex-start }` in both apps, so `.icon-text` centres it                                                                                                                |
| Join a room   | Figma's back link said "Join a room", a link to the page itself, on the filtered, no-results, load-error and member states, and on the guest's "Sign in to join a room". The search state and both apps say "Dashboard", and the guest page "Book a room" in both apps | Figma changed to match the apps, through the back link's label property on the 15 masters. The prototype links on the 15 screens now open the Dashboard, or Guest · Browse rooms from the guest page. No code change |

## Work

- [X] <a id="s11t01"></a> 🟢 **S11T01** — Add client-side validation to Subapp 1's forms, with the server's messages, and solve the two known problems
- [X] <a id="s11t02"></a> 🟢 **S11T02** — Rewrite the README for the examiner, and move the team's material to the documentation guide
- [X] <a id="s11t03"></a> 🟢 **S11T03** — Fix the screens that differ from their Figma masters, in both apps

## Checks

- [X] S11T01: on each form in the table, sending it with an empty or too-long value shows the message in the field's error line without a request to the server, and the text matches the server's. Result: in headless Edge on a throwaway database, an empty Sign in, Create account, Edit profile, Change password, Add booking details, Edit booking, chat message and Members tab invite each showed every expected message, word for word, and sent no POST. A bad email format and a 5-character password showed their messages. The title field has `maxlength="80"` with "Use 80 characters or fewer." ready
- [X] S11T01: a value that only the server can check, such as a taken email or a room clash, still shows the server's message after the post, and no field shows two messages. Result: Create account with student-01's email was sent to the server and came back with "This email is already registered…", in one error line
- [X] S11T01: Back, Cancel, Add and Remove on Add booking details work with an empty title. Result: Back, which sits outside the form, left the page with an empty title and kept the draft. Clear year on Edit profile posted with an empty name. Add, Remove and Change room are inside the form with `formnovalidate`, which the validator honours. @Tammzz then clicked Back, Change room, Edit time, Add and Remove on Add booking details, and Change room on Edit booking, each with an empty title: every one did its job without asking for a title
- [X] S11T01: each error line appears once in the page, and the field has `aria-invalid` while it has an error. Result: every checked field had exactly one element with its `-error` id, `aria-invalid="true"` after a blocked submit, and lost it once the value was fixed
- [X] S11T01: keyboard and screen reader: focus moves to the first field with an error and its message is read. 200% zoom loses no content. Result: focus moved to the first field with an error on every form, in headless Edge. @Tammzz then checked keyboard use and 200% zoom by hand, with no faults. The message is tied to its field through `aria-describedby`
- [X] S11T01: with JavaScript turned off, every form still validates on the server. Result: with scripts disabled, an empty Sign in was sent and came back with "Enter your email address." in one error line
- [X] S11T01: pages without a form no longer load jQuery, and `dotnet build` has 0 warnings. Result: Book a room loads no jQuery script, and Sign in loads jQuery, jQuery Validation and the unobtrusive adapter. `dotnet build` of `RoomBooking.csproj` and of the API: 0 warnings, 0 errors. The 13 unit tests pass
- [X] S11T03: Room reserved's Directions heading matches its Figma master in both apps, with the pin centred on the line. Result: both builds pass with the rule removed, and @Tammzz checked the pin is centred in the browser
- [X] S11T02: the README has no links to `docs/` or `specs/` and no team workflow, and every command in it works from a fresh copy of the zip contents. Result: the README links to no file, and its phases, checklists, task links and team notes moved to the documentation guide. From a fresh copy of only `README.md`, `Subapp-1`, `Subapp-1.Tests` and `Subapp-2`: `dotnet build` in `Subapp-1` and `Subapp-2/api` gave 0 warnings, `dotnet test` passed 13 tests, `npm install` found 0 vulnerabilities and `npm run build` passed. Subapp 1 and the API started with the README's commands and created their databases. Scalar and the OpenAPI document answered, and a default account signed in. They ran on spare ports, because the team's own apps held the README's ports. Not seen: the API's missing-key message, because this machine has a key in user secrets. @Tammzz then followed the README's "On a real phone or tablet" steps for both apps and used them on a phone
- [X] S11T02: every shared document is still reachable through links from the documentation guide, and every link works. Result: a link check from the guide reached all 53 shared documents, and all 1,269 local links and anchors resolved
- [ ] Independent owner review, testing and debugging

## References

- Course demo: [Demo-UnitTesting / MyShop](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-UnitTesting/MyShop), which loads `_ValidationScriptsPartial` on its forms.
- The field template and its comment: `Subapp-1/Views/Shared/EditorTemplates/Field.cshtml`.
- The server rules: [Phase 02 spec 03](../phase-02/03-accounts-profiles.md) (accounts and profiles), [Phase 02 spec 04](../phase-02/04-booking-management.md) (bookings) and [Phase 02 spec 06](../phase-02/06-booking-chat.md) (chat).
