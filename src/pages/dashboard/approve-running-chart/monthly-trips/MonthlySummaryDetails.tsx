import DetailsList from '../../../../components/ui/DetailsList'
import type { MonthlySummary } from '../../../../types/monthlyTrip'
import { formatAmount, formatKm, formatSlashDate, padMonth } from '../../../../utils/date'
import { alreadyDoneLabel, remarksOf, statusLabel } from './monthlySummaryLabels'

export interface MonthlySummaryDetailsProps {
  id: string
  summary: MonthlySummary
}

export default function MonthlySummaryDetails({ id, summary }: MonthlySummaryDetailsProps) {
  const left = [
    { label: 'Vehicle No', value: summary.vehicleNo },
    { label: 'Vehicle Type', value: summary.vehicleType ?? '—' },
    { label: 'Approved Run (Km)', value: formatKm(summary.approvedKmRun) },
    { label: 'Actual Run (Km)', value: formatKm(summary.actualKmRun) },
    { label: 'Not Approved Run (Km)', value: formatKm(summary.notApprovedKmRun) },
    { label: 'Total Fuel Pumps', value: formatAmount(summary.totalFuelPumps) },
    { label: 'Tank Balance BOM', value: formatAmount(summary.tankBalanceBom) },
    { label: 'Total Fuel Consumed', value: formatAmount(summary.totalFuelConsumed) },
    { label: 'Tank Balance EOM', value: formatAmount(summary.tankBalanceEom) },
  ]
  const right = [
    { label: 'KMPL', value: formatAmount(summary.kmpl) },
    { label: 'Remarks', value: remarksOf(summary) || '—' },
    { label: 'Approved By', value: summary.approvedBy ?? '—' },
    { label: 'Approved On', value: formatSlashDate(summary.approvedOn) },
    { label: 'Summary Year', value: summary.summaryYear },
    { label: 'Summary Month', value: padMonth(summary.summaryMonth) },
    { label: 'Already Done', value: alreadyDoneLabel(summary) || '—' },
    { label: 'Status', value: statusLabel(summary) },
    { label: 'Year - Month', value: summary.yearMon },
  ]

  return (
    <div
      id={id}
      className="grid grid-cols-1 gap-[19px] @4xl:grid-cols-2 @5xl:pr-[97px] @5xl:pl-[105px]"
    >
      <DetailsList items={left} />
      <DetailsList items={right} />
    </div>
  )
}
