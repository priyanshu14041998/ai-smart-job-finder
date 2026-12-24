import { useState } from 'react'
import { getErrorMessage } from '../utils/errors.js'

/** Runs an async action while tracking its pending and error state. */
export function useSubmit(action) {
  const [isPending, setIsPending] = useState(false)
  const [error, setError] = useState(null)

  const submit = async (...args) => {
    setIsPending(true)
    setError(null)
    try {
      await action(...args)
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setIsPending(false)
    }
  }
  return { submit, isPending, error }
}
