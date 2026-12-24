export default function MatchBadge({ match }) {
  if (!match) return null
  return (
    <span
      className={`shrink-0 rounded-lg px-3 py-1.5 text-sm font-bold ${
        match.overall >= 60 ? 'bg-brand text-white' : 'bg-brand-soft text-brand-dark'
      }`}
    >
      {match.overall}% match
    </span>
  )
}
