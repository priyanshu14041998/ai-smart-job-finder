import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth.js'
import { homePathFor } from '../utils/roles.js'
import Spinner from './Spinner.jsx'

/** UI convenience only; the API enforces roles on every request. */
export function ProtectedRoute({ role }) {
  const { user, isLoading } = useAuth()
  const location = useLocation()
  if (isLoading) return <Spinner fullPage />
  if (!user) return <Navigate to="/login" state={{ from: location.pathname }} replace />
  if (!user.roles.includes(role)) return <Navigate to={homePathFor(user)} replace />
  return <Outlet />
}

/** Sends people who are already signed in to where they were going, or to their home page. */
export function GuestRoute() {
  const { user, isLoading } = useAuth()
  const location = useLocation()
  if (isLoading) return <Spinner fullPage />
  if (user) return <Navigate to={location.state?.from ?? homePathFor(user)} replace />
  return <Outlet />
}
