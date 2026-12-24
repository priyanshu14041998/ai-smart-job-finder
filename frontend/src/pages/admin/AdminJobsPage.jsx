import { useCallback, useState } from 'react'
import Alert from '../../components/Alert.jsx'
import FormField from '../../components/FormField.jsx'
import PageHeader from '../../components/PageHeader.jsx'
import SearchableTable from '../../components/SearchableTable.jsx'
import StatusPill from '../../components/StatusPill.jsx'
import { useLoad } from '../../hooks/useLoad.js'
import { useSubmit } from '../../hooks/useSubmit.js'
import { createJob, getCompanies, getJobs, setJobHidden } from '../../services/adminService.js'

function JobForm({ onSaved, onCancel }) {
  const companies = useLoad(useCallback((signal) => getCompanies({ pageSize: 100 }, signal), []))
  const save = useSubmit(async (event) => {
    event.preventDefault()
    const form = Object.fromEntries(new FormData(event.currentTarget))
    await createJob({ ...form, companyId: Number(form.companyId) })
    onSaved()
  })
  return (
    <form onSubmit={save.submit} className="card mb-6 space-y-4 p-6">
      <h2 className="font-bold">Add a job</h2>
      <Alert>{companies.error ?? save.error}</Alert>
      <div className="grid gap-4 sm:grid-cols-2">
        <FormField label="Job title" name="title" maxLength={200} required />
        <label className="text-sm font-semibold">
          Company
          <select name="companyId" className="input mt-1.5 font-normal" required defaultValue="">
            <option value="" disabled>
              Choose
            </option>
            {companies.data?.items.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
          </select>
        </label>
        <FormField label="Location" name="location" maxLength={200} />
        <FormField label="Link to apply" name="applyUrl" type="url" maxLength={2000} required />
      </div>
      <label className="block text-sm font-semibold">
        Description
        <textarea name="description" className="input mt-1.5 min-h-40 font-normal" minLength={50} maxLength={20000} required />
        <span className="mt-1.5 block text-xs font-normal text-muted">Skills, experience and education are recognized from this text.</span>
      </label>
      <div className="flex gap-2">
        <button type="submit" className="btn btn-primary" disabled={save.isPending}>
          Add job
        </button>
        <button type="button" className="btn btn-secondary" onClick={onCancel}>
          Cancel
        </button>
      </div>
    </form>
  )
}

export default function AdminJobsPage() {
  const [isAdding, setIsAdding] = useState(false)
  const [version, setVersion] = useState(0)
  const toggle = useSubmit(async (job, reload) => {
    await setJobHidden(job.id, !job.isHidden)
    reload()
  })
  const columns = (reload) => [
    {
      label: 'Job',
      render: (j) => (
        <>
          <a href={j.applyUrl} target="_blank" rel="noreferrer" className="font-semibold text-brand hover:underline">
            {j.title}
          </a>
          <p className="text-muted">{j.companyName}</p>
        </>
      ),
    },
    { label: 'Location', render: (j) => j.location ?? '–' },
    { label: 'Source', render: (j) => j.sourceName },
    { label: 'Status', render: (j) => <StatusPill isOn={j.isActive && !j.isHidden} on="Listed" off={j.isHidden ? 'Hidden' : 'Closed'} /> },
    {
      label: 'Actions',
      render: (j) => (
        <button type="button" className="btn btn-secondary" disabled={toggle.isPending} onClick={() => toggle.submit(j, reload)}>
          {j.isHidden ? 'Show' : 'Hide'}
        </button>
      ),
    },
  ]
  return (
    <>
      <div className="flex flex-wrap items-start justify-between gap-x-4">
        <PageHeader title="Jobs" description="Listings are refreshed automatically. Hidden jobs stay hidden." />
        <button type="button" className="btn btn-primary mb-6" onClick={() => setIsAdding(true)}>
          Add job
        </button>
      </div>
      <Alert>{toggle.error}</Alert>
      {isAdding && (
        <JobForm
          onCancel={() => setIsAdding(false)}
          onSaved={() => {
            setIsAdding(false)
            setVersion((v) => v + 1)
          }}
        />
      )}
      <SearchableTable load={getJobs} columns={columns} placeholder="Search by title or company" version={version} />
    </>
  )
}
