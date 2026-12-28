import { MONTHLY_SUMMARY_REPORT_CONFIG } from '../config/monthlySummaryReportConfig'
import { ApiError } from '../services/apiClient'
import type { NotApprovedVehicle, Region } from '../types/monthlySummaryReport'
import { isIsoMonth } from '../utils/date'
import { mockDelay } from './mockDelay'

type SummaryStatus = 'APPROVED' | 'PENDING'

const REGIONS: Region[] = [
  { code: 'TST-CENTRAL', name: 'Test Region Central' },
  { code: 'TST-NORTH', name: 'Test Region North' },
  { code: 'TST-SOUTH', name: 'Test Region South' },
]

const VEHICLES: NotApprovedVehicle[] = [
  {
    vehicleNo: 'TST-3004',
    vehicleType: 'Hired',
    dailyApproverName: 'Test Officer Two',
    monthlyApproverName: 'Test Officer Three',
    userDivision: 'Test Division B',
    userSection: 'Test Section C',
    region: 'TST-SOUTH',
  },
  {
    vehicleNo: 'TST-3001',
    vehicleType: 'Owned',
    dailyApproverName: 'Test Officer One',
    monthlyApproverName: 'Test Officer One',
    userDivision: null,
    userSection: 'Test Section A',
    region: 'TST-NORTH',
  },
  {
    vehicleNo: 'TST-3010',
    vehicleType: 'Owned',
    dailyApproverName: 'Test Officer Four',
    monthlyApproverName: null,
    userDivision: 'Test Division A',
    userSection: 'Test Section D',
    region: 'TST-CENTRAL',
  },
  {
    vehicleNo: 'TST-3002',
    vehicleType: 'Owned',
    dailyApproverName: 'Test Officer One',
    monthlyApproverName: 'Test Officer Two',
    userDivision: null,
    userSection: 'Test Section A',
    region: 'TST-NORTH',
  },
  {
    vehicleNo: 'TST-3003',
    vehicleType: 'Hired',
    dailyApproverName: 'Test Officer Three',
    monthlyApproverName: 'Test Officer Two',
    userDivision: 'Test Division A',
    userSection: 'Test Section B',
    region: 'TST-NORTH',
  },
  {
    vehicleNo: 'TST-3005',
    vehicleType: null,
    dailyApproverName: null,
    monthlyApproverName: 'Test Officer Three',
    userDivision: 'Test Division B',
    userSection: null,
    region: 'TST-SOUTH',
  },
  {
    vehicleNo: 'TST-3011',
    vehicleType: 'Pool',
    dailyApproverName: 'Test Officer Four',
    monthlyApproverName: 'Test Officer One',
    userDivision: 'Test Division A',
    userSection: 'Test Section D',
    region: 'TST-CENTRAL',
  },
]

const ALL_APPROVED: Record<string, SummaryStatus> = Object.fromEntries(
  VEHICLES.map((vehicle) => [vehicle.vehicleNo, 'APPROVED' as const]),
)

const SUMMARIES: Record<string, Record<string, SummaryStatus>> = {
  '2026-02': ALL_APPROVED,
  '2026-03': {
    'TST-3001': 'APPROVED',
    'TST-3002': 'PENDING',
    'TST-3004': 'APPROVED',
    'TST-3010': 'PENDING',
    'TST-3011': 'APPROVED',
  },
  '2026-11': {
    ...ALL_APPROVED,
    'TST-3003': 'PENDING',
  },
  '2026-12': {
    'TST-3001': 'PENDING',
    'TST-3011': 'PENDING',
  },
}

function isNotApproved(status: SummaryStatus | undefined): boolean {
  const { includeMissingSummary, includeNotApprovedStatus } = MONTHLY_SUMMARY_REPORT_CONFIG.notApproved
  if (status === undefined) return includeMissingSummary
  return includeNotApprovedStatus && status !== 'APPROVED'
}

export async function mockGetRegions(signal?: AbortSignal): Promise<Region[]> {
  await mockDelay(signal)
  return REGIONS.map((region) => ({ ...region }))
}

export async function mockGetMonthlySummaryNotApproved(
  month: string,
  region?: string,
  signal?: AbortSignal,
): Promise<NotApprovedVehicle[]> {
  await mockDelay(signal)
  if (!isIsoMonth(month)) throw new ApiError(400, `Month ${month} is not valid.`, null)
  if (!region && MONTHLY_SUMMARY_REPORT_CONFIG.regionRequired) throw new ApiError(400, 'Select a region.', null)
  if (region && !REGIONS.some((item) => item.code === region)) throw new ApiError(404, `Region ${region} was not found.`, null)
  const statuses = SUMMARIES[month] ?? {}
  return VEHICLES.filter((vehicle) => (!region || vehicle.region === region) && isNotApproved(statuses[vehicle.vehicleNo]))
    .map((vehicle) => ({ ...vehicle }))
    .sort((a, b) => a.vehicleNo.localeCompare(b.vehicleNo, undefined, { numeric: true }))
}
