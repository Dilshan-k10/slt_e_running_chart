export type MonthlySummaryStatus = 'APPROVED'

export interface MonthlySummary {
  vehicleNo: string
  vehicleType: string | null
  actualKmRun: number
  approvedKmRun: number
  notApprovedKmRun: number
  totalFuelPumps: number
  tankBalanceBom: number
  totalFuelConsumed: number
  tankBalanceEom: number
  kmpl: number
  approvedBy: string | null
  approvedOn: string | null
  summaryYear: number
  summaryMonth: number
  yearMon: string
  remarks: string | null
  status: MonthlySummaryStatus | null
  approvable: boolean
  blockReason: string | null
}

export interface LastApprovedMonth {
  vehicleNo: string
  vehicleType: string | null
  summaryYear: number
  summaryMonth: number
  yearMon: string
  approvedBy: string
  approvedOn: string
}

export interface MonthlyApprovalChange {
  vehicleNo: string
  approved: boolean
}

export interface MonthlyApprovalRequest {
  approvals: MonthlyApprovalChange[]
}

export type ApprovedMonthlySummary = Pick<
  MonthlySummary,
  'vehicleNo' | 'approvedKmRun' | 'summaryYear' | 'summaryMonth' | 'yearMon'
> & {
  approvedBy: string
  approvedOn: string
}

export interface RemoveAllSummariesResult {
  removedCount: number
}
