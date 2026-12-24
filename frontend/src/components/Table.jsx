export default function Table({ columns, items, footer }) {
  return (
    <div className="card overflow-hidden">
      <div className="relative overflow-x-auto">
        <table className="w-full min-w-3xl text-left text-sm">
          <thead className="border-b border-line text-muted">
            <tr>
              {columns.map(({ label }) => (
                <th key={label} scope="col" className="px-5 py-3 font-semibold">
                  {label === 'Actions' ? <span className="sr-only">Actions</span> : label}
                </th>
              ))}
            </tr>
          </thead>
          <tbody className="divide-y divide-line">
            {items.map((item) => (
              <tr key={item.id}>
                {columns.map(({ label, render }) => (
                  <td key={label} className={`px-5 py-3 ${label === 'Actions' ? 'text-right whitespace-nowrap' : ''}`}>
                    {render(item)}
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {items.length === 0 && <p className="px-5 py-12 text-center text-sm text-muted">Nothing found.</p>}
      {footer && <div className="flex flex-wrap items-center justify-between gap-2 border-t border-line px-5 py-3 text-sm text-muted">{footer}</div>}
    </div>
  )
}
