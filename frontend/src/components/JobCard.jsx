import { Link } from 'react-router-dom'
import { formatDate, formatExperience, formatSalary, WORK_MODES } from '../utils/format.js'
import MatchBadge from './MatchBadge.jsx'
import SaveButton from './SaveButton.jsx'
import Tags from './Tags.jsx'

const MAX_SKILLS = 8

export function JobFacts({ job }) {
  const facts = [
    job.location,
    WORK_MODES[job.workMode],
    formatExperience(job.minExperienceYears, job.maxExperienceYears),
    formatSalary(job.salaryMin, job.salaryMax, job.salaryCurrency),
    job.postedAtUtc && `Posted ${formatDate(job.postedAtUtc)}`,
  ].filter(Boolean)
  return <p className="text-sm text-muted">{facts.join(' · ')}</p>
}

export default function JobCard({ job, children }) {
  const known = new Set(job.match?.matchedSkills)
  // Skills the user has come first, so the overlap is visible even when the list is cut.
  const skills = [...job.skills].sort((a, b) => known.has(b) - known.has(a))
  return (
    <article className="card p-5">
      <div className="flex items-start justify-between gap-4">
        <div className="min-w-0">
          <h3 className="font-bold [overflow-wrap:anywhere]">
            <Link to={`/jobs/${job.id}`} className="hover:text-brand hover:underline">
              {job.title}
            </Link>
          </h3>
          <p className="mt-0.5 text-sm">
            <span className="font-semibold">{job.companyName}</span>
            <span className="text-muted"> · {job.companyCategories.join(', ')}</span>
          </p>
        </div>
        <MatchBadge match={job.match} />
      </div>
      <div className="mt-2">
        <JobFacts job={job} />
      </div>
      {skills.length > 0 && (
        <div className="mt-3">
          <Tags items={skills.slice(0, MAX_SKILLS)} />
          {skills.length > MAX_SKILLS && <p className="mt-1.5 text-xs text-muted">and {skills.length - MAX_SKILLS} more</p>}
        </div>
      )}
      {!job.isActive && <p className="mt-3 text-sm font-semibold text-red-800">This job is no longer listed by the company.</p>}
      <div className="mt-4 flex flex-wrap items-center gap-2">
        <Link to={`/jobs/${job.id}`} className="btn btn-primary">
          View details
        </Link>
        <SaveButton job={job} />
        <a href={job.applyUrl} target="_blank" rel="noreferrer" className="btn btn-secondary">
          Apply on company site
        </a>
        <span className="text-xs text-muted">via {job.sourceName}</span>
      </div>
      {children}
    </article>
  )
}
