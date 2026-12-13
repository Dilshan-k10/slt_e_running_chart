import { MANUAL_TRIP_CONFIG } from '../../../../config/manualTripConfig'
import type { NewManualTripRequest } from '../../../../types/manualTrip'
import { isIsoDate, todayIsoDate } from '../../../../utils/date'

export type DriverStatus = 'idle' | 'checking' | 'found' | 'notFound' | 'error'

export interface ManualTripFormValues {
  eventDate: string | null
  mileage: string
  startLocation: string
  tripInfo: string
  purpose: string
  driverServiceNo: string
  remarks: string
}

export type ManualTripFormField = keyof ManualTripFormValues

export type ManualTripFormErrors = Partial<Record<ManualTripFormField, string>>

export interface DriverCheck {
  status: DriverStatus
  checkedServiceNo: string
  message: string | null
}

export const EMPTY_MANUAL_TRIP_FORM: ManualTripFormValues = {
  eventDate: null,
  mileage: '',
  startLocation: '',
  tripInfo: '',
  purpose: '',
  driverServiceNo: '',
  remarks: '',
}

const MILEAGE_PATTERN = /^\d{1,7}(\.\d{1,3})?$/

const tooLong = (value: string, max: number) => (value.trim().length > max ? `Use ${max} characters or fewer.` : undefined)

export const driverRequired = (hired: boolean): boolean => !hired && MANUAL_TRIP_CONFIG.driverRequiredForNonHired

export function validateManualTrip(
  values: ManualTripFormValues,
  hired: boolean,
  driver: DriverCheck,
): ManualTripFormErrors {
  const errors: ManualTripFormErrors = {}
  const today = todayIsoDate()

  if (!values.eventDate || !isIsoDate(values.eventDate)) errors.eventDate = 'Select the event date.'
  else if (!MANUAL_TRIP_CONFIG.allowFutureEventDate && values.eventDate > today)
    errors.eventDate = 'Event date cannot be in the future.'

  const mileage = values.mileage.trim()
  if (!mileage) errors.mileage = 'Enter the total run.'
  else if (!MILEAGE_PATTERN.test(mileage)) errors.mileage = 'Enter a number with up to 3 decimal places.'
  else if (Number(mileage) <= 0) errors.mileage = 'Total run must be more than 0.'

  if (!values.startLocation.trim()) errors.startLocation = 'Enter the start location.'
  else errors.startLocation = tooLong(values.startLocation, MANUAL_TRIP_CONFIG.startLocationMaxLength)

  if (!values.tripInfo.trim()) errors.tripInfo = 'Enter the trip info.'
  else errors.tripInfo = tooLong(values.tripInfo, MANUAL_TRIP_CONFIG.tripInfoMaxLength)

  if (!values.purpose.trim()) errors.purpose = 'Select the purpose.'
  else errors.purpose = tooLong(values.purpose, MANUAL_TRIP_CONFIG.purposeMaxLength)

  const serviceNo = values.driverServiceNo.trim()
  if (!serviceNo) {
    if (driverRequired(hired)) errors.driverServiceNo = 'Enter the driver service number.'
  } else if (driver.checkedServiceNo !== serviceNo || driver.status === 'checking') {
    errors.driverServiceNo = 'Check the driver service number.'
  } else if (driver.status !== 'found') {
    errors.driverServiceNo = driver.message ?? 'No employee found'
  }

  errors.remarks = tooLong(values.remarks, MANUAL_TRIP_CONFIG.remarksMaxLength)

  return Object.fromEntries(Object.entries(errors).filter(([, message]) => message)) as ManualTripFormErrors
}

const optional = (value: string) => value.trim() || null

export const toNewManualTripRequest = (vehicleNo: string, values: ManualTripFormValues): NewManualTripRequest => ({
  vehicleNo,
  eventDate: values.eventDate ?? '',
  mileageKm: Number(values.mileage.trim()),
  startLocation: values.startLocation.trim(),
  tripInfo: values.tripInfo.trim(),
  purpose: values.purpose.trim(),
  driverServiceNo: optional(values.driverServiceNo),
  remarks: optional(values.remarks),
})
