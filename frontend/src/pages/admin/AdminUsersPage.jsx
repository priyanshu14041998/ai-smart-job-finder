import { useEffect, useState } from 'react'
import Alert from '../../components/Alert.jsx'
import PageHeader from '../../components/PageHeader.jsx'
import Spinner from '../../components/Spinner.jsx'
import { useAuth } from '../../hooks/useAuth.js'
import { useDebounce } from '../../hooks/useDebounce.js'
import { useSubmit } from '../../hooks/useSubmit.js'
import { getUsers, setUserStatus } from '../../services/adminService.js'
import { getErrorMessage } from '../../utils/errors.js'
import { formatDate, formatDateTime } from '../../utils/format.js'

const PAGE_SIZE = 10

export default function AdminUsersPage() {
  const { user: currentUser } = useAuth()
  const [searchText, setSearchText] = useState('')
  const [page, setPage] = useState(1)
  const [result, setResult] = useState(null)
  const [loadError, setLoadError] = useState(null)
  const search = useDebounce(searchText.trim())

  useEffect(() => {
    const controller = new AbortController()
    getUsers({ search, page, pageSize: PAGE_SIZE }, controller.signal)
      .then((data) => {
        setResult(data)
        setLoadError(null)
      })
      .catch((err) => {
        if (!controller.signal.aborted) setLoadError(getErrorMessage(err))
      })
    return () => controller.abort()
  }, [search, page])

  const toggle = useSubmit(async (user) => {
    if (user.isActive && !window.confirm(`Deactivate ${user.fullName}? They will be signed out immediately.`)) return
    await setUserStatus(user.id, !user.isActive)
    setResult((current) => ({
      ...current,
      items: current.items.map((item) => (item.id === user.id ? { ...item, isActive: !user.isActive } : item)),
    }))
  })

  return (
    <>
      <PageHeader title="Users" description="Find accounts and control who can sign in" />
      <input
        type="search"
        className="input mb-4 max-w-sm"
        placeholder="Search by name or email"
        aria-label="Search users"
        maxLength={100}
        value={searchText}
        onChange={(event) => {
          setSearchText(event.target.value)
          setPage(1)
        }}
      />
      <Alert>{loadError ?? toggle.error}</Alert>
      {!result && !loadError && <Spinner />}
      {result && (
        <div className="card mt-4 overflow-hidden">
          <div className="overflow-x-auto">
            <table className="w-full min-w-3xl text-left text-sm">
              <thead className="border-b border-line text-muted">
                <tr>
                  {['User', 'Role', 'Status', 'Registered', 'Last sign-in'].map((heading) => (
                    <th key={heading} scope="col" className="px-5 py-3 font-semibold">
                      {heading}
                    </th>
                  ))}
                  <th scope="col" className="px-5 py-3">
                    <span className="sr-only">Actions</span>
                  </th>
                </tr>
              </thead>
              <tbody className="divide-y divide-line">
                {result.items.map((user) => (
                  <tr key={user.id}>
                    <td className="px-5 py-3">
                      <p className="font-semibold">{user.fullName}</p>
                      <p className="text-muted">{user.email}</p>
                    </td>
                    <td className="px-5 py-3">{user.roles.join(', ')}</td>
                    <td className="px-5 py-3">
                      <span
                        className={`rounded-full px-2.5 py-1 text-xs font-semibold ${
                          user.isActive ? 'bg-brand-soft text-brand-dark' : 'bg-red-50 text-red-800'
                        }`}
                      >
                        {user.isActive ? 'Active' : 'Deactivated'}
                      </span>
                    </td>
                    <td className="px-5 py-3 whitespace-nowrap">{formatDate(user.createdAtUtc)}</td>
                    <td className="px-5 py-3 whitespace-nowrap">{formatDateTime(user.lastLoginAtUtc)}</td>
                    <td className="px-5 py-3 text-right">
                      {user.id !== currentUser.id && (
                        <button
                          type="button"
                          className="btn btn-secondary"
                          disabled={toggle.isPending}
                          onClick={() => toggle.submit(user)}
                        >
                          {user.isActive ? 'Deactivate' : 'Activate'}
                        </button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          {result.items.length === 0 && (
            <p className="px-5 py-12 text-center text-sm text-muted">No users match this search.</p>
          )}
          <div className="flex items-center justify-between border-t border-line px-5 py-3 text-sm text-muted">
            <span>
              {result.totalCount} {result.totalCount === 1 ? 'user' : 'users'}
            </span>
            {result.totalPages > 1 && (
              <div className="flex items-center gap-3">
                <button type="button" className="btn btn-secondary" disabled={page <= 1} onClick={() => setPage(page - 1)}>
                  Previous
                </button>
                <span>
                  Page {result.page} of {result.totalPages}
                </span>
                <button
                  type="button"
                  className="btn btn-secondary"
                  disabled={page >= result.totalPages}
                  onClick={() => setPage(page + 1)}
                >
                  Next
                </button>
              </div>
            )}
          </div>
        </div>
      )}
    </>
  )
}
