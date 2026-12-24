import { useState } from 'react'
import { useSubmit } from '../hooks/useSubmit.js'
import { removeApplication, setApplication } from '../services/jobService.js'
import { APPLICATION_STATUSES } from '../utils/format.js'
import Alert from './Alert.jsx'

/** Records the user's own application. JobFinder never applies on anyone's behalf. */
export default function ApplicationForm({ job, onRemoved }) {
  const [isTracked, setIsTracked] = useState(Boolean(job.applicationStatus))
  const [status, setStatus] = useState(job.applicationStatus ?? 'Applied')
  const [notes, setNotes] = useState(job.applicationNotes ?? '')
  const [isSaved, setIsSaved] = useState(false)

  const save = useSubmit(async (event) => {
    event.preventDefault()
    await setApplication(job.id, { status, notes })
    setIsTracked(true)
    setIsSaved(true)
  })
  const remove = useSubmit(async () => {
    await removeApplication(job.id)
    setIsTracked(false)
    setIsSaved(false)
    onRemoved?.()
  })
  const change = (setter) => (event) => {
    setter(event.target.value)
    setIsSaved(false)
  }

  return (
    <form onSubmit={save.submit} className="space-y-3">
      <Alert>{save.error ?? remove.error}</Alert>
      <div className="grid gap-3 sm:grid-cols-[11rem_1fr]">
        <label className="text-xs font-semibold text-muted">
          Application status
          <select className="input mt-1 text-ink" value={status} onChange={change(setStatus)}>
            {APPLICATION_STATUSES.map((s) => (
              <option key={s}>{s}</option>
            ))}
          </select>
        </label>
        <label className="text-xs font-semibold text-muted">
          Notes
          <input className="input mt-1 text-ink" value={notes} maxLength={2000} onChange={change(setNotes)} placeholder="Interview date, contact person…" />
        </label>
      </div>
      <div className="flex items-center gap-2">
        <button type="submit" className="btn btn-secondary" disabled={save.isPending || isSaved}>
          {isSaved ? 'Saved' : isTracked ? 'Update' : 'Track application'}
        </button>
        {isTracked && (
          <button type="button" className="btn text-muted hover:text-ink" disabled={remove.isPending} onClick={remove.submit}>
            Stop tracking
          </button>
        )}
      </div>
    </form>
  )
}
