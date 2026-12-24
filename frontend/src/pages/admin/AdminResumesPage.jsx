import Alert from '../../components/Alert.jsx'
import PageHeader from '../../components/PageHeader.jsx'
import SearchableTable from '../../components/SearchableTable.jsx'
import { useSubmit } from '../../hooks/useSubmit.js'
import { downloadResume, getResumes } from '../../services/adminService.js'
import { formatDateTime } from '../../utils/format.js'

export default function AdminResumesPage() {
  const download = useSubmit((resume) => downloadResume(resume.id, resume.fileName))
  const columns = () => [
    { label: 'File', render: (r) => <span className="font-semibold">{r.fileName}</span> },
    {
      label: 'User',
      render: (r) => (
        <>
          <p>{r.userName}</p>
          <p className="text-muted">{r.userEmail}</p>
        </>
      ),
    },
    { label: 'Score', render: (r) => r.overallScore ?? 'Not analyzed' },
    { label: 'Uploaded', render: (r) => formatDateTime(r.uploadedAtUtc) },
    {
      label: 'Actions',
      render: (r) => (
        <button type="button" className="btn btn-secondary" disabled={download.isPending} onClick={() => download.submit(r)}>
          Download
        </button>
      ),
    },
  ]
  return (
    <>
      <PageHeader title="Resumes" description="Resumes contain personal data. Open them only when you need to." />
      <Alert>{download.error}</Alert>
      <SearchableTable load={getResumes} columns={columns} placeholder="Search by user or file name" />
    </>
  )
}
