import { useCallback } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import ListRange, { PAGE_SIZES } from '../components/ListRange.jsx'
import NoResumeHint from '../components/NoResumeHint.jsx'
import PageHeader from '../components/PageHeader.jsx'
import Pagination from '../components/Pagination.jsx'
import Spinner from '../components/Spinner.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { getCompanies, getFilters } from '../services/jobService.js'
import { formatDateTime } from '../utils/format.js'

export default function CompaniesPage() {
  const [params, setParams] = useSearchParams()
  const location = params.get('location') ?? ''
  const { data, error, isStale } = useLoad(
    useCallback((signal) => getCompanies({ location: location || undefined }, signal), [location]),
  )
  const locations = useLoad(getFilters).data?.locations
  const group = data?.groups.find((g) => g.category === params.get('category')) ?? data?.groups[0]

  // The whole list is loaded at once (there are few companies), so paging happens here.
  const pageSize = PAGE_SIZES.find((size) => size === Number(params.get('pageSize'))) ?? PAGE_SIZES[0]
  const totalPages = Math.max(1, Math.ceil((group?.companies.length ?? 0) / pageSize))
  const page = Math.min(Math.max(1, Math.trunc(Number(params.get('page'))) || 1), totalPages)
  const offset = (page - 1) * pageSize

  const set = (name, value) =>
    setParams((current) => {
      const next = new URLSearchParams(current)
      if (value) next.set(name, value)
      else next.delete(name)
      if (name !== 'page') next.delete('page')
      return next
    })

  return (
    <>
      <PageHeader
        title="Companies for you"
        description={`Ranked by how well their current openings fit your resume.${
          data?.lastUpdatedAtUtc ? ` Last updated ${formatDateTime(data.lastUpdatedAtUtc)}.` : ''
        }`}
      />
      <Alert>{error}</Alert>
      {!data && !error && <Spinner />}
      {data && !data.hasResume && <NoResumeHint />}
      {group && (
        <div aria-busy={isStale} className={isStale ? 'opacity-50' : ''}>
          <label className="mb-4 block max-w-xs text-xs font-semibold text-muted">
            Location
            <select className="input mt-1 text-ink" value={location} onChange={(event) => set('location', event.target.value)}>
              <option value="">Anywhere in India</option>
              {locations?.map((l) => <option key={l}>{l}</option>)}
            </select>
          </label>
          <div className="mb-4 flex flex-wrap gap-2">
            {data.groups.map(({ category }) => (
              <button
                key={category}
                type="button"
                aria-pressed={category === group.category}
                className={`btn ${category === group.category ? 'btn-primary' : 'btn-secondary'}`}
                onClick={() => set('category', category)}
              >
                {category}
              </button>
            ))}
          </div>
          <div className="mb-4 space-y-3 text-sm text-muted">
            <ListRange
              page={page}
              pageSize={pageSize}
              totalCount={group.companies.length}
              noun="companies"
              onPageSizeChange={(size) => set('pageSize', size)}
            />
          </div>
          <ol className="grid gap-4 md:grid-cols-2">
            {group.companies.slice(offset, offset + pageSize).map((company, index) => (
              <li key={company.companyId} className="card flex flex-col p-5">
                <div className="flex items-start justify-between gap-3">
                  <h2 className="font-bold">
                    <span className="text-muted">{offset + index + 1}.</span> {company.name}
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
                  <Link to={`/jobs?${new URLSearchParams({ companyId: company.companyId, ...(location && { location }) })}`} className="btn btn-primary">
                    {company.openJobs} open {company.openJobs === 1 ? 'job' : 'jobs'}
                  </Link>
                  {company.careersUrl && (
                    <a href={company.careersUrl} target="_blank" rel="noreferrer" className="btn btn-secondary">
                      {company.careersUrl.startsWith('https://himalayas.app/') ? 'On Himalayas' : 'Career page'}
                    </a>
                  )}
                </div>
              </li>
            ))}
          </ol>
          {group.companies.length === 0 && (
            <p className="card p-10 text-center text-sm text-muted">No company in this category has a matching opening here right now.</p>
          )}
          <div className="mt-4">
            <Pagination
              page={page}
              totalPages={totalPages}
              onChange={(next) => {
                set('page', next)
                window.scrollTo(0, 0)
              }}
            />
          </div>
        </div>
      )}
    </>
  )
}
