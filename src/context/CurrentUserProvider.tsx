import type { ReactNode } from 'react'
import { useAuth } from '../auth/authContext'
import { useCurrentUser } from '../hooks/useCurrentUser'
import { CurrentUserContext } from './currentUserContext'

export default function CurrentUserProvider({ children }: { children: ReactNode }) {
  const { accountId } = useAuth()
  const state = useCurrentUser(accountId)
  return <CurrentUserContext value={state}>{children}</CurrentUserContext>
}
