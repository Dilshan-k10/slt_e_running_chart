import { TANK_BALANCE_CONFIG } from '../../../../config/tankBalanceConfig'
import type { TankBalance, TankBalanceEntry } from '../../../../types/tankBalance'
import { isIsoDate, todayIsoDate } from '../../../../utils/date'

export interface TankBalanceFormValues {
  asAtDate: string | null
  balanceLiters: string
  fuelConsumptionKmpl: string
}

export type TankBalanceFormErrors = Partial<Record<keyof TankBalanceFormValues, string>>

const MAX_BALANCE_LITERS = 999.999
const MAX_CONSUMPTION_KMPL = 999.9
const FIRST_WEEK_LAST_DAY = 7

const NUMBER_PATTERN = /^-?(\d+(\.\d*)?|\.\d+)$/

const decimalsOf = (text: string) => text.split('.')[1]?.length ?? 0

const balanceText = (value: number | null) =>
  value === null ? '' : value.toFixed(Math.max(2, decimalsOf(String(value))))

export const initialTankBalanceValues = (
  balance: TankBalance | null,
  fuelConsumptionKmpl: number | null,
): TankBalanceFormValues => ({
  asAtDate: balance?.asAtDate ?? null,
  balanceLiters: balanceText(balance?.balanceLiters ?? null),
  fuelConsumptionKmpl: fuelConsumptionKmpl === null ? '' : fuelConsumptionKmpl.toFixed(1),
})

function asAtDateError(value: string | null): string | undefined {
  if (!value || !isIsoDate(value)) return 'Select the AS AT DATE.'
  if (!TANK_BALANCE_CONFIG.allowFutureAsAtDate && value > todayIsoDate()) return 'AS AT DATE cannot be in the future.'
  if (TANK_BALANCE_CONFIG.enforceFirstWeek && Number(value.slice(8, 10)) > FIRST_WEEK_LAST_DAY)
    return 'Select a day in the first week of the month.'
}

function balanceError(value: string): string | undefined {
  const text = value.trim()
  if (!text) return 'Enter the balance in tank.'
  if (!NUMBER_PATTERN.test(text)) return 'Enter a valid number.'
  if (Number(text) < 0) return 'Balance in tank must be 0 or more.'
  if (Number(text) > MAX_BALANCE_LITERS) return `Balance in tank must be ${MAX_BALANCE_LITERS} or less.`
  if (decimalsOf(text) > 3) return 'Use up to 3 decimal places.'
}

function consumptionError(value: string): string | undefined {
  const text = value.trim()
  if (!text) return 'Enter the fuel consumption rate.'
  if (!NUMBER_PATTERN.test(text)) return 'Enter a valid number.'
  if (Number(text) <= 0) return 'Fuel consumption rate must be more than 0.'
  if (Number(text) > MAX_CONSUMPTION_KMPL) return `Fuel consumption rate must be ${MAX_CONSUMPTION_KMPL} or less.`
  if (decimalsOf(text) > 1) return 'Use up to 1 decimal place.'
}

export const validateTankBalance = (values: TankBalanceFormValues): TankBalanceFormErrors => ({
  asAtDate: asAtDateError(values.asAtDate),
  balanceLiters: balanceError(values.balanceLiters),
  fuelConsumptionKmpl: consumptionError(values.fuelConsumptionKmpl),
})

export const hasErrors = (errors: TankBalanceFormErrors): boolean => Object.values(errors).some(Boolean)

const numberOf = (text: string) => (text.trim() === '' ? null : Number(text.trim()))

export const hasTankBalanceChanges = (
  values: TankBalanceFormValues,
  balance: TankBalance,
  fuelConsumptionKmpl: number | null,
): boolean =>
  values.asAtDate !== balance.asAtDate ||
  numberOf(values.balanceLiters) !== balance.balanceLiters ||
  numberOf(values.fuelConsumptionKmpl) !== fuelConsumptionKmpl

export const toTankBalanceEntry = (vehicleNo: string, values: TankBalanceFormValues): TankBalanceEntry => ({
  vehicleNo,
  asAtDate: values.asAtDate ?? '',
  balanceLiters: Number(values.balanceLiters.trim()),
  fuelConsumptionKmpl: Number(values.fuelConsumptionKmpl.trim()),
})
