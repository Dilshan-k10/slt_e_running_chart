import type { Permission } from '../types/permission'

export type PurposeInputMode = 'list' | 'text'
export type DriverLookupMode = 'blur' | 'button'

interface ManualTripConfig {
  addPermission: Permission
  deletePermission: Permission
  allowDeleteApproved: boolean
  purposeInput: PurposeInputMode
  driverLookup: DriverLookupMode
  driverRequiredForNonHired: boolean
  allowFutureEventDate: boolean
  startLocationMaxLength: number
  tripInfoMaxLength: number
  purposeMaxLength: number
  remarksMaxLength: number
}

// These rules are waiting for BA confirmation.
export const MANUAL_TRIP_CONFIG: ManualTripConfig = {
  addPermission: 'manualTrips',
  deletePermission: 'removeTripData',
  allowDeleteApproved: false,
  purposeInput: 'list',
  driverLookup: 'blur',
  driverRequiredForNonHired: true,
  allowFutureEventDate: false,
  startLocationMaxLength: 200,
  tripInfoMaxLength: 200,
  purposeMaxLength: 50,
  remarksMaxLength: 100,
}

export const canDeleteManualTrip = (trip: { approvalStatus: string }): boolean =>
  MANUAL_TRIP_CONFIG.allowDeleteApproved || trip.approvalStatus !== 'APPROVED'
