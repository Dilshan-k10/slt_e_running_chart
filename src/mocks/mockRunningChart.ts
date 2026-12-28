import { RUNNING_CHART_CONFIG } from '../config/runningChartConfig'
import { ApiError } from '../services/apiClient'
import type { ApprovalStatus } from '../types/dailyTrip'
import type { RunningChartRecord, ViewableVehicle } from '../types/runningChart'
import { mockDelay } from './mockDelay'
import { mockDriverName } from './mockDailyTrips'

interface SeedTrip {
  approvalStatus: ApprovalStatus
  driverServiceNo: string
  trip: Omit<RunningChartRecord, 'driverName'>
}

const VEHICLES: ViewableVehicle[] = [
  { vehicleNo: 'TST-1001' },
  { vehicleNo: 'TST-1002' },
  { vehicleNo: 'TST-2001' },
  { vehicleNo: 'TST-3001' },
  { vehicleNo: 'TST-3002' },
]

const SEED: SeedTrip[] = [
  {
    approvalStatus: 'APPROVED',
    driverServiceNo: '880001',
    trip: {
      vehicleNo: 'TST-1001',
      eventDate: '2026-10-14',
      orderNo: 1,
      purpose: 'Field Visit',
      startTime: '08:15:20',
      endTime: '09:02:45',
      startLocation: 'Galle Road, Panadura',
      endLocation: 'Main Street, Kalutara South',
      mileageKm: 18.4,
      approvedBy: '889001',
    },
  },
  {
    approvalStatus: 'APPROVED',
    driverServiceNo: '880002',
    trip: {
      vehicleNo: 'TST-1001',
      eventDate: '2026-10-28',
      orderNo: 2,
      purpose: 'Others',
      startTime: '14:17:55',
      endTime: '14:50:31',
      startLocation: 'Nivasipura Road, Kotugoda Junction, Croose Watta',
      endLocation: 'Baseline Road, Dematagoda Junction, Colombo 09',
      mileageKm: 10.84,
      approvedBy: '889001',
    },
  },
  {
    approvalStatus: 'APPROVED',
    driverServiceNo: '880002',
    trip: {
      vehicleNo: 'TST-1001',
      eventDate: '2026-10-28',
      orderNo: 1,
      purpose: 'Official Duty',
      startTime: '08:05:33',
      endTime: '09:10:12',
      startLocation: 'High Level Road, Nugegoda',
      endLocation: 'Nivasipura Road, Kotugoda Junction, Croose Watta',
      mileageKm: 24.56,
      approvedBy: '889001',
    },
  },
  {
    approvalStatus: 'APPROVED',
    driverServiceNo: '880002',
    trip: {
      vehicleNo: 'TST-1001',
      eventDate: '2026-10-28',
      orderNo: 3,
      purpose: 'Fuel Filling',
      startTime: '16:05:00',
      endTime: '16:48:27',
      startLocation: 'Baseline Road, Dematagoda Junction, Colombo 09',
      endLocation: 'High Level Road, Nugegoda',
      mileageKm: 12.3,
      approvedBy: '889001',
    },
  },
  {
    approvalStatus: 'APPROVED',
    driverServiceNo: '880001',
    trip: {
      vehicleNo: 'TST-1001',
      eventDate: '2026-11-20',
      orderNo: 1,
      purpose: 'Fault Repair',
      startTime: '10:22:41',
      endTime: '11:36:08',
      startLocation: 'Galle Road, Moratuwa',
      endLocation: 'Old Kottawa Road, Mirihana, Nugegoda',
      mileageKm: 15.75,
      approvedBy: '889002',
    },
  },
  {
    approvalStatus: 'PENDING',
    driverServiceNo: '880001',
    trip: {
      vehicleNo: 'TST-1001',
      eventDate: '2026-12-08',
      orderNo: 1,
      purpose: 'Field Visit',
      startTime: '09:12:04',
      endTime: '10:01:39',
      startLocation: 'Galle Road, Panadura',
      endLocation: 'Galle Road, Moratuwa',
      mileageKm: 9.62,
      approvedBy: null,
    },
  },
  {
    approvalStatus: 'APPROVED',
    driverServiceNo: '880003',
    trip: {
      vehicleNo: 'TST-1002',
      eventDate: '2026-10-09',
      orderNo: 1,
      purpose: 'Maintenance',
      startTime: '07:45:18',
      endTime: '08:30:52',
      startLocation: 'Peradeniya Road, Kandy',
      endLocation: 'Colombo Road, Katugastota Junction, Kandy',
      mileageKm: 8.25,
      approvedBy: '889002',
    },
  },
  {
    approvalStatus: 'APPROVED',
    driverServiceNo: '880002',
    trip: {
      vehicleNo: 'TST-1002',
      eventDate: '2026-12-03',
      orderNo: 1,
      purpose: 'Field Visit',
      startTime: '13:02:26',
      endTime: '14:44:10',
      startLocation: 'Colombo Road, Katugastota Junction, Kandy',
      endLocation: 'Main Street, Matale',
      mileageKm: 31.47,
      approvedBy: '889002',
    },
  },
  {
    approvalStatus: 'APPROVED',
    driverServiceNo: '880003',
    trip: {
      vehicleNo: 'TST-2001',
      eventDate: '2026-11-05',
      orderNo: 1,
      purpose: 'Official Duty',
      startTime: '09:30:00',
      endTime: '10:15:44',
      startLocation: 'Negombo Road, Ja-Ela',
      endLocation: 'Station Road, Gampaha',
      mileageKm: 14.9,
      approvedBy: '889001',
    },
  },
  {
    approvalStatus: 'APPROVED',
    driverServiceNo: '880001',
    trip: {
      vehicleNo: 'TST-2001',
      eventDate: '2026-12-12',
      orderNo: 1,
      purpose: 'Others',
      startTime: '15:20:37',
      endTime: '16:05:13',
      startLocation: 'Station Road, Gampaha',
      endLocation: 'Kandy Road, Kadawatha, Gampaha District',
      mileageKm: 11.08,
      approvedBy: '889001',
    },
  },
]

export async function mockGetViewableVehicles(signal?: AbortSignal): Promise<ViewableVehicle[]> {
  await mockDelay(signal)
  return VEHICLES.map((vehicle) => ({ ...vehicle }))
}

export async function mockGetRunningChart(
  vehicleNo: string,
  from: string,
  to: string,
  signal?: AbortSignal,
): Promise<RunningChartRecord[]> {
  await mockDelay(signal)
  if (!VEHICLES.some((vehicle) => vehicle.vehicleNo === vehicleNo)) {
    throw new ApiError(404, `Vehicle ${vehicleNo} was not found.`, null)
  }
  if (from > to) throw new ApiError(422, 'The start date must not be after the end date.', null)
  return SEED.filter(
    ({ approvalStatus, trip }) =>
      trip.vehicleNo === vehicleNo &&
      trip.eventDate >= from &&
      trip.eventDate <= to &&
      (!RUNNING_CHART_CONFIG.approvedOnly || approvalStatus === 'APPROVED'),
  ).map(({ driverServiceNo, trip }) => ({ ...trip, driverName: mockDriverName(driverServiceNo) }))
}
