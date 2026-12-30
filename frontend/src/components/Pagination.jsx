/** The first, last and current page with its neighbours; 0 stands for a gap. */
function pageNumbers(page, totalPages) {
  const shown = [1, page - 1, page, page + 1, totalPages].filter((n) => n >= 1 && n <= totalPages)
  return [...new Set(shown)].flatMap((n, i, all) => (i > 0 && n - all[i - 1] > 1 ? [0, n] : [n]))
}

export default function Pagination({ page, totalPages, onChange }) {
  if (totalPages <= 1) return null
  return (
    <nav aria-label="Pages" className="flex flex-wrap items-center gap-1.5 text-sm text-muted">
      <button type="button" className="btn btn-secondary" disabled={page <= 1} onClick={() => onChange(page - 1)}>
        Previous
      </button>
      {pageNumbers(page, totalPages).map((n, i) =>
        n === 0 ? (
          <span key={`gap-${i}`} aria-hidden="true">
            …
          </span>
        ) : (
          <button
            key={n}
            type="button"
            aria-label={`Page ${n}`}
            aria-current={n === page ? 'page' : undefined}
            className={`btn ${n === page ? 'btn-primary' : 'btn-secondary'}`}
            onClick={() => n !== page && onChange(n)}
          >
            {n}
          </button>
        ),
      )}
      <button type="button" className="btn btn-secondary" disabled={page >= totalPages} onClick={() => onChange(page + 1)}>
        Next
      </button>
    </nav>
  )
}
