import { Link } from 'react-router'
import { buttonClasses } from '../../../../components/ui/buttonStyles'
import DataTable, { type DataTableColumn } from '../../../../components/ui/DataTable'
import StatusBadge from '../../../../components/ui/StatusBadge'
import { tripInfoPath } from '../../../../constants/routes'
import type { DailyTripSummary } from '../../../../types/dailyTrip'
import { formatKm, weekdayOf } from '../../../../utils/date'

export interface DailyTripsTableProps {
  days: readonly DailyTripSummary[]
}

const monoCell = 'font-mono text-xs leading-4 font-bold whitespace-nowrap'

const columns: DataTableColumn<DailyTripSummary>[] = [
  {
    key: 'eventDate',
    header: 'Event Date',
    headerClassName: 'w-[19.3%] pl-11',
    className: 'pl-[27px] whitespace-nowrap',
    cell: (day) => `${day.eventDate} | ${weekdayOf(day.eventDate)}`,
  },
  {
    key: 'drivingDuration',
    header: 'Driving Duration',
    align: 'center',
    headerClassName: 'w-[18.7%] whitespace-nowrap',
    className: monoCell,
    cell: (day) => day.drivingDuration,
  },
  {
    key: 'mileage',
    header: 'Run (km)',
    align: 'center',
    headerClassName: 'w-[22%]',
    className: monoCell,
    cell: (day) => formatKm(day.mileageKm),
  },
  {
    key: 'status',
    header: 'Approval Status',
    align: 'center',
    headerClassName: 'w-[17.6%] whitespace-nowrap',
    cell: (day) => <StatusBadge status={day.approvalStatus} />,
  },
  {
    key: 'info',
    header: 'Trip Info',
    align: 'center',
    headerClassName: 'w-[22.4%] whitespace-nowrap sm:pl-[86px]',
    className: 'sm:pl-[86px]',
    cell: (day) => (
      <Link
        to={tripInfoPath(day.vehicleNo, day.eventDate)}
        aria-label={`Trip information for ${day.eventDate}`}
        className={buttonClasses({ variant: 'success', size: 'xs' })}
      >
        Info
      </Link>
    ),
  },
]

export default function DailyTripsTable({ days }: DailyTripsTableProps) {
  return (
    <DataTable
      columns={columns}
      rows={days}
      getRowKey={(day) => day.eventDate}
      caption="Daily trips"
      tableClassName="min-w-[720px] table-fixed"
    />
  )
}
