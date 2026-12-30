import { useCallback, useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import JobCard from '../components/JobCard.jsx'
import ListRange from '../components/ListRange.jsx'
import NoResumeHint from '../components/NoResumeHint.jsx'
import PageHeader from '../components/PageHeader.jsx'
import Pagination from '../components/Pagination.jsx'
import SearchLinks from '../components/SearchLinks.jsx'
import Spinner from '../components/Spinner.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { getFilters, searchJobs } from '../services/jobService.js'
import { formatDateTime } from '../utils/format.js'

const EXPERIENCE = [0, 1, 2, 3, 5, 8, 10]

function Select({ label, value, onChange, children }) {
  return (
    <label className="text-xs font-semibold text-muted">
      {label}
      <select className="input mt-1 text-ink" value={value} onChange={(event) => onChange(event.target.value)}>
        {children}
      </select>
    </label>
  )
}

export default function JobsPage() {
  // The address holds the filters, so going back from a job restores the list.
  const [params, setParams] = useSearchParams()
  const query = params.toString()
  const { data, error, isStale } = useLoad(useCallback((signal) => searchJobs(new URLSearchParams(query), signal), [query]))
  const filters = useLoad(getFilters).data
  const [text, setText] = useState(params.get('search') ?? '')

  useEffect(() => setText(new URLSearchParams(query).get('search') ?? ''), [query])

  const get = (name) => params.get(name) ?? ''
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
        title="Jobs"
        description={
          data?.lastUpdatedAtUtc
            ? `Current IT openings in India from company career pages and job sites. Last updated ${formatDateTime(data.lastUpdatedAtUtc)}.`
            : 'Current IT openings in India from company career pages and job sites'
        }
      />
      <div className="space-y-4">
        <section className="card p-5" aria-label="Search and filters">
          <form
            role="search"
            className="flex gap-2"
            onSubmit={(event) => {
              event.preventDefault()
              set('search', text.trim())
            }}
          >
            <input
              type="search"
              className="input"
              placeholder="Job title, company or skill"
              aria-label="Search jobs"
              maxLength={100}
              value={text}
              onChange={(event) => setText(event.target.value)}
            />
            <button type="submit" className="btn btn-primary">
              Search
            </button>
          </form>
          {filters?.recentSearches.length > 0 && (
            <p className="mt-3 text-xs text-muted">
              Recent:{' '}
              {filters.recentSearches.map((recent) => (
                <button key={recent} type="button" className="mr-3 cursor-pointer font-semibold text-brand hover:underline" onClick={() => set('search', recent)}>
                  {recent}
                </button>
              ))}
            </p>
          )}
          <div className="mt-4 grid gap-3 sm:grid-cols-3 lg:grid-cols-6">
            <Select label="Location" value={get('location')} onChange={(v) => set('location', v)}>
              <option value="">Anywhere in India</option>
              {filters?.locations.map((l) => <option key={l}>{l}</option>)}
            </Select>
            <Select label="My experience" value={get('maxExperience')} onChange={(v) => set('maxExperience', v)}>
              <option value="">Any</option>
              {EXPERIENCE.map((years) => (
                <option key={years} value={years}>
                  {years === 0 ? 'Fresher' : `${years} ${years === 1 ? 'year' : 'years'}`}
                </option>
              ))}
            </Select>
            <Select label="Technology" value={get('skill')} onChange={(v) => set('skill', v)}>
              <option value="">Any</option>
              {filters?.skills.map((s) => <option key={s}>{s}</option>)}
            </Select>
            <Select label="Company type" value={get('categoryId')} onChange={(v) => set('categoryId', v)}>
              <option value="">Any</option>
              {filters?.categories.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
            </Select>
            <Select label="Company" value={get('companyId')} onChange={(v) => set('companyId', v)}>
              <option value="">Any</option>
              {filters?.companies.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
            </Select>
            <Select label="Sort by" value={get('sort')} onChange={(v) => set('sort', v)}>
              <option value="">Best match</option>
              <option value="Newest">Newest</option>
            </Select>
          </div>
        </section>

        <SearchLinks search={get('search') || get('skill')} location={get('location')} />

        <Alert>{error}</Alert>
        {!data && !error && <Spinner />}
        {data && (
          <div aria-busy={isStale} className={`space-y-4 ${isStale ? 'opacity-50' : ''}`}>
            {!data.hasResume && <NoResumeHint />}
            <div className="flex flex-wrap items-center justify-between gap-2 text-sm text-muted">
              <ListRange
                page={data.jobs.page}
                pageSize={data.jobs.pageSize}
                totalCount={data.jobs.totalCount}
                noun="jobs"
                onPageSizeChange={(size) => set('pageSize', size)}
              />
              {query && (
                <button type="button" className="cursor-pointer font-semibold text-brand hover:underline" onClick={() => setParams({})}>
                  Clear all filters
                </button>
              )}
            </div>
            <Pagination page={data.jobs.page} totalPages={data.jobs.totalPages} onChange={(page) => set('page', page)} />
            {data.jobs.items.map((job) => (
              <JobCard key={job.id} job={job} />
            ))}
            {data.jobs.totalCount === 0 && (
              <p className="card p-10 text-center text-sm text-muted">
                {query
                  ? 'No jobs match these filters. Try removing one, or search the other job sites above.'
                  : 'The first job list is being downloaded. Please reload in a minute or two.'}
              </p>
            )}
            <Pagination
              page={data.jobs.page}
              totalPages={data.jobs.totalPages}
              onChange={(page) => {
                set('page', page)
                window.scrollTo(0, 0)
              }}
            />
          </div>
        )}
      </div>
    </>
  )
}
