import DataTable, { type DataTableColumn } from '../../../../components/ui/DataTable'
import type { NotApprovedVehicle } from '../../../../types/monthlySummaryReport'
import { NOT_APPROVED_COLUMNS } from './notApprovedColumns'

export interface NotApprovedVehiclesTableProps {
  rows: readonly NotApprovedVehicle[]
}

const TABLE_COLUMNS: DataTableColumn<NotApprovedVehicle>[] = NOT_APPROVED_COLUMNS.map((column) => ({
  key: column.key,
  header: column.header,
  align: 'center',
  className: 'whitespace-nowrap',
  cell: (row) => {
    const value = column.value(row)
    return value === null || value === '' ? '—' : value
  },
}))

export default function NotApprovedVehiclesTable({ rows }: NotApprovedVehiclesTableProps) {
  return (
    <DataTable
      columns={TABLE_COLUMNS}
      rows={rows}
      getRowKey={(row) => row.vehicleNo}
      caption="Vehicles with monthly summaries not approved"
      headerCase="normal"
      scrollHint
      tableClassName="min-w-[880px]"
    />
  )
}
