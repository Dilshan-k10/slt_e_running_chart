import type { User } from '../types/user'
import { apiClient } from './apiClient'

const USE_MOCK_API = import.meta.env.VITE_USE_MOCK_API !== 'false'

const MOCK_CURRENT_USER: User = {
  name: 'Nimesha Jayathilaka',
  serviceNumber: '019781',
}

export function getCurrentUser(signal?: AbortSignal): Promise<User> {
  if (USE_MOCK_API) return Promise.resolve({ ...MOCK_CURRENT_USER })
  return apiClient.get<User>('/api/users/me', { signal })
}
