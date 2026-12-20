export const FIRST_YEAR = 2020

export interface MonthlyPeriod {
  year: number
  month: number
}

const lastMonthOf = (year: number, now: Date): number => (year === now.getFullYear() ? now.getMonth() + 1 : 12)

export function parsePeriod(year: string | null, month: string | null, now = new Date()): MonthlyPeriod | null {
  if (!year || !month || !/^\d{4}$/.test(year) || !/^\d{1,2}$/.test(month)) return null
  const period = { year: Number(year), month: Number(month) }
  if (period.year < FIRST_YEAR || period.year > now.getFullYear()) return null
  if (period.month < 1 || period.month > lastMonthOf(period.year, now)) return null
  return period
}
