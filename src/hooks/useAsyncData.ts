import { useCallback, useEffect, useState } from 'react'

export type AsyncLoader<T> = (signal: AbortSignal) => Promise<T>

export interface AsyncDataState<T> {
  data: T | null
  error: Error | null
  isLoading: boolean
  reload: () => void
}

interface LoadState<T> {
  data: T | null
  error: Error | null
  isLoading: boolean
}

const toError = (reason: unknown) => (reason instanceof Error ? reason : new Error('Something went wrong.'))

export function useAsyncData<T>(load: AsyncLoader<T> | null): AsyncDataState<T> {
  const [requestId, setRequestId] = useState(0)
  const [current, setCurrent] = useState({ load, requestId })
  const [state, setState] = useState<LoadState<T>>({ data: null, error: null, isLoading: load !== null })

  if (current.load !== load || current.requestId !== requestId) {
    const sameLoader = current.load === load
    setCurrent({ load, requestId })
    setState({ data: sameLoader ? state.data : null, error: null, isLoading: load !== null })
  }

  useEffect(() => {
    if (!load) return
    const controller = new AbortController()
    load(controller.signal).then(
      (data) => {
        if (!controller.signal.aborted) setState({ data, error: null, isLoading: false })
      },
      (reason: unknown) => {
        if (!controller.signal.aborted) setState({ data: null, error: toError(reason), isLoading: false })
      },
    )
    return () => controller.abort()
  }, [load, requestId])

  const reload = useCallback(() => setRequestId((id) => id + 1), [])

  return { ...state, reload }
}
