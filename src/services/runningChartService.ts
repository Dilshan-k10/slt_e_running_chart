import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type { RunningChartRecord, ViewableVehicle } from '../types/runningChart'
import { apiClient } from './apiClient'

const useMocks = import.meta.env.DEV && MOCK_MODE_ENABLED

const loadMocks = () => import('../mocks/mockRunningChart')

export async function getViewableVehicles(signal?: AbortSignal): Promise<ViewableVehicle[]> {
  if (useMocks) return (await loadMocks()).mockGetViewableVehicles(signal)
  return apiClient.get<ViewableVehicle[]>('/api/vehicles/viewable', { signal })
}

export async function getRunningChart(
  vehicleNo: string,
  from: string,
  to: string,
  signal?: AbortSignal,
): Promise<RunningChartRecord[]> {
  if (useMocks) return (await loadMocks()).mockGetRunningChart(vehicleNo, from, to, signal)
  const query = new URLSearchParams({ vehicleNo, from, to })
  return apiClient.get<RunningChartRecord[]>(`/api/running-chart?${query}`, { signal })
}
