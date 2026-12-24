import { useState } from 'react'
import { useSubmit } from '../hooks/useSubmit.js'
import { setSaved } from '../services/jobService.js'

export default function SaveButton({ job }) {
  const [isSaved, setIsSaved] = useState(job.isSaved)
  const { submit, isPending, error } = useSubmit(async () => {
    await setSaved(job.id, !isSaved)
    setIsSaved(!isSaved)
  })
  return (
    <button type="button" className="btn btn-secondary" aria-pressed={isSaved} disabled={isPending} onClick={submit}>
      {error ? 'Try again' : isSaved ? '★ Saved' : '☆ Save'}
    </button>
  )
}
