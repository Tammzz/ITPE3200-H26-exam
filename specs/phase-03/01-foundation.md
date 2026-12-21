# Spec 01: Foundation and API contract

Owners:

* @Bhavan — [S01T01](#s01t01), [S01T02](#s01t02)
* @Tammzz — [S01T03](#s01t03)

Status: Implemented

Branches: `feature/api` (@Bhavan) supplied the API project ([S01T01](#s01t01)) and the API contract ([S01T02](#s01t02)). `feature/client` (@Tammzz) supplied the client project ([S01T03](#s01t03))

Integration: The API project and the contract's first part merged to `main` through PR #44 at `36b2b3d`, and the full contract through PR #45 at `88a0c1b`. The client project merged through PR #53

Outstanding: None

## Scope

Set up the two halves of Subapp 2 and agree how they talk to each other, so every feature spec can build on them. Follows the [Phase 03 plan](../../docs/planning/phase-03.md): its technical decisions, what comes over from Subapp 1 and the status mapping. Feature endpoints and pages belong to specs 02–07.

## Requirements and contracts

### API project (S01T01)

- `Subapp-2/api`: an ASP.NET 10 Web API that runs on its own. Copy the Subapp 1 backend from `main` as listed under "What comes over from Subapp 1" in the plan: models, DAL (DbContext, migrations, seed, repositories, query helpers), services and results, the background release, rule helpers, the common-password list and settings.
- `Program.cs`: keep the Identity options, password validator, rate limits, Serilog, service registrations and the seed. Use `AddControllers` with enums as strings, `AddProblemDetails` and the OpenAPI document with Scalar in development. Drop the cookie, status-code pages and static assets. JWT authentication is added in [S02T01](02-accounts-authentication.md#s02t01).
- Database: its own SQLite file with the same migrations and seed. A fresh database migrates and seeds at startup, as in Subapp 1.
- CORS: one policy that allows only the Vite address and any header, without credentials.
- Dates: DTOs carry UTC with a `Z`. Mark dates read from SQLite as UTC when building DTOs.
- One shared place maps service results to status codes, as in the plan's table: success 200/201/204, not found or hidden 404, access denied 403, refusals such as clash, full or closed 409, field errors 400 as ValidationProblemDetails.
- The README gives the run command: `dotnet run` in `api`.

### API contract (S01T02)

A contract page, `specs/phase-03/api-contract.md`, lists every endpoint from the plan's API contract table with its request DTO, response DTO, possible results and status codes. It names the Subapp 1 service method behind each endpoint. Entities are never returned. @Tammzz reviews it for what the pages need. The OpenAPI document becomes its live version once the endpoints exist.

### Client project (S01T03)

- `Subapp-2/client`: Vite with React and TypeScript, React Router and ESLint, so `npm run build` fails on lint and type errors.
- Tailwind with Subapp 1's design tokens and DM Sans, so the client matches the approved Figma design.
- API service layer: one `fetch` wrapper that reads the API address from `VITE_API_URL`, adds the token, signs out on 401 while keeping the current page, and reads ProblemDetails into field errors. One service file per feature.
- Generated types: `schema.d.ts` from the API's OpenAPI document with openapi-typescript, with short aliases for the DTOs. If it causes trouble in the thin slice ([S02T02](02-accounts-authentication.md#s02t02)), switch to hand-written types.
- Campus time: the API returns UTC, and the client shows it in the campus time zone with `Intl.DateTimeFormat`. Forms send campus dates and times as they are, and the API converts them to UTC.
- App shell: the header and menu, the page layout and the Something went wrong, 404 and 403 pages.
- The README gives the run commands: `npm install`, then `npm run dev` in `client`.

## Work

- [X] <a id="s01t01"></a> 🟢 **S01T01** — Create the API project from the copied Subapp 1 backend, with its database, ProblemDetails, OpenAPI, CORS and the status mapping
- [X] <a id="s01t02"></a> 🟢 **S01T02** — Write the API contract: endpoints, DTOs, results and status codes
- [X] <a id="s01t03"></a> 🟢 **S01T03** — Create the client project with Tailwind tokens, the API service layer, generated types, campus-time helpers and the app shell

## Checks

- [X] `dotnet build` in `api` and `npm run build` in `client` finish with 0 warnings. Result: `dotnet build` in `api` finished with 0 warnings and 0 errors. `npm run build` in `client` runs the TypeScript check, ESLint with `--max-warnings 0` and the Vite build, and finished with no warnings or errors
- [X] A fresh database migrates and seeds, and the demo accounts and sample bookings match Subapp 1's. Result: on throwaway databases, a fresh API database and a fresh Subapp 1 database had the same schema (30 tables and indexes) and identical accounts, students, rooms and bookings (5, 5, 5 and 13). The 20 memberships and 12 messages differed only in seed-time timestamps, a few seconds apart. The startup log shows EF Core's three warnings about table rebuilds in migrations, the same as Subapp 1's
- [X] The OpenAPI document opens in Scalar, and the generated types build in the client. Result: `/openapi/v1.json` and `/scalar` answer 200. `npm run types` generated `src/api/schema.d.ts` from the running API without errors, and the account, profile and booking-list types built in the client. TypeScript is pinned to 5.9, because typescript-eslint and openapi-typescript don't support TypeScript 7 yet
- [X] A request from another origin than the Vite address is refused by CORS. Result: requests from `http://localhost:5173`, including the browser's pre-check for a PUT with a token and JSON, got the CORS headers, without credentials. Requests from `http://localhost:3000` got none
- [X] The contract covers every endpoint in the plan, and @Tammzz has reviewed it. Result: the [API contract](api-contract.md) describes all 37 endpoints named in specs 02–07. @Tammzz reviewed it, and it merged through PR #45
- [X] The client reads the API address from `VITE_API_URL`, and the browser accepts its calls. Result: in headless Edge on `http://localhost:5173`, the client signed in, loaded the profile and the booking list from the API on a throwaway database, and the API answered with the CORS header for the Vite address
- [X] The app shell matches the approved Figma design. Result: the client uses a copy of Subapp 1's `Styles/site.css`, with only its file paths changed, and the same fonts and icon sprite. Screenshots of My profile and the Dashboard at 1440px, and the menu and Create your account at 390px, matched their Figma masters, apart from the account data. The other states and widths were captured but not compared. Page not found, Access denied, Account unavailable and Something went wrong use Subapp 1's wording
- [X] Independent owner review, testing and debugging. Result: @Tammzz reviewed, tested and debugged the client task and @Bhavan the API tasks, by hand

### Hosted demo checks

- [X] Build the client with a test `VITE_API_URL`. TypeScript, ESLint and Vite passed, and the built bundle used the test URL. The Vercel JSON parsed and its rewrite matched `/rooms`.
- [X] Build and start both Docker images. The MVC landing page and `/api/options/locations` returned HTTP 200 locally. Both apps wrote SQLite files to their mounted volumes. MVC stored its sign-in keys on the volume, and the API returned the CORS header for the configured client origin.
- [X] Fix the API dependency warning and rebuild. The earlier Docker build reported `NU1903` for `Microsoft.Bcl.Cryptography` `10.0.2`, pulled in by `Microsoft.IdentityModel.Tokens`. The project now requires the patched `10.0.16` package. The Release build passed with 0 warnings and 0 errors, NuGet Audit reported no known vulnerable packages, and a clean Docker build included the patched version. The container created its default SQLite database and passed the health, CORS, registration, sign-in and protected profile checks. [Microsoft security advisory](https://github.com/dotnet/runtime/security/advisories/GHSA-jhxf-6qff-p2jg)
- [X] Check both public links. The MVC landing page, Vercel homepage and direct Vercel `/rooms` route returned HTTP 200. The API returned location data and allowed the Vercel origin. The frontend owner confirmed that the rooms loaded in the browser.
- [ ] Sign in, create a booking and check My bookings in each hosted app.

## Deployment settings

Deploy the React client on Vercel Hobby and the two .NET apps on Render Free. Keep the Render workspace without a payment method to avoid charges for bandwidth or build minutes beyond the free allowances. Render shares 750 free running hours per month across the workspace. Each service sleeps after 15 minutes without traffic and takes about a minute to wake. SQLite changes and MVC sign-in keys are lost when a service sleeps, restarts or redeploys. The booking release timer pauses while the service is asleep. Use fictional data for this demo. [Render Free limits](https://render.com/docs/free) · [Vercel Hobby](https://vercel.com/docs/plans/hobby)

The [README](../../README.md#live-demos) lists both public demo links. To set up another deployment, use `main` and import `Tammzz/ITPE3200-H26-exam` on both platforms. Use the repository owner's GitHub account for the Vercel import. [Vercel GitHub permissions](https://vercel.com/docs/git/vercel-for-github)

### 1. Create two free Render services

1. In the [Render dashboard](https://dashboard.render.com/), choose **New → Web Service**, connect GitHub and select the repository. Create the API first, then repeat for MVC. Use **Language → Docker**, **Branch → `main`**, **Region → Frankfurt** and **Instance Type → Free** for both. [Render creation fields](https://render.com/docs/your-first-deploy) · [Render regions](https://render.com/docs/regions)
2. Fill in the settings below. The service names are suggestions. Under **Advanced**, keep **Registry Credential** at **No credential** and **Docker Build Context Directory** at `.`. Leave **Docker Command** and **Pre-Deploy Command** blank. The Dockerfiles start the apps on port `10000`, and both apps run migrations at startup. You can also set the health path under **Settings → Health Checks** after creating the service. [Render Docker settings](https://render.com/docs/docker) · [Root directories](https://render.com/docs/monorepo-support) · [Health checks](https://render.com/docs/health-checks) · [Port binding](https://render.com/docs/web-services#port-binding)

| Field             | Subapp 2 API             | Subapp 1 MVC    |
| ----------------- | ------------------------ | --------------- |
| Name              | `alderwick-api`          | `alderwick-mvc` |
| Root Directory    | `Subapp-2/api`           | `Subapp-1`      |
| Dockerfile Path   | `./Dockerfile`           | `./Dockerfile`  |
| Health Check Path | `/api/options/locations` | `/`             |

3. Under **Environment Variables**, add `ASPNETCORE_ENVIRONMENT=Production` and `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` to both services. Render handles public HTTPS at its proxy and forwards the request scheme to ASP.NET Core. Keep the default SQLite paths and leave disk settings empty. [Render HTTPS](https://render.com/docs/web-services#connecting-from-the-public-internet) · [ASP.NET Core proxy setup](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0)
4. Add `Jwt__Key` on the API only. Run this in Windows PowerShell 5.1 or PowerShell 7, then paste the copied secret into the Render value field. Keep the same value across deploys.

   ```powershell
   $jwtBytes = New-Object byte[] 48
   $jwtRng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
   try {
       $jwtRng.GetBytes($jwtBytes)
       Set-Clipboard -Value ([Convert]::ToBase64String($jwtBytes))
   }
   finally {
       $jwtRng.Dispose()
   }
   ```

5. Click **Deploy Web Service** for each service. Once they are live, open the MVC `onrender.com` URL. For the API, open its `onrender.com` URL followed by `/api/options/locations` and check that it returns location data as JSON. Copy the API's base HTTPS URL for Vercel. [Render dashboard deploy](https://render.com/docs/your-first-deploy)

### 2. Create the Vercel Hobby project

1. Open [New Project](https://vercel.com/new) in your Hobby scope. Under **Import Git Repository**, select the same repo and click **Import**. Name the project `alderwick-study-spaces` or another available name. Set **Root Directory** to `Subapp-2/client` and **Application Preset** to **Vite**. Leave the default Node.js version for new projects. [Vercel import](https://vercel.com/docs/git) · [Vercel Node.js versions](https://vercel.com/docs/functions/runtimes/node-js/node-js-versions)
2. Under **Build and Output Settings**, use `npm ci` for **Install Command**, `npm run build` for **Build Command**, and `dist` for **Output Directory**. Enable the override switch when entering these values. [Vercel build settings](https://vercel.com/docs/builds/configure-a-build)
3. Under **Environment Variables**, add `VITE_API_URL` with the API's base HTTPS URL, for example `https://alderwick-api.onrender.com`. Leave off `/api` and the trailing slash. Apply it to **Production**, then click **Deploy**. Vite reads the value during the build. If it changes later, save the new value and redeploy the client. [Vite on Vercel](https://vercel.com/docs/frameworks/frontend/vite) · [Vercel environment variables](https://vercel.com/docs/environment-variables)

### 3. Connect the client to the API

1. Copy the production `vercel.app` URL from the Vercel project's **Domains**. In Render, open the API service and choose **Environment → Edit → Add variable**. Set `Cors__ClientOrigin` to the exact Vercel HTTPS origin without a trailing slash, then choose **Save and deploy**. The API uses this setting to let browsers at that address read its responses. [Render environment settings](https://render.com/docs/configure-environment-variables)
2. Follow the hosted demo checks above. If the API is asleep, open `/api/options/locations` and wait for JSON before reloading the client. Share the production Vercel URL for Subapp 2 and the MVC Render URL for Subapp 1.

## References

- Course React demos: [6-React-Intro](https://github.com/Baifan-Zhou/ITPE3200-26H/tree/main/6-React-Intro), including `Demo-react-10-authentication-frontend`.
- Subapp 1's backend contracts in the [Phase 02 specs](../phase-02/README.md).
