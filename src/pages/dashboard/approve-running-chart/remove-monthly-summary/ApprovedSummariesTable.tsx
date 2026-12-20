import Button from '../../../../components/ui/Button'
import DataTable, { type DataTableColumn } from '../../../../components/ui/DataTable'
import Tooltip from '../../../../components/ui/Tooltip'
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
      const button = (
        <Button
          variant="danger-outline"
          size="tag"
          disabled={blocked}
          aria-label={`Remove monthly summary ${row.yearMon} for ${row.vehicleNo}`}
          onClick={() => onRemove(row)}
          className={`w-[72px] ${blocked ? 'pointer-events-none' : ''}`}
        >
          Remove
        </Button>
      )
      return blocked ? <Tooltip content="Remove the later months first">{button}</Tooltip> : button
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
