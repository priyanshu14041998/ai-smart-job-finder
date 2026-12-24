import { useState } from 'react'
import { NavLink, Outlet } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import Logo from '../components/Logo.jsx'
import { useAuth } from '../hooks/useAuth.js'
import { useSubmit } from '../hooks/useSubmit.js'
import { ROLES } from '../utils/roles.js'

const USER_LINKS = [
  { to: '/dashboard', label: 'Dashboard' },
  { to: '/resumes', label: 'My resumes' },
  { to: '/jobs', label: 'Jobs' },
  { to: '/companies', label: 'Companies' },
  { to: '/tracker', label: 'Saved and applied' },
  { to: '/tailored', label: 'Tailored resumes' },
  { to: '/assistant', label: 'Career assistant' },
  { to: '/preferences', label: 'Preferences' },
]
const ADMIN_LINKS = [
  { to: '/admin', label: 'Overview' },
  { to: '/admin/users', label: 'Users' },
  { to: '/admin/resumes', label: 'Resumes' },
  { to: '/admin/companies', label: 'Companies' },
  { to: '/admin/jobs', label: 'Jobs' },
  { to: '/admin/sources', label: 'Job sources' },
]

export default function AppLayout() {
  const { user, logout } = useAuth()
  const { submit: signOut, isPending, error } = useSubmit(logout)
  const [isMenuOpen, setIsMenuOpen] = useState(false)
  const links = user.roles.includes(ROLES.admin) ? ADMIN_LINKS : USER_LINKS

  return (
    <div className="min-h-dvh lg:grid lg:grid-cols-[15rem_1fr]">
      <aside className="border-b border-line bg-white lg:sticky lg:top-0 lg:flex lg:h-dvh lg:flex-col lg:border-r lg:border-b-0">
        <div className="flex items-center justify-between px-5 py-4">
          <Logo />
          <button
            type="button"
            className="btn btn-secondary lg:hidden"
            aria-expanded={isMenuOpen}
            aria-controls="app-menu"
            onClick={() => setIsMenuOpen((open) => !open)}
          >
            Menu
          </button>
        </div>
        <div id="app-menu" className={`${isMenuOpen ? 'flex' : 'hidden'} flex-1 flex-col lg:flex`}>
          <nav aria-label="Main" className="flex flex-1 flex-col gap-1 px-3 py-2">
            {links.map(({ to, label }) => (
              <NavLink
                key={to}
                to={to}
                end={to === '/admin'}
                onClick={() => setIsMenuOpen(false)}
                className={({ isActive }) =>
                  `rounded-lg px-3 py-2 text-sm font-semibold ${
                    isActive ? 'bg-brand-soft text-brand-dark' : 'text-muted hover:bg-canvas hover:text-ink'
                  }`
                }
              >
                {label}
              </NavLink>
            ))}
          </nav>
          <div className="border-t border-line p-4">
            <p className="truncate text-sm font-semibold">{user.fullName}</p>
            <p className="truncate text-xs text-muted">{user.email}</p>
            <button type="button" className="btn btn-secondary mt-3 w-full" disabled={isPending} onClick={signOut}>
              Sign out
            </button>
          </div>
        </div>
      </aside>
      <main className="mx-auto w-full max-w-6xl min-w-0 px-5 py-8 sm:px-8">
        {error && (
          <div className="mb-6">
            <Alert>{error}</Alert>
          </div>
        )}
        <Outlet />
      </main>
    </div>
  )
}
