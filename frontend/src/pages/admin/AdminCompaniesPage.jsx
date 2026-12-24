import { useState } from 'react'
import Alert from '../../components/Alert.jsx'
import FormField from '../../components/FormField.jsx'
import PageHeader from '../../components/PageHeader.jsx'
import SearchableTable from '../../components/SearchableTable.jsx'
import StatusPill from '../../components/StatusPill.jsx'
import { useLoad } from '../../hooks/useLoad.js'
import { useSubmit } from '../../hooks/useSubmit.js'
import { getCategories, getCompanies, getJobSources, saveCategory, saveCompany } from '../../services/adminService.js'

function CompanyForm({ company, categories, sources, onSaved, onCancel }) {
  const save = useSubmit(async (event) => {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    await saveCompany(company.id, {
      name: form.get('name'),
      careersUrl: form.get('careersUrl') || null,
      isActive: form.get('isActive') === 'on',
      jobSourceId: Number(form.get('jobSourceId')) || null,
      jobBoardToken: form.get('jobBoardToken') || null,
      categoryIds: form.getAll('categoryIds').map(Number),
    })
    onSaved()
  })
  return (
    <form onSubmit={save.submit} className="card mb-6 space-y-4 p-6">
      <h2 className="font-bold">{company.id ? `Edit ${company.name}` : 'Add a company'}</h2>
      <Alert>{save.error}</Alert>
      <div className="grid gap-4 sm:grid-cols-2">
        <FormField label="Name" name="name" defaultValue={company.name} maxLength={200} required />
        <FormField label="Career page" name="careersUrl" type="url" defaultValue={company.careersUrl ?? ''} maxLength={500} />
        <label className="text-sm font-semibold">
          Job feed
          <select name="jobSourceId" className="input mt-1.5 font-normal" defaultValue={company.jobSourceId ?? ''}>
            <option value="">None</option>
            {sources.filter((s) => s.type === 'Api').map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
          </select>
        </label>
        <FormField
          label="Company name in the feed"
          name="jobBoardToken"
          defaultValue={company.jobBoardToken ?? ''}
          maxLength={100}
          hint="The part after the domain, e.g. “meesho” in jobs.lever.co/meesho"
        />
      </div>
      <fieldset>
        <legend className="text-sm font-semibold">Categories</legend>
        <div className="mt-2 flex flex-wrap gap-4 text-sm">
          {categories.map((c) => (
            <label key={c.id} className="flex items-center gap-2">
              <input type="checkbox" name="categoryIds" value={c.id} className="accent-brand" defaultChecked={company.categoryIds.includes(c.id)} />
              {c.name}
            </label>
          ))}
        </div>
      </fieldset>
      <label className="flex items-center gap-2 text-sm font-semibold">
        <input type="checkbox" name="isActive" className="accent-brand" defaultChecked={company.isActive} />
        Show this company’s jobs
      </label>
      <div className="flex gap-2">
        <button type="submit" className="btn btn-primary" disabled={save.isPending}>
          Save
        </button>
        <button type="button" className="btn btn-secondary" onClick={onCancel}>
          Cancel
        </button>
      </div>
    </form>
  )
}

function Categories({ categories, reload }) {
  const save = useSubmit(async (event, id) => {
    event.preventDefault()
    const element = event.currentTarget
    const form = new FormData(element)
    await saveCategory(id, { name: form.get('name'), type: form.get('type') })
    if (!id) element.reset()
    reload()
  })
  return (
    <section className="card mt-8 p-6">
      <h2 className="font-bold">Categories</h2>
      <Alert>{save.error}</Alert>
      {[...categories, { id: null, name: '', type: 'Size', companies: 0 }].map((c) => (
        <form key={c.id ?? 'new'} onSubmit={(event) => save.submit(event, c.id)} className="mt-3 flex flex-wrap items-center gap-2">
          <input name="name" className="input w-52" defaultValue={c.name} placeholder="New category" aria-label="Category name" maxLength={100} required />
          <select name="type" className="input w-40" defaultValue={c.type} aria-label="Category type">
            <option value="Size">Company size</option>
            <option value="BusinessModel">Business model</option>
          </select>
          <button type="submit" className="btn btn-secondary" disabled={save.isPending}>
            {c.id ? 'Save' : 'Add'}
          </button>
          {c.id && <span className="text-sm text-muted">{c.companies} companies</span>}
        </form>
      ))}
    </section>
  )
}

const NEW_COMPANY = { id: null, name: '', isActive: true, categoryIds: [] }

export default function AdminCompaniesPage() {
  const categories = useLoad(getCategories)
  const sources = useLoad(getJobSources)
  const [edited, setEdited] = useState(null)
  const [version, setVersion] = useState(0)
  const categoryNames = (ids) => ids.map((id) => categories.data?.find((c) => c.id === id)?.name).filter(Boolean).join(', ')

  const edit = (company) => {
    setEdited(company)
    window.scrollTo(0, 0)
  }
  const columns = () => [
    { label: 'Company', render: (c) => <span className="font-semibold">{c.name}</span> },
    { label: 'Categories', render: (c) => categoryNames(c.categoryIds) },
    { label: 'Job feed', render: (c) => sources.data?.find((s) => s.id === c.jobSourceId)?.name ?? 'None' },
    { label: 'Open jobs', render: (c) => c.openJobs },
    { label: 'Status', render: (c) => <StatusPill isOn={c.isActive} on="Active" off="Hidden" /> },
    {
      label: 'Actions',
      render: (c) => (
        <button type="button" className="btn btn-secondary" onClick={() => edit(c)}>
          Edit
        </button>
      ),
    },
  ]

  return (
    <>
      <div className="flex flex-wrap items-start justify-between gap-x-4">
        <PageHeader title="Companies" description="Whose career pages are read, and how companies are categorized" />
        <button type="button" className="btn btn-primary mb-6" onClick={() => edit(NEW_COMPANY)}>
          Add company
        </button>
      </div>
      <Alert>{categories.error ?? sources.error}</Alert>
      {edited && categories.data && sources.data && (
        <CompanyForm
          key={edited.id ?? 'new'}
          company={edited}
          categories={categories.data}
          sources={sources.data}
          onCancel={() => setEdited(null)}
          onSaved={() => {
            setEdited(null)
            setVersion((v) => v + 1)
            categories.reload()
          }}
        />
      )}
      <SearchableTable load={getCompanies} columns={columns} placeholder="Search companies" version={version} />
      {categories.data && <Categories categories={categories.data} reload={categories.reload} />}
    </>
  )
}
