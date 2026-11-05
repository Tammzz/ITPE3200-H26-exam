# Spec 06: Student profile backend

Owner:

* @Tara — initial storage foundation.
* @Tammzz — Student creation and validation for registration
* @Bhavan / @Tammzz — profile reads/updates and deletion. Individual owners for these tasks are not yet assigned

Status: In progress

Branches: Storage foundation: `feature/student-profile-backend`. Student creation for registration: `feature/account-backend` (planned). Other profile branches are not assigned.

Integration: Storage foundation from `feature/student-profile-backend` is included in shared `main` at `4e5db12`.

Outstanding: Student creation/validation for registration, profile reads/updates and deletion. Domain relationships and authentication are tracked in specs 04 and 05.

## Scope

@Tara added Student, Identity storage, the migration and a nullable organiser link in `4e5db12`. @Tammzz handles Student creation and validation for registration. Profile reads/updates and deletion remain shared work awaiting individual owners. [Spec 05](05-authentication-authorisation-tammzz.md) covers accounts and sign-in; [spec 04](04-message-and-participants-bhavan.md#implementation-contract) covers domain relationships.

## Requirements and contracts

- Create `Student` as a normal C# class (**POCO**). It does not inherit from `IdentityUser`.
- Properties: `int StudentId`, `string UserId`, `string Name`, `string Programme`, `int? GraduationYear`. StudentId is the generated primary key. UserId is a required, unique foreign key to IdentityUser.Id.
- **Identity** is ASP.NET Core's account system. IdentityUser holds email/password information; Student holds profile information. Add both to the same SQLite database through the existing DbContext and a migration. See [spec 05&#39;s setup](05-authentication-authorisation-tammzz.md#accounts-and-registration).
- Use async data access (DAL). Find Student from the signed-in account, never a form-supplied identity. Students access only their own profiles. Email is read-only.
- Registration saves account and Student together, or neither. @Bhavan implements the database links in spec 04; @Bhavan and @Tammzz complete profile deletion once booking/attendance operations are ready.

### Profile operations

Show field errors beside their inputs. Use the existing handler for database failures. A missing profile triggers sign-out and logging.

| Operation              | Information needed                                | Result                                                       |
| ---------------------- | ------------------------------------------------- | ------------------------------------------------------------ |
| Load profile           | Signed-in account                                 | Name, email, programme and optional year, or missing profile |
| Save profile           | Signed-in account; name, programme, optional year | Saved, field errors or missing profile                       |
| Create Student for registration | New account UserId, name, programme and optional year | Student saved within spec 05's registration transaction, or field/save errors. Spec 05 rolls back both records on failure |
| Delete account/profile | Signed-in account; attendance/organiser checks    | Deleted, blocked with a reason, or missing profile           |

S06T02 provides Student creation and shared field validation for registration. S05T02 creates the Identity account and controls the transaction. S06T03 reuses that validation for profile updates.

Validate programme and optional graduation year against the [registration options](05-authentication-authorisation-tammzz.md#accounts-and-registration).

### Name

- Keep one full-name field. Trim surrounding spaces and reject blank names
- Accept accented letters, apostrophes, hyphens and other writing systems
- Maximum 200 characters after trimming: a project limit, not an official standard

Apply these rules to registration, profile editing and backend checks.

### Account deletion

Block deletion while the student is checked in or organises a future or ongoing booking. Use the normal check-out and booking-management actions to resolve these before deletion.

| Relationship                     | Outcome                                                                                                  |
| -------------------------------- | -------------------------------------------------------------------------------------------------------- |
| Student and Identity account     | Delete both and end all logins through spec 05                                                           |
| Historical booking and organiser | Keep the booking, clear its Student link and show “Deleted user”                                       |
| Message and sender               | Keep the Message/Booking link, clear its Student link and show “Deleted user”                          |
| Membership/attendance history    | Keep Booking links and history, clear the Student link and show “Deleted user”                         |
| Future joined bookings           | End membership and free the reserved place                                                               |
| Pending invitations              | Remove the rows and the student from active lists. Do not mark them declined. Free their reserved places |

Follow [spec 04&#39;s keys and deletion relationships](04-message-and-participants-bhavan.md#implementation-contract). Its separate participant key preserves history after Student links are cleared. Account/session invalidation follows [spec 05](05-authentication-authorisation-tammzz.md#passwords-and-sessions).

## Contribution and remaining gaps

Storage is implemented. The 200-character name limit, programme/year validation and profile data access are not. Booking has an organiser foreign key, but seed ownership and preserving history on deletion still need implementation. The comment beside Identity-to-Student cascade deletion describes the direction backwards: deleting Identity cascades to Student, not the reverse. Review this before implementing deletion.

## Work

- [X] <a id="s06t01"></a> **S06T01** — Implement the Student/Identity storage foundation (depends on [S02T03](02-database-migrations-bhavan.md#s02t03))
- [ ] <a id="s06t02"></a> **S06T02** — Implement Student creation and validation for registration (depends on [S06T01](#s06t01), [S05T01](05-authentication-authorisation-tammzz.md#s05t01))
- [ ] <a id="s06t03"></a> **S06T03** — Implement profile reads and updates (depends on [S06T02](#s06t02))
- [ ] <a id="s06t04"></a> **S06T04** — Implement profile deletion while preserving shared history (depends on [S04T02](04-message-and-participants-bhavan.md#s04t02), [S05T03](05-authentication-authorisation-tammzz.md#s05t03), [S07T02](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t02))

Task order and dependencies are in the [Phase 02 spec overview](README.md).

## Checks

Build of `4e5db12` passed with no warnings or errors using `dotnet build Subapp-1/RoomBooking.csproj --no-restore -p:TailwindCli=`. CSS regeneration was skipped.

@Tammzz completed the manual database checks and reported success: a fresh database contains both migrations and the expected tables; upgrading a database containing a room and booking preserves their values and leaves the new organiser link null. Foreign-key and integrity checks pass. A second migration run reports no pending changes. These checks used separate test files, leaving the developer database untouched.

Separate account-link constraint tests were not run. Check the remaining account/profile behaviour through the completed features. The course-required backend unit tests remain in the Phase 02 plan.

- [X] Build the received storage foundation
- [X] Create a fresh database with both migrations and the expected tables. Foreign-key and integrity checks pass, as reported by @Tammzz
- [X] Upgrade an old-schema database containing a room and booking. Preserve their values, add a null organiser link and rerun migrations without further changes, as reported by @Tammzz
- [ ] Check profile loading, saving, validation, own-profile access and profile deletion with shared history preserved. Authentication and seeding checks belong to spec 05
- [ ] Each contributor independently reviews, tests and debugs their own work. Tara's foundation review remains separate from Bhavan/Tammzz's follow-up checks
