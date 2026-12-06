import { PublicClientApplication } from '@azure/msal-browser'
import { isAzureConfigured, msalConfiguration } from './authConfig'
import { describeAuthError } from './authErrors'

export const msalInstance = isAzureConfigured ? new PublicClientApplication(msalConfiguration) : null

let msalReady = false
let redirectError: string | null = null

export const isMsalReady = () => msalReady

export const getRedirectError = () => redirectError

export async function initializeMsal(): Promise<void> {
  if (!msalInstance) return

  await msalInstance.initialize()
  msalReady = true

  try {
    const result = await msalInstance.handleRedirectPromise({ navigateToLoginRequestUrl: false })
    if (result?.account) msalInstance.setActiveAccount(result.account)
  } catch (reason) {
    redirectError = describeAuthError(reason)
  }

  if (!msalInstance.getActiveAccount()) {
    const [firstAccount] = msalInstance.getAllAccounts()
    if (firstAccount) msalInstance.setActiveAccount(firstAccount)
  }
}
