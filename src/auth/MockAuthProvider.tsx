import { useCallback, useMemo, useState, type ReactNode } from 'react'
import { endMockSession, getMockSessionKey, startMockSession } from '../mocks/mockUserSelection'
import { isMockUserKey, type MockUserKey } from '../mocks/mockUsers'
import { AuthContext, type AuthState, type SignInOptions } from './authContext'
import { clearReturnTo, saveReturnTo } from './returnTo'

export default function MockAuthProvider({ children }: { children: ReactNode }) {
  const [sessionKey, setSessionKey] = useState<MockUserKey | null>(getMockSessionKey)
  const [error, setError] = useState<string | null>(null)

  const signIn = useCallback(({ returnTo, mockUserKey }: SignInOptions) => {
    if (!isMockUserKey(mockUserKey)) {
      setError('Pick a mock user to sign in.')
      return
    }
    saveReturnTo(returnTo)
    startMockSession(mockUserKey)
    setError(null)
    setSessionKey(mockUserKey)
  }, [])

  const endSession = useCallback(() => {
    endMockSession()
    setSessionKey(null)
  }, [])

  const signInAgain = useCallback(
    (returnTo: string) => {
      saveReturnTo(returnTo)
      endSession()
    },
    [endSession],
  )

  const signOut = useCallback(() => {
    clearReturnTo()
    endMockSession()
    window.location.replace('/')
  }, [])

  const value = useMemo<AuthState>(
    () => ({
      status: sessionKey ? 'signedIn' : 'signedOut',
      accountId: sessionKey,
      isConfigured: true,
      isRedirecting: false,
      error,
      signIn,
      signInAgain,
      signOut,
      clearError: () => setError(null),
    }),
    [sessionKey, error, signIn, signInAgain, signOut],
  )

  return <AuthContext value={value}>{children}</AuthContext>
}
