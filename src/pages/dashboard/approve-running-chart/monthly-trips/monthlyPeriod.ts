import type { SelectOption } from '../../../../components/ui/Select'
import { MONTH_NAMES } from '../../../../utils/date'

export const FIRST_YEAR = 2020

export interface MonthlyPeriod {
  year: number
  month: number
}

export const lastMonthOf = (year: number, now = new Date()): number =>
  year === now.getFullYear() ? now.getMonth() + 1 : 12

export function yearOptions(now = new Date()): SelectOption[] {
  const options: SelectOption[] = []
  for (let year = now.getFullYear(); year >= FIRST_YEAR; year--) options.push({ value: String(year), label: String(year) })
  return options
}

export const monthOptions = (year: string, now = new Date()): SelectOption[] =>
  MONTH_NAMES.slice(0, year ? lastMonthOf(Number(year), now) : 12).map((label, index) => ({
    value: String(index + 1),
    label,
  }))

export function parsePeriod(year: string | null, month: string | null, now = new Date()): MonthlyPeriod | null {
  if (!year || !month || !/^\d{4}$/.test(year) || !/^\d{1,2}$/.test(month)) return null
  const period = { year: Number(year), month: Number(month) }
  if (period.year < FIRST_YEAR || period.year > now.getFullYear()) return null
  if (period.month < 1 || period.month > lastMonthOf(period.year, now)) return null
  return period
}
