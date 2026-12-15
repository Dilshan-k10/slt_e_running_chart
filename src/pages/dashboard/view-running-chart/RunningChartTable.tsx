import DataTable, { type DataTableColumn } from '../../../components/ui/DataTable'
import type { RunningChartRecord } from '../../../types/runningChart'
import { formatDmyDate, formatKm } from '../../../utils/date'

export interface RunningChartTableProps {
  records: readonly RunningChartRecord[]
}

const dash = (value: string | null) => value || '—'

const nowrapCell = 'whitespace-nowrap'
const location = (value: string | null) => <span className="mx-auto block w-full max-w-[170px] text-left">{dash(value)}</span>

const columns: DataTableColumn<RunningChartRecord>[] = [
  { key: 'eventDate', header: 'Date', align: 'center', className: nowrapCell, cell: (record) => formatDmyDate(record.eventDate) },
  { key: 'purpose', header: 'Purpose', align: 'center', cell: (record) => dash(record.purpose) },
  { key: 'startTime', header: 'Start Time', align: 'center', className: nowrapCell, cell: (record) => dash(record.startTime) },
  { key: 'endTime', header: 'End Time', align: 'center', className: nowrapCell, cell: (record) => dash(record.endTime) },
  { key: 'startLocation', header: 'Start Location', align: 'center', cell: (record) => location(record.startLocation) },
  { key: 'endLocation', header: 'End Location', align: 'center', cell: (record) => location(record.endLocation) },
  { key: 'mileageKm', header: '(Km) Run', align: 'center', className: nowrapCell, cell: (record) => formatKm(record.mileageKm) },
  { key: 'approvedBy', header: 'Aprvd.By', align: 'center', className: nowrapCell, cell: (record) => dash(record.approvedBy) },
  { key: 'driverName', header: 'Driver Name', align: 'center', cell: (record) => dash(record.driverName) },
]

const recordKey = (record: RunningChartRecord) => `${record.vehicleNo}|${record.eventDate}|${record.orderNo}`

export default function RunningChartTable({ records }: RunningChartTableProps) {
  return (
    <DataTable
      columns={columns}
      rows={records}
      getRowKey={recordKey}
      caption="Running chart records"
      tableClassName="max-lg:min-w-[960px]"
      headerCase="normal"
      scrollHint
    />
  )
}
