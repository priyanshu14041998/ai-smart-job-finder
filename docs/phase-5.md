# Phase 5: Dashboards and job tracking

## What we built

| Part | Content |
|---|---|
| User dashboard | Current jobs, good matches, resume score, best jobs, suggestions, recent searches |
| Saved and applied | Status (Applied, Interviewing, Offered, Rejected, Withdrawn) and notes per job |
| Admin overview | Users, resumes, listings, AI use, searches, applications |
| Admin management | Users, resumes, companies, categories, jobs, job sources |

The app never applies on the user's behalf: they apply on the company's site and record it here. Saved and applied jobs stay visible after the listing closes.

## New files

```
backend/src/
  JobFinder.Application/Admin/AdminCatalog.cs
  JobFinder.Infrastructure/Persistence/AdminCatalogService.cs
  JobFinder.API/Controllers/AdminCatalogController.cs
frontend/src/
  pages/         DashboardPage, TrackerPage
  pages/admin/   Overview, Users, Resumes, Companies, Jobs, Sources
  components/    ApplicationForm, StatTile, Table, SearchableTable
```

## Database changes

`Jobs.IsHidden` (migration `AddJobIsHidden`), so that a job hidden by an admin stays hidden after a refresh.

## API endpoints

| Method | URL | Purpose |
|---|---|---|
| GET | `/api/me/dashboard` | User dashboard |
| PUT, DELETE | `/api/jobs/{id}/saved` | Save, unsave |
| PUT, DELETE | `/api/jobs/{id}/application` | Track, stop tracking |
| GET, POST, PUT | `/api/admin/companies`, `/api/admin/categories` | Manage |
| GET, POST, PATCH | `/api/admin/jobs` | List, add, hide |
| GET, PATCH | `/api/admin/job-sources` | List, enable or disable |
| POST | `/api/admin/job-sources/sync` | Refresh jobs now |
| GET | `/api/admin/resumes`, `/api/admin/resumes/{id}/file` | List, download |
| GET | `/api/admin/reports` | Statistics |

## Test it yourself

| Step | Expected result |
|---|---|
| Save a job and record an application | Both appear in **Saved and applied** and on the dashboard |
| As admin, hide a job | Users no longer find it |
| As admin, choose **Refresh jobs now** | After a few minutes the number of refreshed companies appears |
