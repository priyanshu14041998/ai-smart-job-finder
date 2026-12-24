import { Link } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import PageHeader from '../components/PageHeader.jsx'
import ResumeUpload from '../components/ResumeUpload.jsx'
import Spinner from '../components/Spinner.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { getResumes } from '../services/resumeService.js'
import { formatDateTime, formatFileSize } from '../utils/format.js'

export default function ResumesPage() {
  const { data, error } = useLoad(getResumes)

  return (
    <>
      <PageHeader title="My resumes" description="Upload your CV to see its score, strengths and gaps" />
      <Alert>{error}</Alert>
      {!data && !error && <Spinner />}
      {data && (
        <>
          <ResumeUpload isAiConfigured={data.isAiConfigured} />
          {data.resumes.length > 0 && (
            <section className="mt-8" aria-labelledby="history-title">
              <h2 id="history-title" className="mb-3 font-bold">
                Uploaded resumes
              </h2>
              <ul className="card divide-y divide-line">
                {data.resumes.map((resume) => (
                  <li key={resume.id}>
                    <Link to={`/resumes/${resume.id}`} className="flex items-center justify-between gap-4 px-5 py-4 hover:bg-canvas">
                      <span className="min-w-0">
                        <span className="block truncate text-sm font-semibold">{resume.fileName}</span>
                        <span className="text-xs text-muted">
                          {formatDateTime(resume.uploadedAtUtc)} · {formatFileSize(resume.fileSizeBytes)}
                        </span>
                      </span>
                      <span className="shrink-0 text-sm font-semibold text-brand-dark">
                        {resume.overallScore === null ? 'Not analyzed' : `${resume.overallScore} / 100`}
                      </span>
                    </Link>
                  </li>
                ))}
              </ul>
            </section>
          )}
        </>
      )}
    </>
  )
}
