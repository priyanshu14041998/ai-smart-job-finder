import { useId, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { analyzeResume, MAX_FILE_SIZE, uploadResume } from '../services/resumeService.js'
import { getErrorMessage } from '../utils/errors.js'
import Alert from './Alert.jsx'

const STAGE_TEXT = {
  uploading: 'Uploading and reading your file…',
  analyzing: 'Analyzing your resume. This can take up to a minute…',
}

export default function ResumeUpload({ isAiConfigured }) {
  const inputId = useId()
  const navigate = useNavigate()
  const [stage, setStage] = useState(null)
  const [error, setError] = useState(null)
  const [isDragging, setIsDragging] = useState(false)

  const upload = async (file) => {
    if (!file || stage) return
    setError(null)
    if (!/\.(pdf|docx)$/i.test(file.name)) return setError('Please choose a PDF or DOCX file.')
    if (file.size > MAX_FILE_SIZE) return setError('The file is larger than 5 MB.')

    let resume
    try {
      setStage('uploading')
      resume = await uploadResume(file)
    } catch (err) {
      setStage(null)
      return setError(getErrorMessage(err))
    }

    // The resume is saved now, so a failed analysis is shown on its page, where it can be retried.
    let analysisError
    if (isAiConfigured) {
      setStage('analyzing')
      try {
        await analyzeResume(resume.id)
      } catch (err) {
        analysisError = getErrorMessage(err)
      }
    }
    navigate(`/resumes/${resume.id}`, { state: { analysisError } })
  }

  return (
    <section className="card p-6" aria-label="Upload a resume">
      <label
        htmlFor={inputId}
        onDragOver={(event) => {
          event.preventDefault()
          setIsDragging(true)
        }}
        onDragLeave={() => setIsDragging(false)}
        onDrop={(event) => {
          event.preventDefault()
          setIsDragging(false)
          upload(event.dataTransfer.files[0])
        }}
        className={`flex flex-col items-center rounded-lg border-2 border-dashed px-4 py-10 text-center has-focus-visible:border-brand ${
          isDragging ? 'border-brand bg-brand-soft' : 'border-line'
        } ${stage ? '' : 'cursor-pointer hover:border-brand'}`}
      >
        <input
          id={inputId}
          type="file"
          accept=".pdf,.docx"
          className="sr-only"
          disabled={Boolean(stage)}
          onChange={(event) => {
            upload(event.target.files[0])
            event.target.value = '' // Lets the same file be chosen again after an error.
          }}
        />
        {stage ? (
          <>
            <span className="size-8 animate-spin rounded-full border-3 border-line border-t-brand" />
            <span role="status" className="mt-4 text-sm font-semibold">
              {STAGE_TEXT[stage]}
            </span>
          </>
        ) : (
          <>
            <span className="btn btn-primary">Choose your resume</span>
            <span className="mt-3 text-sm text-muted">or drop it here. PDF or DOCX, up to 5 MB.</span>
          </>
        )}
      </label>
      {isAiConfigured && (
        <p className="mt-4 text-xs text-muted">
          The text of your resume, including contact details, is sent to Google Gemini for analysis. On Gemini’s free
          tier, Google may use it to improve its products.
        </p>
      )}
      {error && (
        <div className="mt-4">
          <Alert>{error}</Alert>
        </div>
      )}
    </section>
  )
}
