import { Link, useLocation } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import FormField from '../components/FormField.jsx'
import { useAuth } from '../hooks/useAuth.js'
import { useSubmit } from '../hooks/useSubmit.js'

export default function RegisterPage() {
  const { register } = useAuth()
  const { submit, isPending, error } = useSubmit(register)
  const location = useLocation()

  const handleSubmit = (event) => {
    event.preventDefault()
    submit(Object.fromEntries(new FormData(event.currentTarget)))
  }

  return (
    <>
      <h1 className="text-3xl font-bold tracking-tight">Create your account</h1>
      <p className="mt-2 text-sm text-muted">
        Already registered?{' '}
        <Link to="/login" state={location.state} className="font-semibold text-brand hover:underline">
          Sign in
        </Link>
      </p>
      <form onSubmit={handleSubmit} className="mt-8 space-y-5">
        <Alert>{error}</Alert>
        <FormField label="Full name" name="fullName" autoComplete="name" minLength={2} maxLength={100} required />
        <FormField label="Email" name="email" type="email" autoComplete="email" maxLength={256} required />
        <FormField
          label="Password"
          name="password"
          type="password"
          autoComplete="new-password"
          minLength={8}
          maxLength={128}
          hint="At least 8 characters. A longer phrase is stronger."
          required
        />
        <button type="submit" className="btn btn-primary w-full py-2.5" disabled={isPending}>
          {isPending ? 'Creating account…' : 'Create account'}
        </button>
      </form>
    </>
  )
}
