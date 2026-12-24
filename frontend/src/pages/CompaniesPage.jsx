import { useState } from 'react'
import { Link } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import NoResumeHint from '../components/NoResumeHint.jsx'
import PageHeader from '../components/PageHeader.jsx'
import Spinner from '../components/Spinner.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { getCompanies } from '../services/jobService.js'
import { formatDateTime } from '../utils/format.js'

export default function CompaniesPage() {
  const { data, error } = useLoad(getCompanies)
  const [selected, setSelected] = useState(null)
  const group = data?.groups.find((g) => g.category === selected) ?? data?.groups[0]

  return (
    <>
      <PageHeader
        title="Companies for you"
        description={`Up to 10 per category, ranked by how well their current openings fit your resume.${
          data?.lastUpdatedAtUtc ? ` Last updated ${formatDateTime(data.lastUpdatedAtUtc)}.` : ''
        }`}
      />
      <Alert>{error}</Alert>
      {!data && !error && <Spinner />}
      {data && !data.hasResume && <NoResumeHint />}
      {group && (
        <>
          <div className="mb-4 flex flex-wrap gap-2">
            {data.groups.map(({ category }) => (
              <button
                key={category}
                type="button"
                aria-pressed={category === group.category}
                className={`btn ${category === group.category ? 'btn-primary' : 'btn-secondary'}`}
                onClick={() => setSelected(category)}
              >
                {category}
              </button>
            ))}
          </div>
          <ol className="grid gap-4 md:grid-cols-2">
            {group.companies.map((company, index) => (
              <li key={company.companyId} className="card flex flex-col p-5">
                <div className="flex items-start justify-between gap-3">
                  <h2 className="font-bold">
                    <span className="text-muted">{index + 1}.</span> {company.name}
                  </h2>
                  <span className="shrink-0 rounded-lg bg-brand-soft px-3 py-1.5 text-sm font-bold text-brand-dark">
                    up to {company.bestMatch}%
                  </span>
                </div>
                <p className="mt-1 text-sm text-muted">{company.categories.join(', ')}</p>
                <p className="mt-3 mb-4 text-sm">
                  Best fit:{' '}
                  <Link to={`/jobs/${company.bestJobId}`} className="font-semibold text-brand hover:underline">
                    {company.bestJobTitle}
                  </Link>
                </p>
                <div className="mt-auto flex flex-wrap gap-2">
                  <Link to={`/jobs?companyId=${company.companyId}`} className="btn btn-primary">
                    {company.openJobs} open {company.openJobs === 1 ? 'job' : 'jobs'}
                  </Link>
                  {company.careersUrl && (
                    <a href={company.careersUrl} target="_blank" rel="noreferrer" className="btn btn-secondary">
                      Career page
                    </a>
                  )}
                </div>
              </li>
            ))}
          </ol>
          {group.companies.length === 0 && (
            <p className="card p-10 text-center text-sm text-muted">No company in this category has a matching opening right now.</p>
          )}
        </>
      )}
    </>
  )
}
