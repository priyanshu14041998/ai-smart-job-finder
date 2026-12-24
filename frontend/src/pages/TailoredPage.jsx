import { Link, useNavigate } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import FormField from '../components/FormField.jsx'
import PageHeader from '../components/PageHeader.jsx'
import Spinner from '../components/Spinner.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { useSubmit } from '../hooks/useSubmit.js'
import { createTailoredResume, getTailoredResumes } from '../services/aiService.js'
import { formatDateTime } from '../utils/format.js'

export default function TailoredPage() {
  const navigate = useNavigate()
  const { data, error } = useLoad(getTailoredResumes)
  const create = useSubmit(async (event) => {
    event.preventDefault()
    const created = await createTailoredResume(Object.fromEntries(new FormData(event.currentTarget)))
    navigate(`/tailored/${created.id}`)
  })

  return (
    <>
      <PageHeader title="Tailored resumes" description="A version of your resume for each job, using only facts you confirm" />
      <div className="space-y-6">
        <Alert>{error}</Alert>
        {!data && !error && <Spinner />}
        {data?.length > 0 && (
          <ul className="card divide-y divide-line">
            {data.map((item) => (
              <li key={item.id}>
                <Link to={`/tailored/${item.id}`} className="flex items-center justify-between gap-4 px-5 py-4 hover:bg-canvas">
                  <span className="min-w-0">
                    <span className="block truncate text-sm font-semibold">{item.jobTitle}</span>
                    <span className="text-xs text-muted">
                      {item.companyName} · {formatDateTime(item.createdAtUtc)}
                    </span>
                  </span>
                  <span className="shrink-0 text-sm font-semibold text-brand-dark">{item.status === 'Final' ? 'Ready' : 'Needs your review'}</span>
                </Link>
              </li>
            ))}
          </ul>
        )}
        <section className="card p-6">
          <h2 className="font-bold">Tailor for any job description</h2>
          <p className="mt-1 text-sm text-muted">
            For a listed job, use “Tailor my resume” on its page. For a job from Naukri, LinkedIn or elsewhere, paste it here.
            Your resume text is sent to Google Gemini.
          </p>
          <form onSubmit={create.submit} className="mt-5 space-y-4">
            <Alert>{create.error}</Alert>
            <div className="grid gap-4 sm:grid-cols-2">
              <FormField label="Job title" name="jobTitle" maxLength={200} required />
              <FormField label="Company" name="companyName" maxLength={200} required />
            </div>
            <label className="block text-sm font-semibold">
              Job description
              <textarea name="jobDescription" className="input mt-1.5 min-h-48 font-normal" minLength={100} maxLength={20000} required />
            </label>
            <button type="submit" className="btn btn-primary" disabled={create.isPending}>
              {create.isPending ? 'Tailoring, up to a minute…' : 'Tailor my resume'}
            </button>
          </form>
        </section>
      </div>
    </>
  )
}
