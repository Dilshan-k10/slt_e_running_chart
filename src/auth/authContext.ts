import { createContext, useContext } from 'react'

export type AuthStatus = 'loading' | 'signedOut' | 'signedIn'

export interface SignInOptions {
  returnTo: string
  mockUserKey?: string
}

export interface AuthState {
  status: AuthStatus
  accountId: string | null
  isConfigured: boolean
  isRedirecting: boolean
  error: string | null
  signIn: (options: SignInOptions) => void
  signInAgain: (returnTo: string) => void
  signOut: () => void
  clearError: () => void
}

export const AuthContext = createContext<AuthState | null>(null)

export function useAuth(): AuthState {
  const value = useContext(AuthContext)
  if (!value) throw new Error('useAuth must be used inside an auth provider.')
  return value
}
