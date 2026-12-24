import { useCallback } from 'react'
import { useSearchParams } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import ApplicationForm from '../components/ApplicationForm.jsx'
import JobCard from '../components/JobCard.jsx'
import PageHeader from '../components/PageHeader.jsx'
import Pagination from '../components/Pagination.jsx'
import Spinner from '../components/Spinner.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { searchJobs } from '../services/jobService.js'

const EMPTY = {
  Saved: 'No saved jobs yet. Use “Save” on a job to keep it here.',
  Applied: 'No applications yet. After applying on a company site, track it on the job’s page.',
}

export default function TrackerPage() {
  const [params, setParams] = useSearchParams()
  const tracking = params.get('tab') === 'Applied' ? 'Applied' : 'Saved'
  const page = Number(params.get('page')) || 1
  const load = useCallback((signal) => searchJobs({ tracking, page, sort: 'Newest' }, signal), [tracking, page])
  const { data, error } = useLoad(load)

  return (
    <>
      <PageHeader title="Saved and applied" description="Keep track of interesting jobs and your applications" />
      <div className="mb-4 flex gap-2">
        {['Saved', 'Applied'].map((tab) => (
          <button
            key={tab}
            type="button"
            aria-pressed={tab === tracking}
            className={`btn ${tab === tracking ? 'btn-primary' : 'btn-secondary'}`}
            onClick={() => setParams({ tab })}
          >
            {tab} jobs
          </button>
        ))}
      </div>
      <Alert>{error}</Alert>
      {!data && !error && <Spinner />}
      {data && (
        <div className="space-y-4">
          {data.jobs.items.map((job) => (
            <JobCard key={`${tracking}-${job.id}`} job={job}>
              {job.applicationStatus && (
                <div className="mt-4 border-t border-line pt-4">
                  <ApplicationForm job={job} />
                </div>
              )}
            </JobCard>
          ))}
          {data.jobs.totalCount === 0 && <p className="card p-10 text-center text-sm text-muted">{EMPTY[tracking]}</p>}
          <Pagination page={data.jobs.page} totalPages={data.jobs.totalPages} onChange={(next) => setParams({ tab: tracking, page: next })} />
        </div>
      )}
    </>
  )
}
