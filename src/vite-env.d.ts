/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_API_BASE_URL?: string
  readonly VITE_USE_MOCK_API?: string
  readonly VITE_MOCK_USER?: string
  readonly VITE_AZURE_CLIENT_ID?: string
  readonly VITE_AZURE_TENANT_ID?: string
  readonly VITE_AZURE_REDIRECT_URI?: string
  readonly VITE_AZURE_API_SCOPE?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
