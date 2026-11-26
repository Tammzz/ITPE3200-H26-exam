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

Two answers add one more field. A registration 400 for an email that is already registered has `"emailRegistered": true`, so the client can add the Sign in link beside the message. An accept or decline 409 `BookingClosed` has `bookingStatus`, `Ended` or `Released`, so the client can show the right closed page.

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

| Result               | Status                                            | Note                                                                                                |
| -------------------- | ------------------------------------------------- | --------------------------------------------------------------------------------------------------- |
| `Invited`            | 201                                               |                                                                                                     |
| `Accepted`           | 200                                               |                                                                                                     |
| `Declined`           | 204                                               |                                                                                                     |
| `Joined`             | 200                                               |                                                                                                     |
| `Rejoined`           | 200                                               |                                                                                                     |
| `AlreadyMember`      | 200 on join and accept, 409 on invite and decline | On join and accept nothing changes, and the client opens the booking as Subapp 1 does               |
| `AlreadyInvited`     | 409                                               | On join, the client opens the invitation instead                                                    |
| `Full`               | 409                                               |                                                                                                     |
| `Conflict`           | 409                                               | The student is in another booking at that time                                                      |
| `StudentNotFound`    | 400                                               | When inviting: a field error on `email`, because no student uses that email                         |
| `InvitationNotFound` | 404                                               |                                                                                                     |
| `InvitationExpired`  | 409                                               |                                                                                                     |
| `BookingNotFound`    | 404                                               | Also for a private booking the student can't see                                                    |
| `BookingClosed`      | 409                                               | The booking has ended or was released. On accept and decline, the body's `bookingStatus` says which |
| `AccessDenied`       | 403                                               |                                                                                                     |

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

The client fills Building and Floor from the chosen campus and building. Behind it: `IRoomRepository.GetAllRooms`, grouped by campus and building.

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

- `rooms` has every room that passes the filters, free or not. Each filter is applied as sent, even one Subapp 1's form wouldn't offer, such as a building without its campus. A filter that matches nothing gives an empty list.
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

The room page: one room with a day's timeline. It takes `date` (required), and `start`, `end` and `bookingId` (optional), with the same rules as above. The times come as a pair: when either is sent, both are checked.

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
  "defaultWindow": { "date": "2026-11-21", "start": "14:00", "end": "22:00" },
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

Each of the three programmes is listed, with its own courses. `defaultWindow` is Join a room's first search: today, from the half hour that's running now until 22:00, so a session in progress is still found. It follows campus time when the request is made. Behind it: `ActivityOptions`, `StudentProfileOptions` and Subapp 1's Join a room defaults.

## Bookings

Creating, reading, editing and cancelling a booking, and the My bookings list. They use `BookingService` and `BookingAccessService`, copied from Subapp 1, and need a token. The client keeps the booking form in its own state between the steps. The server checks it at Review and saves it at Confirm, and the confirmation reads the saved booking.

### `POST /api/bookings`

Creates a booking. The signed-in student is the organiser.

```json
{
  "roomId": 1,
  "title": "Exam revision",
  "description": "Chapters 4 and 5",
  "date": "2026-11-23",
  "start": "14:00",
  "end": "16:00",
  "visibility": "Private",
  "activityProgramme": null,
  "courseCode": null,
  "invitees": ["kari@alderwick.edu"]
}
```

`description`, `activityProgramme` and `courseCode` may be `null`, and `invitees` may be empty. The fields follow Subapp 1's form rules:

- A title is required, with at most 80 characters, and the description has at most 300.
- The date and times follow the booking-time rules.
- The activity fields follow Subapp 1's rules: a course must belong to its programme.
- Each invitee must be a registered student other than the organiser, listed once, and everyone must fit in the room.

| Result             | Status | Body                                                                                                              |
| ------------------ | ------ | ----------------------------------------------------------------------------------------------------------------- |
| `Success`          | 201    | `{ "bookingId": 7 }`, with `Location: /api/bookings/7`                                                            |
| `InvalidFields`    | 400    | Field errors on `title`, `description`, `date`, `start`, `end`, `visibility`, `activityProgramme` or `courseCode` |
| `InvalidTimeRange` | 400    | A field error on `end`                                                                                            |
| `InvalidActivity`  | 400    | A field error on `courseCode`                                                                                     |
| `InvalidInvitees`  | 400    | A field error on each refused invitee, such as `invitees[1]`                                                      |
| `TooManyInvitees`  | 400    | A field error on `invitees`                                                                                       |
| `Clash`            | 409    | Someone booked the room in the meantime. Nothing was saved, and the client offers another time or room            |
| `OrganiserBusy`    | 409    | The organiser joined another booking at that time in the meantime                                                 |
| `NotFoundRoom`     | 404    |                                                                                                                   |

Behind it: Subapp 1's form rules, then `BookingService.TryCreateBooking`, which saves the organiser's membership and the invitations with the booking.

### `POST /api/bookings/check`

The Review step. It takes the same body as `POST /api/bookings` and runs the same checks without saving: the form rules, the invitees, and whether the organiser is busy. It answers 204, or 400 and 409 as above. When other fields are wrong as well, the result is `InvalidFields`, with the invitees' errors among them. Like Subapp 1's Review, it doesn't check or hold the room, so a clash shows when saving. Behind it: Subapp 1's form rules, `BookingService.CheckInvitees` and `IsOrganiserBusy`.

### `GET /api/bookings/{id}`

The booking page's Overview, the confirmation, and the edit form's starting values.

```json
{
  "bookingId": 7,
  "title": "Exam revision",
  "description": "Chapters 4 and 5",
  "startUtc": "2026-11-23T13:00:00Z",
  "endUtc": "2026-11-23T15:00:00Z",
  "visibility": "Private",
  "activityProgramme": "Bachelor in IT",
  "courseCode": "IT2200",
  "organiserName": "Kari Nordmann",
  "room": {
    "roomId": 1,
    "name": "A-204",
    "campus": "Willow Campus",
    "building": "Building A",
    "floor": 2,
    "capacity": 6,
    "equipment": ["Whiteboard", "Display"],
    "floorPlan": "a-204"
  },
  "access": "Organiser",
  "canEdit": true,
  "roomAndTimeLocked": false,
  "canCancel": true,
  "canEnd": false,
  "attendance": {
    "state": "Upcoming",
    "checkedInCount": 0,
    "membersNeeded": 2,
    "deadlineUtc": "2026-11-23T13:15:00Z",
    "checkInOpensUtc": "2026-11-23T12:45:00Z",
    "openAttendanceId": null,
    "checkedOutUtc": null,
    "checkedOutAutomatically": false,
    "checkOut": null
  }
}
```

- `access` is `Organiser` or `Member`.
- The flags follow Subapp 1's rules:
  - `canEdit`: the organiser, until the booking ends.
  - `roomAndTimeLocked`: once the booking has started or anyone has checked in, the edit form keeps the room, date and times.
  - `canCancel`: the organiser, before the start.
  - `canEnd`: the organiser, from the start until the end.
- `organiserName` is `null` when the organiser has deleted their account, and the client shows "Deleted user".
- `floorPlan` names the map in the client's `maps` folder, or is `null` for a room without one.
- `attendance` is the Overview's attendance card, described in [the attendance card](#the-attendance-card).

| Case                                                     | Status | Body                                                                            |
| -------------------------------------------------------- | ------ | ------------------------------------------------------------------------------- |
| The booking                                              | 200    | As above                                                                        |
| Unknown, a campus block, or Private without a membership | 404    | `BookingNotFound`                                                               |
| A pending invitee, or a non-member of a Public booking   | 403    | `AccessDenied`. The client opens the invitation or the activity preview instead |

Behind it: `ProcessDueRelease`, `BookingAccessService.GetAccess`, Subapp 1's rules for the flags, and `FloorPlans`, copied from Subapp 1.

### `PUT /api/bookings/{id}`

Edits a booking. Only the organiser can do this. The body is as for `POST /api/bookings`, without `invitees`, and follows the same rules. Subapp 1's edit form allows one exception: a time that hasn't changed may already have started. While `roomAndTimeLocked` is true, the client sends the saved room, date and times, and a different room or time is refused.

| Result                                                 | Status | Body                                                                                                                                                      |
| ------------------------------------------------------ | ------ | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Success`                                              | 200    | The booking, as from `GET`                                                                                                                                |
| `InvalidFields`, `InvalidTimeRange`, `InvalidActivity` | 400    | Field errors, as for `POST`                                                                                                                               |
| `Clash`                                                | 409    |                                                                                                                                                           |
| `RoomOrTimeChangeRefused`                              | 409    | The room or time can't move: the booking has started, someone has checked in, the room is too small for everyone holding a seat, or a member is busy then |
| `BookingClosed`                                        | 409    | The booking has ended or was released. Subapp 1 hides Edit booking then, and the API refuses it                                                           |
| `BookingNotFound`, `NotFoundRoom`                      | 404    |                                                                                                                                                           |
| `AccessDenied`                                         | 403    | Not the organiser                                                                                                                                         |

Behind it: `ProcessDueRelease`, `BookingAccessService.GetAccess`, Subapp 1's edit form rules and `BookingService.TryUpdateBooking`.

### `DELETE /api/bookings/{id}`

Cancels a booking, removing it with its chat, members and invitations. Only the organiser can do this, and only before the start.

| Result            | Status | Body                                                                 |
| ----------------- | ------ | -------------------------------------------------------------------- |
| `Cancelled`       | 204    |                                                                      |
| `BookingNotFound` | 404    | Also for a booking hidden from the student, or one already cancelled |
| `AccessDenied`    | 403    | Not the organiser                                                    |
| `AlreadyStarted`  | 409    | After the start, the organiser ends the booking instead              |

Behind it: `BookingAccessService.GetAccess`, then `BookingService.TryCancelBooking`.

### `GET /api/bookings`

My bookings. It takes `tab` (`Upcoming`, the default, or `Past`) and `search`, which matches the title, the room name or the course code.

```json
{
  "bookings": [
    { "bookingId": 7, "title": "Exam revision", "roomName": "A-204", "campus": "Willow Campus", "startUtc": "2026-11-23T13:00:00Z", "endUtc": "2026-11-23T15:00:00Z" }
  ]
}
```

- **Upcoming** lists the bookings that haven't ended, including one in progress, soonest first.
- **Past** lists the ended bookings, most recent first.
- The Invitations tab uses `GET /api/invitations`.

Behind it: `ProcessDueRelease` and `IBookingRepository.GetBookings`.

### The Dashboard

The Dashboard has no endpoint of its own. The client builds it from:

- `GET /api/me/profile` for the greeting;
- `GET /api/bookings`, for the first upcoming booking and the count;
- `GET /api/invitations`, for the first invitation and the count.

These are the same three queries Subapp 1's Dashboard uses.

## Activities and joining

Join a room, the activity preview, joining and rejoining, and the booking page's Members tab. They use `ActivityDiscoveryService` and `ParticipationService`, copied from Subapp 1, and need a token: as in Subapp 1, a guest signs in before Join a room.

### `GET /api/activities`

Join a room's search: Public activities that haven't ended and overlap the chosen window.

| Query field                                            | Example                    | Note                                                                            |
| ------------------------------------------------------ | -------------------------- | ------------------------------------------------------------------------------- |
| `date`                                                 | `2026-11-23`               | Required. A campus date, today or later                                         |
| `start`, `end`                                         | `14:00`, `22:00`           | Required. Campus times from the 30-minute lists                                 |
| `programme`, `course`                                  | `Bachelor in IT`, `IT2200` | Optional. Without `programme`, activities with any programme or none are listed |
| `campus`, `building`, `floor`, `minSeats`, `equipment` |                            | Optional, as for `GET /api/rooms`                                               |

```json
{
  "activities": [
    {
      "bookingId": 12,
      "title": "Web development practice",
      "roomName": "A-206",
      "campus": "Willow Campus",
      "building": "Building A",
      "floor": 2,
      "startUtc": "2026-11-23T14:00:00Z",
      "endUtc": "2026-11-23T16:00:00Z",
      "activityProgramme": "Bachelor in IT",
      "courseCode": "IT2200",
      "seatsReserved": 4,
      "capacity": 8,
      "isMember": false
    }
  ]
}
```

- The activities come soonest first. Private bookings and campus blocks never appear.
- A full activity is still listed, because a seat may free up.
- `seatsReserved` counts the members and the unexpired invitations, with the organiser counted once.
- `isMember` is true when the student organises the booking or is or was a member. The card then opens the booking page instead of the preview.
- Each filter is applied as sent, as for `GET /api/rooms`. An unknown programme, or a course from another programme, gives an empty list.

| Case                                                                                                     | Status | Body                                     |
| -------------------------------------------------------------------------------------------------------- | ------ | ---------------------------------------- |
| The activities                                                                                           | 200    | As above                                 |
| A missing, past or unreadable date, a time that isn't on the lists, or an end that isn't after the start | 400    | `InvalidFields`, as for `GET /api/rooms` |

Behind it: `ProcessDueRelease`, `ActivityDiscoveryService.SearchActivities`, and `IBookingRepository.GetBookings` for `isMember`.

### `GET /api/activities/{id}`

The activity preview before joining. As in Subapp 1, it shows no members, chat or description.

```json
{
  "bookingId": 12,
  "title": "Web development practice",
  "roomName": "A-206",
  "campus": "Willow Campus",
  "building": "Building A",
  "floor": 2,
  "startUtc": "2026-11-23T14:00:00Z",
  "endUtc": "2026-11-23T16:00:00Z",
  "activityProgramme": "Bachelor in IT",
  "courseCode": "IT2200",
  "seatsReserved": 4,
  "capacity": 8,
  "isFull": false,
  "status": "Open",
  "studentStatus": null,
  "organiserName": null
}
```

- `status` is `Open`, `Ended` or `Released`. A released booking ended at its attendance deadline because too few members checked in. An ended or released activity can't be joined, and the client shows Subapp 1's closed page.
- `studentStatus` is the student's own place: `null`, `Joined`, `CheckedOut` or `Invited`. While `status` is `Open`, the client opens the booking page for `Joined` and `CheckedOut`, and the invitation preview for `Invited`, as in Subapp 1. An ended or released activity shows the closed page whatever the student's place.
- `organiserName` is only filled in while `studentStatus` is `Invited`, for the invitation preview. Otherwise it is `null`, because Subapp 1's activity preview names no organiser. For an invited student, `null` means the organiser has deleted their account.

| Case                                                                                          | Status | Body                                                     |
| --------------------------------------------------------------------------------------------- | ------ | -------------------------------------------------------- |
| The preview                                                                                   | 200    | As above                                                 |
| Unknown, a campus block, or Private without the student organising it or having a place in it | 404    | `BookingNotFound`. An expired invitation gives no access |

Behind it: `ActivityDiscoveryService.GetActivityPreview`, `IBookingRepository.FindBookingWithOrganiser` for `status` and `organiserName`, and Subapp 1's rule for a release: the booking ended 15 minutes after its start.

### `POST /api/bookings/{id}/join`

Joins a Public activity, or rejoins a booking the student checked out of. No body. Join activity on the preview and Rejoin on the booking page's attendance card both use it.

| Result            | Status | Body                                                               |
| ----------------- | ------ | ------------------------------------------------------------------ |
| `Joined`          | 200    | `{ "result": "Joined" }`                                           |
| `Rejoined`        | 200    | `{ "result": "Rejoined" }`                                         |
| `AlreadyMember`   | 200    | `{ "result": "AlreadyMember" }`. Nothing changes                   |
| `AlreadyInvited`  | 409    | The client opens the invitation preview, where the student accepts |
| `Full`            | 409    | The client reloads the preview, which then shows it as full        |
| `Conflict`        | 409    | The student is in another booking at that time                     |
| `BookingClosed`   | 409    | The booking has ended or was released                              |
| `BookingNotFound` | 404    | Also for a Private booking the student has no place in             |

The checks and the join run in one transaction, so two students can't both take the last seat. Behind it: `ParticipationService.TryJoinBooking`.

### `GET /api/bookings/{id}/members`

The booking page's Members tab.

```json
{
  "seatsReserved": 3,
  "capacity": 6,
  "members": [
    { "name": "Kari Nordmann", "role": "Organiser", "isYou": true },
    { "name": "Jonas Larsen", "role": "Member", "isYou": false }
  ],
  "invited": [
    { "name": "Sara Adams" }
  ],
  "canInvite": true
}
```

- `members` lists the joined members: the organiser first, then in the order they joined. `isYou` marks the student's own row.
- `invited` lists the invitations that still hold a seat, in the order they were sent.
- Checked-out members, expired invitations and deleted accounts aren't listed.
- `canInvite` is true for the organiser until the booking ends, and shows Invite students.

| Case                                                     | Status | Body              |
| -------------------------------------------------------- | ------ | ----------------- |
| The members                                              | 200    | As above          |
| Unknown, a campus block, or Private without a membership | 404    | `BookingNotFound` |
| A pending invitee, or a non-member of a Public booking   | 403    | `AccessDenied`    |

Behind it: `ProcessDueRelease`, `BookingAccessService.GetAccess`, `IParticipantRepository.GetParticipantsForBooking`, and `ParticipationRules.HoldsSeat` and `IsExpiredInvitation`.

## Chat

The booking page's Chat tab. These endpoints use `MessageService`, copied from Subapp 1, and need a token. Messages are plain text, and the client shows them as text, never as HTML.

### `GET /api/bookings/{id}/messages`

The chat as this student may see it. A due release is processed first, so the chat can come back already ended.

```json
{
  "access": "CanWrite",
  "messages": [
    {
      "messageId": 31,
      "senderName": "Kari Nordmann",
      "isMine": true,
      "content": "See you at two",
      "sentUtc": "2026-11-23T12:40:00Z",
      "editedUtc": null,
      "canChange": true
    }
  ]
}
```

- `access` is `CanWrite`, `ReadOnlyCheckedOut` or `ReadOnlyEnded`. With `CanWrite` the client shows the composer. With the read-only values it shows Subapp 1's notice instead: the student checked out, or the booking has ended.
- `messages` come oldest first, with equal times in the order they were saved.
- `senderName` is `null` when the sender has deleted their account, and the client shows "Deleted user".
- `canChange` is true on the student's own messages while they can write. It shows Edit and Delete.

| Case                                                     | Status | Body              |
| -------------------------------------------------------- | ------ | ----------------- |
| The chat                                                 | 200    | As above          |
| Unknown, a campus block, or Private without a membership | 404    | `BookingNotFound` |
| A pending invitee, or a non-member of a Public booking   | 403    | `AccessDenied`    |

Behind it: `MessageService.GetChat`.

### `POST /api/bookings/{id}/messages`

Sends a message.

```json
{ "content": "See you at two" }
```

The text is trimmed, and a line break counts as one character. It must not be blank, and it has at most 500 characters. A missing `content` counts as blank.

| Result                       | Status | Body                                                                                      |
| ---------------------------- | ------ | ----------------------------------------------------------------------------------------- |
| `Sent`                       | 201    | The new message, as in the list, with `Location: /api/bookings/{id}/messages/{messageId}` |
| `Blank`, `TooLong`           | 400    | A field error on `content`, with Subapp 1's text                                          |
| `CheckedOut`, `BookingEnded` | 409    | The client reloads the chat, which is now read-only                                       |
| `AccessDenied`               | 403    | Not a member                                                                              |
| `BookingNotFound`            | 404    |                                                                                           |

Behind it: `MessageService.TrySendMessage`, then the saved message from `GetChat`.

### `PUT /api/bookings/{id}/messages/{messageId}`

Edits the student's own message. The body and text rules are as for sending. A message can't be edited to blank; Delete removes it instead.

| Result                               | Status | Body                                                |
| ------------------------------------ | ------ | --------------------------------------------------- |
| `Edited`                             | 200    | The edited message, as in the list                  |
| `Blank`, `TooLong`                   | 400    | A field error on `content`                          |
| `CheckedOut`, `BookingEnded`         | 409    | The client reloads the chat, which is now read-only |
| `AccessDenied`                       | 403    | Someone else's message, or not a member             |
| `MessageNotFound`, `BookingNotFound` | 404    |                                                     |

Behind it: `MessageService.TryEditMessage`, then the saved message from `GetChat`.

### `DELETE /api/bookings/{id}/messages/{messageId}`

Deletes the student's own message for everyone.

| Result                               | Status | Body                                                |
| ------------------------------------ | ------ | --------------------------------------------------- |
| `Deleted`                            | 204    |                                                     |
| `CheckedOut`, `BookingEnded`         | 409    | The client reloads the chat, which is now read-only |
| `AccessDenied`                       | 403    | Someone else's message, or not a member             |
| `MessageNotFound`, `BookingNotFound` | 404    | A second delete of the same message is 404 too      |

Behind it: `MessageService.TryDeleteMessage`.

## Invitations

Inviting students on the booking form and the Members tab, the student suggestions, the invitation preview, Accept and Decline, and the invitation list. They use `BookingService` and `ParticipationService`, copied from Subapp 1, and need a token. An invitation reserves a seat until it expires: at the start if it was sent before the start, otherwise when the booking ends.

### `POST /api/bookings/invitees/check`

Add under Invite students on the booking form. It checks the list without saving anything. The client keeps the list in the form state, and `POST /api/bookings` sends the invitations with the booking.

```json
{ "roomId": 1, "invitees": ["kari@alderwick.edu", "jonas@alderwick.edu"] }
```

`invitees` is the list so far with the typed email last, so a student added twice is caught. If Review booking is pressed with an email still in the field, the client adds it with this check first, as Subapp 1 does.

Spaces around each email are removed, as in Subapp 1's Add, and the answer gives each email without them.

| Case                                                             | Status | Body                                                                                                                           |
| ---------------------------------------------------------------- | ------ | ------------------------------------------------------------------------------------------------------------------------------ |
| Everyone can be invited                                          | 200    | `{ "invitees": [{ "email": "kari@alderwick.edu", "name": "Kari Nordmann" }] }`, with the names for the list and Review booking |
| A student isn't registered, is listed twice, or is the organiser | 400    | `InvalidInvitees`, with a field error on each, such as `invitees[1]`                                                           |
| Everyone, the organiser included, doesn't fit in the room        | 400    | `TooManyInvitees`, with a field error on `invitees`. Checked only when no invitee is refused                                   |
| Unknown room                                                     | 404    | `NotFoundRoom`                                                                                                                 |

Behind it: `BookingService.CheckInvitees`, Subapp 1's seat rule, and the names from `IStudentRepository.FindStudentByEmail`.

### `POST /api/bookings/{id}/invitations`

Invite students on the Members tab. Only the organiser can do this, until the booking ends.

```json
{ "email": "sara@alderwick.edu" }
```

| Result                            | Status | Body                                                                                                                  |
| --------------------------------- | ------ | --------------------------------------------------------------------------------------------------------------------- |
| `Invited`                         | 201    | The Members tab, as from `GET /api/bookings/{id}/members`, with `Location: /api/bookings/{id}/members`                |
| `InvalidFields`                   | 400    | A field error on `email`: empty, or not an email address                                                              |
| `StudentNotFound`                 | 400    | A field error on `email`                                                                                              |
| `AlreadyMember`, `AlreadyInvited` | 409    | The client shows Subapp 1's text under the field. A student who checked out counts as a member and rejoins instead    |
| `Full`                            | 409    | The client shows Subapp 1's text under the field                                                                      |
| `BookingClosed`                   | 409    | The booking has ended or was released. The client shows Subapp 1's banner and reloads the tab without Invite students |
| `AccessDenied`                    | 403    | Not the organiser                                                                                                     |
| `BookingNotFound`                 | 404    | Also for a Private booking the student has no place in                                                                |

The checks and the invitation run in one transaction, so two invitations can't both take the last seat. Behind it: `ParticipationService.TryInviteStudent`, then the members as for `GET`.

### `GET /api/bookings/invitees/suggestions`

The suggestion menu under Invite students, on the booking form and the Members tab. Allows 30 a minute per account, so the client asks after a pause in typing, as Subapp 1 does after 300 ms. Above the limit, the menu stays closed instead of showing "Too many attempts", as in Subapp 1, and the field still takes a full email. The typed text is never logged.

| Query field | Example              | Note                                                                                   |
| ----------- | -------------------- | -------------------------------------------------------------------------------------- |
| `q`         | `kar`                | The typed text. Fewer than 3 characters gives an empty list, so the client waits for 3 |
| `bookingId` | `7`                  | From the Members tab: a booking the student organises                                  |
| `added`     | `kari@alderwick.edu` | From the booking form: the emails already on the list, one `added` each                |

```json
{ "students": [{ "name": "Kari Nordmann", "email": "kari@alderwick.edu" }] }
```

- At most 5 students whose email starts with the typed text, sorted by email.
- The signed-in student and the `added` emails are left out. With `bookingId`, so are its members, students who checked out and students with an unexpired invitation, and an ended booking gives an empty list.
- Choosing a student only fills in the email. Add and Invite still check the student.

| Case                                                               | Status | Body                            |
| ------------------------------------------------------------------ | ------ | ------------------------------- |
| The students                                                       | 200    | As above. The list may be empty |
| `bookingId` is unknown, a campus block, or Private without a place | 404    | `BookingNotFound`               |
| `bookingId` is a booking the student can see but doesn't organise  | 403    | `AccessDenied`                  |

Behind it: `BookingAccessService.GetAccess` for `bookingId`, then `ParticipationService.SuggestInvitees`.

### `GET /api/invitations`

The My bookings Invitations tab and the Dashboard's invitations. It takes `search`, which matches the title or the room name, as for `GET /api/bookings`.

```json
{
  "invitations": [
    { "bookingId": 7, "title": "Exam revision", "organiserName": "Kari Nordmann", "roomName": "A-204", "campus": "Willow Campus", "startUtc": "2026-11-23T13:00:00Z", "endUtc": "2026-11-23T15:00:00Z" }
  ]
}
```

- Only invitations that can still be answered, soonest first.
- `organiserName` is `null` when the organiser has deleted their account, and the client shows "Deleted user".
- A card has enough data for the Decline dialog, so the client doesn't need to load the preview first.

Behind it: `ParticipationService.GetActiveInvitations`, which processes a due release first.

### The invitation preview

There's no endpoint of its own, as in Subapp 1. The client uses `GET /api/activities/{id}`. When `studentStatus` is `Invited`, it shows the invitation preview with Accept invitation and Decline invitation. That response then also gives `organiserName`, for the decline dialog and the expired banner.

### `POST /api/bookings/{id}/invitation/accept`

Accept invitation. No body. The service looks up the signed-in student's own invitation, so nobody can answer someone else's.

| Result                                  | Status | Body                                                                                                                                   |
| --------------------------------------- | ------ | -------------------------------------------------------------------------------------------------------------------------------------- |
| `Accepted`                              | 200    | `{ "result": "Accepted" }`. The client opens the booking page with Subapp 1's notice                                                   |
| `AlreadyMember`                         | 200    | `{ "result": "AlreadyMember" }`. Nothing changes                                                                                       |
| `Conflict`                              | 409    | The student is in another booking at that time. The preview stays, with Subapp 1's banner                                              |
| `InvitationExpired`                     | 409    | It ran out at the start and has been removed. The client shows Subapp 1's expired banner, which names the start time and the organiser |
| `BookingClosed`                         | 409    | The booking has ended or was released. `bookingStatus` says which: `Ended` or `Released`                                               |
| `InvitationNotFound`, `BookingNotFound` | 404    |                                                                                                                                        |

Accepting keeps the seat the invitation already holds, so the seats aren't counted again. The checks run in one transaction. Behind it: `ParticipationService.TryAcceptInvitation`.

### `DELETE /api/bookings/{id}/invitation`

Decline invitation, from the preview's dialog, the Dashboard or the Invitations tab. It removes the invitation, which frees the seat, and the organiser can invite the student again.

| Result                                  | Status | Body                                                                                                                        |
| --------------------------------------- | ------ | --------------------------------------------------------------------------------------------------------------------------- |
| `Declined`                              | 204    |                                                                                                                             |
| `InvitationExpired`                     | 409    | It had already run out. It's removed all the same, and the client shows the expired banner instead of "Invitation declined" |
| `AlreadyMember`                         | 409    | The student has already accepted. The client opens the booking page                                                         |
| `BookingClosed`                         | 409    | As for accept                                                                                                               |
| `InvitationNotFound`, `BookingNotFound` | 404    | A second decline is 404 too                                                                                                 |

Behind it: `ParticipationService.TryDeclineInvitation`.

## Attendance and ending

The attendance card on the booking page's Overview, check-in, check-out and End booking. They use `AttendanceService`, copied from Subapp 1, and need a token. Check-in opens 15 minutes before the start. On a booking with attendance rules, 2 members must be checked in together by 15 minutes after the start, or the room is released. Rejoin on the card uses `POST /api/bookings/{id}/join`.

### The attendance card

`GET /api/bookings/{id}` includes the card as `attendance`, worked out for the signed-in student:

```json
{
  "state": "CheckedIn",
  "checkedInCount": 1,
  "membersNeeded": 1,
  "deadlineUtc": "2026-11-23T13:15:00Z",
  "checkInOpensUtc": "2026-11-23T12:45:00Z",
  "openAttendanceId": 41,
  "checkedOutUtc": null,
  "checkedOutAutomatically": false,
  "checkOut": { "endsBooking": true, "nextOrganiserName": null }
}
```

- `checkedInCount` is the number of members checked in now.
- `membersNeeded` is how many more members must check in by `deadlineUtc` to keep the room: 2 or 1, until the deadline passes. Otherwise it is `null`.
- `deadlineUtc` is `null` for a booking without attendance rules, such as the sample bookings.
- `openAttendanceId` is the student's check-in while `state` is `CheckedIn`. Check-out sends it back.
- `checkOut` describes the check-out dialog while `state` is `CheckedIn`, and is otherwise `null`. `endsBooking` is true when fewer than 2 members would stay checked in. `nextOrganiserName` names who becomes the organiser when the organiser checks out.
- `attendance` is `null` when there is no card to show, as in Subapp 1.

| `state`        | Subapp 1's card                                | The client uses                                                                                                          |
| -------------- | ---------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------ |
| `Upcoming`     | "Your booking is upcoming"                     | `membersNeeded` and `deadlineUtc`, or `checkInOpensUtc` when `membersNeeded` is `null`                                   |
| `CheckInOpen`  | "Check-in is open", with Check in              | `membersNeeded` and `deadlineUtc`, or the end time when `membersNeeded` is `null`                                        |
| `NotCheckedIn` | "You’re not checked in", with Check in         | The end time                                                                                                             |
| `CheckedIn`    | "You’re checked in", with Check out            | `membersNeeded` and `deadlineUtc`, or `checkedInCount` and the end time. `openAttendanceId` and `checkOut` for Check out |
| `CheckedOut`   | "You checked out at …", with Rejoin            | `checkedOutUtc`                                                                                                          |
| `Ended`        | "This booking has ended", at its scheduled end | The end time                                                                                                             |
| `EndedEarly`   | "This booking has ended", early                |                                                                                                                          |
| `Released`     | "The room was released"                        | `deadlineUtc`, and `checkedOutAutomatically` when the release checked the student out                                    |

Behind it: `ProcessDueRelease` first, then `IParticipantRepository.FindParticipation`, `IAttendanceRepository.GetAttendanceForBooking`, and Subapp 1's card rules. A release is recorded as ending exactly at the deadline, which tells it apart from an early end.

### `POST /api/bookings/{id}/check-in`

Check in. No body. Only the organiser or a member can do this, while the room is free.

| Result             | Status | Body                                                                                                        |
| ------------------ | ------ | ----------------------------------------------------------------------------------------------------------- |
| `Success`          | 200    | `{ "result": "Success" }`. The client reloads the booking and shows "You checked in"                        |
| `AlreadyCheckedIn` | 200    | `{ "result": "AlreadyCheckedIn" }`. Nothing changes                                                         |
| `TooEarly`         | 409    | The client shows Subapp 1's banner with `checkInOpensUtc`                                                   |
| `RoomOccupied`     | 409    | The room is still in use. The client shows Subapp 1's banner with the room's name                           |
| `BookingClosed`    | 409    | The client reloads the booking, and the card says how it ended                                              |
| `NotMember`        | 409    | The student checked out after the page loaded. The client shows Subapp 1's "out of date" banner and reloads |
| `AccessDenied`     | 403    | A pending invitee, or a non-member of a Public booking                                                      |
| `BookingNotFound`  | 404    | Also for a Private booking the student has no place in                                                      |

The checks and the check-in run in one transaction. Behind it: `BookingAccessService.GetAccess`, then `AttendanceService.TryCheckIn`.

### `POST /api/bookings/{id}/check-out`

Check out, from the dialog. The client reloads the booking before opening the dialog, so it describes who is checked in now, as Subapp 1's does.

```json
{ "attendanceId": 41 }
```

`attendanceId` is the card's `openAttendanceId`, so an old page can't close a later check-in. In the same transaction, the booking ends for everyone if fewer than 2 members stay checked in. If the organiser leaves, the checked-in member who joined first becomes the organiser.

| Result                          | Status | Body                                                                                                                                                                                                                                                                           |
| ------------------------------- | ------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `Success`                       | 200    | `{ "result": "Success", "newOrganiserName": "Jonas Larsen" }`. `newOrganiserName` is given when the organiser handed the booking over, for the checked-out card's "… is now the organiser". Otherwise it is `null`. The client reloads the booking and shows "You checked out" |
| `InvalidFields`                 | 400    | `attendanceId` is missing                                                                                                                                                                                                                                                      |
| `NoOpenAttendance`, `NotMember` | 409    | A second press, or a page that showed an earlier check-in. The client shows Subapp 1's "out of date" banner and reloads                                                                                                                                                        |
| `BookingClosed`                 | 409    | The client reloads the booking, and the card says how it ended                                                                                                                                                                                                                 |
| `AccessDenied`                  | 403    | A pending invitee, or a non-member of a Public booking                                                                                                                                                                                                                         |
| `BookingNotFound`               | 404    |                                                                                                                                                                                                                                                                                |

Behind it: `BookingAccessService.GetAccess`, then `AttendanceService.TryCheckOut`.

### `POST /api/bookings/{id}/end`

End booking, from the dialog. No body. Only the organiser can do this, from the start until the booking ends. Everyone still checked in is checked out, pending invitations are removed, and the room is free for others.

| Result                          | Status | Body                                                                |
| ------------------------------- | ------ | ------------------------------------------------------------------- |
| `Ended`                         | 204    | The client reloads the booking and shows "Booking ended"            |
| `AlreadyEnded`, `BookingClosed` | 409    | The client reloads the booking, and the card says how it ended      |
| `NotStarted`                    | 409    | The client shows Subapp 1's banner, with its link to Cancel booking |
| `AccessDenied`                  | 403    | Not the organiser, for example after a handover                     |
| `BookingNotFound`               | 404    |                                                                     |

Behind it: `BookingAccessService.GetAccess`, then `AttendanceService.TryEndBooking`.
