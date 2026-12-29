import { FUEL_PUMP_CONFIG } from '../config/fuelPumpConfig'
import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type { FuelPump, NewFuelPumpRequest } from '../types/fuelPump'
import { apiClient } from './apiClient'
import { getCurrentUser } from './userService'

const useMocks = import.meta.env.DEV && MOCK_MODE_ENABLED

const loadMocks = () => import('../mocks/mockFuelPumps')

export async function getFuelPumps(vehicleNo: string, signal?: AbortSignal): Promise<FuelPump[]> {
  if (useMocks) return (await loadMocks()).mockGetFuelPumps(vehicleNo, signal)
  const query = new URLSearchParams({ vehicleNo })
  return apiClient.get<FuelPump[]>(`/api/fuel-pumps?${query}`, { signal })
}

export async function addFuelPump(entry: NewFuelPumpRequest, signal?: AbortSignal): Promise<FuelPump> {
  if (useMocks) {
    const [mocks, user] = await Promise.all([loadMocks(), getCurrentUser()])
    return mocks.mockAddFuelPump(entry, user.permissions.includes(FUEL_PUMP_CONFIG.addPermission), signal)
  }
  return apiClient.post<FuelPump>('/api/fuel-pumps', entry, { signal })
}
