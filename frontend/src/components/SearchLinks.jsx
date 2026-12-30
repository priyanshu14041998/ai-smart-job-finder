import { useCallback } from 'react'
import { useLoad } from '../hooks/useLoad.js'
import { getSearchLinks } from '../services/jobService.js'

function LinkGroup({ title, links }) {
  return (
    <div>
      <h3 className="text-xs font-semibold text-muted">{title}</h3>
      <ul className="mt-2 grid grid-cols-2 gap-2 sm:grid-cols-3 lg:grid-cols-4">
        {links.map((link) => (
          <li key={link.name}>
            <a
              href={link.url}
              target="_blank"
              rel="noreferrer"
              className="block h-full rounded-lg border border-line px-3 py-2 hover:border-brand"
            >
              <span className="block text-sm font-semibold text-brand">{link.name} ↗</span>
              <span className="block text-xs text-muted">{link.hint}</span>
            </a>
          </li>
        ))}
      </ul>
    </div>
  )
}

export default function SearchLinks({ search, location }) {
  const { data } = useLoad(
    useCallback((signal) => getSearchLinks({ search: search || undefined, location: location || undefined }, signal), [search, location]),
  )
  if (!data) return null
  return (
    <section className="card space-y-4 p-5" aria-labelledby="other-sites">
      <div>
        <h2 id="other-sites" className="text-sm font-bold">More jobs on Naukri, Indeed and startup sites</h2>
        <p className="mt-1 text-sm text-muted">
          These sites do not let other apps show their jobs. Click one to open {search ? `“${search}”` : 'your search'} there.
        </p>
      </div>
      <LinkGroup title="Job sites" links={data.filter((link) => !link.forStartups)} />
      <LinkGroup title="Startup jobs" links={data.filter((link) => link.forStartups)} />
    </section>
  )
}
