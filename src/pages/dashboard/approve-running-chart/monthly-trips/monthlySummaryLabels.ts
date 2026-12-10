import type { MonthlySummary } from '../../../../types/monthlyTrip'

export const remarksOf = (summary: MonthlySummary): string => summary.blockReason ?? summary.remarks ?? ''

export const alreadyDoneLabel = (summary: MonthlySummary): string => (summary.status === 'APPROVED' ? 'Approved' : '')

export const statusLabel = (summary: MonthlySummary): string => (summary.approvable ? 'True' : 'False')
