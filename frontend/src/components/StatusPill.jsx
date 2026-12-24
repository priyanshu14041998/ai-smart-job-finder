export default function StatusPill({ isOn, on, off }) {
  return (
    <span className={`rounded-full px-2.5 py-1 text-xs font-semibold whitespace-nowrap ${isOn ? 'bg-brand-soft text-brand-dark' : 'bg-red-50 text-red-800'}`}>
      {isOn ? on : off}
    </span>
  )
}
