import { useState } from 'react'
import Alert from '../../components/Alert.jsx'
import PageHeader from '../../components/PageHeader.jsx'
import Spinner from '../../components/Spinner.jsx'
import StatusPill from '../../components/StatusPill.jsx'
import Table from '../../components/Table.jsx'
import { useLoad } from '../../hooks/useLoad.js'
import { useSubmit } from '../../hooks/useSubmit.js'
import { getJobSources, setJobSourceEnabled, syncJobs } from '../../services/adminService.js'
import { formatDateTime } from '../../utils/format.js'

const TYPES = {
  Api: 'Read automatically',
  Aggregator: 'Job site with many companies',
  SearchLink: 'Search link',
  CompanyPortal: 'Career page',
  Manual: 'Entered by admins',
}

export default function AdminSourcesPage() {
  const { data, error, reload } = useLoad(getJobSources)
  const [result, setResult] = useState(null)
  const sync = useSubmit(async () => {
    setResult(null)
    setResult(await syncJobs())
    reload()
  })
  const toggle = useSubmit(async (source) => {
    await setJobSourceEnabled(source.id, !source.isEnabled)
    reload()
  })
  const columns = [
    { label: 'Source', render: (s) => <span className="font-semibold">{s.name}</span> },
    { label: 'Type', render: (s) => TYPES[s.type] },
    { label: 'Active jobs', render: (s) => s.activeJobs.toLocaleString() },
    { label: 'Last refreshed', render: (s) => (['Api', 'Aggregator'].includes(s.type) ? formatDateTime(s.lastSyncedAtUtc) : '–') },
    { label: 'Status', render: (s) => <StatusPill isOn={s.isEnabled} on="Enabled" off="Disabled" /> },
    {
      label: 'Actions',
      render: (s) => (
        <button type="button" className="btn btn-secondary" disabled={toggle.isPending} onClick={() => toggle.submit(s)}>
          {s.isEnabled ? 'Disable' : 'Enable'}
        </button>
      ),
    },
  ]
  return (
    <>
      <div className="flex flex-wrap items-start justify-between gap-x-4">
        <PageHeader title="Job sources" description="Listings are refreshed every 6 hours by default" />
        <button type="button" className="btn btn-primary mb-6" disabled={sync.isPending} onClick={sync.submit}>
          {sync.isPending ? 'Refreshing, a few minutes…' : 'Refresh jobs now'}
        </button>
      </div>
      <Alert>{error ?? sync.error ?? toggle.error}</Alert>
      {result && (
        <p role="status" className="card mb-4 p-4 text-sm">
          Refreshed {result.companies - result.failedCompanies} of {result.companies} companies. {result.activeJobs.toLocaleString()} jobs are active.
        </p>
      )}
      {!data && !error && <Spinner />}
      {data && <Table columns={columns} items={data} />}
    </>
  )
}
