import { FUEL_PUMP_CONFIG, type FuelPumpRequiredField } from '../../../../config/fuelPumpConfig'
import type { NewFuelPumpRequest } from '../../../../types/fuelPump'
import { isIsoDate, todayIsoDate } from '../../../../utils/date'

export interface FuelPumpFormValues {
  pumpedOn: string | null
  pumpedLiters: string
  pumpedValue: string
  fuelType: string
  fuelSupplier: string
  infoSource: string
  invoiceNo: string
  updatedBy: string
  updatedOn: string | null
}

export type FuelPumpFormField = keyof FuelPumpFormValues

export type FuelPumpFormErrors = Partial<Record<FuelPumpFormField, string>>

export const emptyFuelPumpForm = (serviceNumber: string, today: string): FuelPumpFormValues => ({
  pumpedOn: null,
  pumpedLiters: '',
  pumpedValue: '',
  fuelType: '',
  fuelSupplier: '',
  infoSource: FUEL_PUMP_CONFIG.defaultInfoSource,
  invoiceNo: '',
  updatedBy: FUEL_PUMP_CONFIG.autoFillUpdated ? serviceNumber : '',
  updatedOn: FUEL_PUMP_CONFIG.autoFillUpdated ? today : null,
})

const LITERS_PATTERN = /^\d{1,3}(\.\d{1,3})?$/
const VALUE_PATTERN = /^\d{1,8}(\.\d{1,2})?$/

const isRequired = (field: FuelPumpRequiredField) => FUEL_PUMP_CONFIG.required.includes(field)

const tooLong = (value: string, max: number) => (value.trim().length > max ? `Use ${max} characters or fewer.` : undefined)

function validateNumber(
  raw: string,
  field: 'pumpedLiters' | 'pumpedValue',
  pattern: RegExp,
  max: number,
  decimals: number,
  name: string,
): string | undefined {
  const value = raw.trim()
  if (!value) return isRequired(field) ? `Enter the ${name}.` : undefined
  if (!pattern.test(value) || Number(value) > max)
    return `Enter a number up to ${max.toLocaleString('en-US', { maximumFractionDigits: decimals })} with up to ${decimals} decimal places.`
  if (Number(value) <= 0) return `${name[0].toUpperCase()}${name.slice(1)} must be more than 0.`
  return undefined
}

export function validateFuelPump(values: FuelPumpFormValues): FuelPumpFormErrors {
  const errors: FuelPumpFormErrors = {}

  if (!values.pumpedOn) {
    if (isRequired('pumpedOn')) errors.pumpedOn = 'Select the pumped date.'
  } else if (!isIsoDate(values.pumpedOn)) errors.pumpedOn = 'Enter a valid date.'
  else if (!FUEL_PUMP_CONFIG.allowFutureDate && values.pumpedOn > todayIsoDate())
    errors.pumpedOn = 'Pumped date cannot be in the future.'

  errors.pumpedLiters = validateNumber(values.pumpedLiters, 'pumpedLiters', LITERS_PATTERN, FUEL_PUMP_CONFIG.maxLiters, 3, 'liters pumped')
  errors.pumpedValue = validateNumber(values.pumpedValue, 'pumpedValue', VALUE_PATTERN, FUEL_PUMP_CONFIG.maxValue, 2, 'pumped value')

  if (!values.fuelType.trim()) {
    if (isRequired('fuelType')) errors.fuelType = 'Select the fuel type.'
  } else errors.fuelType = tooLong(values.fuelType, FUEL_PUMP_CONFIG.fuelTypeMaxLength)

  if (!values.infoSource.trim()) {
    if (isRequired('infoSource')) errors.infoSource = 'Select the info source.'
  } else errors.infoSource = tooLong(values.infoSource, FUEL_PUMP_CONFIG.infoSourceMaxLength)

  errors.fuelSupplier = tooLong(values.fuelSupplier, FUEL_PUMP_CONFIG.fuelSupplierMaxLength)
  errors.invoiceNo = tooLong(values.invoiceNo, FUEL_PUMP_CONFIG.invoiceNoMaxLength)
  errors.updatedBy = tooLong(values.updatedBy, FUEL_PUMP_CONFIG.updatedByMaxLength)
  if (values.updatedOn && !isIsoDate(values.updatedOn)) errors.updatedOn = 'Enter a valid date.'

  return Object.fromEntries(Object.entries(errors).filter(([, message]) => message)) as FuelPumpFormErrors
}

const optional = (value: string) => value.trim() || null

const optionalNumber = (value: string) => (value.trim() ? Number(value.trim()) : null)

export const toNewFuelPumpRequest = (vehicleNo: string, values: FuelPumpFormValues): NewFuelPumpRequest => ({
  vehicleNo,
  pumpedOn: values.pumpedOn ?? '',
  pumpedLiters: optionalNumber(values.pumpedLiters),
  pumpedValue: optionalNumber(values.pumpedValue),
  fuelType: optional(values.fuelType),
  infoSource: optional(values.infoSource),
  updatedBy: optional(values.updatedBy),
  updatedOn: values.updatedOn,
  invoiceNo: optional(values.invoiceNo),
  fuelSupplier: optional(values.fuelSupplier),
})
