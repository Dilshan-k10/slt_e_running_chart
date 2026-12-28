import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type { NotApprovedVehicle, Region } from '../types/monthlySummaryReport'
import { apiClient } from './apiClient'

const useMocks = import.meta.env.DEV && MOCK_MODE_ENABLED

const loadMocks = () => import('../mocks/mockMonthlySummaryReport')

export async function getRegions(signal?: AbortSignal): Promise<Region[]> {
  if (useMocks) return (await loadMocks()).mockGetRegions(signal)
  return apiClient.get<Region[]>('/api/regions', { signal })
}

export async function getMonthlySummaryNotApproved(
  month: string,
  region?: string,
  signal?: AbortSignal,
): Promise<NotApprovedVehicle[]> {
  if (useMocks) return (await loadMocks()).mockGetMonthlySummaryNotApproved(month, region, signal)
  const query = new URLSearchParams({ month })
  if (region) query.set('region', region)
  return apiClient.get<NotApprovedVehicle[]>(`/api/reports/monthly-summary-not-approved?${query}`, { signal })
}
