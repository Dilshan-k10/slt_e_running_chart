import type { Officer, VehicleApprovingOfficers } from '../types/approvingOfficer'
import type { User } from '../types/user'
import { mockDelay } from './mockDelay'

const DAILY_APPROVER: Officer = { serviceNo: '990003', name: 'Mr. T.D. Approver' }
const MONTHLY_APPROVER: Officer = { serviceNo: '990004', name: 'Mr. T.M. Approver' }
const EXECUTIVE_OFFICER: Officer = { serviceNo: '990005', name: 'Mr. T.E. Officer' }
const OTHER_APPROVER: Officer = { serviceNo: '889101', name: 'Ms. T.O. Approver' }

const VEHICLE_OFFICERS: VehicleApprovingOfficers[] = [
  {
    vehicleNo: 'TST-1001',
    dailyOfficer: DAILY_APPROVER,
    monthlyOfficer: MONTHLY_APPROVER,
    executiveOfficer: EXECUTIVE_OFFICER,
  },
  {
    vehicleNo: 'TST-1002',
    dailyOfficer: DAILY_APPROVER,
    monthlyOfficer: MONTHLY_APPROVER,
    executiveOfficer: EXECUTIVE_OFFICER,
  },
  {
    vehicleNo: 'TST-2001',
    dailyOfficer: OTHER_APPROVER,
    monthlyOfficer: null,
    executiveOfficer: EXECUTIVE_OFFICER,
  },
]

const isLinked = (vehicle: VehicleApprovingOfficers, serviceNo: string) =>
  [vehicle.dailyOfficer, vehicle.monthlyOfficer, vehicle.executiveOfficer].some(
    (officer) => officer?.serviceNo === serviceNo,
  )

export async function mockGetApprovingOfficers(user: User, signal?: AbortSignal): Promise<VehicleApprovingOfficers[]> {
  await mockDelay(signal)
  return VEHICLE_OFFICERS.filter(
    (vehicle) => user.accessLevel === 'superUser' || isLinked(vehicle, user.serviceNumber),
  ).map((vehicle) => ({ ...vehicle }))
}
