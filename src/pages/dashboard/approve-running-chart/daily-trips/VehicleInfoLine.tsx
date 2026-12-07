import type { VehicleInfo } from '../../../../types/dailyTrip'
import { formatIsoDate } from '../../../../utils/date'

export interface VehicleInfoLineProps {
  info: VehicleInfo
}

export default function VehicleInfoLine({ info }: VehicleInfoLineProps) {
  const items = [
    { label: 'Cost Centre', value: info.costCentreName ?? info.costCentre },
    { label: 'Category', value: info.category ?? '—' },
    ...(info.owner ? [{ label: 'Owner', value: info.owner }] : []),
    { label: 'Date of Allocation', value: formatIsoDate(info.allocationDate) },
  ]

  return (
    <dl className="flex flex-col gap-1 font-inter text-[11px] leading-normal font-normal text-body-text sm:flex-row sm:flex-wrap sm:justify-center sm:gap-x-20">
      {items.map((item) => (
        <div key={item.label} className="flex min-w-0 gap-1 sm:whitespace-nowrap">
          <dt>{item.label}:</dt>
          <dd className="min-w-0 break-words">{item.value}</dd>
        </div>
      ))}
    </dl>
  )
}
