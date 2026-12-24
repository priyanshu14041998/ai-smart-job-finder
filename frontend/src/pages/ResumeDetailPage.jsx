import { useCallback } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import PageHeader from '../components/PageHeader.jsx'
import ResumeAnalysis from '../components/ResumeAnalysis.jsx'
import Spinner from '../components/Spinner.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { useSubmit } from '../hooks/useSubmit.js'
import { analyzeResume, deleteResume, downloadResume, getResume } from '../services/resumeService.js'
import { formatDateTime, formatFileSize } from '../utils/format.js'

export default function ResumeDetailPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const location = useLocation()
  const { data: resume, error, setData } = useLoad(useCallback((signal) => getResume(id, signal), [id]))

  const analyze = useSubmit(async () => {
    const updated = await analyzeResume(id)
    setData(updated)
    navigate('.', { replace: true, state: null }) // Clears the error handed over by the upload.
  })
  const download = useSubmit(() => downloadResume(id, resume.fileName))
  const remove = useSubmit(async () => {
    if (!window.confirm(`Delete ${resume.fileName} and its analysis? This cannot be undone.`)) return
    await deleteResume(id)
    navigate('/resumes', { replace: true })
  })
  const isBusy = analyze.isPending || download.isPending || remove.isPending
  const actionError = analyze.error ?? download.error ?? remove.error
  const uploadError = analyze.isPending ? null : location.state?.analysisError

  return (
    <>
      <Link to="/resumes" className="mb-4 inline-block text-sm font-semibold text-brand hover:underline">
        ← My resumes
      </Link>
      <Alert>{error}</Alert>
      {!resume && !error && <Spinner />}
      {resume && (
        <>
          <div className="flex flex-wrap items-start justify-between gap-x-4 [overflow-wrap:anywhere]">
            <PageHeader
              title={resume.fileName}
              description={`Uploaded ${formatDateTime(resume.uploadedAtUtc)} · ${formatFileSize(resume.fileSizeBytes)}`}
            />
            <div className="mb-6 flex flex-wrap gap-2">
              {resume.isAiConfigured && (
                <button type="button" className={`btn ${resume.analysis ? 'btn-secondary' : 'btn-primary'}`} disabled={isBusy} onClick={analyze.submit}>
                  {analyze.isPending ? 'Analyzing…' : resume.analysis ? 'Analyze again' : 'Analyze with AI'}
                </button>
              )}
              <button type="button" className="btn btn-secondary" disabled={isBusy} onClick={download.submit}>
                Download
              </button>
              <button type="button" className="btn btn-secondary" disabled={isBusy} onClick={remove.submit}>
                Delete
              </button>
            </div>
          </div>

          <div className="space-y-4">
            <Alert>{actionError ?? uploadError}</Alert>
            <section className="card flex flex-wrap items-center justify-between gap-4 border-brand p-6">
              <div>
                <h2 className="font-bold">Your matching jobs are ready</h2>
                <p className="mt-1 text-sm text-muted">Jobs are ranked using your newest resume.</p>
              </div>
              <div className="flex flex-wrap gap-2">
                <Link to="/jobs" className="btn btn-primary">
                  See matching jobs
                </Link>
                <Link to="/companies" className="btn btn-secondary">
                  Companies for me
                </Link>
              </div>
            </section>
            {!resume.isAiConfigured && !resume.analysis && (
              <div className="card p-6 text-sm">
                <h2 className="font-bold">AI analysis is not set up yet</h2>
                <p className="mt-2 text-muted">
                  Job matching works without it. Once the administrator adds a Gemini API key, you can start the
                  analysis here. Until then, check below that your text was read correctly.
                </p>
              </div>
            )}
            {resume.analysis && <ResumeAnalysis analysis={resume.analysis} />}
            <details className="card p-6" open={!resume.analysis}>
              <summary className="cursor-pointer font-bold">Text read from your file</summary>
              <p className="mt-2 text-sm text-muted">
                Screening software sees something similar. Missing or jumbled text here is a warning sign.
              </p>
              <pre className="mt-4 max-h-[32rem] overflow-y-auto rounded-lg bg-canvas p-4 font-sans text-sm [overflow-wrap:anywhere] whitespace-pre-wrap">
                {resume.extractedText}
              </pre>
            </details>
          </div>
        </>
      )}
    </>
  )
}
