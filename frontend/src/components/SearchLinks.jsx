import { useCallback } from 'react'
import { useLoad } from '../hooks/useLoad.js'
import { getSearchLinks } from '../services/jobService.js'

export default function SearchLinks({ search, location }) {
  const { data } = useLoad(
    useCallback((signal) => getSearchLinks({ search: search || undefined, location: location || undefined }, signal), [search, location]),
  )
  if (!data) return null
  return (
    <section className="card p-5">
      <h2 className="text-sm font-bold">Search other job sites</h2>
      <p className="mt-1 text-sm text-muted">These sites do not share their listings, so this search opens there.</p>
      <div className="mt-3 flex flex-wrap gap-2">
        {data.map((link) => (
          <a key={link.name} href={link.url} target="_blank" rel="noreferrer" className="btn btn-secondary">
            {link.name}
          </a>
        ))}
      </div>
    </section>
  )
}
