const STYLES = {
  brand: 'bg-brand-soft text-brand-dark',
  plain: 'border border-line text-muted',
}

export default function Tags({ items, tone = 'brand' }) {
  return (
    <ul className="flex flex-wrap gap-1.5">
      {items.map((item) => (
        <li key={item} className={`rounded-md px-2.5 py-1 text-xs font-semibold ${STYLES[tone]}`}>
          {item}
        </li>
      ))}
    </ul>
  )
}
