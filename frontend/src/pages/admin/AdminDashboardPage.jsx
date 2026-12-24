import { useEffect, useState } from 'react'
import Alert from '../../components/Alert.jsx'
import PageHeader from '../../components/PageHeader.jsx'
import Spinner from '../../components/Spinner.jsx'
import { getDashboard } from '../../services/adminService.js'
import { getErrorMessage } from '../../utils/errors.js'

const STATS = [
  { key: 'totalUsers', label: 'Registered users' },
  { key: 'activeUsers', label: 'Active users' },
  { key: 'newUsersLast7Days', label: 'New in the last 7 days' },
  { key: 'totalResumes', label: 'Uploaded resumes' },
  { key: 'totalAnalyses', label: 'AI analyses' },
  { key: 'activeJobs', label: 'Active job listings' },
  { key: 'activeCompanies', label: 'Active companies' },
  { key: 'enabledJobSources', label: 'Enabled job sources' },
]

export default function AdminDashboardPage() {
  const [summary, setSummary] = useState(null)
  const [error, setError] = useState(null)

  useEffect(() => {
    const controller = new AbortController()
    getDashboard(controller.signal)
      .then(setSummary)
      .catch((err) => {
        if (!controller.signal.aborted) setError(getErrorMessage(err))
      })
    return () => controller.abort()
  }, [])

  return (
    <>
      <PageHeader title="Overview" description="What is in the system right now" />
      <Alert>{error}</Alert>
      {!summary && !error && <Spinner />}
      {summary && (
        <dl className="grid grid-cols-2 gap-4 lg:grid-cols-4">
          {STATS.map(({ key, label }) => (
            <div key={key} className="card flex flex-col p-5">
              <dt className="text-sm text-muted">{label}</dt>
              <dd className="mt-auto pt-2 text-3xl font-bold tracking-tight">{summary[key].toLocaleString()}</dd>
            </div>
          ))}
        </dl>
      )}
    </>
  )
}
