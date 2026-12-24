import { Link } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import JobCard from '../components/JobCard.jsx'
import NoResumeHint from '../components/NoResumeHint.jsx'
import PageHeader from '../components/PageHeader.jsx'
import Spinner from '../components/Spinner.jsx'
import StatTile from '../components/StatTile.jsx'
import { useAuth } from '../hooks/useAuth.js'
import { useLoad } from '../hooks/useLoad.js'
import { getDashboard } from '../services/jobService.js'
import { formatDateTime } from '../utils/format.js'

export default function DashboardPage() {
  const { user } = useAuth()
  const { data, error } = useLoad(getDashboard)

  return (
    <>
      <PageHeader
        title={`Welcome, ${user.fullName}`}
        description={data?.lastUpdatedAtUtc && `Jobs last updated ${formatDateTime(data.lastUpdatedAtUtc)}`}
      />
      <Alert>{error}</Alert>
      {!data && !error && <Spinner />}
      {data && (
        <div className="space-y-6">
          <dl className="grid grid-cols-2 gap-4 lg:grid-cols-5">
            <StatTile label="Current jobs" value={data.totalJobs} to="/jobs" />
            <StatTile label="Good matches (60%+)" value={data.resumeCount ? data.goodMatches : null} to="/jobs" />
            <StatTile label="Resume score" value={data.resumeScore} to="/resumes" />
            <StatTile label="Saved jobs" value={data.savedJobs} to="/tracker" />
            <StatTile label="Applications" value={data.appliedJobs} to="/tracker?tab=Applied" />
          </dl>
          <div className="grid items-start gap-6 lg:grid-cols-[1fr_18rem]">
            <section aria-labelledby="best-title" className="min-w-0 space-y-4">
              <div className="flex items-center justify-between">
                <h2 id="best-title" className="font-bold">
                  Best matching jobs
                </h2>
                <Link to="/jobs" className="text-sm font-semibold text-brand hover:underline">
                  All jobs
                </Link>
              </div>
              {data.resumeCount === 0 && <NoResumeHint />}
              {data.resumeCount > 0 && data.bestMatches.length === 0 && (
                <p className="card p-8 text-center text-sm text-muted">No matches yet. If you just started, jobs are still being downloaded.</p>
              )}
              {data.bestMatches.map((job) => (
                <JobCard key={job.id} job={job} />
              ))}
            </section>
            <aside className="space-y-4">
              <section className="card p-5">
                <h2 className="text-sm font-bold">Improve your resume</h2>
                {data.resumeSuggestions.length > 0 ? (
                  <ul className="mt-3 list-disc space-y-1.5 pl-5 text-sm marker:text-brand">
                    {data.resumeSuggestions.map((tip) => (
                      <li key={tip}>{tip}</li>
                    ))}
                  </ul>
                ) : (
                  <p className="mt-2 text-sm text-muted">Run the AI analysis on your resume to get suggestions here.</p>
                )}
                <Link to="/resumes" className="btn btn-secondary mt-4">
                  My resumes
                </Link>
              </section>
              {data.applications.length > 0 && (
                <section className="card p-5">
                  <h2 className="text-sm font-bold">Applications</h2>
                  <ul className="mt-3 space-y-1.5 text-sm">
                    {data.applications.map(({ status, count }) => (
                      <li key={status} className="flex justify-between">
                        <span>{status}</span>
                        <span className="font-semibold">{count}</span>
                      </li>
                    ))}
                  </ul>
                </section>
              )}
              {data.recentSearches.length > 0 && (
                <section className="card p-5">
                  <h2 className="text-sm font-bold">Recent searches</h2>
                  <ul className="mt-3 space-y-1.5 text-sm">
                    {data.recentSearches.map((search) => (
                      <li key={search}>
                        <Link to={`/jobs?search=${encodeURIComponent(search)}`} className="font-semibold text-brand hover:underline">
                          {search}
                        </Link>
                      </li>
                    ))}
                  </ul>
                </section>
              )}
            </aside>
          </div>
        </div>
      )}
    </>
  )
}
