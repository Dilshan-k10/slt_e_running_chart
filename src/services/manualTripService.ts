import { MANUAL_TRIP_CONFIG } from '../config/manualTripConfig'
import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type { ManualTrip, NewManualTripRequest } from '../types/manualTrip'
import { apiClient } from './apiClient'
import { getCurrentUser } from './userService'

const useMocks = import.meta.env.DEV && MOCK_MODE_ENABLED

const loadMocks = () => import('../mocks/mockManualTrips')

const segment = encodeURIComponent

export async function getManualTrips(vehicleNo: string, signal?: AbortSignal): Promise<ManualTrip[]> {
  if (useMocks) return (await loadMocks()).mockGetManualTrips(vehicleNo, signal)
  const query = new URLSearchParams({ vehicleNo })
  return apiClient.get<ManualTrip[]>(`/api/manual-trips?${query}`, { signal })
}

export async function addManualTrip(data: NewManualTripRequest, signal?: AbortSignal): Promise<ManualTrip> {
  if (useMocks) {
    const [mocks, user] = await Promise.all([loadMocks(), getCurrentUser()])
    return mocks.mockAddManualTrip(data, user.permissions.includes(MANUAL_TRIP_CONFIG.addPermission), signal)
  }
  return apiClient.post<ManualTrip>('/api/manual-trips', data, { signal })
}

export async function deleteManualTrip(
  vehicleNo: string,
  eventDate: string,
  orderNo: number,
  signal?: AbortSignal,
): Promise<void> {
  if (useMocks) {
    const [mocks, user] = await Promise.all([loadMocks(), getCurrentUser()])
    const canDelete = user.permissions.includes(MANUAL_TRIP_CONFIG.deletePermission)
    return mocks.mockDeleteManualTrip(vehicleNo, eventDate, orderNo, canDelete, signal)
  }
  await apiClient.delete<null>(`/api/manual-trips/${segment(vehicleNo)}/${segment(eventDate)}/${orderNo}`, { signal })
}
