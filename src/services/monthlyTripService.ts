import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type { LastApprovedMonth, MonthlyApprovalRequest, MonthlySummary } from '../types/monthlyTrip'
import { apiClient } from './apiClient'
import { getCurrentUser } from './userService'

const useMocks = import.meta.env.DEV && MOCK_MODE_ENABLED

const loadMocks = () => import('../mocks/mockMonthlyTrips')

export async function getMonthlySummaries(year: number, month: number, signal?: AbortSignal): Promise<MonthlySummary[]> {
  if (useMocks) return (await loadMocks()).mockGetMonthlySummaries(year, month, signal)
  const query = new URLSearchParams({ year: String(year), month: String(month) })
  return apiClient.get<MonthlySummary[]>(`/api/monthly-summaries?${query}`, { signal })
}

export async function getLastApprovedMonths(signal?: AbortSignal): Promise<LastApprovedMonth[]> {
  if (useMocks) return (await loadMocks()).mockGetLastApprovedMonths(signal)
  return apiClient.get<LastApprovedMonth[]>('/api/monthly-summaries/last-approved', { signal })
}

export async function saveMonthlyApproval(
  year: number,
  month: number,
  request: MonthlyApprovalRequest,
  signal?: AbortSignal,
): Promise<MonthlySummary[]> {
  if (useMocks) {
    const [mocks, user] = await Promise.all([loadMocks(), getCurrentUser()])
    const approver = { serviceNo: user.serviceNumber, canApprove: user.permissions.includes('approveMonthlyTrips') }
    return mocks.mockSaveMonthlyApproval(year, month, request, approver, signal)
  }
  return apiClient.post<MonthlySummary[]>(`/api/monthly-summaries/${year}/${month}/approval`, request, { signal })
}
