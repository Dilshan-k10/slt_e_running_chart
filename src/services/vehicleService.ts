import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type { ViewableVehicle } from '../types/vehicle'
import { apiClient } from './apiClient'

const useMocks = import.meta.env.DEV && MOCK_MODE_ENABLED

export async function getViewableVehicles(signal?: AbortSignal): Promise<ViewableVehicle[]> {
  if (useMocks) return (await import('../mocks/mockVehicles')).mockGetViewableVehicles(signal)
  return apiClient.get<ViewableVehicle[]>('/api/vehicles/viewable', { signal })
}
