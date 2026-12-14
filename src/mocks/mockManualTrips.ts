import { MANUAL_TRIP_CONFIG, canDeleteManualTrip } from '../config/manualTripConfig'
import { ApiError } from '../services/apiClient'
import type { ManualTrip, NewManualTripRequest } from '../types/manualTrip'
import { mockDelay } from './mockDelay'
import { mockDriverName, mockFindVehicleInfo } from './mockDailyTrips'

type SeedTrip = Omit<ManualTrip, 'entryType' | 'driverName'>

const SEED: SeedTrip[] = [
  {
    vehicleNo: 'TST-1001',
    eventDate: '2026-10-05',
    orderNo: 1,
    mileageKm: 23.56,
    startLocation: 'Galle Road, Panadura',
    tripInfo: 'Panadura, Kalutara, Beruwala, Aluthgama',
    purpose: 'Field Visit',
    driverServiceNo: '880001',
    remarks: null,
    approvalStatus: 'APPROVED',
    approvedBy: '889001',
    approvedOn: '2026-10-07',
  },
  {
    vehicleNo: 'TST-1001',
    eventDate: '2026-08-16',
    orderNo: 1,
    mileageKm: 33.25,
    startLocation: 'Galle Road, Moratuwa',
    tripInfo: 'Moratuwa, Panadura',
    purpose: 'Fault Repair',
    driverServiceNo: '880002',
    remarks: 'GPS unit offline',
    approvalStatus: 'PENDING',
    approvedBy: null,
    approvedOn: null,
  },
  {
    vehicleNo: 'TST-1001',
    eventDate: '2026-01-15',
    orderNo: 2,
    mileageKm: 45.05,
    startLocation: 'High Level Road, Nugegoda',
    tripInfo: 'Nugegoda, Maharagama, Homagama',
    purpose: 'Official Duty',
    driverServiceNo: '880003',
    remarks: null,
    approvalStatus: 'DISAPPROVED',
    approvedBy: '889001',
    approvedOn: '2026-01-20',
  },
  {
    vehicleNo: 'TST-1002',
    eventDate: '2026-11-03',
    orderNo: 1,
    mileageKm: 12.4,
    startLocation: 'Peradeniya Road, Kandy',
    tripInfo: 'Kandy, Katugastota, Matale',
    purpose: 'Maintenance',
    driverServiceNo: '880002',
    remarks: null,
    approvalStatus: 'APPROVED',
    approvedBy: '889002',
    approvedOn: '2026-11-05',
  },
  {
    vehicleNo: 'TST-2001',
    eventDate: '2026-09-21',
    orderNo: 1,
    mileageKm: 58.7,
    startLocation: 'Kandy Road, Kadawatha',
    tripInfo: 'Kadawatha, Gampaha, Negombo',
    purpose: 'Official Duty',
    driverServiceNo: null,
    remarks: 'Hired vehicle, driver from supplier',
    approvalStatus: 'PENDING',
    approvedBy: null,
    approvedOn: null,
  },
  {
    vehicleNo: 'TST-2001',
    eventDate: '2026-07-02',
    orderNo: 1,
    mileageKm: 19.9,
    startLocation: 'Colombo Road, Gampaha',
    tripInfo: 'Gampaha, Kurunegala',
    purpose: 'Fuel Filling',
    driverServiceNo: null,
    remarks: null,
    approvalStatus: 'APPROVED',
    approvedBy: '889001',
    approvedOn: '2026-07-04',
  },
]

let store: ManualTrip[] | null = null

const getStore = (): ManualTrip[] => {
  store ??= SEED.map((trip) => ({
    ...trip,
    entryType: 'MANUAL',
    driverName: trip.driverServiceNo ? mockDriverName(trip.driverServiceNo) : null,
  }))
  return store
}

const requireVehicle = (vehicleNo: string) => {
  const info = mockFindVehicleInfo(vehicleNo)
  if (!info) throw new ApiError(404, `Vehicle ${vehicleNo} was not found.`, null)
  return info
}

export async function mockGetManualTrips(vehicleNo: string, signal?: AbortSignal): Promise<ManualTrip[]> {
  await mockDelay(signal)
  requireVehicle(vehicleNo)
  return getStore()
    .filter((trip) => trip.vehicleNo === vehicleNo)
    .sort((a, b) => b.eventDate.localeCompare(a.eventDate) || b.orderNo - a.orderNo)
    .map((trip) => ({ ...trip }))
}

export async function mockAddManualTrip(
  request: NewManualTripRequest,
  canAdd: boolean,
  signal?: AbortSignal,
): Promise<ManualTrip> {
  await mockDelay(signal)
  if (!canAdd) throw new ApiError(403, 'You are not allowed to add manual trips.', null)
  const info = requireVehicle(request.vehicleNo)
  if (!(request.mileageKm > 0)) throw new ApiError(400, 'Total run must be more than 0.', null)

  let driverName: string | null = null
  if (request.driverServiceNo) {
    driverName = mockDriverName(request.driverServiceNo)
    if (!driverName) throw new ApiError(400, 'No employee found for the driver service number.', null)
  } else if (!info.hired && MANUAL_TRIP_CONFIG.driverRequiredForNonHired) {
    throw new ApiError(400, 'Driver service number is required.', null)
  }

  const trips = getStore()
  const sameDay = trips.filter((trip) => trip.vehicleNo === request.vehicleNo && trip.eventDate === request.eventDate)
  const trip: ManualTrip = {
    vehicleNo: request.vehicleNo,
    eventDate: request.eventDate,
    orderNo: Math.max(0, ...sameDay.map((existing) => existing.orderNo)) + 1,
    mileageKm: request.mileageKm,
    startLocation: request.startLocation,
    tripInfo: request.tripInfo,
    purpose: request.purpose,
    driverServiceNo: request.driverServiceNo,
    driverName,
    remarks: request.remarks,
    approvalStatus: 'PENDING',
    approvedBy: null,
    approvedOn: null,
    entryType: 'MANUAL',
  }
  trips.push(trip)
  return { ...trip }
}

export async function mockDeleteManualTrip(
  vehicleNo: string,
  eventDate: string,
  orderNo: number,
  canDelete: boolean,
  signal?: AbortSignal,
): Promise<void> {
  await mockDelay(signal)
  if (!canDelete) throw new ApiError(403, 'You are not allowed to delete manual trips.', null)
  const trips = getStore()
  const index = trips.findIndex(
    (trip) => trip.vehicleNo === vehicleNo && trip.eventDate === eventDate && trip.orderNo === orderNo,
  )
  if (index === -1) throw new ApiError(404, 'The manual trip was not found.', null)
  if (!canDeleteManualTrip(trips[index])) throw new ApiError(409, 'Approved trips cannot be deleted.', null)
  trips.splice(index, 1)
}
