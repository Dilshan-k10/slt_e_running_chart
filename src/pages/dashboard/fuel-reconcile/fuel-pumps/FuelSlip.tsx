import type { FuelSlipData } from '../../../../utils/fuelSlip/fuelSlipData'

export interface FuelSlipProps {
  data: FuelSlipData
  className?: string
}

const rowClasses = 'grid grid-cols-[minmax(0,150px)_minmax(0,1fr)] items-start gap-x-6'

export default function FuelSlip({ data, className = '' }: FuelSlipProps) {
  return (
    <article
      aria-label={data.title}
      className={`border border-table-border bg-white font-inter text-[13px] leading-5 text-slate-900 ${className}`}
    >
      <h3 className="px-6 pt-4 pb-3 text-center text-lg leading-6 font-bold">{data.title}</h3>
      <dl className="m-0 flex flex-col gap-y-4 px-6 pt-2 pb-5">
        {data.fields.map((field, index) => (
          <div key={field.label} className={rowClasses}>
            <dt className={index === 0 ? 'font-bold' : ''}>{field.label} :</dt>
            <dd className={`m-0 wrap-anywhere ${index === 0 ? 'font-bold' : ''}`}>{field.value}</dd>
          </div>
        ))}
        <div className="grid grid-cols-[minmax(0,150px)_minmax(0,1fr)_auto] items-start gap-x-6 pt-2">
          <dt>{data.updatedBy.label} :</dt>
          <dd className="m-0 wrap-anywhere">{data.updatedBy.value}</dd>
          <span className="whitespace-nowrap">{data.generatedAt}</span>
        </div>
      </dl>
      <p className="m-0 border-t border-table-border px-6 py-3 text-center">{data.footer}</p>
    </article>
  )
}
