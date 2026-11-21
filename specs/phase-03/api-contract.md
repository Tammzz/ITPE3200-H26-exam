# Subapp 2 API contract

The agreement between the Subapp 2 API and the React client: every endpoint with its request and response, the results it can return and their status codes. It belongs to [the contract task in spec 01](01-foundation.md#s01t02), and @Tammzz reviews it for what the pages need. Once the endpoints exist, the OpenAPI document at `/openapi/v1.json` describes them live, and the client's types are generated from it.

This first part holds the rules every endpoint follows. The endpoint sections follow area by area, in the [build order](../../docs/planning/phase-03.md#scope-and-build-order).

## General rules

- **Address.** In development the API runs at `https://localhost:7038`, started with `dotnet run --launch-profile https`. Every endpoint starts with `/api/`. The client reads the address from `VITE_API_URL`.
- **Token.** Every endpoint needs the header `Authorization: Bearer <token>`, except registration, sign-in and the guest endpoints for rooms and options. The student always comes from the token, never from the request.
- **JSON.** Field names are camelCase. Enums are sent as their names, such as `"Public"` or `"OrganiserBusy"`.
- **Times.** UTC in ISO 8601 ending in `Z`, in both directions, such as `"2026-11-20T13:00:00Z"`. A request time without the `Z` is refused with 400. A date without a time is a campus date written `yyyy-MM-dd`, and a time of day from the 30-minute lists is a campus time written `HH:mm`, as the dropdowns show them. The server converts them to UTC with Subapp 1's rules.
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

| Status | Meaning                                                                                                                           |
| ------ | --------------------------------------------------------------------------------------------------------------------------------- |
| 200    | Success, with the endpoint's response                                                                                             |
| 201    | A record was created. The response has its id, or for registration the sign-in response, and a `Location` header with its address |
| 204    | Success with nothing to return                                                                                                    |
| 400    | Invalid input                                                                                                                     |
| 401    | Not signed in (see above)                                                                                                         |
| 403    | Not allowed, such as cancelling a booking the student doesn't organise                                                            |
| 404    | Not found, or hidden from this student, such as a private booking                                                                 |
| 409    | Refused because of the current state, such as a clash, a full room or an ended booking                                            |
| 429    | A rate limit (see above)                                                                                                          |
| 500    | Something failed on the server. The client shows Something went wrong                                                             |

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

These endpoints use `AccountService` and `StudentProfileService`, copied from Subapp 1, with Subapp 1's rules and messages. Where a token is needed, the account always comes from it. `/api/account` is for registering and signing in and out, and `/api/me` for the signed-in student's own profile, password and account.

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
| `Registered`    | 201    | The sign-in response, with `Location: /api/me/profile`                                                                                                                                                         |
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

Signs the student out on every device, as in Subapp 1. No body. Answers 204, and the client deletes its token. Without a valid token it answers 401, and the client deletes its token anyway. Behind it: `AccountService.SignOut`, which changes the security stamp.

### `PUT /api/me/password`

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

### `DELETE /api/me`

Deletes the account, with its profile. No body.

| Result                       | Status | Body                                                                                               |
| ---------------------------- | ------ | -------------------------------------------------------------------------------------------------- |
| `Deleted`                    | 204    | The client signs out. Other devices are refused on their next request, because the account is gone |
| `CheckedIn`                  | 409    | The student checks out first                                                                       |
| `OrganisesUnfinishedBooking` | 409    | The student cancels or ends that booking first                                                     |
| `ProfileNotFound`            | 404    |                                                                                                    |

Behind it: `StudentProfileService.TryDeleteProfile`.

## Rooms and options

Book a room, the room page and the lists the forms offer. Guests can use them without a token. They follow Subapp 1's rules for Book a room and the room page. Display choices, such as paging, the selected room, the calendar and Vacant only, are left to the client. The API applies what it's sent and refuses values that break a rule; it doesn't correct them.

### `GET /api/options/rooms`

The lists and the starting point for Book a room, the room page and the booking form. No token needed.

```json
{
  "today": "2026-11-21",
  "defaultSelection": { "date": "2026-11-21", "start": "15:00", "end": "17:00" },
  "dateOptionDays": 14,
  "startTimes": ["08:00", "08:30", "…", "21:30"],
  "endTimes": ["08:30", "09:00", "…", "22:00"],
  "minimumSeats": [2, 4, 6, 8, 10, 12],
  "equipment": ["Whiteboard", "Display", "Power outlets", "Blackboard", "Projector"]
}
```

- `today` and `defaultSelection` follow campus time when the request is made, so the client fetches this when Book a room opens.
- `defaultSelection` is Subapp 1's first-visit time: the next half hour, two hours long. After the last start time of the day, it's 08:00–10:00 tomorrow.
- `dateOptionDays` is how many days the Date dropdown lists, starting with `today`.

Behind it: `BookingTimeOptions`, `EquipmentOptions` and the Minimum seats choices from Subapp 1's Book a room.

### `GET /api/options/locations`

Every campus with its buildings and their floors, for the Campus, Building and Floor dropdowns. No token needed.

```json
{
  "campuses": [
    {
      "name": "Willow Campus",
      "buildings": [
        { "name": "Building A", "floors": [2] },
        { "name": "Building B", "floors": [1] }
      ]
    }
  ]
}
```

The client fills Building and Floor from the chosen campus and building. Behind it: `IRoomRepository.GetCampuses`, `GetBuildings` and `GetFloors`.

### `GET /api/rooms`

The rooms for Book a room, each with the chosen day's timeline.

| Query field                   | Example                                  | Note                                                                                 |
| ----------------------------- | ---------------------------------------- | ------------------------------------------------------------------------------------ |
| `date`                        | `2026-11-23`                             | Required. A campus date, today or later                                              |
| `start`, `end`                | `14:00`, `16:00`                         | Required. Campus times from the 30-minute lists                                      |
| `campus`, `building`, `floor` | `Willow Campus`                          | Optional                                                                             |
| `minSeats`                    | `6`                                      | Optional. At least this many seats                                                   |
| `equipment`                   | `equipment=Whiteboard&equipment=Display` | Optional. The room must have all of them                                             |
| `bookingId`                   | `7`                                      | Optional. The booking being changed, from Change room on Edit booking. Needs a token |

```json
{
  "totalRooms": 5,
  "rooms": [
    {
      "roomId": 1,
      "name": "A-204",
      "campus": "Willow Campus",
      "building": "Building A",
      "floor": 2,
      "capacity": 6,
      "equipment": ["Whiteboard", "Display"],
      "isFree": true,
      "blocks": [
        { "kind": "Booked", "title": null, "startUtc": "2026-11-23T08:00:00Z", "endUtc": "2026-11-23T09:30:00Z" },
        { "kind": "Unavailable", "title": "Maintenance", "startUtc": "2026-11-23T15:00:00Z", "endUtc": "2026-11-23T16:00:00Z" }
      ]
    }
  ]
}
```

- `rooms` has every room that passes the filters, free or not. A filter that matches nothing gives an empty list.
- `isFree` says whether the room is free at the chosen time.
- `blocks` are that campus day's bookings. A student booking is `Booked` with no title, so no one's booking is revealed. A campus block, such as teaching, an exam or maintenance, is `Unavailable` with its title. The client places them on the 08:00–22:00 grid and draws the selection.
- `totalRooms` counts every room, for "3 of 5 rooms".
- With `bookingId`, that booking is left out of `isFree` and `blocks`, so its own time reads as free.

| Case                                                                  | Status | Body                                                           |
| --------------------------------------------------------------------- | ------ | -------------------------------------------------------------- |
| The rooms                                                             | 200    | As above                                                       |
| A missing, past or unreadable date, or a time that isn't on the lists | 400    | `InvalidFields`, with field errors on `date`, `start` or `end` |
| The end isn't after the start                                         | 400    | `InvalidFields`, with Subapp 1's message on `end`              |
| `bookingId`: booking hidden, unknown, or no token                     | 404    | `BookingNotFound`                                              |
| `bookingId`: not the organiser                                        | 403    | `AccessDenied`                                                 |

As on Subapp 1's Book a room, a start time that has already passed today isn't refused here. Booking it is refused by the availability check and when saving. Behind it: `ProcessDueRelease`, then `IRoomRepository.GetRoomsWithBookings` and `GetAllRooms`, with Subapp 1's free check and timeline rules, and `BookingAccessService` for `bookingId`.

### `GET /api/rooms/{id}`

The room page: one room with a day's timeline. It takes `date` (required), and `start`, `end` and `bookingId` (optional), with the same rules as above.

```json
{
  "roomId": 1,
  "name": "A-204",
  "campus": "Willow Campus",
  "building": "Building A",
  "floor": 2,
  "capacity": 6,
  "equipment": ["Whiteboard", "Display"],
  "isFree": true,
  "blocks": []
}
```

`isFree` is `null` when no times were sent. The cases are as for `GET /api/rooms`, plus 404 `NotFoundRoom` for an unknown room. Behind it: `ProcessDueRelease` and `IRoomRepository.GetRoomWithBookings`.

### `GET /api/rooms/{id}/availability`

Whether a booking can be made: the date and times pass all of Subapp 1's booking-time rules, and the room is free. Continue to booking calls it before the booking form opens. It takes `date`, `start`, `end` and `bookingId`.

| Case                                                          | Status     | Body                                                                                |
| ------------------------------------------------------------- | ---------- | ----------------------------------------------------------------------------------- |
| Valid and free                                                | 204        |                                                                                     |
| A date or time breaks a rule, such as a start that has passed | 400        | `InvalidFields`, with field errors on `date`, `start` and `end` in Subapp 1's texts |
| The time is valid, but the room is taken                      | 409        | `Clash`                                                                             |
| No room with that id                                          | 404        | `NotFoundRoom`                                                                      |
| `bookingId`                                                   | 404 or 403 | As for `GET /api/rooms`                                                             |

Behind it: `BookingTimeValidator.Validate` and Subapp 1's free check. Saving the booking checks again, as in Subapp 1.

### `GET /api/options/activities`

The programmes and their courses, for the activity fields on the booking form and the Join a room filters. No token needed.

```json
{
  "programmes": [
    {
      "value": "Bachelor in IT",
      "label": "Bachelor in IT (BIT)",
      "courses": [
        { "code": "IT2100", "name": "Database Systems" },
        { "code": "IT2200", "name": "Web Applications" },
        { "code": "IT2300", "name": "Information Security" }
      ]
    }
  ]
}
```

Each of the three programmes is listed, with its own courses. Behind it: `ActivityOptions` and `StudentProfileOptions`.
