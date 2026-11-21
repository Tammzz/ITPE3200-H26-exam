# Subapp 2 API contract

The agreement between the Subapp 2 API and the React client: every endpoint with its request and response, the results it can return and their status codes. It belongs to [the contract task in spec 01](01-foundation.md#s01t02), and @Tammzz reviews it for what the pages need. Once the endpoints exist, the OpenAPI document at `/openapi/v1.json` describes them live, and the client's types are generated from it.

This first part holds the rules every endpoint follows. The endpoint sections follow area by area, in the [build order](../../docs/planning/phase-03.md#scope-and-build-order).

## General rules

- **Address.** In development the API runs at `https://localhost:7038`, started with `dotnet run --launch-profile https`. Every endpoint starts with `/api/`. The client reads the address from `VITE_API_URL`.
- **Token.** Every endpoint needs the header `Authorization: Bearer <token>`, except registration, sign-in and the guest endpoints for rooms and options. The student always comes from the token, never from the request.
- **JSON.** Field names are camelCase. Enums are sent as their names, such as `"Public"` or `"OrganiserBusy"`.
- **Times.** UTC in ISO 8601 ending in `Z`, in both directions, such as `"2026-11-20T13:00:00Z"`. A request time without the `Z` is refused with 400. A date without a time, such as the timeline's date, is a campus date written `yyyy-MM-dd`.
- **DTOs only.** Requests and responses use their own small types (DTOs), shaped for the page that uses them, like Subapp 1's view models and input models. The database classes in `Models/` are never sent or accepted.

## Errors

An error with a body is ProblemDetails with one extra field, `result`: the name of the service result. The client shows Subapp 1's sentence for that result, so refusal texts live in the client.

```json
{ "title": "Conflict", "status": 409, "result": "OrganiserBusy" }
```

A 400 for invalid fields also has `errors`. Each key is the request field's JSON name, and list items have their position, such as `invitees[1]`. The messages are Subapp 1's texts, shown under the field as they are. When the request itself doesn't fit the endpoint, such as a missing field or a time without `Z`, `result` is `InvalidFields`.

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "result": "InvalidFields",
  "errors": { "email": ["…"] }
}
```

Some responses come before the endpoint runs and have no body:

| Status | When                                                                                                                     | What the client does                                               |
| ------ | ------------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------ |
| 401    | No token, or the token has expired or was rejected                                                                       | Signs out and keeps the page to come back to after signing in      |
| 404    | No endpoint matches the address                                                                                          | Shows Not found                                                    |
| 429    | A rate limit. Sign-in and registration allow 3 a minute per network address, student suggestions 30 a minute per account | Shows "Too many attempts". `Retry-After` gives the seconds to wait |

## Status codes

| Status | Meaning                                                                                 |
| ------ | --------------------------------------------------------------------------------------- |
| 200    | Success, with the endpoint's response                                                   |
| 201    | A record was created. The response has its id, or for registration the sign-in response |
| 204    | Success with nothing to return                                                          |
| 400    | Invalid input                                                                           |
| 401    | Not signed in (see above)                                                               |
| 403    | Not allowed, such as cancelling a booking the student doesn't organise                  |
| 404    | Not found, or hidden from this student, such as a private booking                       |
| 409    | Refused because of the current state, such as a clash, a full room or an ended booking  |
| 429    | A rate limit (see above)                                                                |
| 500    | Something failed on the server. The client shows Something went wrong                   |

## Results

Every result the services return, with its status. A few results mean something different on different endpoints, and those rows say so. The API keeps this table in one place, `Helpers/ResultStatus.cs`, and checks at startup that every result has a status.

### Accounts and profile

**Registration** (`ResultsFromRegistration`)

| Result          | Status | Note                                                   |
| --------------- | ------ | ------------------------------------------------------ |
| `Registered`    | 201    | The student is signed in. The response holds the token |
| `InvalidFields` | 400    | With field errors                                      |
| `Failed`        | 500    | Identity refused the account unexpectedly              |

**Sign-in** (`ResultsFromSignIn`)

| Result               | Status | Note                                                                                               |
| -------------------- | ------ | -------------------------------------------------------------------------------------------------- |
| `SignedIn`           | 200    | The response holds the token                                                                       |
| `Failed`             | 400    | Wrong email or password. Both give the same answer, so sign-in doesn't reveal which accounts exist |
| `LockedOut`          | 409    | Five failed sign-ins in a row lock sign-in for five minutes                                        |
| `AccountUnavailable` | 403    | The account has no student profile                                                                 |

**Password change** (`ResultsFromPasswordChange`)

| Result                 | Status | Note                                                                          |
| ---------------------- | ------ | ----------------------------------------------------------------------------- |
| `Changed`              | 204    | Every session ends, this one included. The client signs out and opens Sign in |
| `InvalidFields`        | 400    | With field errors                                                             |
| `WrongCurrentPassword` | 400    | No field errors. The client shows Subapp 1's banner                           |
| `AccountNotFound`      | 404    |                                                                               |
| `Failed`               | 500    |                                                                               |

**Profile changes** (`ResultsFromProfileUpdate`)

| Result            | Status | Note              |
| ----------------- | ------ | ----------------- |
| `Saved`           | 200    |                   |
| `InvalidProfile`  | 400    | With field errors |
| `ProfileNotFound` | 404    |                   |

**Account deletion** (`ResultsFromProfileDeletion`)

| Result                       | Status | Note                                   |
| ---------------------------- | ------ | -------------------------------------- |
| `Deleted`                    | 204    | The client signs out                   |
| `CheckedIn`                  | 409    | The student is checked in to a booking |
| `OrganisesUnfinishedBooking` | 409    |                                        |
| `ProfileNotFound`            | 404    |                                        |

### Bookings

**Creating and editing** (`ResultsFromBooking`)

| Result                    | Status                     | Note                           |
| ------------------------- | -------------------------- | ------------------------------ |
| `Success`                 | 201 on create, 200 on edit |                                |
| `Clash`                   | 409                        |                                |
| `NotFoundRoom`            | 404                        |                                |
| `BookingNotFound`         | 404                        |                                |
| `InvalidTimeRange`        | 400                        | With field errors on the times |
| `InvalidActivity`         | 400                        | With field errors              |
| `RoomOrTimeChangeRefused` | 409                        |                                |
| `InvalidInvitees`         | 400                        | One field error per invitee    |
| `TooManyInvitees`         | 400                        | With a field error             |
| `OrganiserBusy`           | 409                        |                                |

**Cancelling** (`ResultsFromCancellation`)

| Result            | Status | Note                                                    |
| ----------------- | ------ | ------------------------------------------------------- |
| `Cancelled`       | 204    |                                                         |
| `BookingNotFound` | 404    |                                                         |
| `AccessDenied`    | 403    |                                                         |
| `AlreadyStarted`  | 409    | After the start, the organiser ends the booking instead |

### Joining and invitations (`ResultsFromParticipation`)

| Result               | Status                                            | Note                                                                                  |
| -------------------- | ------------------------------------------------- | ------------------------------------------------------------------------------------- |
| `Invited`            | 201                                               |                                                                                       |
| `Accepted`           | 200                                               |                                                                                       |
| `Declined`           | 204                                               |                                                                                       |
| `Joined`             | 200                                               |                                                                                       |
| `Rejoined`           | 200                                               |                                                                                       |
| `AlreadyMember`      | 200 on join and accept, 409 on invite and decline | On join and accept nothing changes, and the client opens the booking as Subapp 1 does |
| `AlreadyInvited`     | 409                                               | On join, the client opens the invitation instead                                      |
| `Full`               | 409                                               |                                                                                       |
| `Conflict`           | 409                                               | The student is in another booking at that time                                        |
| `StudentNotFound`    | 400                                               | When inviting: a field error on `email`, because no student uses that email           |
| `InvitationNotFound` | 404                                               |                                                                                       |
| `InvitationExpired`  | 409                                               |                                                                                       |
| `BookingNotFound`    | 404                                               | Also for a private booking the student can't see                                      |
| `BookingClosed`      | 409                                               | The booking has ended or was released                                                 |
| `AccessDenied`       | 403                                               |                                                                                       |

### Attendance and ending

**Check-in and check-out** (`AttendanceCheckResult`)

| Result             | Status | Note                                                                                                             |
| ------------------ | ------ | ---------------------------------------------------------------------------------------------------------------- |
| `Success`          | 200    |                                                                                                                  |
| `BookingNotFound`  | 404    |                                                                                                                  |
| `NotMember`        | 409    | A page from before the student checked out or left. Subapp 1 refreshes the card instead of showing Access denied |
| `AccessDenied`     | 403    |                                                                                                                  |
| `BookingClosed`    | 409    |                                                                                                                  |
| `TooEarly`         | 409    | Check-in opens 15 minutes before the start                                                                       |
| `RoomOccupied`     | 409    | The room is still in use                                                                                         |
| `AlreadyCheckedIn` | 200    | Nothing changes, as in Subapp 1                                                                                  |
| `NoOpenAttendance` | 409    | An old page's check-out: the attendance record it names is already closed                                        |

**Ending** (`AttendanceEndResult`)

| Result            | Status | Note                                            |
| ----------------- | ------ | ----------------------------------------------- |
| `Ended`           | 204    |                                                 |
| `AlreadyEnded`    | 409    |                                                 |
| `BookingNotFound` | 404    |                                                 |
| `AccessDenied`    | 403    |                                                 |
| `BookingClosed`   | 409    |                                                 |
| `NotStarted`      | 409    | Before the start, the organiser cancels instead |

### Chat (`ResultsFromMessage`)

| Result            | Status | Note                                         |
| ----------------- | ------ | -------------------------------------------- |
| `Sent`            | 201    |                                              |
| `Edited`          | 200    |                                              |
| `Deleted`         | 204    |                                              |
| `Blank`           | 400    | A field error on `content`                   |
| `TooLong`         | 400    | A field error on `content`                   |
| `BookingNotFound` | 404    |                                              |
| `MessageNotFound` | 404    |                                              |
| `AccessDenied`    | 403    | For example, someone else's message          |
| `CheckedOut`      | 409    | The chat is read-only after checking out     |
| `BookingEnded`    | 409    | The chat is read-only after the booking ends |

`ResultsFromStudentCreation` isn't listed, because registration uses it inside the service and no endpoint returns it. `BookingAccess`, `ChatAccess` and `InviteeProblem` aren't results: they appear as fields in responses and are described with their endpoints.

## Accounts and profile

These endpoints use `AccountService` and `StudentProfileService`, copied from Subapp 1, with Subapp 1's rules and messages. Where a token is needed, the account always comes from it.

### `GET /api/options/profile`

The lists the registration and profile forms offer. No token needed.

```json
{
  "programmes": [
    { "value": "Bachelor in IT", "label": "Bachelor in IT (BIT)" },
    { "value": "MSc in Nursing", "label": "MSc in Nursing (MSN)" },
    { "value": "BSc in Astrobiology", "label": "BSc in Astrobiology" }
  ],
  "graduationYears": [2027, 2028, 2029]
}
```

The forms show `label` and send `value`. Behind it: `StudentProfileOptions`.

### `POST /api/account/register`

Creates the account and signs the student in. No token needed. Allows 3 a minute per network address.

```json
{ "name": "Kari Nordmann", "email": "kari@alderwick.edu", "password": "…", "programme": "Bachelor in IT", "graduationYear": 2028 }
```

`graduationYear` may be `null`.

| Result          | Status | Body                                                                                                                                                                                                           |
| --------------- | ------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Registered`    | 201    | The sign-in response                                                                                                                                                                                           |
| `InvalidFields` | 400    | Field errors on `name`, `email`, `password`, `programme` and `graduationYear`. When the email is already registered, also `"emailRegistered": true`, so the client can add the Sign in link beside the message |
| `Failed`        | 500    | Nothing was saved                                                                                                                                                                                              |

Behind it: `AccountService.CreateAccount`, then the token.

**The sign-in response**, from registration and sign-in:

```json
{ "token": "eyJ…", "expiresUtc": "2026-11-22T06:00:00Z" }
```

The token lasts 8 hours. The client sends it as `Authorization: Bearer <token>`.

### `POST /api/account/login`

Signs a student in. No token needed. Allows 3 a minute per network address.

```json
{ "email": "kari@alderwick.edu", "password": "…" }
```

The fields are checked first, as in Subapp 1. An empty or invalid email, or an empty password, gives 400 `InvalidFields` with field errors on `email` and `password`, and doesn't count towards the lockout.

| Result               | Status | Body                                                                    |
| -------------------- | ------ | ----------------------------------------------------------------------- |
| `SignedIn`           | 200    | The sign-in response                                                    |
| `Failed`             | 400    | No field errors. A wrong email and a wrong password get the same answer |
| `LockedOut`          | 409    |                                                                         |
| `AccountUnavailable` | 403    | The account has no student profile                                      |

Behind it: `AccountService.SignIn`, changed to return the token.

### `POST /api/account/logout`

Signs the student out on every device, as in Subapp 1. No body. Answers 204, and the client deletes its token. Behind it: `AccountService.SignOut`, which changes the security stamp.

### `POST /api/account/change-password`

```json
{ "currentPassword": "…", "newPassword": "…" }
```

| Result                 | Status | Body                                                                          |
| ---------------------- | ------ | ----------------------------------------------------------------------------- |
| `Changed`              | 204    | Every session ends, this one included. The client signs out and opens Sign in |
| `InvalidFields`        | 400    | Field errors on `currentPassword` and `newPassword`                           |
| `WrongCurrentPassword` | 400    | No field errors                                                               |
| `AccountNotFound`      | 404    |                                                                               |
| `Failed`               | 500    |                                                                               |

Behind it: `AccountService.ChangePassword`.

### `GET /api/me/profile`

```json
{ "name": "Kari Nordmann", "email": "kari@alderwick.edu", "programme": "Bachelor in IT", "graduationYear": 2028 }
```

`graduationYear` may be `null`. The client shows the programme's label from `GET /api/options/profile`. An account without a profile gets 404 `ProfileNotFound`, although the token check normally answers 401 first. Behind it: `StudentProfileService.GetProfile`.

### `PUT /api/me/profile`

```json
{ "name": "Kari Nordmann", "programme": "Bachelor in IT", "graduationYear": 2028 }
```

The email can't be changed.

| Result            | Status | Body                                                     |
| ----------------- | ------ | -------------------------------------------------------- |
| `Saved`           | 200    | The updated profile, as from `GET`                       |
| `InvalidProfile`  | 400    | Field errors on `name`, `programme` and `graduationYear` |
| `ProfileNotFound` | 404    |                                                          |

Behind it: `StudentProfileService.UpdateProfile`, then `GetProfile`.

### `DELETE /api/me/profile`

Deletes the account. No body.

| Result                       | Status | Body                                                                                               |
| ---------------------------- | ------ | -------------------------------------------------------------------------------------------------- |
| `Deleted`                    | 204    | The client signs out. Other devices are refused on their next request, because the account is gone |
| `CheckedIn`                  | 409    | The student checks out first                                                                       |
| `OrganisesUnfinishedBooking` | 409    | The student cancels or ends that booking first                                                     |
| `ProfileNotFound`            | 404    |                                                                                                    |

Behind it: `StudentProfileService.TryDeleteProfile`.
