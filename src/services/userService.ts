import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type { User } from '../types/user'
import { ApiError, apiClient } from './apiClient'

async function getMockCurrentUser(): Promise<User> {
  const [{ MOCK_USERS }, { getMockSessionKey }] = await Promise.all([
    import('../mocks/mockUsers'),
    import('../mocks/mockUserSelection'),
  ])
  const key = getMockSessionKey()
  if (!key) throw new ApiError(401, 'You are not signed in.', null)
  const mockUser: User = MOCK_USERS[key]
  return { ...mockUser, permissions: [...mockUser.permissions] }
}

export function getCurrentUser(signal?: AbortSignal): Promise<User> {
  if (import.meta.env.DEV && MOCK_MODE_ENABLED) return getMockCurrentUser()
  return apiClient.get<User>('/api/users/me', { signal })
}
