import { MONTHLY_SUMMARY_REMOVAL_CONFIG } from '../config/monthlySummaryRemovalConfig'
import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type { ApprovedMonthlySummary, RemoveAllSummariesResult } from '../types/monthlyTrip'
import { apiClient } from './apiClient'
import { getCurrentUser } from './userService'

const useMocks = import.meta.env.DEV && MOCK_MODE_ENABLED

const loadMocks = () => import('../mocks/mockSummaryRemoval')

const segment = encodeURIComponent

async function mockCanRemove() {
  const user = await getCurrentUser()
  return user.permissions.includes(MONTHLY_SUMMARY_REMOVAL_CONFIG.removePermission)
}

export async function getApprovedSummaries(vehicleNo: string, signal?: AbortSignal): Promise<ApprovedMonthlySummary[]> {
  if (useMocks) return (await loadMocks()).mockGetApprovedSummaries(vehicleNo, signal)
  const query = new URLSearchParams({ vehicleNo })
  return apiClient.get<ApprovedMonthlySummary[]>(`/api/monthly-summaries/approved?${query}`, { signal })
}

export async function removeSummary(vehicleNo: string, year: number, month: number, signal?: AbortSignal): Promise<void> {
  if (useMocks) {
    const [mocks, canRemove] = await Promise.all([loadMocks(), mockCanRemove()])
    return mocks.mockRemoveSummary(vehicleNo, year, month, canRemove, signal)
  }
  await apiClient.delete<null>(`/api/monthly-summaries/${segment(vehicleNo)}/${year}/${month}`, { signal })
}

export async function removeAllSummaries(vehicleNo: string, signal?: AbortSignal): Promise<RemoveAllSummariesResult> {
  if (useMocks) {
    const [mocks, canRemove] = await Promise.all([loadMocks(), mockCanRemove()])
    return mocks.mockRemoveAllSummaries(vehicleNo, canRemove, signal)
  }
  return apiClient.delete<RemoveAllSummariesResult>(`/api/monthly-summaries/${segment(vehicleNo)}`, { signal })
}
