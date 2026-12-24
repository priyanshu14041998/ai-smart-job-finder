import { Link, useLocation } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import FormField from '../components/FormField.jsx'
import { useAuth } from '../hooks/useAuth.js'
import { useSubmit } from '../hooks/useSubmit.js'

export default function LoginPage() {
  const { login } = useAuth()
  const { submit, isPending, error } = useSubmit(login) // GuestRoute redirects once signed in.
  const location = useLocation()

  const handleSubmit = (event) => {
    event.preventDefault()
    submit(Object.fromEntries(new FormData(event.currentTarget)))
  }

  return (
    <>
      <h1 className="text-3xl font-bold tracking-tight">Sign in</h1>
      <p className="mt-2 text-sm text-muted">
        New here?{' '}
        <Link to="/register" state={location.state} className="font-semibold text-brand hover:underline">
          Create an account
        </Link>
      </p>
      <form onSubmit={handleSubmit} className="mt-8 space-y-5">
        <Alert>{error}</Alert>
        <FormField label="Email" name="email" type="email" autoComplete="email" maxLength={256} required />
        <FormField label="Password" name="password" type="password" autoComplete="current-password" maxLength={128} required />
        <button type="submit" className="btn btn-primary w-full py-2.5" disabled={isPending}>
          {isPending ? 'Signing in…' : 'Sign in'}
        </button>
      </form>
    </>
  )
}
