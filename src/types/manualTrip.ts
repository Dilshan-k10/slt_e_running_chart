import type { ApprovalStatus } from './dailyTrip'

export type ManualTripEntryType = 'MANUAL'

export interface ManualTripKey {
  vehicleNo: string
  eventDate: string
  orderNo: number
}

export interface ManualTrip extends ManualTripKey {
  mileageKm: number
  startLocation: string | null
  tripInfo: string | null
  purpose: string | null
  driverServiceNo: string | null
  driverName: string | null
  remarks: string | null
  approvalStatus: ApprovalStatus
  approvedBy: string | null
  approvedOn: string | null
  entryType: ManualTripEntryType
}

export interface NewManualTripRequest {
  vehicleNo: string
  eventDate: string
  mileageKm: number
  startLocation: string
  tripInfo: string
  purpose: string
  driverServiceNo: string | null
  remarks: string | null
}
