# Spec 02: Accounts and authentication

Owners:

* @Bhavan — [S02T01](#s02t01)
* @Tammzz — [S02T02](#s02t02), [S02T03](#s02t03)

Status: In progress

Branches: `feature/api-jwtauth` (@Bhavan) supplied JWT sign-in and the account and profile endpoints ([S02T01](#s02t01)). `feature/client` (@Tammzz) is planned

Integration: JWT sign-in and the account and profile endpoints merged to `main` through PR #46 at `c58aa0a`

Outstanding: The thin slice and the account pages ([S02T02](#s02t02), [S02T03](#s02t03)). See [Work](#work)

## Scope

Sign-in with JWT, registration, profiles, password changes and account deletion in Subapp 2. The thin slice ([S02T02](#s02t02)) comes first in the build order and proves the whole setup before any feature is built. The account rules are Subapp 1's, in [Phase 02 spec 03](../phase-02/03-accounts-profiles.md).

## Requirements and contracts

### Authentication and account endpoints (S02T01)

- `AddIdentityCore` with JWT bearer as the default scheme, so `[Authorize]` reads the token and never a cookie.
- Tokens are valid for 8 hours, with no refresh tokens. The signing key is at least 32 bytes and comes from user secrets or an environment variable, never from the repository. The issuer, audience and lifetime are in settings.
- The token check runs when each token is read: the account exists, its security stamp matches the token and the Student exists. Sign-out, password changes and account deletion change the security stamp, so they end sessions on every device, as in Subapp 1.
- `AccountService` sign-in returns a token. `CheckPasswordSignInAsync` keeps the lockout. Registration and password changes keep their rules and messages. The rate limits for sign-in and registration still apply.
- `CurrentStudentService` reads the student from the token. A request without a valid token gets 401.
- Endpoints: `POST /api/account/register`, `/login` and `/logout`, `GET` and `PUT /api/me/profile`, `PUT /api/me/password`, `DELETE /api/me`, and `GET /api/options/profile` for the registration and profile forms. Register signs the student in and returns a token. Deletion uses `TryDeleteProfile` and its blockers.

### Thin slice (S02T02)

A sign-in page gets a token, keeps it in `localStorage` and calls one protected endpoint, such as the profile. It proves JWT, CORS with `VITE_API_URL`, ProblemDetails field errors, a UTC date shown in campus time and the generated types before other pages are built. An auth context holds the signed-in student, protected routes send a signed-out student to Sign in and back to the page they asked for, and an expired or rejected token signs the student out.

### Account and profile pages (S02T03)

Registration, the profile and its editing, password change, account deletion with its blocked states, and sign-out. They follow the approved account designs and Subapp 1's wording. User text is never rendered as HTML.

## Work

- [X] <a id="s02t01"></a> 🟢 **S02T01** — Add JWT authentication, the token check and the account and profile endpoints (depends on [S01T01](01-foundation.md#s01t01))
- [ ] <a id="s02t02"></a> 🟠 **S02T02** — Build the thin slice: sign-in, the auth context, protected routes and one protected call (depends on [S01T03](01-foundation.md#s01t03), [S02T01](#s02t01))
- [ ] <a id="s02t03"></a> 🟠 **S02T03** — Build the registration, profile, password and account deletion pages (depends on [S02T02](#s02t02))

## Checks

- [X] A request without a token, with an expired token or after sign-out gets 401. A password change or account deletion ends the session on another device. Result: on a throwaway database, requests got 401 with no token, with an expired token (a 0-hour lifetime for that test run) and with a token used after sign-out. After a password change, and after an account deletion, a second token for the same account got 401 too
- [X] Lockout after five failed sign-ins and the sign-in and registration limits still apply. Result: the fifth wrong password got 409 `LockedOut`, and so did the right password straight after. A fourth sign-in or registration within a minute got 429 with `Retry-After: 60`
- [X] No signing key is committed: it comes from user secrets or an environment variable. Result: the key is set with `dotnet user-secrets`, and a search of every commit on every branch and of the tracked files found it nowhere. Without a key, the API stops at startup with the README's command
- [ ] A booking time shows in campus time in the browser, and a field error from the API appears under its field
- [ ] The account journeys work at 390, 768 and 1440px, with keyboard use, visible focus, screen-reader feedback and 200% zoom
- [ ] Independent owner review, testing and debugging
