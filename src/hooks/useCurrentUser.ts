import { useCallback, useEffect, useState } from 'react'
import { getCurrentUser } from '../services/userService'
import type { User } from '../types/user'

export interface CurrentUserState {
  user: User | null
  isLoading: boolean
  error: Error | null
  reload: () => void
}

export function useCurrentUser(accountId: string | null): CurrentUserState {
  const [user, setUser] = useState<User | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<Error | null>(null)
  const [requestId, setRequestId] = useState(0)
  const [loadedAccountId, setLoadedAccountId] = useState(accountId)

  if (loadedAccountId !== accountId) {
    setLoadedAccountId(accountId)
    setIsLoading(true)
  }

  useEffect(() => {
    const controller = new AbortController()

    getCurrentUser(controller.signal)
      .then((result) => {
        if (controller.signal.aborted) return
        setUser(result)
        setError(null)
      })
      .catch((reason: unknown) => {
        if (controller.signal.aborted) return
        setUser(null)
        setError(reason instanceof Error ? reason : new Error('Could not load the current user.'))
      })
      .finally(() => {
        if (!controller.signal.aborted) setIsLoading(false)
      })

    return () => controller.abort()
  }, [requestId, accountId])

  const reload = useCallback(() => {
    setIsLoading(true)
    setRequestId((id) => id + 1)
  }, [])

  return { user, isLoading, error, reload }
}
