import { ApiError } from '../services/apiClient'
import type {
  ApprovableVehicle,
  ApprovalStatus,
  DailyApprovalRequest,
  DailyTripSummary,
  DayTrips,
  Employee,
  Trip,
  TripPurpose,
  VehicleInfo,
} from '../types/dailyTrip'
import { dayStatusAfterSave, tripStatusAfterSave } from '../utils/approvalStatus'

interface MockVehicle {
  info: VehicleInfo
  canApprove: boolean
  monthsWithoutTrips: number[]
}

const VEHICLES: MockVehicle[] = [
  {
    canApprove: true,
    monthsWithoutTrips: [],
    info: {
      vehicleNo: 'TST-1001',
      costCentre: 'CC-TEST-01',
      costCentreName: 'OPMC_Testville',
      category: 'CAR',
      owner: 'SLT',
      allocationDate: '2025-03-15',
    },
  },
  {
    canApprove: true,
    monthsWithoutTrips: [0],
    info: {
      vehicleNo: 'TST-1002',
      costCentre: 'CC-TEST-02',
      costCentreName: 'OPMC_Mockford',
      category: 'CRANE',
      owner: null,
      allocationDate: '2024-11-02',
    },
  },
  {
    canApprove: false,
    monthsWithoutTrips: [],
    info: {
      vehicleNo: 'TST-2001',
      costCentre: 'CC-TEST-03',
      costCentreName: 'RTOM_Sampletown',
      category: 'VAN',
      owner: 'HIRED',
      allocationDate: '2026-01-20',
    },
  },
]

const DRIVERS: Record<string, string> = {
  '880001': 'Test Driver One',
  '880002': 'Test Driver Two',
  '880003': 'Test Driver Three',
}

const PURPOSES: TripPurpose[] = ['Official Duty', 'Field Visit', 'Fault Repair', 'Fuel Filling', 'Maintenance', 'Other'].map(
  (label, index) => ({ id: label, label, order: index + 1 }),
)

const LOCATIONS = [
  'Sample Road, Testville',
  'Demo Junction, Mockford',
  'Placeholder Lane, Fakegama',
  'Test Depot, Exampleton',
  'Dummy Street, Sampletown',
  'Mock Exchange, Testpura',
  'Example Avenue, Demowatta',
]

const MONTHS_OF_DATA = 3
const NORMAL_HOURS = { startSeconds: 7 * 3600, endSeconds: 19 * 3600 }
const MOCK_DELAY_MS = 350

function seededRandom(seed: string): () => number {
  let state = 0
  for (const char of seed) state = (Math.imul(state, 31) + char.charCodeAt(0)) | 0
  return () => {
    state = (state + 0x6d2b79f5) | 0
    let t = Math.imul(state ^ (state >>> 15), 1 | state)
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296
  }
}

const pad = (value: number) => String(value).padStart(2, '0')

const toClock = (totalSeconds: number) =>
  `${pad(Math.floor(totalSeconds / 3600))}:${pad(Math.floor((totalSeconds % 3600) / 60))}:${pad(totalSeconds % 60)}`

const toIsoDate = (date: Date) => `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`

const roundKm = (value: number) => Math.round(value * 100) / 100

function buildTrips(seed: string, status: ApprovalStatus): Trip[] {
  const random = seededRandom(seed)
  const count = 2 + Math.floor(random() * 3)
  const hasLateTrip = random() < 0.35
  let clock = NORMAL_HOURS.startSeconds + Math.floor(random() * 5400)
  let locationIndex = Math.floor(random() * LOCATIONS.length)

  return Array.from({ length: count }, (_, index): Trip => {
    const isLast = index === count - 1
    const start = isLast && hasLateTrip ? 19 * 3600 + 1800 + Math.floor(random() * 3600) : clock
    const duration = 900 + Math.floor(random() * 3600)
    const end = start + duration
    const nextLocation = (locationIndex + 1 + Math.floor(random() * 3)) % LOCATIONS.length
    const outOfHours = start < NORMAL_HOURS.startSeconds || end > NORMAL_HOURS.endSeconds
    const tripStatus: ApprovalStatus = status === 'APPROVED' && outOfHours ? 'DISAPPROVED' : status

    const trip: Trip = {
      tripId: index + 1,
      startTime: toClock(start),
      startLocation: LOCATIONS[locationIndex],
      endTime: toClock(end),
      endLocation: LOCATIONS[nextLocation],
      mileageKm: roundKm((duration / 3600) * (18 + random() * 27)),
      drivingDuration: toClock(duration),
      approvalStatus: tripStatus,
      purpose: status === 'PENDING' ? null : PURPOSES[Math.floor(random() * PURPOSES.length)].id,
      remark: tripStatus === 'DISAPPROVED' && outOfHours ? 'Not an official trip (after hours).' : null,
      outOfHours,
    }

    locationIndex = nextLocation
    clock = end + 600 + Math.floor(random() * 3600)
    return trip
  })
}

function sumDurations(trips: readonly Trip[]): string {
  const total = trips.reduce((sum, trip) => {
    const [hours, minutes, seconds] = trip.drivingDuration.split(':').map(Number)
    return sum + hours * 3600 + minutes * 60 + seconds
  }, 0)
  return toClock(total)
}

function buildStore(): Map<string, DayTrips> {
  const store = new Map<string, DayTrips>()
  const today = new Date()

  for (const vehicle of VEHICLES) {
    for (let monthOffset = 0; monthOffset < MONTHS_OF_DATA; monthOffset += 1) {
      const age = MONTHS_OF_DATA - 1 - monthOffset
      if (vehicle.monthsWithoutTrips.includes(monthOffset)) continue
      const monthStart = new Date(today.getFullYear(), today.getMonth() - age, 1)
      const daysInMonth = new Date(monthStart.getFullYear(), monthStart.getMonth() + 1, 0).getDate()

      for (let day = 1; day <= daysInMonth; day += 1) {
        const date = new Date(monthStart.getFullYear(), monthStart.getMonth(), day)
        if (date > today) break
        const eventDate = toIsoDate(date)
        const random = seededRandom(`${vehicle.info.vehicleNo}|${eventDate}`)
        if (random() > 0.4) continue

        const roll = random()
        const status: ApprovalStatus =
          age >= 2 ? (roll < 0.85 ? 'APPROVED' : 'DISAPPROVED') : age === 1 ? (roll < 0.45 ? 'APPROVED' : roll < 0.65 ? 'DISAPPROVED' : 'PENDING') : 'PENDING'
        const trips = buildTrips(`${vehicle.info.vehicleNo}|${eventDate}|trips`, status)
        const driverServiceNo = status === 'PENDING' ? null : roll < 0.5 ? '880001' : '880002'

        const summary: DailyTripSummary = {
          vehicleNo: vehicle.info.vehicleNo,
          eventDate,
          drivingDuration: sumDurations(trips),
          mileageKm: roundKm(trips.reduce((sum, trip) => sum + trip.mileageKm, 0)),
          approvalStatus: status,
          approvedBy: status === 'PENDING' ? null : '990003',
          approvedOn: status === 'PENDING' ? null : eventDate,
          driverServiceNo,
          driverName: driverServiceNo ? DRIVERS[driverServiceNo] : null,
          remarks: null,
          locked: age >= 2,
        }
        store.set(`${vehicle.info.vehicleNo}|${eventDate}`, { summary, trips })
      }
    }
  }
  return store
}

let store: Map<string, DayTrips> | null = null

const getStore = () => {
  store ??= buildStore()
  return store
}

function delay(signal?: AbortSignal): Promise<void> {
  return new Promise((resolve, reject) => {
    if (signal?.aborted) return reject(new DOMException('Aborted', 'AbortError'))
    const timer = setTimeout(resolve, MOCK_DELAY_MS)
    signal?.addEventListener('abort', () => {
      clearTimeout(timer)
      reject(new DOMException('Aborted', 'AbortError'))
    })
  })
}

const findVehicle = (vehicleNo: string) => {
  const vehicle = VEHICLES.find((candidate) => candidate.info.vehicleNo === vehicleNo)
  if (!vehicle) throw new ApiError(404, `Vehicle ${vehicleNo} was not found.`, null)
  return vehicle
}

export async function mockGetApprovableVehicles(userCanApprove: boolean, signal?: AbortSignal): Promise<ApprovableVehicle[]> {
  await delay(signal)
  return VEHICLES.map((vehicle) => ({
    vehicleNo: vehicle.info.vehicleNo,
    canApprove: vehicle.canApprove && userCanApprove,
  }))
}

export async function mockGetVehicleInfo(vehicleNo: string, signal?: AbortSignal): Promise<VehicleInfo> {
  await delay(signal)
  return { ...findVehicle(vehicleNo).info }
}

export async function mockGetDailyTrips(vehicleNo: string, month: string, signal?: AbortSignal): Promise<DailyTripSummary[]> {
  await delay(signal)
  findVehicle(vehicleNo)
  return [...getStore().values()]
    .filter(({ summary }) => summary.vehicleNo === vehicleNo && summary.eventDate.startsWith(`${month}-`))
    .map(({ summary }) => ({ ...summary }))
    .sort((a, b) => a.eventDate.localeCompare(b.eventDate))
}

export async function mockGetTripsForDay(vehicleNo: string, date: string, signal?: AbortSignal): Promise<DayTrips> {
  await delay(signal)
  findVehicle(vehicleNo)
  const day = getStore().get(`${vehicleNo}|${date}`)
  if (!day) throw new ApiError(404, `No trips found for ${vehicleNo} on ${date}.`, null)
  return structuredClone(day)
}

export async function mockGetTripPurposes(signal?: AbortSignal): Promise<TripPurpose[]> {
  await delay(signal)
  return PURPOSES.map((purpose) => ({ ...purpose }))
}

export async function mockGetEmployee(serviceNo: string, signal?: AbortSignal): Promise<Employee> {
  await delay(signal)
  const name = DRIVERS[serviceNo]
  if (!name) throw new ApiError(404, `No employee found with service number ${serviceNo}.`, null)
  return { serviceNo, name }
}

export async function mockSaveDailyApproval(
  vehicleNo: string,
  date: string,
  request: DailyApprovalRequest,
  approver: { serviceNo: string; canApprove: boolean },
  signal?: AbortSignal,
): Promise<DailyTripSummary> {
  await delay(signal)
  const vehicle = findVehicle(vehicleNo)
  if (!vehicle.canApprove || !approver.canApprove) {
    throw new ApiError(403, 'You are not allowed to approve trips for this vehicle.', null)
  }
  const day = getStore().get(`${vehicleNo}|${date}`)
  if (!day) throw new ApiError(404, `No trips found for ${vehicleNo} on ${date}.`, null)
  if (day.summary.locked) throw new ApiError(409, 'This day is locked and can no longer be changed.', null)

  const inputs = new Map(request.trips.map((trip) => [trip.tripId, trip]))
  if (inputs.size !== day.trips.length || day.trips.some((trip) => !inputs.has(trip.tripId))) {
    throw new ApiError(422, 'Every trip of the day must be included.', null)
  }

  const anyApproved = request.trips.some((trip) => trip.approved)
  const driverName = request.driverServiceNo ? DRIVERS[request.driverServiceNo] : undefined
  if (anyApproved && !driverName) throw new ApiError(422, 'A valid driver service number is required to approve trips.', null)

  for (const trip of day.trips) {
    const input = inputs.get(trip.tripId)!
    trip.approvalStatus = tripStatusAfterSave(input.approved)
    trip.purpose = input.purposeId
    trip.remark = input.remark
  }

  day.summary = {
    ...day.summary,
    approvalStatus: dayStatusAfterSave(request.trips),
    approvedBy: approver.serviceNo,
    approvedOn: toIsoDate(new Date()),
    driverServiceNo: driverName ? request.driverServiceNo : day.summary.driverServiceNo,
    driverName: driverName ?? day.summary.driverName,
  }
  return { ...day.summary }
}
