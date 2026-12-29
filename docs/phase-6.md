# Phase 6: Testing, security and deployment

## Tests

`dotnet test` in `backend` runs 100 tests against temporary SQL Server databases. AI and career pages are replaced by fakes, so nothing leaves the computer. They cover sign-in, roles, upload checks, matching rules, job import, tracking, tailoring rules and access to other people's data.

## Security

| Risk | Protection |
|---|---|
| Stolen passwords | Salted hashes, sign-in limited per IP address |
| Stolen tokens | 15-minute access token kept in memory, HttpOnly SameSite cookie for renewal |
| Access to others' data | Every query filters by the signed-in user; other people's items answer 404 |
| Dangerous uploads | Size, extension and content checks; random file names outside the web folder |
| Script injection | React escapes text, imported HTML is reduced to plain text, content security policy in production |
| Leaked secrets | Keys are in user-secrets or environment variables, never in Git |
| AI cost and abuse | AI requests limited per user |

Before inviting real users, also add: email verification and password reset, a privacy policy, and the paid Gemini tier (see [Phase 2](phase-2.md)).

## Deploy

For free hosting, follow [Put the project online for free](deploy-free.md). The steps below work on any server.

The API serves the web app too, so there is one site to host.

```powershell
cd frontend
npm ci
npm run build
cd ../backend
dotnet publish src/JobFinder.API -c Release -o ../publish
Copy-Item ../frontend/dist ../publish/wwwroot -Recurse
```

Set these environment variables on the server:

| Variable | Value |
|---|---|
| `ConnectionStrings__Default` | The production database |
| `Jwt__Key` | A new random text of at least 32 characters |
| `SeedAdmin__Email`, `SeedAdmin__Password` | First administrator |
| `Gemini__ApiKey` | Optional |
| `Storage__ResumePath` | A folder that is backed up and not public |
| `AllowedHosts` | The site's host name |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true` behind a reverse proxy other than IIS, so that limits see real addresses |

Update the database before starting a new version. This creates a script that is safe to run repeatedly:

```powershell
dotnet ef migrations script --idempotent -p src/JobFinder.Infrastructure -s src/JobFinder.API -o migrate.sql
```

Use HTTPS: the sign-in cookie depends on it. Run one instance only, because the job refresh and the request limits are kept in memory. `/health` answers `Healthy` while the API runs.
