import type { ViewableVehicle } from '../types/vehicle'
import { mockDelay } from './mockDelay'

const VIEWABLE_VEHICLES: ViewableVehicle[] = [
  { vehicleNo: 'TST-1001' },
  { vehicleNo: 'TST-1002' },
  { vehicleNo: 'TST-2001' },
  { vehicleNo: 'TST-3001' },
  { vehicleNo: 'TST-3002' },
]

export const isMockViewableVehicle = (vehicleNo: string): boolean =>
  VIEWABLE_VEHICLES.some((vehicle) => vehicle.vehicleNo === vehicleNo)

export async function mockGetViewableVehicles(signal?: AbortSignal): Promise<ViewableVehicle[]> {
  await mockDelay(signal)
  return VIEWABLE_VEHICLES.map((vehicle) => ({ ...vehicle }))
}
