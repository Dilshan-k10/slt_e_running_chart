export const APPROVAL_STATUSES = ['APPROVED', 'PENDING', 'DISAPPROVED'] as const

export type ApprovalStatus = (typeof APPROVAL_STATUSES)[number]

export interface ApprovableVehicle {
  vehicleNo: string
  canApprove: boolean
}

export interface VehicleInfo {
  vehicleNo: string
  costCentre: string
  costCentreName: string | null
  category: string | null
  owner: string | null
  hired: boolean
  allocationDate: string | null
}

export interface DailyTripSummary {
  vehicleNo: string
  eventDate: string
  drivingDuration: string
  mileageKm: number
  approvalStatus: ApprovalStatus
  approvedBy: string | null
  approvedOn: string | null
  driverServiceNo: string | null
  driverName: string | null
  remarks: string | null
  locked: boolean
}

export interface Trip {
  tripId: number
  startTime: string
  startLocation: string
  endTime: string
  endLocation: string
  mileageKm: number
  drivingDuration: string
  approvalStatus: ApprovalStatus
  purpose: string | null
  remark: string | null
  outOfHours: boolean
}

export interface DayTrips {
  summary: DailyTripSummary
  trips: Trip[]
}

export interface TripPurpose {
  id: string
  label: string
  order: number
}

export interface Employee {
  serviceNo: string
  name: string
}

export interface TripApprovalInput {
  tripId: number
  approved: boolean
  purposeId: string | null
  remark: string | null
}

export interface DailyApprovalRequest {
  driverServiceNo: string | null
  trips: TripApprovalInput[]
}
