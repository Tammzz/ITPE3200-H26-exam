# Authentication, student accounts and access

Phase 02, Subapp 1 · full app.

Status: V2 — ready for team review. See [Remaining decisions](#remaining-decisions).

We'll use ASP.NET Core Identity for passwords and login, following the professor's MVC demo. We build the profiles, pages and booking permissions around it.

## How the account links to Student

Keep two linked records:

- **IdentityUser:** email and password details, managed by Identity.
- **Student:** name, programme and optional graduation year, with its own StudentId.

Student.UserId gives each account exactly one Student profile, and each Student one account.

Bookings and messages use Student IDs, so Miya can change her name without losing bookings. Controllers get her ID from the signed-in account, not a form field.

## Registration and demo accounts

Use one form for name, email, password, programme and graduation year. Name, email, password and programme are required. Graduation year is optional and can be left blank.

Use email to log in. Each email can have only one account, ignoring capital letters. Accept any valid email format and display email as read-only on the profile. We won't send confirmation emails or add a Forgot password flow for this demo.

Save the account and Student in one database transaction: both succeed or neither is saved. Show errors on failure and sign in only after both are saved.

Keep SQLite and migrations. After Figma, assign the sample bookings to Students before implementing ownership. Tara and Bhavan need an explicit mapping, not name matching. Keep unresolved bookings. Campus blocks need no Student owner.

### Student profiles

These are the proposed demo data for seeding.

| Profile | Name         | Email                    | Programme            | Graduation year |
| ------- | ------------ | ------------------------ | -------------------- | --------------- |
| 1       | Miya Cruz    | student-01@alderwick.edu | Bachelor in IT (BIT) | 2027            |
| 2       | Alex Chen    | student-02@alderwick.edu | MSc in Nursing       | 2028            |
| 3       | Idris Bayan  | student-03@alderwick.edu | BSc in Astrobiology  | 2029            |
| 4       | Jonas Larsen | student-04@alderwick.edu | Bachelor in IT       | 2027            |
| 5       | Sara Adams   | student-05@alderwick.edu | MSc in Nursing       | 2028            |

MVP programmes: Bachelor in IT (BIT), MSc in Nursing (MSN) and BSc in Astrobiology. Years: 2027, 2028 and 2029. BIT and Bachelor in IT are the same programme.

I suggest one shared password for these five demo accounts. Create them through Identity and apply the same password checks as registration. Newly registered accounts choose their own password.

### Sample bookings to assign

The [seed](../../Subapp-1/DAL/DBInit.cs) creates nine student bookings and three campus blocks. Days are relative to the first run. Times are campus time. Actual databases may differ. Student owners are still to assign.

| Booking           | Room  | Day           | Time         | Current label  | Future owner |
| ----------------- | ----- | ------------- | ------------ | -------------- | ------------ |
| Database revision | A-204 | First-run day | 14:00–16:00 | Miya Cruz      | To agree     |
| Project planning  | B-103 | +1 day        | 10:00–11:30 | Miya Cruz      | To agree     |
| Exam preparation  | A-206 | +4 days       | 12:00–15:00 | Miya Cruz      | To agree     |
| Group study       | A-206 | −2 days      | 10:00–11:00 | Miya Cruz      | To agree     |
| Group study       | A-204 | First-run day | 09:00–10:30 | Sample student | To agree     |
| Group study       | A-206 | First-run day | 10:00–11:30 | Sample student | To agree     |
| Group study       | B-101 | First-run day | 08:00–09:00 | Sample student | To agree     |
| Group study       | B-105 | First-run day | 09:30–12:00 | Sample student | To agree     |
| Group study       | A-206 | First-run day | 13:30–15:30 | Sample student | To agree     |

The three campus blocks keep the Campus services label and need no Student owner:

| Block       | Room  | Day           | Time         |
| ----------- | ----- | ------------- | ------------ |
| Maintenance | A-204 | First-run day | 12:00–13:00 |
| Exam        | B-101 | First-run day | 15:00–18:00 |
| Teaching    | B-103 | First-run day | 11:00–12:30 |

## Passwords and failed logins

| Setting                       | Plan                                                                                                                                                                                 |
| ----------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Length                        | 15–128 characters                                                                                                                                                                   |
| Characters                    | Allow all characters, including spaces and accented letters. Keep the password exactly as typed                                                                                      |
| Capitals, numbers and symbols | No requirement to include a particular combination                                                                                                                                   |
| Common passwords              | Reject known common passwords. We still need to choose the list                                                                                                                      |
| Password managers             | Allow paste and browser autofill                                                                                                                                                     |
| Changing a password           | Ask for the current password and the new one. Use Identity to make the change                                                                                                        |
| Scheduled password changes    | Don't require these                                                                                                                                                                  |
| Failed logins                 | After five failed attempts, block further attempts for five minutes                                                                                                                  |
| Repeated form submissions     | Per IP address: up to three login submissions and three registration submissions per minute, counted separately. Further submissions are refused with a message to try again shortly |

Use the same login error for an unknown email or wrong password. Field errors can explain invalid email formats or short passwords. Registration feedback for an email already in use is still to agree.

Count successful and invalid POSTs. These limits are separate from account lockout. People on the same network may share an IP limit.

## How long login lasts

Login lasts eight hours, with no inactivity timeout. Then the student signs in again, even if they've been active.

Logout, password changes and deletion end all the account's logins. Another browser/device must ask for sign-in on its next protected request.

Use Identity's **security stamp**: change that account value to reject earlier logins, and check it on protected requests.

Use HTTPS-only login cookies, HttpOnly to block JavaScript access, and SameSite=Lax to limit cross-site sending. Keep Logout visible. Add antiforgery tokens to submitted forms, including Logout, so other sites cannot submit actions as our student.

## Where login takes the student

| Situation                                                  | Destination                                         |
| ---------------------------------------------------------- | --------------------------------------------------- |
| Ordinary login                                             | Dashboard                                           |
| Registration                                               | Sign in automatically and open Dashboard            |
| A guest chooses a room and time, then logs in or registers | Return to that booking form with the selection kept |
| Logout                                                     | Book a room                                         |

Signing in doesn't reserve the room. Check the selection again on return and check availability when the student confirms.

If something goes wrong:

- **The slot was taken during login:** return to room selection, explain what happened and keep any usable selections.
- **The return link is invalid or points to another website:** go to Book a room.
- **The account has no Student profile:** refuse access, sign out and log the problem.
- **Someone requests a private booking or another student's profile:** return 404 without showing its details.
- **They can view a booking but aren't allowed to perform an action:** show access denied.

Return links contain no passwords or acting Student IDs. Use the signed-in identity.

## Who can see and do what

- **Guests** can search/filter rooms, open room details and view availability. They don't see activity titles, organisers or member details.
- **Signed-in students** can find public bookings and see a preview: title, room, time, course/programme and remaining places. Private bookings stay out of discovery.
- **Invited students** can see the preview needed to accept or decline. Save their accepted membership before giving full access.
- **Members** can see the booking's member details and chat, and use the check-in/check-out actions when allowed.
- **The organiser** has organiser permissions for that booking, including End booking.
- **Each student** can access their own profile and My bookings. There are no public student profiles or admin accounts.

Course/programme on a booking describes the activity. For example, a nursing revision session is listed under nursing even if its organiser studies IT. Don't copy the organiser's programme into the activity label automatically.

Miya organises a booking and Alex joins. Both can chat, but only Miya can end it. Alex can organise another booking. Organiser is a booking permission, not a permanent account role.

Members can edit/delete only their own messages while the booking is active. After it ends, retained members can read the chat but cannot add, edit or delete messages. Leaving or losing membership removes chat access.

Check permissions on the backend, even when a button is hidden.

## Deleting an account

Before deletion, check out of attended sessions and resolve future/ongoing bookings the student organises. Use normal check-out/ending rules, leaving no active booking without an organiser.

Delete the account and personal Student profile, end all logins, and retain shared booking/chat/attendance history as “Deleted user”. Tara and Bhavan still need to agree the database links and future membership/invitation effects. Preserve other members' history.

## Who builds what

- **Tara:** account/Student database setup and migrations, registration, password changes, logout and login expiry. Tara also owns attendance rules.
- **Tammzz:** Figma screens, Razor forms and their input models, controllers, navigation, error messages and redirects. Connect the pages to the account and booking operations.
- **Bhavan:** booking, participant and message data, joining/chat operations and their permission checks. Coordinate with Tara where attendance uses those records.

We'll agree what the account operations accept and return before connecting the controllers.

## Remaining decisions

Before we start building, can we agree on these?

- **Common passwords:** Are we happy to use a local copy of [SecLists&#39; common-password list](https://github.com/danielmiessler/SecLists/blob/master/Passwords/Common-Credentials/10k-most-common.txt)? It would work offline, but could only block passwords included in the file.
- **Account operations:** Tara, can we agree what information registration, login, password changes and deletion need, and what they return on success or failure? I need this for the controllers and form messages, including what to show when an email is already registered.
- **Account deletion:** Tara/Bhavan, how should booking, participation, attendance and message records stay linked after deleting the Student profile? We've agreed to check out first and keep shared history under “Deleted user”. Should deletion also remove future memberships and decline pending invitations, freeing any reserved places?

We'll assign owners to the nine student bookings above once the Figma screens are settled, before implementing ownership. The three campus blocks won't need Student owners.

Two optional ideas can wait: a guest landing page with Book a room and Sign in buttons, and a dialog explaining that login has expired. A dialog must not extend a login after the eight-hour limit.

Before calling auth ready, test it with two different accounts. Check that one cannot access the other's protected actions, expired logins stop working, failed registration saves neither record, and a room taken during login cannot still be booked.

## Implementation references

- [Microsoft: Identity settings and lockout](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0)
- [OWASP: password and login guidance](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)
- [OWASP: login expiry and cookies](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
