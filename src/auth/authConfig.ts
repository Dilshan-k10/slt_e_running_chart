import { BrowserCacheLocation, type Configuration } from '@azure/msal-browser'

const clientId = import.meta.env.VITE_AZURE_CLIENT_ID?.trim() ?? ''
const tenantId = import.meta.env.VITE_AZURE_TENANT_ID?.trim() ?? ''
const apiScope = import.meta.env.VITE_AZURE_API_SCOPE?.trim() ?? ''
const redirectUri = import.meta.env.VITE_AZURE_REDIRECT_URI?.trim() || `${window.location.origin}/login`

export const isAzureConfigured = clientId !== '' && tenantId !== ''

export const msalConfiguration: Configuration = {
  auth: {
    clientId,
    authority: `https://login.microsoftonline.com/${tenantId}`,
    redirectUri,
    postLogoutRedirectUri: `${window.location.origin}/`,
  },
  cache: {
    cacheLocation: BrowserCacheLocation.SessionStorage,
  },
}

export const apiScopes = apiScope ? [apiScope] : []
