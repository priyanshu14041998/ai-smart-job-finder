import { useCallback, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import ApplicationForm from '../components/ApplicationForm.jsx'
import { applyLabel, hasOnlyPreview, JobFacts, SourceName } from '../components/JobCard.jsx'
import NoResumeHint from '../components/NoResumeHint.jsx'
import SaveButton from '../components/SaveButton.jsx'
import Spinner from '../components/Spinner.jsx'
import Tags from '../components/Tags.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { useSubmit } from '../hooks/useSubmit.js'
import { createTailoredResume } from '../services/aiService.js'
import { getJob } from '../services/jobService.js'
import { formatDateTime } from '../utils/format.js'

function MatchRow({ label, value }) {
  return (
    <div>
      <div className="flex justify-between text-sm">
        <span>{label}</span>
        <span className="font-semibold">{value === null ? 'Not compared' : `${value}%`}</span>
      </div>
      <div className="mt-1 h-2 overflow-hidden rounded-full bg-brand-soft" aria-hidden="true">
        <div className="h-full rounded-full bg-brand" style={{ width: `${value ?? 0}%` }} />
      </div>
    </div>
  )
}

function MatchPanel({ match }) {
  return (
    <section className="card p-6" aria-labelledby="match-title">
      <h2 id="match-title" className="font-bold">
        Your match: {match.overall}%
      </h2>
      <div className="mt-4 space-y-3">
        <MatchRow label="Technical skills" value={match.skills} />
        <MatchRow label="Experience" value={match.experience} />
        <MatchRow label="Education" value={match.education} />
        <MatchRow label="Location" value={match.location} />
      </div>
      <h3 className="mt-5 text-sm font-bold">Why</h3>
      <ul className="mt-2 list-disc space-y-1 pl-5 text-sm marker:text-brand">
        {match.reasons.map((reason) => (
          <li key={reason}>{reason}</li>
        ))}
      </ul>
      {match.matchedSkills.length > 0 && (
        <>
          <h3 className="mt-5 mb-2 text-sm font-bold">Skills you have</h3>
          <Tags items={match.matchedSkills} />
        </>
      )}
      {match.missingSkills.length > 0 && (
        <>
          <h3 className="mt-5 mb-2 text-sm font-bold">Not found in your resume</h3>
          <Tags items={match.missingSkills} tone="plain" />
        </>
      )}
      <p className="mt-5 text-xs text-muted">An estimate from words in your resume and the job text. It does not predict selection.</p>
    </section>
  )
}

export default function JobDetailPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const { data, error } = useLoad(useCallback((signal) => getJob(id, signal), [id]))
  const [isTracking, setIsTracking] = useState(false)
  const tailor = useSubmit(async () => {
    const created = await createTailoredResume({ jobId: Number(id) })
    navigate(`/tailored/${created.id}`)
  })
  const job = data?.job

  return (
    <>
      <button type="button" className="mb-4 cursor-pointer text-sm font-semibold text-brand hover:underline" onClick={() => navigate(-1)}>
        ← Back
      </button>
      <Alert>{error}</Alert>
      {!data && !error && <Spinner />}
      {job && (
        <div className="grid items-start gap-6 lg:grid-cols-[1fr_20rem]">
          <div className="min-w-0 space-y-4">
            <header className="card p-6">
              <h1 className="text-2xl font-bold tracking-tight [overflow-wrap:anywhere]">{job.title}</h1>
              <p className="mt-1 font-semibold">
                <Link to={`/jobs?companyId=${job.companyId}`} className="text-brand hover:underline">
                  {job.companyName}
                </Link>
                {job.companyCategories.length > 0 && (
                  <span className="font-normal text-muted"> · {job.companyCategories.join(', ')}</span>
                )}
              </p>
              <div className="mt-2">
                <JobFacts job={job} />
              </div>
              {!job.isActive && (
                <p className="mt-3 text-sm font-semibold text-red-800">This job is no longer listed.</p>
              )}
              <div className="mt-5 flex flex-wrap gap-2">
                <a href={job.applyUrl} target="_blank" rel="noreferrer" className="btn btn-primary" onClick={() => setIsTracking(true)}>
                  {applyLabel(job)}
                </a>
                <button type="button" className="btn btn-secondary" disabled={tailor.isPending} onClick={tailor.submit}>
                  {tailor.isPending ? 'Tailoring, up to a minute…' : 'Tailor my resume'}
                </button>
                <Link to={`/assistant?jobId=${job.id}`} className="btn btn-secondary">
                  Prepare for interview
                </Link>
                <SaveButton key={job.id} job={job} />
              </div>
              {tailor.error && (
                <div className="mt-4">
                  <Alert>{tailor.error}</Alert>
                </div>
              )}
              {(isTracking || job.applicationStatus) && (
                <div className="mt-5 border-t border-line pt-5">
                  <ApplicationForm job={job} />
                </div>
              )}
              {!isTracking && !job.applicationStatus && (
                <button type="button" className="mt-4 cursor-pointer text-sm font-semibold text-brand hover:underline" onClick={() => setIsTracking(true)}>
                  I have applied for this job
                </button>
              )}
            </header>
            <section className="card p-6">
              <h2 className="font-bold">{hasOnlyPreview(job) ? 'Short preview' : 'Job description'}</h2>
              {hasOnlyPreview(job) && (
                <p className="mt-2 text-sm text-muted">
                  Jooble shares only a few lines of each job, so the match is a rough estimate. Open the job on Jooble to read all of it. For a
                  better tailored resume, copy the full text into{' '}
                  <Link to="/tailored" className="font-semibold text-brand hover:underline">
                    Tailored resumes
                  </Link>
                  .
                </p>
              )}
              <p className="mt-3 text-sm leading-relaxed [overflow-wrap:anywhere] whitespace-pre-wrap">{data.description}</p>
              <p className="mt-6 border-t border-line pt-4 text-xs text-muted">
                Source: <SourceName job={job} />. Last checked {formatDateTime(job.lastVerifiedAtUtc)}.
              </p>
            </section>
          </div>
          <div className="lg:sticky lg:top-8">
            {job.match ? (
              <MatchPanel match={job.match} />
            ) : job.skills.length > 0 ? (
              <NoResumeHint />
            ) : (
              <p className="card p-5 text-sm text-muted">This job names no specific technologies, so no match can be calculated.</p>
            )}
          </div>
        </div>
      )}
    </>
  )
}
