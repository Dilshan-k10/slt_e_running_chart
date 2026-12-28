import { ApiError } from '../services/apiClient'
import type { TankBalance, TankBalanceEntry, TankBalanceResult, TankBalanceUpdate } from '../types/tankBalance'
import type { User } from '../types/user'
import { toIsoDate, todayIsoDate } from '../utils/date'
import { hasAnyPermission } from '../utils/permissions'
import { mockDelay } from './mockDelay'

interface MockVehicle {
  balance: TankBalance | null
  previousBalance: TankBalance | null
  fuelConsumptionKmpl: number | null
  access: 'manage' | 'viewOnly'
  reason?: string
}

const pad = (value: number) => String(value).padStart(2, '0')

function seedDate(monthsAgo: number, day: number): string {
  const now = new Date()
  const month = new Date(now.getFullYear(), now.getMonth() - monthsAgo, 1)
  const date = toIsoDate(month.getFullYear(), month.getMonth(), day)
  const today = todayIsoDate(now)
  return date > today ? today : date
}

function seedBalance(vehicleNo: string, monthsAgo: number, day: number, balanceLiters: number, updatedBy: string): TankBalance {
  const asAtDate = seedDate(monthsAgo, day)
  return { vehicleNo, asAtDate, balanceLiters, updatedBy, updatedOn: `${asAtDate}T10:15:00` }
}

const vehicles: Record<string, MockVehicle> = {
  'TST-1001': {
    balance: seedBalance('TST-1001', 0, 5, 60, '990003'),
    previousBalance: seedBalance('TST-1001', 1, 4, 42.5, '990003'),
    fuelConsumptionKmpl: 6,
    access: 'manage',
  },
  'TST-1002': {
    balance: null,
    previousBalance: seedBalance('TST-1002', 1, 3, 35.25, '990004'),
    fuelConsumptionKmpl: 8.5,
    access: 'manage',
  },
  'TST-2001': {
    balance: seedBalance('TST-2001', 0, 2, 28.125, '990005'),
    previousBalance: null,
    fuelConsumptionKmpl: 9.2,
    access: 'viewOnly',
    reason: 'The tank balance of a hired vehicle cannot be changed.',
  },
  'TST-3001': {
    balance: null,
    previousBalance: null,
    fuelConsumptionKmpl: 7.4,
    access: 'viewOnly',
  },
  'TST-3002': {
    balance: seedBalance('TST-3002', 0, 6, 15.75, '990004'),
    previousBalance: null,
    fuelConsumptionKmpl: null,
    access: 'manage',
  },
}

function findVehicle(vehicleNo: string): MockVehicle {
  const vehicle = vehicles[vehicleNo]
  if (!vehicle) throw new ApiError(404, `Vehicle ${vehicleNo} was not found.`, null)
  return vehicle
}

function findManagedVehicle(vehicleNo: string, user: User): MockVehicle {
  const vehicle = findVehicle(vehicleNo)
  if (vehicle.access !== 'manage' || !hasAnyPermission(user, ['fuelReconcile'])) {
    throw new ApiError(403, 'You are not allowed to change the tank balance of this vehicle.', null)
  }
  return vehicle
}

const copyOf = (balance: TankBalance | null) => (balance ? { ...balance } : null)

function save(vehicle: MockVehicle, entry: TankBalanceEntry, user: User): TankBalance {
  const now = new Date()
  const balance: TankBalance = {
    vehicleNo: entry.vehicleNo,
    asAtDate: entry.asAtDate,
    balanceLiters: entry.balanceLiters,
    updatedBy: user.serviceNumber,
    updatedOn: `${todayIsoDate(now)}T${pad(now.getHours())}:${pad(now.getMinutes())}:${pad(now.getSeconds())}`,
  }
  vehicle.balance = balance
  vehicle.fuelConsumptionKmpl = entry.fuelConsumptionKmpl
  return { ...balance }
}

export async function mockGetTankBalance(vehicleNo: string, signal?: AbortSignal): Promise<TankBalanceResult> {
  await mockDelay(signal)
  const { balance, previousBalance, fuelConsumptionKmpl, access, reason } = findVehicle(vehicleNo)
  const canManage = access === 'manage'
  return {
    balance: copyOf(balance),
    previousBalance: copyOf(previousBalance),
    fuelConsumptionKmpl,
    canInsert: canManage && balance === null,
    canEdit: canManage && balance !== null,
    reason,
  }
}

export async function mockInsertTankBalance(
  entry: TankBalanceEntry,
  user: User,
  signal?: AbortSignal,
): Promise<TankBalance> {
  await mockDelay(signal)
  const vehicle = findManagedVehicle(entry.vehicleNo, user)
  if (vehicle.balance) throw new ApiError(409, 'This vehicle already has a balance for the current month.', null)
  return save(vehicle, entry, user)
}

export async function mockUpdateTankBalance(
  entry: TankBalanceUpdate,
  user: User,
  signal?: AbortSignal,
): Promise<TankBalance> {
  await mockDelay(signal)
  const vehicle = findManagedVehicle(entry.vehicleNo, user)
  if (!vehicle.balance || vehicle.balance.asAtDate !== entry.originalAsAtDate) {
    throw new ApiError(409, 'The balance was changed by someone else. Search the vehicle again.', null)
  }
  return save(vehicle, entry, user)
}
