import Alert from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import DataTable, { type DataTableColumn } from '../../../../components/ui/DataTable'
import Dialog from '../../../../components/ui/Dialog'
import EmptyState from '../../../../components/ui/EmptyState'
import { useAsyncData } from '../../../../hooks/useAsyncData'
import { getLastApprovedMonths } from '../../../../services/monthlyTripService'
import type { LastApprovedMonth } from '../../../../types/monthlyTrip'
import { formatSlashDate } from '../../../../utils/date'

export interface LastApprovedMonthsDialogProps {
  open: boolean
  onClose: () => void
}

const columns: DataTableColumn<LastApprovedMonth>[] = [
  { key: 'vehicleNo', header: 'Vehicle No', className: 'whitespace-nowrap', cell: (row) => row.vehicleNo },
  { key: 'vehicleType', header: 'Vehicle Type', cell: (row) => row.vehicleType ?? '—' },
  { key: 'yearMon', header: 'Year - Month', className: 'whitespace-nowrap', cell: (row) => row.yearMon },
  { key: 'approvedBy', header: 'Approved By', cell: (row) => row.approvedBy },
  { key: 'approvedOn', header: 'Approved On', className: 'whitespace-nowrap', cell: (row) => formatSlashDate(row.approvedOn) },
]

export default function LastApprovedMonthsDialog({ open, onClose }: LastApprovedMonthsDialogProps) {
  const lastApproved = useAsyncData(open ? getLastApprovedMonths : null)

  const renderContent = () => {
    if (lastApproved.isLoading) return <EmptyState variant="loading" message="Loading last approved months…" />
    if (lastApproved.error) {
      return (
        <Alert tone="error">
          <div className="flex flex-wrap items-center justify-between gap-3">
            <span>Could not load the last approved months: {lastApproved.error.message}</span>
            <Button variant="secondary" size="sm" onClick={lastApproved.reload}>
              Try again
            </Button>
          </div>
        </Alert>
      )
    }
    if (!lastApproved.data) return null
    if (lastApproved.data.length === 0) return <EmptyState message="No approved summary months yet." />
    return (
      <DataTable
        columns={columns}
        rows={lastApproved.data}
        getRowKey={(row) => row.vehicleNo}
        caption="Last approved summary months"
        tableClassName="min-w-[480px]"
      />
    )
  }

  return (
    <Dialog open={open} onClose={onClose} title="Last Approved Summary Months">
      {renderContent()}
    </Dialog>
  )
}
