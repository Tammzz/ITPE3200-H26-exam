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

| Status | Meaning                                                                                |
| ------ | -------------------------------------------------------------------------------------- |
| 200    | Success, with the endpoint's response                                                  |
| 201    | A record was created. The response has its id                                          |
| 204    | Success with nothing to return                                                         |
| 400    | Invalid input                                                                          |
| 401    | Not signed in (see above)                                                              |
| 403    | Not allowed, such as cancelling a booking the student doesn't organise                 |
| 404    | Not found, or hidden from this student, such as a private booking                      |
| 409    | Refused because of the current state, such as a clash, a full room or an ended booking |
| 429    | A rate limit (see above)                                                               |
| 500    | Something failed on the server. The client shows Something went wrong                  |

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
