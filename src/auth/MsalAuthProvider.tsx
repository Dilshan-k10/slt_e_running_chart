import { InteractionStatus, type PublicClientApplication } from '@azure/msal-browser'
import { MsalProvider, useMsal } from '@azure/msal-react'
import { useCallback, useMemo, useState, type ReactNode } from 'react'
import { apiScopes } from './authConfig'
import { AuthContext, type AuthState, type AuthStatus, type SignInOptions } from './authContext'
import { describeAuthError } from './authErrors'
import { msalInstance, getRedirectError } from './msalInstance'
import { clearReturnTo, saveReturnTo } from './returnTo'

const NOT_CONFIGURED_MESSAGE = "Microsoft sign-in isn't configured for this site yet. Please contact the system administrator."

export default function MsalAuthProvider({ children }: { children: ReactNode }) {
  if (!msalInstance) return <UnconfiguredAuthProvider>{children}</UnconfiguredAuthProvider>

  return (
    <MsalProvider instance={msalInstance}>
      <MsalAuthBridge instance={msalInstance}>{children}</MsalAuthBridge>
    </MsalProvider>
  )
}

function UnconfiguredAuthProvider({ children }: { children: ReactNode }) {
  const [error, setError] = useState<string | null>(null)

  const value = useMemo<AuthState>(
    () => ({
      status: 'signedOut',
      accountId: null,
      isConfigured: false,
      isRedirecting: false,
      error,
      signIn: () => setError(NOT_CONFIGURED_MESSAGE),
      signInAgain: () => setError(NOT_CONFIGURED_MESSAGE),
      signOut: clearReturnTo,
      clearError: () => setError(null),
    }),
    [error],
  )

  return <AuthContext value={value}>{children}</AuthContext>
}

function MsalAuthBridge({ instance, children }: { instance: PublicClientApplication; children: ReactNode }) {
  const { accounts, inProgress } = useMsal()
  const [error, setError] = useState<string | null>(getRedirectError)
  const [isRedirecting, setIsRedirecting] = useState(false)

  const account = instance.getActiveAccount() ?? accounts[0] ?? null
  const isStarting = inProgress === InteractionStatus.Startup || inProgress === InteractionStatus.HandleRedirect
  const status: AuthStatus = account ? 'signedIn' : isStarting ? 'loading' : 'signedOut'

  const startRedirect = useCallback(
    (returnTo: string) => {
      saveReturnTo(returnTo)
      setError(null)
      setIsRedirecting(true)
      instance.loginRedirect({ scopes: apiScopes, prompt: 'select_account' }).catch((reason: unknown) => {
        setIsRedirecting(false)
        setError(describeAuthError(reason))
      })
    },
    [instance],
  )

  const signOut = useCallback(() => {
    clearReturnTo()
    instance.logoutRedirect({ account: instance.getActiveAccount() }).catch((reason: unknown) => {
      setError(describeAuthError(reason))
    })
  }, [instance])

  const value = useMemo<AuthState>(
    () => ({
      status,
      accountId: account?.homeAccountId ?? null,
      isConfigured: true,
      isRedirecting,
      error,
      signIn: ({ returnTo }: SignInOptions) => startRedirect(returnTo),
      signInAgain: startRedirect,
      signOut,
      clearError: () => setError(null),
    }),
    [status, account?.homeAccountId, isRedirecting, error, startRedirect, signOut],
  )

  return <AuthContext value={value}>{children}</AuthContext>
}
