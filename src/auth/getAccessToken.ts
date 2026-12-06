import { InteractionRequiredAuthError } from '@azure/msal-browser'
import { apiScopes } from './authConfig'
import { isMsalReady, msalInstance } from './msalInstance'

export async function getAccessToken(): Promise<string | null> {
  if (!msalInstance || !isMsalReady()) return null

  const account = msalInstance.getActiveAccount() ?? msalInstance.getAllAccounts()[0]
  if (!account) return null

  const request = { scopes: apiScopes, account }

  try {
    const result = await msalInstance.acquireTokenSilent(request)
    return result.accessToken
  } catch (reason) {
    if (reason instanceof InteractionRequiredAuthError) {
      await msalInstance.acquireTokenRedirect(request)
    }
    throw reason
  }
}
