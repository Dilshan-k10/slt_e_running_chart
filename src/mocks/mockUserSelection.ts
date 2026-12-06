import { isMockUserKey, type MockUserKey } from './mockUsers'

const SESSION_KEY = 'erc.mockSession'
const QUERY_PARAM = 'mockUser'
const FALLBACK_KEY: MockUserKey = 'superUser'

export function startMockSession(key: MockUserKey) {
  try {
    window.sessionStorage.setItem(SESSION_KEY, key)
  } catch {
    return
  }
}

export function endMockSession() {
  try {
    window.sessionStorage.removeItem(SESSION_KEY)
  } catch {
    return
  }
}

export function getMockSessionKey(): MockUserKey | null {
  const fromQuery = new URLSearchParams(window.location.search).get(QUERY_PARAM)
  if (isMockUserKey(fromQuery)) {
    startMockSession(fromQuery)
    return fromQuery
  }

  try {
    const stored = window.sessionStorage.getItem(SESSION_KEY)
    return isMockUserKey(stored) ? stored : null
  } catch {
    return null
  }
}

export function getDefaultMockUserKey(): MockUserKey {
  const fromEnv = import.meta.env.VITE_MOCK_USER
  return isMockUserKey(fromEnv) ? fromEnv : FALLBACK_KEY
}
