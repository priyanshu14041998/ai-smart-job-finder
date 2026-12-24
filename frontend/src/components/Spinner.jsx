export default function Spinner({ fullPage = false }) {
  return (
    <div role="status" className={`grid place-items-center ${fullPage ? 'min-h-dvh' : 'py-16'}`}>
      <span className="size-8 animate-spin rounded-full border-3 border-line border-t-brand" />
      <span className="sr-only">Loading</span>
    </div>
  )
}
