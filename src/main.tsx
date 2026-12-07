import { StrictMode, type ComponentType, type ReactNode } from 'react'
import { createRoot } from 'react-dom/client'

// Self-hosted fonts: Barlow Condensed italic (display) + Inter (body)
import '@fontsource/barlow-condensed/700-italic.css'
import '@fontsource/barlow-condensed/800-italic.css'
import '@fontsource/barlow-condensed/900-italic.css'
import '@fontsource/inter/400.css'
import '@fontsource/inter/500.css'
import '@fontsource/inter/600.css'
import '@fontsource/inter/700.css'
import '@fontsource/inter/800.css'
import '@fontsource/plus-jakarta-sans/400.css'
import '@fontsource/plus-jakarta-sans/600.css'
import '@fontsource/plus-jakarta-sans/700.css'
import '@fontsource/plus-jakarta-sans/800.css'

import { RouterProvider } from 'react-router'
import MsalAuthProvider from './auth/MsalAuthProvider'
import { initializeMsal } from './auth/msalInstance'
import { MOCK_MODE_ENABLED } from './config/mockMode'
import './styles/global.css'
import './styles/tailwind.css'

type AuthProviderComponent = ComponentType<{ children: ReactNode }>

async function loadAuthProvider(): Promise<AuthProviderComponent> {
  if (import.meta.env.DEV && MOCK_MODE_ENABLED) {
    const { default: MockAuthProvider } = await import('./auth/MockAuthProvider')
    return MockAuthProvider
  }
  await initializeMsal()
  return MsalAuthProvider
}

async function start() {
  const AuthProvider = await loadAuthProvider()
  const { router } = await import('./router')

  createRoot(document.getElementById('root')!).render(
    <StrictMode>
      <AuthProvider>
        <RouterProvider router={router} />
      </AuthProvider>
    </StrictMode>,
  )
}

void start()
