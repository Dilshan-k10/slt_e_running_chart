import { ApiError } from '../services/apiClient'
import type { FuelPump, NewFuelPumpRequest } from '../types/fuelPump'
import { mockDelay } from './mockDelay'
import { isMockViewableVehicle } from './mockVehicles'

const SUPPLIERS = ['Test Fuel Station A', 'Test Fuel Station B', 'Test Filling Point C']
const UPDATERS = ['889001', '889002', '889003']

const TST_1001_ROWS: [string, number, number][] = [
  ['2026-12-18', 42.5, 7735],
  ['2026-12-09', 38.25, 6961.5],
  ['2026-12-01', 51, 9282],
  ['2026-11-24', 45, 8190],
  ['2026-11-15', 58, 10556],
  ['2026-11-06', 62.125, 11306.75],
  ['2026-10-28', 40, 7280],
  ['2026-10-19', 47.75, 8690.5],
  ['2026-10-10', 55.5, 10101],
  ['2026-10-02', 36, 6552],
  ['2026-09-20', 62, 17504],
  ['2026-09-11', 44.4, 8080.8],
  ['2026-09-02', 50, 9100],
  ['2026-08-23', 39.9, 7261.8],
  ['2026-08-14', 48, 8736],
  ['2026-08-01', 58, 13370],
  ['2026-07-24', 41.2, 7498.4],
  ['2026-07-12', 45, 8190],
  ['2026-07-03', 53.6, 9755.2],
  ['2026-06-22', 46, 8372],
  ['2026-06-11', 37.5, 6825],
  ['2026-06-01', 60, 10920],
  ['2026-05-20', 43.3, 7880.6],
]

const pad = (value: number) => String(value).padStart(4, '0')

const SEED: FuelPump[] = [
  ...TST_1001_ROWS.map(([pumpedOn, pumpedLiters, pumpedValue], index): FuelPump => ({
    recId: 1000 + index,
    vehicleNo: 'TST-1001',
    pumpedOn,
    pumpedLiters,
    pumpedValue,
    fuelType: index % 4 === 3 ? 'SUPER_PETROL' : 'PETROL',
    infoSource: index % 5 === 4 ? 'MANUAL' : 'FUELCARD',
    updatedBy: UPDATERS[index % UPDATERS.length],
    updatedOn: pumpedOn,
    invoiceNo: `INV-T${pad(index + 1)}`,
    fuelSupplier: SUPPLIERS[index % SUPPLIERS.length],
  })),
  {
    recId: 2000,
    vehicleNo: 'TST-1002',
    pumpedOn: '2026-12-05',
    pumpedLiters: 65.5,
    pumpedValue: 18340,
    fuelType: 'DIESEL',
    infoSource: 'FUELCARD',
    updatedBy: '889002',
    updatedOn: '2026-12-06',
    invoiceNo: 'INV-T2001',
    fuelSupplier: 'Test Fuel Station B',
  },
  {
    recId: 2001,
    vehicleNo: 'TST-1002',
    pumpedOn: '2026-11-18',
    pumpedLiters: null,
    pumpedValue: 15000,
    fuelType: null,
    infoSource: 'INVOICE',
    updatedBy: '889001',
    updatedOn: '2026-11-19',
    invoiceNo: null,
    fuelSupplier: null,
  },
  {
    recId: 2002,
    vehicleNo: 'TST-1002',
    pumpedOn: '2026-11-02',
    pumpedLiters: 70,
    pumpedValue: 19600,
    fuelType: 'SUPER_DIESEL',
    infoSource: null,
    updatedBy: null,
    updatedOn: null,
    invoiceNo: 'INV-T2003',
    fuelSupplier: 'Test Filling Point C',
  },
  {
    recId: 2003,
    vehicleNo: 'TST-1002',
    pumpedOn: '2026-10-14',
    pumpedLiters: 58.333,
    pumpedValue: 16333.24,
    fuelType: 'DIESEL',
    infoSource: 'MANUAL',
    updatedBy: '889003',
    updatedOn: '2026-10-15',
    invoiceNo: 'INV-T2004',
    fuelSupplier: 'Test Fuel Station A',
  },
]

let store: FuelPump[] | null = null

const getStore = (): FuelPump[] => {
  store ??= SEED.map((pump) => ({ ...pump }))
  return store
}

const requireVehicle = (vehicleNo: string) => {
  if (!isMockViewableVehicle(vehicleNo)) throw new ApiError(404, `Vehicle ${vehicleNo} was not found.`, null)
}

export async function mockGetFuelPumps(vehicleNo: string, signal?: AbortSignal): Promise<FuelPump[]> {
  await mockDelay(signal)
  requireVehicle(vehicleNo)
  return getStore()
    .filter((pump) => pump.vehicleNo === vehicleNo)
    .map((pump) => ({ ...pump }))
}

export async function mockAddFuelPump(
  request: NewFuelPumpRequest,
  canAdd: boolean,
  signal?: AbortSignal,
): Promise<FuelPump> {
  await mockDelay(signal)
  if (!canAdd) throw new ApiError(403, 'You are not allowed to add fuel pump records.', null)
  requireVehicle(request.vehicleNo)
  if (!request.pumpedOn) throw new ApiError(400, 'Pumped date is required.', null)

  const pumps = getStore()
  const pump: FuelPump = { ...request, recId: Math.max(0, ...pumps.map((item) => item.recId)) + 1 }
  pumps.push(pump)
  return { ...pump }
}
