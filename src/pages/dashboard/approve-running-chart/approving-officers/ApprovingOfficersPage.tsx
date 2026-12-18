import Button from '../../../../components/ui/Button'
import Card from '../../../../components/ui/Card'
import DataTable, { type DataTableColumn } from '../../../../components/ui/DataTable'
import EmptyState from '../../../../components/ui/EmptyState'
import NoteList from '../../../../components/ui/NoteList'
import PageHeader from '../../../../components/ui/PageHeader'
import { useAsyncData } from '../../../../hooks/useAsyncData'
import { getApprovingOfficers } from '../../../../services/approvingOfficerService'
import type { Officer, VehicleApprovingOfficers } from '../../../../types/approvingOfficer'

const NOTES = [
  'Daily approving officer, Monthly approving officer and Executive officer - all three can do any function in the e-running chart.',
  'Executive officer can remove existing daily trips in case that trip details are wrong or need to overwrite with a manual entry.',
  'Executive officer can remove already approved monthly summaries in case such summaries need to be revised or need to start all over due to long gap between lastly approved summary month and current month.',
] as const

const officerLabel = (officer: Officer | null) => (
  <span className={`inline-block min-w-48 ${officer ? 'text-left' : 'text-center text-muted-text'}`}>
    {officer ? `${officer.serviceNo} - ${officer.name}` : 'Not assigned'}
  </span>
)

const nowrap = 'whitespace-nowrap'

const COLUMNS: readonly DataTableColumn<VehicleApprovingOfficers>[] = [
  { key: 'vehicleNo', header: 'Vehicle No', cell: (row) => row.vehicleNo, className: nowrap },
  {
    key: 'dailyOfficer',
    header: 'Daily Approving Officer',
    cell: (row) => officerLabel(row.dailyOfficer),
    className: nowrap,
  },
  {
    key: 'monthlyOfficer',
    header: 'Monthly Approving Officer',
    cell: (row) => officerLabel(row.monthlyOfficer),
    className: nowrap,
  },
  {
    key: 'executiveOfficer',
    header: 'Executive Officer',
    cell: (row) => officerLabel(row.executiveOfficer),
    className: nowrap,
  },
]

export default function ApprovingOfficersPage() {
  const officers = useAsyncData(getApprovingOfficers)

  const renderContent = () => {
    if (officers.isLoading) return <EmptyState variant="loading" message="Loading approving officers…" />
    if (officers.error) {
      return (
        <EmptyState
          variant="error"
          message={officers.error.message}
          action={
            <Button variant="secondary" size="sm" onClick={officers.reload}>
              Try again
            </Button>
          }
        />
      )
    }
    if (!officers.data?.length) return <EmptyState message="No vehicles assigned to you" />
    return (
      <DataTable
        columns={COLUMNS}
        rows={officers.data}
        getRowKey={(row) => row.vehicleNo}
        caption="Approving officers by vehicle"
        headerCase="normal"
        scrollHint
        tableClassName="min-w-[720px]"
      />
    )
  }

  return (
    <div className="flex w-full flex-col gap-2.5">
      <Card>
        <PageHeader title="Approving Officers" />
      </Card>
      <Card padding="table" aria-label="Approving officers" aria-busy={officers.isLoading}>
        {renderContent()}
      </Card>
      <NoteList items={NOTES} className="mt-1.5 sm:mt-3.5" />
    </div>
  )
}
