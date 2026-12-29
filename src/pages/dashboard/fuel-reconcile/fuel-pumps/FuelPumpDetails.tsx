import DetailsList from '../../../../components/ui/DetailsList'
import { fuelTypeLabel, infoSourceLabel } from '../../../../config/fuelPumpConfig'
import type { FuelPump } from '../../../../types/fuelPump'
import { formatGrouped, formatIsoDate } from '../../../../utils/date'

export interface FuelPumpDetailsProps {
  id: string
  pump: FuelPump
}

export default function FuelPumpDetails({ id, pump }: FuelPumpDetailsProps) {
  const left = [
    { label: 'Vehicle No', value: pump.vehicleNo },
    { label: 'Liters Pumped (L)', value: formatGrouped(pump.pumpedLiters) },
    { label: 'Fuel Type', value: fuelTypeLabel(pump.fuelType) },
    { label: 'Info Source', value: infoSourceLabel(pump.infoSource) },
    { label: 'Updated By', value: pump.updatedBy ?? '—' },
  ]
  const right = [
    { label: 'Pumped On', value: formatIsoDate(pump.pumpedOn) },
    { label: 'Pumped Value (Rs)', value: formatGrouped(pump.pumpedValue) },
    { label: 'Fuel Supplier', value: pump.fuelSupplier ?? '—' },
    { label: 'Invoice No', value: pump.invoiceNo ?? '—' },
    { label: 'Updated On', value: formatIsoDate(pump.updatedOn) },
  ]

  return (
    <div
      id={id}
      className="grid grid-cols-1 gap-[19px] @4xl:grid-cols-2 @5xl:pr-[97px] @5xl:pl-[105px]"
    >
      <DetailsList items={left} />
      <DetailsList items={right} />
    </div>
  )
}
