import { RUNNING_CHART_CONFIG } from '../../../config/runningChartConfig'
import { firstDayOfMonth, isIsoDate, lastDayOfMonth, monthOf, todayIsoDate } from '../../../utils/date'

export const latestAllowedDate = (): string | undefined =>
  RUNNING_CHART_CONFIG.allowFutureDates ? undefined : todayIsoDate()

const earlier = (a: string | undefined, b: string | undefined) => (a && b ? (a < b ? a : b) : (a ?? b))

export interface DateLimits {
  min?: string
  max?: string
}

export function fromDateLimits(to: string): DateLimits {
  const validTo = isIsoDate(to) ? to : undefined
  return {
    min: validTo && RUNNING_CHART_CONFIG.sameMonthOnly ? firstDayOfMonth(validTo) : undefined,
    max: earlier(validTo, latestAllowedDate()),
  }
}

export function toDateLimits(from: string): DateLimits {
  const validFrom = isIsoDate(from) ? from : undefined
  const monthEnd = validFrom && RUNNING_CHART_CONFIG.sameMonthOnly ? lastDayOfMonth(validFrom) : undefined
  return { min: validFrom, max: earlier(monthEnd, latestAllowedDate()) }
}

export function rangeError(from: string, to: string): string | null {
  if (!from || !to) return null
  if (!isIsoDate(from) || !isIsoDate(to)) return 'Enter valid FROM and TO dates.'
  const latest = latestAllowedDate()
  if (latest && (from > latest || to > latest)) return "Dates can't be in the future."
  if (from > to) return "FROM date can't be after TO date."
  if (RUNNING_CHART_CONFIG.sameMonthOnly && monthOf(from) !== monthOf(to)) return 'FROM and TO must be in the same month.'
  return null
}
