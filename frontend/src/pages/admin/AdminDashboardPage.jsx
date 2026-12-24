import Alert from '../../components/Alert.jsx'
import PageHeader from '../../components/PageHeader.jsx'
import Spinner from '../../components/Spinner.jsx'
import StatTile from '../../components/StatTile.jsx'
import { useLoad } from '../../hooks/useLoad.js'
import { getDashboard, getReports } from '../../services/adminService.js'
import { formatDate } from '../../utils/format.js'

function BarList({ title, items, emptyText }) {
  const max = Math.max(1, ...items.map((item) => item.count))
  return (
    <section className="card p-6">
      <h2 className="font-bold">{title}</h2>
      {items.length === 0 && <p className="mt-3 text-sm text-muted">{emptyText}</p>}
      <ul className="mt-4 space-y-3 text-sm">
        {items.map((item) => (
          <li key={item.name}>
            <div className="flex justify-between gap-3">
              <span className="truncate">{item.name}</span>
              <span className="font-semibold">{item.count.toLocaleString()}</span>
            </div>
            <div className="mt-1 h-2 rounded-full bg-brand-soft" aria-hidden="true">
              <div className="h-full rounded-full bg-brand" style={{ width: `${(item.count / max) * 100}%` }} />
            </div>
          </li>
        ))}
      </ul>
    </section>
  )
}

function DailyBars({ title, items }) {
  const max = Math.max(1, ...items.map((item) => item.count))
  return (
    <section className="card p-6">
      <h2 className="font-bold">{title}</h2>
      <ol className="mt-4 flex h-32 items-end gap-1.5">
        {items.map((item) => (
          <li key={item.name} title={`${formatDate(item.name)}: ${item.count}`} className="flex h-full flex-1 items-end rounded-t bg-canvas">
            <span className="sr-only">
              {formatDate(item.name)}: {item.count}
            </span>
            <div className="w-full rounded-t bg-brand" style={{ height: `${(item.count / max) * 100}%` }} />
          </li>
        ))}
      </ol>
      <div className="mt-2 flex justify-between text-xs text-muted">
        <span>{formatDate(items[0].name)}</span>
        <span>Highest: {Math.max(...items.map((i) => i.count))} a day</span>
        <span>{formatDate(items.at(-1).name)}</span>
      </div>
    </section>
  )
}

export default function AdminDashboardPage() {
  const summary = useLoad(getDashboard)
  const reports = useLoad(getReports)
  const s = summary.data
  const r = reports.data

  return (
    <>
      <PageHeader title="Overview" description="What is in the system right now" />
      <Alert>{summary.error ?? reports.error}</Alert>
      {!s && !summary.error && <Spinner />}
      {s && (
        <dl className="grid grid-cols-2 gap-4 lg:grid-cols-4">
          <StatTile label="Registered users" value={s.totalUsers} to="/admin/users" />
          <StatTile label="Active users" value={s.activeUsers} to="/admin/users" />
          <StatTile label="Uploaded resumes" value={s.totalResumes} to="/admin/resumes" />
          <StatTile label="AI analyses" value={s.totalAnalyses} />
          <StatTile label="Active job listings" value={s.activeJobs} to="/admin/jobs" />
          <StatTile label="Active companies" value={s.activeCompanies} to="/admin/companies" />
          <StatTile label="Enabled job sources" value={s.enabledJobSources} to="/admin/sources" />
          <StatTile label="New users, last 7 days" value={s.newUsersLast7Days} to="/admin/users" />
        </dl>
      )}
      {r && (
        <>
          <h2 className="mt-8 mb-4 text-lg font-bold">AI use</h2>
          <dl className="grid grid-cols-2 gap-4 lg:grid-cols-4">
            <StatTile label="Average resume score" value={r.averageScore} />
            <StatTile label="Tokens used for analyses" value={r.inputTokens + r.outputTokens} />
            <StatTile label="Tailored resumes (confirmed)" value={`${r.tailoredResumes} (${r.confirmedResumes})`} />
            <StatTile label="Assistant replies" value={r.assistantReplies} />
          </dl>
          <h2 className="mt-8 mb-4 text-lg font-bold">Activity</h2>
          <div className="grid gap-4 md:grid-cols-2">
            <DailyBars title="New users, last 14 days" items={r.newUsersByDay} />
            <BarList title="Jobs by source" items={r.jobsBySource} emptyText="No jobs yet." />
            <BarList title={`Top searches (${r.searchesLast7Days} in the last 7 days)`} items={r.topSearches} emptyText="No searches yet." />
            <BarList title="Applications by status" items={r.applicationsByStatus} emptyText="No applications yet." />
          </div>
        </>
      )}
    </>
  )
}
