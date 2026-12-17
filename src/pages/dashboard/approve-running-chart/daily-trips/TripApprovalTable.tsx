import DataTable, { type DataTableColumn } from '../../../../components/ui/DataTable'
import PlusSquareIcon from '../../../../components/ui/icons/PlusSquareIcon'
import Select, { type SelectOption } from '../../../../components/ui/Select'
import ToggleSwitch from '../../../../components/ui/ToggleSwitch'
import Tooltip from '../../../../components/ui/Tooltip'
import { TRIP_APPROVAL_CONFIG } from '../../../../config/tripApprovalConfig'
import type { Trip, TripPurpose } from '../../../../types/dailyTrip'
import { formatKm } from '../../../../utils/date'
import type { TripDrafts } from './tripApproval'

export interface TripApprovalTableProps {
  trips: readonly Trip[]
  drafts: TripDrafts
  purposes: readonly TripPurpose[]
  canEdit: boolean
  remarkMissing: readonly number[]
  purposeMissing: readonly number[]
  onToggle: (tripId: number, approved: boolean) => void
  onToggleAll: (approved: boolean) => void
  onPurposeChange: (tripId: number, purposeId: string | null) => void
  onPurposeChangeAll: (purposeId: string | null) => void
  onOpenRemark: (tripId: number) => void
}

const monoCell = 'font-mono text-xs leading-4 font-bold whitespace-nowrap'
const locationCell = 'min-w-48 font-mono text-xs leading-4 font-bold'

export default function TripApprovalTable({
  trips,
  drafts,
  purposes,
  canEdit,
  remarkMissing,
  purposeMissing,
  onToggle,
  onToggleAll,
  onPurposeChange,
  onPurposeChangeAll,
  onOpenRemark,
}: TripApprovalTableProps) {
  const approvedCount = trips.filter((trip) => drafts[trip.tripId].approved).length
  const allApproved = approvedCount === trips.length
  const mixed = approvedCount > 0 && !allApproved

  const purposeOptions: SelectOption[] = [...purposes]
    .sort((a, b) => a.order - b.order)
    .map((purpose) => ({ value: purpose.id, label: purpose.label }))
  const firstPurpose = drafts[trips[0].tripId].purposeId
  const sharedPurpose = trips.every((trip) => drafts[trip.tripId].purposeId === firstPurpose) ? (firstPurpose ?? '') : ''

  const purposeColumn: DataTableColumn<Trip> = {
    key: 'purpose',
    header: (
      <span className="inline-flex items-center gap-1.5 whitespace-nowrap">
        <span>Purpose</span>
        <Select
          size="sm"
          aria-label="Set purpose for all trips"
          value={sharedPurpose}
          onChange={(value) => onPurposeChangeAll(value || null)}
          options={purposeOptions}
          placeholder="Set for all"
          disabled={!canEdit}
          clearable
          clearLabel="Clear purpose for all trips"
          className="w-28 normal-case"
        />
      </span>
    ),
    cell: (trip) => (
      <Select
        size="sm"
        aria-label={`Purpose of trip starting at ${trip.startTime}`}
        value={drafts[trip.tripId].purposeId ?? ''}
        onChange={(value) => onPurposeChange(trip.tripId, value || null)}
        options={purposeOptions}
        placeholder="Select purpose"
        disabled={!canEdit}
        clearable
        clearLabel={`Clear purpose of trip starting ${trip.startTime}`}
        invalid={purposeMissing.includes(trip.tripId)}
        className="w-full"
      />
    ),
    className: 'w-px',
  }

  const remarkColumn: DataTableColumn<Trip> = {
    key: 'remark',
    header: <span className="sr-only">Remark</span>,
    align: 'center',
    cell: (trip) => {
      const remark = drafts[trip.tripId].remark
      const missing = remarkMissing.includes(trip.tripId)
      const label = `${remark ? 'View or edit' : 'Add'} remark for trip starting ${trip.startTime}${missing ? ' (remark required)' : ''}`
      return (
        <button
          type="button"
          aria-label={label}
          title={remark ?? 'Add remark'}
          disabled={!canEdit && !remark}
          onClick={() => onOpenRemark(trip.tripId)}
          className={[
            'relative inline-flex size-8 cursor-pointer items-center justify-center rounded-md border-0 bg-transparent text-success hover:bg-success-soft',
            'focus-visible:outline-2 focus-visible:outline-accent disabled:cursor-not-allowed disabled:opacity-40',
            missing ? 'ring-2 ring-danger-text' : '',
          ].join(' ')}
        >
          <PlusSquareIcon className="size-6" />
          {remark && <span aria-hidden="true" className="absolute top-0.5 right-0.5 size-2 rounded-full bg-navy" />}
        </button>
      )
    },
  }

  const columns: DataTableColumn<Trip>[] = [
    {
      key: 'approved',
      header: (
        <span className="inline-flex items-center gap-1.5 whitespace-nowrap">
          <Tooltip content="Approve all trips">
            <input
              type="checkbox"
              aria-label="Approve all trips"
              checked={allApproved}
              ref={(element) => {
                if (element) element.indeterminate = mixed
              }}
              onChange={(event) => onToggleAll(event.target.checked)}
              disabled={!canEdit}
              className="m-0 block size-5 shrink-0 cursor-pointer accent-navy disabled:cursor-not-allowed"
            />
          </Tooltip>
          <span>Approve</span>
        </span>
      ),
      className: 'w-16',
      cell: (trip) => (
        <ToggleSwitch
          checked={drafts[trip.tripId].approved}
          onChange={(approved) => onToggle(trip.tripId, approved)}
          disabled={!canEdit}
          aria-label={`Approve trip starting ${trip.startTime}`}
        />
      ),
    },
    ...(TRIP_APPROVAL_CONFIG.showPurposeColumn ? [purposeColumn] : []),
    {
      key: 'startTime',
      header: 'Start Time',
      cell: (trip) => (
        <div className="flex flex-col items-start gap-1">
          <span className={monoCell}>{trip.startTime}</span>
          {trip.outOfHours && (
            <span className="rounded bg-warning-soft px-1.5 py-0.5 font-inter text-[11px] font-bold whitespace-nowrap text-warning-text ring-1 ring-warning-border ring-inset">
              Out of hours
            </span>
          )}
        </div>
      ),
    },
    { key: 'startLocation', header: 'Start Location', className: locationCell, cell: (trip) => trip.startLocation },
    { key: 'endTime', header: 'Reach Time', className: monoCell, cell: (trip) => trip.endTime },
    { key: 'endLocation', header: 'Reach Location', className: locationCell, cell: (trip) => trip.endLocation },
    {
      key: 'mileage',
      header: 'Run (km)',
      align: 'center',
      className: monoCell,
      cell: (trip) => formatKm(trip.mileageKm),
    },
    {
      key: 'drivingDuration',
      header: 'Driving Duration',
      align: 'center',
      headerClassName: 'w-28',
      className: monoCell,
      cell: (trip) => trip.drivingDuration,
    },
    ...(TRIP_APPROVAL_CONFIG.showRemarkButton ? [remarkColumn] : []),
  ]

  return (
    <DataTable
      columns={columns}
      rows={trips}
      getRowKey={(trip) => trip.tripId}
      caption="Trips for the day"
      tableClassName="min-w-[980px]"
    />
  )
}
