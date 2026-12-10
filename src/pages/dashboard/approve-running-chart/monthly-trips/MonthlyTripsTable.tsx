import { useId } from 'react'
import Button from '../../../../components/ui/Button'
import DataTable, { type DataTableColumn } from '../../../../components/ui/DataTable'
import ToggleSwitch from '../../../../components/ui/ToggleSwitch'
import type { MonthlySummary } from '../../../../types/monthlyTrip'
import { formatAmount, formatKm, formatSlashDate } from '../../../../utils/date'
import MonthlySummaryDetails from './MonthlySummaryDetails'
import { alreadyDoneLabel, remarksOf, statusLabel } from './monthlySummaryLabels'

export interface MonthlyTripsTableProps {
  summaries: readonly MonthlySummary[]
  isApproved: (summary: MonthlySummary) => boolean
  onApprovedChange: (vehicleNo: string, approved: boolean) => void
  canApprove: boolean
  expandedVehicles: ReadonlySet<string>
  onToggleExpanded: (vehicleNo: string) => void
}

const numberCell = 'whitespace-nowrap'

export default function MonthlyTripsTable({
  summaries,
  isApproved,
  onApprovedChange,
  canApprove,
  expandedVehicles,
  onToggleExpanded,
}: MonthlyTripsTableProps) {
  const baseId = useId()
  const idFor = (summary: MonthlySummary, part: string) => `${baseId}-${summary.vehicleNo.replace(/[^\w-]/g, '_')}-${part}`

  const columns: DataTableColumn<MonthlySummary>[] = [
    {
      key: 'approved',
      header: 'Approved',
      headerClassName: 'pl-2',
      className: 'pl-3 pr-2',
      cell: (summary) => {
        const blocked = !summary.approvable
        return (
          <span title={blocked ? (summary.blockReason ?? undefined) : undefined} className="inline-flex">
            <ToggleSwitch
              checked={!blocked && isApproved(summary)}
              onChange={(approved) => onApprovedChange(summary.vehicleNo, approved)}
              disabled={!canApprove || blocked}
              aria-label={`Approve ${summary.vehicleNo}`}
              aria-describedby={blocked ? idFor(summary, 'remarks') : undefined}
            />
          </span>
        )
      },
    },
    {
      key: 'details',
      header: <span className="sr-only">Details</span>,
      className: 'px-2',
      cell: (summary) => {
        const expanded = expandedVehicles.has(summary.vehicleNo)
        return (
          <Button
            variant="success-outline"
            size="tag"
            aria-expanded={expanded}
            aria-controls={expanded ? idFor(summary, 'details') : undefined}
            aria-label={`${expanded ? 'View less' : 'View more'} for ${summary.vehicleNo}`}
            onClick={() => onToggleExpanded(summary.vehicleNo)}
            className="w-[72px]"
          >
            {expanded ? 'View Less' : 'View More'}
          </Button>
        )
      },
    },
    {
      key: 'actualKmRun',
      header: 'Actual Run (Km)',
      align: 'center',
      className: numberCell,
      cell: (summary) => formatKm(summary.actualKmRun),
    },
    {
      key: 'vehicleNo',
      header: 'Vehicle No',
      align: 'center',
      className: numberCell,
      cell: (summary) => summary.vehicleNo,
    },
    {
      key: 'vehicleType',
      header: 'Vehicle Type',
      align: 'center',
      cell: (summary) => summary.vehicleType ?? '—',
    },
    {
      key: 'approvedKmRun',
      header: 'Approved Run (Km)',
      align: 'center',
      className: numberCell,
      cell: (summary) => formatKm(summary.approvedKmRun),
    },
    {
      key: 'totalFuelPumps',
      header: 'Total Fuel Pumped',
      align: 'center',
      className: numberCell,
      cell: (summary) => formatAmount(summary.totalFuelPumps),
    },
    {
      key: 'remarks',
      header: 'Remarks',
      align: 'center',
      className: 'min-w-[190px] text-left',
      cell: (summary) => <span id={idFor(summary, 'remarks')}>{remarksOf(summary)}</span>,
    },
    {
      key: 'approvedBy',
      header: 'Approved By',
      align: 'center',
      className: numberCell,
      cell: (summary) => summary.approvedBy ?? '—',
    },
    {
      key: 'approvedOn',
      header: 'Approved On',
      align: 'center',
      className: numberCell,
      cell: (summary) => formatSlashDate(summary.approvedOn),
    },
    {
      key: 'alreadyDone',
      header: 'Already Done',
      align: 'center',
      cell: alreadyDoneLabel,
    },
    {
      key: 'status',
      header: 'Status',
      align: 'center',
      cell: statusLabel,
    },
  ]

  return (
    <DataTable
      columns={columns}
      rows={summaries}
      getRowKey={(summary) => summary.vehicleNo}
      caption="Monthly trip summaries"
      tableClassName="min-w-[1100px]"
      headerCase="normal"
      expandedRowKeys={expandedVehicles}
      renderExpanded={(summary) => <MonthlySummaryDetails id={idFor(summary, 'details')} summary={summary} />}
    />
  )
}
