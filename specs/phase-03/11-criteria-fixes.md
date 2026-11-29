# Spec 11: Course criteria and delivery fixes

Owner: @Tammzz — [S11T01](#s11t01), [S11T02](#s11t02)

Status: Planned

Branches: Not created. Planned: `feature/mvc-pages` ([S11T01](#s11t01)) and `docs/phase-03-planning` ([S11T02](#s11t02))

Integration: Not merged to `main`

## Scope

Gaps found against the course brief and the final submission, fixed before delivery. Each task closes one gap. Add a task here when another gap turns up, instead of starting a new spec.

| Task              | Gap                                                                                                                                                    |
| ----------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------ |
| [S11T01](#s11t01) | Both subapps are graded on client and server validation. Subapp 1 checks its forms on the server only                                                  |
| [S11T02](#s11t02) | The README goes in the submission zip, but it is written for the team: phases, task links and links to `docs/` and `specs/`, which stay out of the zip |

## Requirements and contracts

### Client-side validation in Subapp 1 (S11T01)

The Subapp 2 client checks its forms in the browser. Subapp 1 checks them only on the server: every form posts, and the errors come back on the reloaded page. This task adds browser checks to Subapp 1's forms, so a student sees a missing or too-long value before the form is sent. The server checks stay and remain the authority. The Phase 01 basic app asked for server-side validation only, so this was carried over to the full app ([full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md)).

#### How it works

- Use the course's way: jQuery Validation with the unobtrusive adapter, loaded through `_ValidationScriptsPartial` in a `Scripts` section on the pages that have forms. The script files are already in `wwwroot/lib`.
- jQuery moves from the layout into that partial, so pages without a form no longer load it.
- The field template (`Views/Shared/EditorTemplates/Field.cshtml`) already writes the browser-check attributes (`data-val-*`) from a property's validation annotations. Keep using it, so every field gets the same behaviour.
- The forms keep `novalidate`, so the browser's own pop-up bubbles never show. The unobtrusive script shows the messages in the field's own error line instead, in the same place and style as a server error.

#### Decision: the account rules move into annotations

The account input models (`LoginInput`, `RegisterInput`, `ProfileInput`, `PasswordChangeInput`) had no validation annotations. Their controllers and services checked the fields and added the errors themselves. The owner chose to move the fixed-limit rules into annotations on those models, as the booking form already does and as the course demo does. The controllers then stop adding the errors that the annotations now cover, so a post never shows two messages for one field. Each rule lives in one place.

#### Which rules run in the browser

Only rules with a fixed limit, which the browser can check without the server:

| Form                                   | Field            | Browser check and message                                                                                 |
| -------------------------------------- | ---------------- | --------------------------------------------------------------------------------------------------------- |
| Sign in                                | Email            | Required: "Enter your email address." Format: "Enter a valid email address."                              |
| Sign in                                | Password         | Required: "Enter your password."                                                                          |
| Create account                         | Name             | Required and the maximum length, with the server's messages                                               |
| Create account                         | Email            | Required and format, as on Sign in                                                                        |
| Create account                         | Password         | Required: "Enter a password." Length: "Use 15–128 characters."                                            |
| Create account and Edit profile        | Study programme  | Required, with the server's message                                                                       |
| Create account and Edit profile        | Graduation year  | A whole number in the allowed range, with the server's message. Optional                                  |
| Edit profile                           | Name             | Required and the maximum length, as on Create account                                                     |
| Change password                        | Current password | Required: "Enter your current password."                                                                  |
| Change password                        | New password     | Required: "Enter a new password." Length: "Use 15–128 characters."                                        |
| Add booking details and Edit booking   | Booking title    | Required: "Enter a booking title." Length: "Use 80 characters or fewer."                                  |
| Add booking details and Edit booking   | Description      | Length: "Use 300 characters or fewer." Optional                                                           |
| Invite students (form and Members tab) | Student email    | Format: "Enter a valid email address."                                                                    |
| Chat                                   | Message          | Required: the server's blank-message text. The length stays on the server, as `ChatMessageInput` explains |

The messages are word for word the server's. Name, programme and graduation year take theirs from the profile rules in the services.

Rules that need the database, the clock or a list stay on the server only: a taken email, a common password, a wrong password, the booking time range and its relation to now, a room clash, a busy organiser, an invitee who isn't registered or can't be invited, and the seats.

#### Known problems to solve

From the [full project checklist](../../docs/planning/FULL_PROJECT_CHECKLIST.md):

- **Back controls on Add booking details.** They sit outside the form and submit it (`form="booking-form"`), so newly typed text survives the trip. The validator would stop them on an empty title. They need `formnovalidate` or the validator's `cancel` class, so going back never asks for a title. The same goes for Cancel, Add and Remove under Invite students, and every other button that posts the form without saving it.
- **The error line's id.** The field template gives its error line the id `<field id>-error`, which is the same id jQuery Validation creates for its own error label. Keep one element: let the unobtrusive script fill the template's line (`data-valmsg-for`), and make sure the validator doesn't add a second.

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
- The project structure, showing only the folders in the zip.

#### What leaves the README

- Deliveries and status, the phase checklists and the task and spec links.
- Every link to `docs/` and `specs/`, and any mention of the team's workflow, branches, Figma pages or tooling.

The team's material moves to the [documentation guide](../../docs/README.md), which becomes the team's starting page. `scripts/check-docs.ps1` then starts from `docs/README.md` instead of `README.md` when it checks that every document is reachable, and still checks the README's own links.

## Work

- [ ] <a id="s11t01"></a> 🟢 **S11T01** — Add client-side validation to Subapp 1's forms, with the server's messages, and solve the two known problems
- [ ] <a id="s11t02"></a> 🟢 **S11T02** — Rewrite the README for the examiner, and move the team's material to the documentation guide

## Checks

- [ ] S11T01: on each form in the table, sending it with an empty or too-long value shows the message in the field's error line without a request to the server, and the text matches the server's
- [ ] S11T01: a value that only the server can check, such as a taken email or a room clash, still shows the server's message after the post, and no field shows two messages
- [ ] S11T01: Back, Cancel, Add and Remove on Add booking details work with an empty title
- [ ] S11T01: each error line appears once in the page, and the field has `aria-invalid` while it has an error
- [ ] S11T01: keyboard and screen reader: focus moves to the first field with an error and its message is read. 200% zoom loses no content
- [ ] S11T01: with JavaScript turned off, every form still validates on the server
- [ ] S11T01: pages without a form no longer load jQuery, and `dotnet build` has 0 warnings
- [ ] S11T02: the README has no links to `docs/` or `specs/` and no team workflow, and every command in it works from a fresh copy of the zip contents
- [ ] S11T02: the docs checker passes, starting from the documentation guide
- [ ] Independent owner review, testing and debugging

## References

- Course demo: [Demo-UnitTesting / MyShop](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/5-Security-UniTesting/Demo-UnitTesting/MyShop), which loads `_ValidationScriptsPartial` on its forms.
- The field template and its comment: `Subapp-1/Views/Shared/EditorTemplates/Field.cshtml`.
- The server rules: [Phase 02 spec 03](../phase-02/03-accounts-profiles.md) (accounts and profiles), [Phase 02 spec 04](../phase-02/04-booking-management.md) (bookings) and [Phase 02 spec 06](../phase-02/06-booking-chat.md) (chat).
