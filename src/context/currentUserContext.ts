import { createContext, useContext } from 'react'
import type { CurrentUserState } from '../hooks/useCurrentUser'

export const CurrentUserContext = createContext<CurrentUserState | null>(null)

export function useCurrentUserContext(): CurrentUserState {
  const value = useContext(CurrentUserContext)
  if (!value) throw new Error('useCurrentUserContext must be used inside CurrentUserProvider.')
  return value
}
