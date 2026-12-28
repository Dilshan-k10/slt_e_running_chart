const WEEKDAYS = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday']

export const MONTH_NAMES = [
  'January',
  'February',
  'March',
  'April',
  'May',
  'June',
  'July',
  'August',
  'September',
  'October',
  'November',
  'December',
]

const pad = (value: number) => String(value).padStart(2, '0')

function parseIsoDate(value: string): Date | null {
  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value)
  if (!match) return null
  const [year, month, day] = match.slice(1).map(Number)
  const date = new Date(Date.UTC(year, month - 1, day))
  return date.getUTCFullYear() === year && date.getUTCMonth() === month - 1 && date.getUTCDate() === day ? date : null
}

export const isIsoDate = (value: string): boolean => parseIsoDate(value) !== null

export const isIsoMonth = (value: string): boolean => /^\d{4}-(0[1-9]|1[0-2])$/.test(value)

export const weekdayOf = (isoDate: string): string => {
  const date = parseIsoDate(isoDate)
  return date ? WEEKDAYS[date.getUTCDay()] : ''
}

export const currentIsoMonth = (now = new Date()): string => `${now.getFullYear()}-${pad(now.getMonth() + 1)}`

export const monthOf = (isoDate: string): string => isoDate.slice(0, 7)

export const formatIsoDate = (value: string | null): string => (value ? value.slice(0, 10) : '—')

export const formatKm = (value: number): string => value.toFixed(2)

export const padMonth = (month: number): string => pad(month)

export const formatSlashDate = (value: string | null): string => (value ? value.slice(0, 10).replace(/-/g, '/') : '—')

export const formatAmount = (value: number): string => (Number.isInteger(value) ? String(value) : value.toFixed(2))

export const toIsoDate = (year: number, monthIndex: number, day: number): string =>
  `${year}-${pad(monthIndex + 1)}-${pad(day)}`

export const todayIsoDate = (now = new Date()): string => toIsoDate(now.getFullYear(), now.getMonth(), now.getDate())

export const formatDmyDate = (value: string | null): string => {
  if (!value || !isIsoDate(value)) return ''
  const [year, month, day] = value.split('-')
  return `${day}/${month}/${year}`
}

export const formatDmyDateTime = (value: string | null): string => {
  const match = /^(\d{4}-\d{2}-\d{2})[T ](\d{2}):(\d{2})/.exec(value ?? '')
  if (!match) return formatDmyDate(value)
  const [, date, hours, minutes] = match
  const hour = Number(hours)
  return `${formatDmyDate(date)} ${hour % 12 || 12}:${minutes} ${hour < 12 ? 'AM' : 'PM'}`
}

export const firstDayOfMonth = (isoDate: string): string => `${monthOf(isoDate)}-01`

export const lastDayOfMonth = (isoDate: string): string => {
  const [year, month] = isoDate.split('-').map(Number)
  return `${monthOf(isoDate)}-${pad(new Date(Date.UTC(year, month, 0)).getUTCDate())}`
}
