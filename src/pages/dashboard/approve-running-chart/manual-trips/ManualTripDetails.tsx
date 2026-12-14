import DetailsList from '../../../../components/ui/DetailsList'
import type { ManualTrip } from '../../../../types/manualTrip'
import { APPROVAL_STATUS_LABELS } from '../../../../utils/approvalStatus'
import { formatKm, formatSlashDate } from '../../../../utils/date'
import { entryTypeLabel } from './manualTripLabels'

export interface ManualTripDetailsProps {
  id: string
  trip: ManualTrip
}

export default function ManualTripDetails({ id, trip }: ManualTripDetailsProps) {
  const left = [
    { label: 'Vehicle No', value: trip.vehicleNo },
    { label: 'Event Date', value: formatSlashDate(trip.eventDate) },
    { label: 'Total Run (Km)', value: formatKm(trip.mileageKm) },
    { label: 'Start Location', value: trip.startLocation ?? '' },
    { label: 'Trip Info', hint: '(Separated by comma)', value: trip.tripInfo ?? '' },
    { label: 'Purpose', value: trip.purpose ?? '' },
    { label: 'Driver SVC no', hint: '(Not required for Hired vehicles)', value: trip.driverServiceNo ?? '' },
  ]
  const right = [
    { label: 'Driver Name', value: trip.driverName ?? '' },
    { label: 'Remarks', value: trip.remarks ?? '' },
    { label: 'Approval Status', value: APPROVAL_STATUS_LABELS[trip.approvalStatus] },
    { label: 'Approved By', value: trip.approvedBy ?? '' },
    { label: 'Approved On', value: trip.approvedOn ? formatSlashDate(trip.approvedOn) : '' },
    { label: 'Entry Type', value: entryTypeLabel(trip) },
  ]

  return (
    <div id={id} className="grid min-w-0 grid-cols-1 items-start gap-[19px] [&_dd]:wrap-anywhere [&_dt]:shrink @4xl:grid-cols-2 @5xl:pr-[97px] @5xl:pl-[105px]">
      <DetailsList items={left} />
      <DetailsList items={right} />
    </div>
  )
}
