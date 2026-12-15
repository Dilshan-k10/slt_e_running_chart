import Button from '../../../../components/ui/Button'
import DataTable, { type DataTableColumn } from '../../../../components/ui/DataTable'
import { canRemoveSummaryAt } from '../../../../config/monthlySummaryRemovalConfig'
import type { ApprovedMonthlySummary } from '../../../../types/monthlyTrip'
import { formatKm, formatSlashDate, padMonth } from '../../../../utils/date'

export interface ApprovedSummariesTableProps {
  summaries: readonly ApprovedMonthlySummary[]
  canRemove: boolean
  onRemove: (summary: ApprovedMonthlySummary) => void
}

const nowrap = 'whitespace-nowrap'

const DATA_COLUMNS: DataTableColumn<ApprovedMonthlySummary>[] = [
  { key: 'vehicleNo', header: 'Vehicle No', align: 'center', className: nowrap, cell: (row) => row.vehicleNo },
  { key: 'approvedKm', header: 'Approved Km', align: 'center', className: nowrap, cell: (row) => formatKm(row.approvedKmRun) },
  { key: 'summaryYear', header: 'Summary Year', align: 'center', className: nowrap, cell: (row) => row.summaryYear },
  { key: 'summaryMonth', header: 'Summary Month', align: 'center', className: nowrap, cell: (row) => padMonth(row.summaryMonth) },
  { key: 'approvedBy', header: 'Approved By', align: 'center', className: nowrap, cell: (row) => row.approvedBy },
  { key: 'approvedOn', header: 'Approved On', align: 'center', className: nowrap, cell: (row) => formatSlashDate(row.approvedOn) },
  { key: 'yearMon', header: 'Year-Month', align: 'center', className: nowrap, cell: (row) => row.yearMon },
]

export default function ApprovedSummariesTable({ summaries, canRemove, onRemove }: ApprovedSummariesTableProps) {
  const removeColumn: DataTableColumn<ApprovedMonthlySummary> = {
    key: 'remove',
    header: <span className="sr-only">Remove</span>,
    align: 'center',
    cell: (row, index) => {
      const blocked = !canRemoveSummaryAt(index)
      return (
        <span title={blocked ? 'Remove the later months first' : undefined} className="inline-flex">
          <Button
            variant="danger-outline"
            size="tag"
            disabled={blocked}
            aria-label={`Remove monthly summary ${row.yearMon} for ${row.vehicleNo}`}
            onClick={() => onRemove(row)}
            className="w-[72px]"
          >
            Remove
          </Button>
        </span>
      )
    },
  }

  return (
    <DataTable
      columns={canRemove ? [removeColumn, ...DATA_COLUMNS] : DATA_COLUMNS}
      rows={summaries}
      getRowKey={(row) => row.yearMon}
      caption="Approved monthly summaries"
      headerCase="normal"
      scrollHint
      tableClassName="min-w-[760px]"
    />
  )
}
