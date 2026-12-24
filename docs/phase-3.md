# Phase 3: Companies and job search

## What we built and why

| Part | Why |
|---|---|
| Automatic import from official career pages | Real, current openings without copying from sites that forbid it |
| Job search with filters | Location, experience, technology, company type (size, product/service) and company |
| Top 10 companies per category | Ranked by their current openings, not by reputation |
| Links to LinkedIn, Naukri, Indeed and Google Jobs | These sites have no open listing API, so we open a search there and never scrape them |
| "Last updated" on every list | The user can see how fresh the data is |

## Where jobs come from

Greenhouse, Lever and SmartRecruiters publish their customers' career pages through public APIs that need no key. The app starts with 54 companies. A refresh runs at startup when the data is old, then every 6 hours (`JobSync:IntervalHours`). Only IT roles in India are stored. A job that disappears from the career page is closed, and if a company cannot be reached its jobs stay with their old "last checked" time.

Companies with their own career systems (for example TCS or Infosys) are not included, because they offer no public feed. The search links cover them.

Feeds rarely state experience, education, skills or salary separately. `JobTextParser` and `SkillCatalog` read the first three from the description with fixed rules, so they can miss or misread unusual wording. Salary is shown only when an entry has one, and the current feeds do not supply it.

## New files

```
backend/src/
  JobFinder.Application/Jobs/      JobService, JobMatcher, SkillCatalog, JobTextParser
  JobFinder.Application/Profile/   Preferences
  JobFinder.Infrastructure/Jobs/   JobBoardClients, JobSyncService (with its background worker)
  JobFinder.Infrastructure/Persistence/CompanySeed.cs
  JobFinder.API/Controllers/JobsController.cs
frontend/src/
  pages/       JobsPage, JobDetailPage, CompaniesPage, PreferencesPage
  components/  JobCard, SearchLinks, MatchBadge, SaveButton, Pagination
```

## Database changes

`Companies` gained its job source and feed name, `JobSources` three rows, and `JobSearches` is new (migration `AddJobBoardsAndSearches`).

## API endpoints

| Method | URL | Purpose |
|---|---|---|
| GET | `/api/jobs` | Search: `search, location, maxExperience, skill, categoryId, companyId, sort, tracking, page, pageSize` |
| GET | `/api/jobs/{id}` | Details with the match explanation |
| GET | `/api/jobs/filters` | Values for the filter lists |
| GET | `/api/jobs/search-links` | Links to other job sites |
| GET | `/api/me/companies` | Recommended companies per category |
| GET, PUT | `/api/me/preferences` | Experience, job titles, locations |

## Test it yourself

| Step | Expected result |
|---|---|
| Upload a resume, then choose **See matching jobs** | Jobs appear, best match first |
| Filter by Pune and 3 years | Only jobs in Pune that ask for at most 3 years, or state no requirement |
| Open **Companies** | Up to 10 companies per category with their open jobs |
