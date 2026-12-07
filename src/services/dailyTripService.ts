import { MOCK_MODE_ENABLED } from '../config/mockMode'
import type {
  ApprovableVehicle,
  DailyApprovalRequest,
  DailyTripSummary,
  DayTrips,
  Employee,
  TripPurpose,
  VehicleInfo,
} from '../types/dailyTrip'
import { apiClient } from './apiClient'
import { getCurrentUser } from './userService'

const useMocks = import.meta.env.DEV && MOCK_MODE_ENABLED

const loadMocks = () => import('../mocks/mockDailyTrips')

const segment = encodeURIComponent

async function currentMockApprover() {
  const user = await getCurrentUser()
  return { serviceNo: user.serviceNumber, canApprove: user.permissions.includes('approveDailyTrips') }
}

export async function getApprovableVehicles(signal?: AbortSignal): Promise<ApprovableVehicle[]> {
  if (useMocks) {
    const [mocks, approver] = await Promise.all([loadMocks(), currentMockApprover()])
    return mocks.mockGetApprovableVehicles(approver.canApprove, signal)
  }
  return apiClient.get<ApprovableVehicle[]>('/api/vehicles/approvable?type=daily', { signal })
}

export async function getVehicleInfo(vehicleNo: string, signal?: AbortSignal): Promise<VehicleInfo> {
  if (useMocks) return (await loadMocks()).mockGetVehicleInfo(vehicleNo, signal)
  return apiClient.get<VehicleInfo>(`/api/vehicles/${segment(vehicleNo)}`, { signal })
}

export async function getDailyTrips(vehicleNo: string, month: string, signal?: AbortSignal): Promise<DailyTripSummary[]> {
  if (useMocks) return (await loadMocks()).mockGetDailyTrips(vehicleNo, month, signal)
  const query = new URLSearchParams({ vehicleNo, month })
  return apiClient.get<DailyTripSummary[]>(`/api/daily-trips?${query}`, { signal })
}

export async function getTripsForDay(vehicleNo: string, date: string, signal?: AbortSignal): Promise<DayTrips> {
  if (useMocks) return (await loadMocks()).mockGetTripsForDay(vehicleNo, date, signal)
  return apiClient.get<DayTrips>(`/api/daily-trips/${segment(vehicleNo)}/${segment(date)}/trips`, { signal })
}

export async function getTripPurposes(signal?: AbortSignal): Promise<TripPurpose[]> {
  if (useMocks) return (await loadMocks()).mockGetTripPurposes(signal)
  return apiClient.get<TripPurpose[]>('/api/trip-purposes', { signal })
}

export async function getEmployee(serviceNo: string, signal?: AbortSignal): Promise<Employee> {
  if (useMocks) return (await loadMocks()).mockGetEmployee(serviceNo, signal)
  return apiClient.get<Employee>(`/api/employees/${segment(serviceNo)}`, { signal })
}

export async function saveDailyApproval(
  vehicleNo: string,
  date: string,
  request: DailyApprovalRequest,
  signal?: AbortSignal,
): Promise<DailyTripSummary> {
  if (useMocks) {
    const [mocks, approver] = await Promise.all([loadMocks(), currentMockApprover()])
    return mocks.mockSaveDailyApproval(vehicleNo, date, request, approver, signal)
  }
  return apiClient.post<DailyTripSummary>(
    `/api/daily-trips/${segment(vehicleNo)}/${segment(date)}/approval`,
    request,
    { signal },
  )
}
