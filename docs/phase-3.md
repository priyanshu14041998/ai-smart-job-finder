# Phase 3: Companies and job search

## What we built and why

| Part | Why |
|---|---|
| Automatic import from official career pages | Real, current openings without copying from sites that forbid it |
| Job search with filters | Location, experience, technology, company type (size, product/service) and company |
| Companies per category, 10 per page, filtered by location | Ranked by their current openings, not by reputation |
| Links to Naukri, Indeed, LinkedIn, Foundit, Hirist, Internshala, Google Jobs and startup sites (Wellfound, Y Combinator, Top Startups) | These sites have no open listing API, so we open a search there and never scrape them |
| "Last updated" on every list | The user can see how fresh the data is |

## Where jobs come from

Greenhouse, Lever, SmartRecruiters and Ashby publish their customers' career pages through public APIs that need no key. The app starts with 109 companies. A refresh runs at startup when the data is old or a source is new, then every 6 hours (`JobSync:IntervalHours`). Only IT roles in India are stored. A job that disappears from the career page is closed, and if a company cannot be reached its jobs stay with their old "last checked" time.

[Himalayas](https://himalayas.app/api) is a job site with a free public API. It adds remote IT jobs of several hundred companies that are open to people in India. Its terms allow showing the jobs here if apply buttons use its links unchanged, it is named with a link, and expired jobs are removed; the jobs must not be passed on to other job sites. Companies that already have their own feed are skipped, so no job appears twice. Himalayas does not state a company's size or type, so these companies appear under "More companies" and not under the company type filters.

[Jooble](https://in.jooble.org/api/about) is a search over many job sites and is used when `Jooble:ApiKey` is set. It offers its API for showing the results on one's own website. A free key allows 100 requests a day, so `JoobleClient` makes 36 searches (main IT roles and cities) once a day; two installations can share a key. Only IT jobs updated in the last 30 days are kept. Jooble returns a short preview instead of the full description, so experience and skills are often missing and the match is rough; the job page says so.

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
| GET | `/api/me/companies` | Recommended companies per category; optional `location` |
| GET, PUT | `/api/me/preferences` | Experience, job titles, locations |

## Test it yourself

| Step | Expected result |
|---|---|
| Upload a resume, then choose **See matching jobs** | Jobs appear, best match first |
| Filter by Pune and 3 years | Only jobs in Pune that ask for at most 3 years, or state no requirement |
| Open **Companies** | Companies per category with their open jobs, in pages of 10; choosing a location narrows them |
