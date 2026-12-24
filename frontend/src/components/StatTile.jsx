import { Link } from 'react-router-dom'

export default function StatTile({ label, value, to }) {
  const content = (
    <>
      <dt className="text-sm text-muted">{label}</dt>
      <dd className="mt-auto pt-2 text-3xl font-bold tracking-tight">
        {typeof value === 'number' ? value.toLocaleString() : (value ?? '–')}
      </dd>
    </>
  )
  return to ? (
    <Link to={to} className="card flex flex-col p-5 hover:border-brand">
      {content}
    </Link>
  ) : (
    <div className="card flex flex-col p-5">{content}</div>
  )
}
