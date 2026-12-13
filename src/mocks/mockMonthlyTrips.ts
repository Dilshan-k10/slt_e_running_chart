import { ApiError } from '../services/apiClient'
import type { LastApprovedMonth, MonthlyApprovalRequest, MonthlySummary } from '../types/monthlyTrip'
import { mockDelay } from './mockDelay'

type MockState = 'approved' | 'pending' | 'blockedJourneys' | 'blockedTank'

interface MockVehicle {
  vehicleNo: string
  vehicleType: string
  baseKm: number
}

const VEHICLES: MockVehicle[] = [
  { vehicleNo: 'TST-1001', vehicleType: 'Owned', baseKm: 562.14 },
  { vehicleNo: 'TST-1002', vehicleType: 'Hired', baseKm: 1240.5 },
  { vehicleNo: 'TST-2001', vehicleType: 'Leased', baseKm: 845.32 },
  { vehicleNo: 'TST-3001', vehicleType: 'Owned', baseKm: 312.08 },
  { vehicleNo: 'TST-3002', vehicleType: 'Owned', baseKm: 978.6 },
]

const STATES_BY_MONTHS_AGO: Record<number, MockState[]> = {
  1: ['pending', 'blockedJourneys', 'pending', 'blockedTank', 'pending'],
  2: ['approved', 'approved', 'pending', 'blockedJourneys', 'approved'],
  3: ['approved', 'approved', 'approved', 'approved', 'approved'],
  4: [],
}

const BLOCK_REASONS: Record<'blockedJourneys' | 'blockedTank', string> = {
  blockedJourneys: 'Not all daily journeys for the month are approved for the vehicle',
  blockedTank: 'Tank balance at the end of the month has not been entered',
}

const MOCK_APPROVER = '990004'

const pad = (value: number) => String(value).padStart(2, '0')

const round = (value: number, digits = 2) => Math.round(value * 10 ** digits) / 10 ** digits

const toIsoDate = (date: Date) => `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`

const yearMonOf = (year: number, month: number) => `${year}-${pad(month)}`

function monthsAgo(count: number, now = new Date()) {
  const date = new Date(now.getFullYear(), now.getMonth() - count, 1)
  return { year: date.getFullYear(), month: date.getMonth() + 1 }
}

function buildSummary(vehicle: MockVehicle, index: number, year: number, month: number, state: MockState): MonthlySummary {
  const actualKmRun = round(vehicle.baseKm + month * 7.3 + index * 3.1)
  const blocked = state === 'blockedJourneys' || state === 'blockedTank'
  const notApprovedKmRun = blocked ? round(actualKmRun * 0.18) : round(actualKmRun * 0.02)
  const approvedKmRun = round(actualKmRun - notApprovedKmRun)
  const totalFuelPumps = Math.round(approvedKmRun / 9)
  const tankBalanceBom = 10 + index * 2
  const totalFuelConsumed = round(approvedKmRun / 9.5)
  const tankBalanceEom = state === 'blockedTank' ? 0 : round(tankBalanceBom + totalFuelPumps - totalFuelConsumed)
  const approved = state === 'approved'
  const approvedOn = new Date(year, month, 3)

  return {
    vehicleNo: vehicle.vehicleNo,
    vehicleType: vehicle.vehicleType,
    actualKmRun,
    approvedKmRun,
    notApprovedKmRun,
    totalFuelPumps,
    tankBalanceBom,
    totalFuelConsumed,
    tankBalanceEom,
    kmpl: round(approvedKmRun / totalFuelConsumed, 1),
    approvedBy: approved ? MOCK_APPROVER : null,
    approvedOn: approved ? toIsoDate(approvedOn) : null,
    summaryYear: year,
    summaryMonth: month,
    yearMon: yearMonOf(year, month),
    remarks: approved ? 'Monthly summary checked' : null,
    status: approved ? 'APPROVED' : null,
    approvable: !blocked,
    blockReason: blocked ? BLOCK_REASONS[state] : null,
  }
}

function buildStore(): Map<string, MonthlySummary[]> {
  const store = new Map<string, MonthlySummary[]>()
  for (const [ago, states] of Object.entries(STATES_BY_MONTHS_AGO)) {
    const { year, month } = monthsAgo(Number(ago))
    store.set(
      yearMonOf(year, month),
      states.map((state, index) => buildSummary(VEHICLES[index], index, year, month, state)),
    )
  }
  return store
}

let store: Map<string, MonthlySummary[]> | null = null

const getStore = () => {
  store ??= buildStore()
  return store
}

export async function mockGetMonthlySummaries(year: number, month: number, signal?: AbortSignal): Promise<MonthlySummary[]> {
  await mockDelay(signal)
  return (getStore().get(yearMonOf(year, month)) ?? []).map((summary) => ({ ...summary }))
}

export async function mockGetLastApprovedMonths(signal?: AbortSignal): Promise<LastApprovedMonth[]> {
  await mockDelay(signal)
  const latest = new Map<string, MonthlySummary>()
  for (const summaries of getStore().values()) {
    for (const summary of summaries) {
      if (summary.status !== 'APPROVED') continue
      const current = latest.get(summary.vehicleNo)
      if (!current || summary.yearMon > current.yearMon) latest.set(summary.vehicleNo, summary)
    }
  }
  return [...latest.values()]
    .sort((a, b) => a.vehicleNo.localeCompare(b.vehicleNo))
    .map((summary) => ({
      vehicleNo: summary.vehicleNo,
      vehicleType: summary.vehicleType,
      summaryYear: summary.summaryYear,
      summaryMonth: summary.summaryMonth,
      yearMon: summary.yearMon,
      approvedBy: summary.approvedBy ?? '',
      approvedOn: summary.approvedOn ?? '',
    }))
}

export async function mockSaveMonthlyApproval(
  year: number,
  month: number,
  request: MonthlyApprovalRequest,
  approver: { serviceNo: string; canApprove: boolean },
  signal?: AbortSignal,
): Promise<MonthlySummary[]> {
  await mockDelay(signal)
  if (!approver.canApprove) throw new ApiError(403, 'You are not allowed to approve monthly summaries.', null)

  if (request.approvals.length === 0) throw new ApiError(422, 'No approval changes were sent.', null)

  const summaries = getStore().get(yearMonOf(year, month)) ?? []
  const byVehicle = new Map(summaries.map((summary) => [summary.vehicleNo, summary]))
  const seen = new Set<string>()
  for (const { vehicleNo } of request.approvals) {
    const summary = byVehicle.get(vehicleNo)
    if (!summary) throw new ApiError(422, `Vehicle ${vehicleNo} has no summary for this month.`, null)
    if (!summary.approvable) throw new ApiError(422, `${vehicleNo}: ${summary.blockReason}`, null)
    if (seen.has(vehicleNo)) throw new ApiError(422, `Vehicle ${vehicleNo} is listed more than once.`, null)
    seen.add(vehicleNo)
  }

  const today = toIsoDate(new Date())
  for (const { vehicleNo, approved } of request.approvals) {
    const summary = byVehicle.get(vehicleNo)!
    summary.status = approved ? 'APPROVED' : null
    summary.approvedBy = approved ? approver.serviceNo : null
    summary.approvedOn = approved ? today : null
  }
  return summaries.map((summary) => ({ ...summary }))
}
