import { useCallback, useEffect, useState } from 'react'
import { getErrorMessage } from '../utils/errors.js'

/** Loads data on mount and whenever `load` changes. Pass a stable function: module-level or from useCallback. */
export function useLoad(load) {
  const [state, setState] = useState({ data: null, error: null, source: null })
  const [version, setVersion] = useState(0)

  useEffect(() => {
    const controller = new AbortController()
    load(controller.signal)
      .then((data) => {
        if (!controller.signal.aborted) setState({ data, error: null, source: load })
      })
      .catch((err) => {
        if (!controller.signal.aborted) setState({ data: null, error: getErrorMessage(err), source: load })
      })
    return () => controller.abort()
  }, [load, version])

  const setData = useCallback((data) => setState((s) => ({ ...s, data, error: null })), [])
  const reload = useCallback(() => setVersion((v) => v + 1), [])
  const { data, error, source } = state
  // isStale: the data still belongs to the previous `load`, e.g. to the filters before the last change.
  return { data, error, isStale: data !== null && source !== load, setData, reload }
}
