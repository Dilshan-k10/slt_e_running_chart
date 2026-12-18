import { MONTHLY_SUMMARY_REMOVAL_CONFIG } from '../config/monthlySummaryRemovalConfig'
import { ApiError } from '../services/apiClient'
import type { ApprovedMonthlySummary, RemoveAllSummariesResult } from '../types/monthlyTrip'
import { mockDelay } from './mockDelay'

type SeedRow = [year: number, month: number, approvedKmRun: number, approvedBy: string, approvedOn: string]

const SEED: Record<string, SeedRow[]> = {
  'TST-1001': [
    [2026, 10, 850.35, '990004', '2026-11-04'],
    [2026, 6, 652.02, '990005', '2026-07-03'],
    [2026, 2, 601.4, '990004', '2026-03-05'],
    [2025, 12, 712.9, '990005', '2026-01-06'],
    [2025, 5, 445.88, '990004', '2025-06-02'],
  ],
  'TST-1002': [
    [2026, 9, 1302.18, '990004', '2026-10-02'],
    [2025, 11, 1188.6, '990005', '2025-12-03'],
  ],
  'TST-2001': [],
}

const pad = (value: number) => String(value).padStart(2, '0')

const byLatestFirst = (a: ApprovedMonthlySummary, b: ApprovedMonthlySummary) => b.yearMon.localeCompare(a.yearMon)

const summaries: Record<string, ApprovedMonthlySummary[]> = Object.fromEntries(
  Object.entries(SEED).map(([vehicleNo, rows]) => [
    vehicleNo,
    rows
      .map(([summaryYear, summaryMonth, approvedKmRun, approvedBy, approvedOn]) => ({
        vehicleNo,
        approvedKmRun,
        summaryYear,
        summaryMonth,
        yearMon: `${summaryYear}-${pad(summaryMonth)}`,
        approvedBy,
        approvedOn,
      }))
      .sort(byLatestFirst),
  ]),
)

function vehicleSummaries(vehicleNo: string): ApprovedMonthlySummary[] {
  const rows = summaries[vehicleNo]
  if (!rows) throw new ApiError(404, `Vehicle ${vehicleNo} was not found.`, null)
  return rows
}

export async function mockGetApprovedSummaries(vehicleNo: string, signal?: AbortSignal): Promise<ApprovedMonthlySummary[]> {
  await mockDelay(signal)
  return vehicleSummaries(vehicleNo).map((row) => ({ ...row }))
}

export async function mockRemoveSummary(
  vehicleNo: string,
  year: number,
  month: number,
  canRemove: boolean,
  signal?: AbortSignal,
): Promise<void> {
  await mockDelay(signal)
  if (!canRemove) throw new ApiError(403, 'You are not allowed to remove monthly summaries.', null)
  const rows = vehicleSummaries(vehicleNo)
  const index = rows.findIndex((row) => row.summaryYear === year && row.summaryMonth === month)
  if (index === -1) throw new ApiError(404, `No approved summary for ${year}-${pad(month)}.`, null)
  if (MONTHLY_SUMMARY_REMOVAL_CONFIG.sequentialRemoval && index !== 0) {
    throw new ApiError(409, 'Remove the later months first.', null)
  }
  rows.splice(index, 1)
}

export async function mockRemoveAllSummaries(
  vehicleNo: string,
  canRemove: boolean,
  signal?: AbortSignal,
): Promise<RemoveAllSummariesResult> {
  await mockDelay(signal)
  if (!canRemove) throw new ApiError(403, 'You are not allowed to remove monthly summaries.', null)
  const rows = vehicleSummaries(vehicleNo)
  const removedCount = rows.length
  rows.length = 0
  return { removedCount }
}
