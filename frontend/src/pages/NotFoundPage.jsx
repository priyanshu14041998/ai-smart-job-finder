import { Link } from 'react-router-dom'

export default function NotFoundPage() {
  return (
    <main className="grid min-h-dvh place-items-center px-6 text-center">
      <div>
        <h1 className="text-3xl font-bold tracking-tight">Page not found</h1>
        <p className="mt-2 text-muted">The page may have moved, or the address may be mistyped.</p>
        <Link to="/" className="btn btn-primary mt-6">
          Go to the start page
        </Link>
      </div>
    </main>
  )
}
