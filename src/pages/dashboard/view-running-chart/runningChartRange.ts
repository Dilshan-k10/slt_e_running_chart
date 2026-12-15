import { RUNNING_CHART_CONFIG } from '../../../config/runningChartConfig'
import { daysBetweenIsoDates, isIsoDate, todayIsoDate } from '../../../utils/date'

export const latestAllowedDate = (): string | undefined =>
  RUNNING_CHART_CONFIG.allowFutureDates ? undefined : todayIsoDate()

export function rangeError(from: string, to: string): string | null {
  if (!from || !to) return null
  if (!isIsoDate(from) || !isIsoDate(to)) return 'Enter valid FROM and TO dates.'
  const latest = latestAllowedDate()
  if (latest && (from > latest || to > latest)) return "Dates can't be in the future."
  if (from > to) return "FROM date can't be after TO date."
  const days = (daysBetweenIsoDates(from, to) ?? 0) + 1
  if (days > RUNNING_CHART_CONFIG.maxRangeDays) {
    return `Date range can't be more than ${RUNNING_CHART_CONFIG.maxRangeDays} days.`
  }
  return null
}
