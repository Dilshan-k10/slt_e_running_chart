import { useId } from 'react'
import Button from '../../../../components/ui/Button'
import DataTable, { type DataTableColumn } from '../../../../components/ui/DataTable'
import IconButton from '../../../../components/ui/IconButton'
import TrashIcon from '../../../../components/ui/icons/TrashIcon'
import { canDeleteManualTrip } from '../../../../config/manualTripConfig'
import type { ManualTrip } from '../../../../types/manualTrip'
import { formatKm, formatSlashDate } from '../../../../utils/date'
import ManualTripDetails from './ManualTripDetails'
import { entryTypeLabel, manualTripKey } from './manualTripLabels'

export interface ManualTripsTableProps {
  trips: readonly ManualTrip[]
  expandedKeys: ReadonlySet<string>
  onToggleExpanded: (key: string) => void
  canDelete: boolean
  onDelete: (trip: ManualTrip) => void
}

const monoCell = 'font-mono whitespace-nowrap'

export default function ManualTripsTable({ trips, expandedKeys, onToggleExpanded, canDelete, onDelete }: ManualTripsTableProps) {
  const baseId = useId()
  const detailsId = (trip: ManualTrip) => `${baseId}-${manualTripKey(trip).replace(/[^\w-]/g, '_')}`

  const columns: DataTableColumn<ManualTrip>[] = [
    {
      key: 'details',
      header: <span className="sr-only">Details</span>,
      align: 'center',
      cell: (trip) => {
        const expanded = expandedKeys.has(manualTripKey(trip))
        return (
          <Button
            variant="success-outline"
            size="tag"
            aria-expanded={expanded}
            aria-controls={expanded ? detailsId(trip) : undefined}
            aria-label={`${expanded ? 'View less' : 'View more'} for ${trip.vehicleNo} on ${formatSlashDate(trip.eventDate)}`}
            onClick={() => onToggleExpanded(manualTripKey(trip))}
            className="w-[72px]"
          >
            {expanded ? 'View Less' : 'View More'}
          </Button>
        )
      },
    },
    { key: 'vehicleNo', header: 'Vehicle No', align: 'center', className: 'whitespace-nowrap', cell: (trip) => trip.vehicleNo },
    { key: 'eventDate', header: 'Event Date', align: 'center', className: monoCell, cell: (trip) => formatSlashDate(trip.eventDate) },
    { key: 'mileage', header: 'Run (Km)', align: 'center', className: monoCell, cell: (trip) => formatKm(trip.mileageKm) },
    { key: 'entryType', header: 'Entry Type', align: 'center', className: monoCell, cell: entryTypeLabel },
  ]

  if (canDelete) {
    columns.push({
      key: 'delete',
      header: <span className="sr-only">Delete</span>,
      align: 'center',
      headerClassName: 'w-px px-2',
      className: 'w-px px-2',
      cell: (trip) => {
        const blocked = !canDeleteManualTrip(trip)
        return (
          <span title={blocked ? "Approved trips can't be deleted" : undefined} className="inline-flex">
            <IconButton
              label={`Delete manual trip for ${trip.vehicleNo} on ${formatSlashDate(trip.eventDate)}`}
              icon={<TrashIcon className="size-6" />}
              aria-disabled={blocked || undefined}
              onClick={() => {
                if (!blocked) onDelete(trip)
              }}
              className="text-danger-text"
            />
          </span>
        )
      },
    })
  }

  return (
    <DataTable
      columns={columns}
      rows={trips}
      getRowKey={manualTripKey}
      caption="Manual trips"
      tableClassName="min-w-[560px]"
      headerCase="upper"
      expandedRowKeys={expandedKeys}
      scrollHint
      renderExpanded={(trip) => <ManualTripDetails id={detailsId(trip)} trip={trip} />}
    />
  )
}
