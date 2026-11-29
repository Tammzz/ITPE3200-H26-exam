# Alderwick Study Spaces

A responsive website where students book campus group rooms, join open study sessions and coordinate through chat. Exam project for ITPE3200 H26.

The project has two subapps with the same features. Each runs on its own, with its own database and sample data.

| Subapp   | Folders                                   | Architecture                                                                                       |
| -------- | ----------------------------------------- | -------------------------------------------------------------------------------------------------- |
| Subapp 1 | `Subapp-1/`, with `Subapp-1.Tests/`       | ASP.NET Core 10 MVC with server-rendered Razor views, Entity Framework Core with SQLite and Identity with cookie sign-in |
| Subapp 2 | `Subapp-2/api/` and `Subapp-2/client/`    | ASP.NET Core 10 Web API with Identity and JWT sign-in, and a React client in TypeScript built with Vite |

Subapp 1 keeps the grayscale design and Subapp 2 has the colour palette, so the two show the design before and after the colour pass. Layout, wording and behaviour are the same.

## Prerequisites

| Part     | Technology                                                                                    |
| -------- | --------------------------------------------------------------------------------------------- |
| Runtime  | .NET 10 SDK for Subapp 1 and the Subapp 2 API (check with `dotnet --list-sdks`)               |
| Client   | Node.js 20.19 or later, or 22.12 or later, with npm, for the Subapp 2 client (check with `node --version`) |
| Data     | Entity Framework Core with SQLite. Each app creates its database and runs its migrations at startup |
| Styling  | Tailwind CSS v4. Subapp 1's built CSS is included, so Subapp 1 needs no Node.js               |
| Logging  | Serilog, to the console and a `Logs/` folder beside each app                                  |
| Browsers | Current Chrome, Edge, Firefox and Safari                                                      |

## Install and run

Run each command from the project root, the folder that holds this README.

### Subapp 1

```powershell
cd Subapp-1
dotnet run
```

`dotnet run` restores the packages, builds the app and starts it at http://localhost:5242. Stop it with Ctrl+C.

For HTTPS, run `dotnet dev-certs https --trust` once, then start with `dotnet run --launch-profile https`. Use the HTTPS address (https://localhost:7143) in Safari: the sign-in cookie is always marked Secure, and Safari does not send it to http://localhost. Chrome, Edge and Firefox accept it on either address.

The first start creates the database `Subapp-1/BookingRoom.db` with sample rooms, bookings and the default accounts. Times are stored in UTC and shown in campus time (Europe/Oslo).

To start again with fresh sample data, stop the app, delete the database files in `Subapp-1` and run it again:

```powershell
Remove-Item -LiteralPath BookingRoom.db, BookingRoom.db-shm, BookingRoom.db-wal -ErrorAction SilentlyContinue
```

On macOS and Linux: `rm -f BookingRoom.db BookingRoom.db-shm BookingRoom.db-wal`.

### Subapp 1 unit tests

```powershell
cd Subapp-1.Tests
dotnet test
```

The 12 backend unit tests, six positive and six negative, use xUnit with NSubstitute substitutes, so they never touch a database. `dotnet build` in `Subapp-1` builds them too, because `RoomBooking.slnx` includes the test project.

### Subapp 2 API

```powershell
cd Subapp-2/api
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48)))
dotnet run --launch-profile https
```

The `user-secrets` line is needed only once. It gives the API a random key for signing its sign-in tokens, stored in your user profile and never in the project. Without it, the API stops at startup and says so. On macOS and Linux, use `dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"` instead.

The API starts at https://localhost:7038, the address the client calls. Run `dotnet dev-certs https --trust` once, if you haven't already for Subapp 1.

The first start creates the API's own database, `Subapp-2/api/BookingRoomApi.db`, with the same sample rooms, bookings and default accounts as Subapp 1. To start again with fresh sample data, stop the API and delete `BookingRoomApi.db` and its `-shm` and `-wal` files in `Subapp-2/api`.

#### Trying the API

While the API runs, open https://localhost:7038/scalar. Scalar lists every endpoint with its request and response types and lets you send test requests. It reads the OpenAPI document at https://localhost:7038/openapi/v1.json.

Registration, sign-in and the room and option endpoints need no token. To try the others:

1. Open `POST /api/account/login` and send a default account, for example `{ "email": "student-01@alderwick.edu", "password": "tst123.stalder!" }`.
2. Copy `token` from the response.
3. On each other request, add the header `Authorization: Bearer <token>`. Without it the API answers 401.

### Subapp 2 client

Start the API first, then, in a second terminal:

```powershell
cd Subapp-2/client
npm install
npm run dev
```

`npm install` is needed only the first time. The client opens at http://localhost:5173, the only address the API accepts calls from, so keep that port free. It calls the API at https://localhost:7038.

`npm run build` checks the types, runs ESLint and builds the client. Any warning fails it.

## Default accounts

Every default account uses the password tst123.stalder!

| Student      | Email                    | Password        |
| ------------ | ------------------------ | --------------- |
| Miya Cruz    | student-01@alderwick.edu | tst123.stalder! |
| Alex Chen    | student-02@alderwick.edu | tst123.stalder! |
| Idris Bayan  | student-03@alderwick.edu | tst123.stalder! |
| Jonas Larsen | student-04@alderwick.edu | tst123.stalder! |
| Sara Adams   | student-05@alderwick.edu | tst123.stalder! |

A visitor who isn't signed in gets a landing page and can browse Book a room and the room pages. The Dashboard, Join a room, My bookings, the booking and invitation pages and My profile need sign-in.

## Project structure

```text
├── Subapp-1/               Subapp 1: the ASP.NET Core MVC app
│   ├── Controllers/        MVC actions
│   ├── Models/             Domain entities: Room, Booking, Student, BookingParticipant, BookingAttendance and Message
│   ├── ViewModels/         Input and display models for the views
│   ├── Views/              Razor views, the shared layout and partials
│   ├── DAL/                Database context, repositories and sample data
│   ├── Service/            Booking, participation, account and profile rules
│   ├── Helpers/            Shared rules, such as campus-time conversion and session checks
│   ├── Migrations/         EF Core schema migrations
│   ├── Data/               Common-password list and its source
│   ├── Styles/             Tailwind source with the design tokens
│   ├── wwwroot/            Built CSS, scripts, validation libraries, icons and fonts
│   └── Program.cs          Startup: services, Identity, logging and routing
├── Subapp-1.Tests/         Subapp 1 backend unit tests (xUnit and NSubstitute)
└── Subapp-2/               Subapp 2: the same product with a React client and a separate .NET API
    ├── api/                ASP.NET Core Web API, with Subapp 1's backend copied in
    │   ├── Controllers/    API controllers and their shared base class
    │   ├── DTOs/           Request and response types. Entities are never returned
    │   ├── Models/         Domain entities, as in Subapp 1
    │   ├── DAL/            Database context, repositories and sample data, as in Subapp 1
    │   ├── Service/        Business rules, as in Subapp 1, with JWT sign-in in the account service
    │   ├── Migrations/     EF Core schema migrations
    │   ├── Helpers/        Shared rules, plus the status mapping, error answers and UTC time handling
    │   ├── Data/           Common-password list and its source
    │   └── Program.cs      Startup: services, Identity, JWT, JSON, OpenAPI, CORS and logging
    └── client/             React client (Vite and TypeScript)
        ├── public/         Fonts, the icon sprite, floor plans and the favicon
        └── src/            Pages by feature, the API service layer, generated API types and shared components
```
