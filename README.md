# JobFinder

AI-based resume analyzer and job finder. ASP.NET Core (.NET 10) API, SQL Server and React.

- Upload a PDF or DOCX resume and see matching jobs with an explained match percentage
- Search about 5,600 current IT jobs in India, imported from official career pages and the Himalayas and Jooble job APIs
- Get company recommendations per category
- Analyze and tailor the resume with AI, which may only use facts the candidate confirms
- Track saved jobs and applications, and prepare for interviews
- Manage users, companies, jobs and sources as an administrator

**Documentation:** [1 Foundation](docs/phase-1.md) · [2 Resume analysis](docs/phase-2.md) · [3 Job search](docs/phase-3.md) · [4 Matching and tailoring](docs/phase-4.md) · [5 Dashboards](docs/phase-5.md) · [6 Testing, security, deployment](docs/phase-6.md)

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
dotnet user-secrets set "Gemini:ApiKey" "<key from https://aistudio.google.com/apikey>"  # Optional: turns on the AI features
dotnet user-secrets set "Jooble:ApiKey" "<key from https://in.jooble.org/api/about>"  # Optional: adds jobs from Jooble

cd ../../../frontend
npm install
```

`dotnet user-secrets list` shows the current values.

## Run

```powershell
# Terminal 1: API on http://localhost:5081, Swagger at /swagger
cd backend
dotnet run --project src/JobFinder.API

# Terminal 2: web app on http://localhost:5174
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

## Author

Designed and developed by **Priyanshu Kumar** ([@priyanshu14041998](https://github.com/priyanshu14041998)).
