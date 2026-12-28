import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type { TankBalance, TankBalanceEntry, TankBalanceResult, TankBalanceUpdate } from '../types/tankBalance'
import { apiClient } from './apiClient'
import { getCurrentUser } from './userService'

const useMocks = import.meta.env.DEV && MOCK_MODE_ENABLED

const loadMocks = () => import('../mocks/mockTankBalance')

export async function getTankBalance(vehicleNo: string, signal?: AbortSignal): Promise<TankBalanceResult> {
  if (useMocks) return (await loadMocks()).mockGetTankBalance(vehicleNo, signal)
  const query = new URLSearchParams({ vehicleNo })
  return apiClient.get<TankBalanceResult>(`/api/tank-balance?${query}`, { signal })
}

export async function insertTankBalance(entry: TankBalanceEntry, signal?: AbortSignal): Promise<TankBalance> {
  if (useMocks) {
    const [mocks, user] = await Promise.all([loadMocks(), getCurrentUser()])
    return mocks.mockInsertTankBalance(entry, user, signal)
  }
  return apiClient.post<TankBalance>('/api/tank-balance', entry, { signal })
}

export async function updateTankBalance(entry: TankBalanceUpdate, signal?: AbortSignal): Promise<TankBalance> {
  if (useMocks) {
    const [mocks, user] = await Promise.all([loadMocks(), getCurrentUser()])
    return mocks.mockUpdateTankBalance(entry, user, signal)
  }
  return apiClient.put<TankBalance>('/api/tank-balance', entry, { signal })
}
