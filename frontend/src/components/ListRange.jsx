export const PAGE_SIZES = [10, 20, 50]

/** "Showing 11–20 of 971 jobs", with a choice of how many to show. */
export default function ListRange({ page, pageSize, totalCount, noun, onPageSizeChange }) {
  if (totalCount === 0) return <p>No {noun}</p>
  const first = (page - 1) * pageSize + 1
  return (
    <div className="flex flex-wrap items-center gap-x-4 gap-y-2">
      <p>
        Showing {first.toLocaleString()}–{Math.min(page * pageSize, totalCount).toLocaleString()} of {totalCount.toLocaleString()} {noun}
      </p>
      <label className="flex items-center gap-2">
        Per page
        <select className="input w-20 text-ink" value={pageSize} onChange={(event) => onPageSizeChange(Number(event.target.value))}>
          {PAGE_SIZES.map((size) => (
            <option key={size}>{size}</option>
          ))}
        </select>
      </label>
    </div>
  )
}
