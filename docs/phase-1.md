# Phase 1: Foundation

## What we built and why

| Part | Why it comes first |
|---|---|
| Four-project backend | Resume, AI and job features can be added without touching each other |
| Complete database schema | Later phases fill tables instead of redesigning them |
| Sign-up, sign-in and roles | Resumes are personal data, so every later feature needs to know who is asking |
| React shell with user and admin areas | Later pages plug into existing routing, layout and API handling |

## Folder structure

```
backend/
  src/JobFinder.Domain/          Entities, enums, constants. No dependencies.
  src/JobFinder.Application/     Use cases (AuthService, AdminService), DTOs, interfaces
  src/JobFinder.Infrastructure/  EF Core, repositories, migrations, JWT, password hashing
  src/JobFinder.API/             Controllers, error handling, rate limiting, startup
  tests/JobFinder.Tests/         Integration tests: real API, real SQL Server
frontend/src/
  components/ pages/ layouts/    UI
  context/ hooks/                Session state and reusable logic
  services/                      API calls; api.js renews expired tokens
  utils/                         Formatting, error messages, roles
```

Dependencies point inwards: API → Infrastructure → Application → Domain. Application defines the interfaces and Infrastructure implements them.

## Database

All 19 planned tables exist, plus two:

- **RefreshTokens** holds signed-in sessions, so they can be revoked.
- **CompanyCategoryAssignments** links companies to categories. A company can be both "MNC" and "Product-Based", which a single category column could not express.

Other decisions:

- `JobMatches` and `CustomizedResumes` reach the user through the resume, so the user is not stored twice.
- Short lists that are always read whole (strengths, preferred locations) are JSON columns. Skills are real tables because they are searched and matched.
- Unique indexes enforce one account per email, one primary resume per user, and one listing per source and external ID.
- Check constraints keep scores within 0–100 and salary and experience ranges in order.
- `usp_GetAdminDashboardSummary` returns all dashboard counts in one round trip.
- Roles, company categories and job sources are seeded by the migration.

## Security

- Passwords are hashed with salted PBKDF2 (ASP.NET Core Identity's hasher).
- The access token lasts 15 minutes and is kept only in browser memory. The refresh token lasts 7 days in an `HttpOnly`, `SameSite=Strict` cookie, and the database stores only its hash.
- Deactivating a user blocks their next request, because each request checks that the account is active.
- Sign-in and registration are limited to 10 requests per minute per IP address.
- Registration always creates a normal user. The first admin comes from configuration.

Before deploying behind a reverse proxy, configure forwarded headers. Otherwise all visitors share one rate limit.

## API endpoints

| Method | URL | Access | Purpose |
|---|---|---|---|
| POST | `/api/auth/register` | Anyone | Create an account and sign in |
| POST | `/api/auth/login` | Anyone | Sign in |
| POST | `/api/auth/refresh` | Refresh cookie | Get a new access token |
| POST | `/api/auth/logout` | Refresh cookie | End the session |
| GET | `/api/auth/me` | Signed in | Current user |
| GET | `/api/admin/dashboard` | Admin | System counts |
| GET | `/api/admin/users?search=&page=&pageSize=` | Admin | Search users |
| PATCH | `/api/admin/users/{id}/status` | Admin | Activate or deactivate: `{ "isActive": false }` |
| GET | `/health` | Anyone | Is the API process running |

Errors use the standard problem-details format.

## Test it yourself

| Step | Expected result |
|---|---|
| Open http://localhost:5174 and create an account | You land on the user dashboard |
| Reload the page | You stay signed in |
| Open `/admin` as that user | You are sent back to `/dashboard` |
| Sign in as the admin in a private window | The overview shows the system counts |
| Under Users, deactivate the new account | Its status changes to "Deactivated" |
| Reload the first window | That user is signed out |
| Register the same email again | "An account with this email already exists." |

Run `dotnet test` in `backend`: all tests should pass.
