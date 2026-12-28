import { FUEL_PUMP_CONFIG } from '../../../../config/fuelPumpConfig'
import type { FuelPump } from '../../../../types/fuelPump'

export interface FuelPumpPage {
  rows: FuelPump[]
  page: number
  pageCount: number
}

export const parsePage = (raw: string | null): number => {
  const page = Number(raw)
  return Number.isInteger(page) && page >= 1 ? page : 1
}

const newestFirst = (a: FuelPump, b: FuelPump) => b.pumpedOn.localeCompare(a.pumpedOn) || b.recId - a.recId

export function pageOfFuelPumps(pumps: readonly FuelPump[], requestedPage: number): FuelPumpPage {
  const pageSize = FUEL_PUMP_CONFIG.pageSize
  const pageCount = Math.max(1, Math.ceil(pumps.length / pageSize))
  const page = requestedPage > pageCount ? 1 : requestedPage
  const rows = [...pumps].sort(newestFirst).slice((page - 1) * pageSize, page * pageSize)
  return { rows, page, pageCount }
}
