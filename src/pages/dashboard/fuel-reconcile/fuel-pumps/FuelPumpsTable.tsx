import { useId } from 'react'
import Button from '../../../../components/ui/Button'
import DataTable, { type DataTableColumn } from '../../../../components/ui/DataTable'
import { infoSourceLabel } from '../../../../config/fuelPumpConfig'
import type { FuelPump } from '../../../../types/fuelPump'
import { formatGrouped, formatIsoDate } from '../../../../utils/date'
import FuelPumpDetails from './FuelPumpDetails'

export interface FuelPumpsTableProps {
  pumps: readonly FuelPump[]
  expandedKeys: ReadonlySet<number>
  onToggleExpanded: (recId: number) => void
  onPrint: (pump: FuelPump) => void
}

const monoCell = 'font-mono whitespace-nowrap'

export default function FuelPumpsTable({ pumps, expandedKeys, onToggleExpanded, onPrint }: FuelPumpsTableProps) {
  const baseId = useId()
  const detailsId = (pump: FuelPump) => `${baseId}-${pump.recId}`
  const rowLabel = (pump: FuelPump) => `${pump.vehicleNo} on ${formatIsoDate(pump.pumpedOn)}`

  const columns: DataTableColumn<FuelPump>[] = [
    { key: 'vehicleNo', header: 'Vehicle No', align: 'center', className: 'whitespace-nowrap', cell: (pump) => pump.vehicleNo },
    {
      key: 'pumpedLiters',
      header: 'Liters Pumped',
      align: 'center',
      className: monoCell,
      cell: (pump) => formatGrouped(pump.pumpedLiters),
    },
    {
      key: 'pumpedValue',
      header: 'Value (Rs)',
      align: 'center',
      className: monoCell,
      cell: (pump) => formatGrouped(pump.pumpedValue),
    },
    {
      key: 'pumpedOn',
      header: 'Pumped On',
      align: 'center',
      className: 'whitespace-nowrap font-medium',
      cell: (pump) => formatIsoDate(pump.pumpedOn),
    },
    {
      key: 'infoSource',
      header: 'Info Source',
      align: 'center',
      className: `${monoCell} font-normal text-body-text`,
      cell: (pump) => infoSourceLabel(pump.infoSource),
    },
    {
      key: 'details',
      header: <span className="sr-only">Details</span>,
      align: 'center',
      cell: (pump) => {
        const expanded = expandedKeys.has(pump.recId)
        return (
          <Button
            variant="success-outline"
            size="tag"
            aria-expanded={expanded}
            aria-controls={expanded ? detailsId(pump) : undefined}
            aria-label={`${expanded ? 'View less' : 'View more'} for ${rowLabel(pump)}`}
            onClick={() => onToggleExpanded(pump.recId)}
            className="w-[72px]"
          >
            {expanded ? 'View Less' : 'View More'}
          </Button>
        )
      },
    },
    {
      key: 'print',
      header: 'Print Slip',
      align: 'center',
      cell: (pump) => (
        <Button variant="success" size="tag" aria-label={`Print slip for ${rowLabel(pump)}`} onClick={() => onPrint(pump)} className="px-2.5">
          Print
        </Button>
      ),
    },
  ]

  return (
    <DataTable
      columns={columns}
      rows={pumps}
      getRowKey={(pump) => pump.recId}
      caption="Fuel pump records"
      tableClassName="min-w-[720px]"
      headerCase="upper"
      expandedRowKeys={expandedKeys}
      scrollHint
      renderExpanded={(pump) => <FuelPumpDetails id={detailsId(pump)} pump={pump} />}
    />
  )
}
