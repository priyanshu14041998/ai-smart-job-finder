export default function ScoreMeter({ label, value, hint }) {
  return (
    <div className="card p-5">
      <p className="text-sm text-muted">{label}</p>
      <p className="mt-1 text-3xl font-bold tracking-tight">
        {value}
        <span className="text-base font-semibold text-muted"> / 100</span>
      </p>
      <div
        role="meter"
        aria-label={label}
        aria-valuenow={value}
        aria-valuemin={0}
        aria-valuemax={100}
        className="mt-3 h-2 overflow-hidden rounded-full bg-brand-soft"
      >
        <div className="h-full rounded-full bg-brand" style={{ width: `${value}%` }} />
      </div>
      <p className="mt-3 text-xs text-muted">{hint}</p>
    </div>
  )
}
