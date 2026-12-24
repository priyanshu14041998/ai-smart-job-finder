# JobFinder

AI-based resume analyzer and job finder. ASP.NET Core (.NET 10) API, SQL Server and React.

**Status:** Phase 1 of 6 is complete (architecture, database, authentication, roles). See [docs/phase-1.md](docs/phase-1.md).

## Prerequisites

- .NET SDK 10 or later
- SQL Server on `localhost` with Windows authentication (otherwise override `ConnectionStrings:Default`)
- Node.js 22.12 or later

## First-time setup

Secrets are kept outside the repository, in .NET user-secrets:

```powershell
cd backend/src/JobFinder.API
dotnet user-secrets set "Jwt:Key" "<at least 32 random characters>"
dotnet user-secrets set "SeedAdmin:Email" "admin@jobfinder.local"
dotnet user-secrets set "SeedAdmin:Password" "<a strong password>"

cd ../../../frontend
npm install
```

`dotnet user-secrets list` shows the current values.

## Run

```powershell
# Terminal 1: API on http://localhost:5080, Swagger at /swagger
cd backend
dotnet run --project src/JobFinder.API

# Terminal 2: web app on http://localhost:5173
cd frontend
npm run dev
```

In Development the API creates and migrates `JobFinderDb` on startup. The admin account is created only if no admin exists yet, so changing `SeedAdmin:Password` later does not change an existing admin's password.

## Test

```powershell
cd backend
dotnet test                 # Uses temporary databases on localhost and drops them afterwards

cd ../frontend
npm run lint
npm run build
```

Set `JOBFINDER_TEST_SQL` to a connection string to run the tests against another server.

## Change the database

```powershell
cd backend
dotnet tool restore
dotnet ef migrations add <Name> -p src/JobFinder.Infrastructure -s src/JobFinder.API -o Persistence/Migrations
```
