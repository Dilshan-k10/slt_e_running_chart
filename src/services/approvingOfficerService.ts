import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type { VehicleApprovingOfficers } from '../types/approvingOfficer'
import { apiClient } from './apiClient'
import { getCurrentUser } from './userService'

const useMocks = import.meta.env.DEV && MOCK_MODE_ENABLED

export async function getApprovingOfficers(signal?: AbortSignal): Promise<VehicleApprovingOfficers[]> {
  if (useMocks) {
    const [mocks, user] = await Promise.all([import('../mocks/mockApprovingOfficers'), getCurrentUser()])
    return mocks.mockGetApprovingOfficers(user, signal)
  }
  return apiClient.get<VehicleApprovingOfficers[]>('/api/vehicles/approving-officers', { signal })
}
