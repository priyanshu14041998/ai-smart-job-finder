import Alert from '../../components/Alert.jsx'
import PageHeader from '../../components/PageHeader.jsx'
import SearchableTable from '../../components/SearchableTable.jsx'
import StatusPill from '../../components/StatusPill.jsx'
import { useAuth } from '../../hooks/useAuth.js'
import { useSubmit } from '../../hooks/useSubmit.js'
import { getUsers, setUserStatus } from '../../services/adminService.js'
import { formatDate, formatDateTime } from '../../utils/format.js'

export default function AdminUsersPage() {
  const { user: currentUser } = useAuth()
  const toggle = useSubmit(async (user, reload) => {
    if (user.isActive && !window.confirm(`Deactivate ${user.fullName}? They will be signed out immediately.`)) return
    await setUserStatus(user.id, !user.isActive)
    reload()
  })

  const columns = (reload) => [
    {
      label: 'User',
      render: (user) => (
        <>
          <p className="font-semibold">{user.fullName}</p>
          <p className="text-muted">{user.email}</p>
        </>
      ),
    },
    { label: 'Role', render: (user) => user.roles.join(', ') },
    { label: 'Status', render: (user) => <StatusPill isOn={user.isActive} on="Active" off="Deactivated" /> },
    { label: 'Registered', render: (user) => formatDate(user.createdAtUtc) },
    { label: 'Last sign-in', render: (user) => formatDateTime(user.lastLoginAtUtc) },
    {
      label: 'Actions',
      render: (user) =>
        user.id !== currentUser.id && (
          <button type="button" className="btn btn-secondary" disabled={toggle.isPending} onClick={() => toggle.submit(user, reload)}>
            {user.isActive ? 'Deactivate' : 'Activate'}
          </button>
        ),
    },
  ]

  return (
    <>
      <PageHeader title="Users" description="Find accounts and control who can sign in" />
      <Alert>{toggle.error}</Alert>
      <SearchableTable load={getUsers} columns={columns} placeholder="Search by name or email" />
    </>
  )
}
