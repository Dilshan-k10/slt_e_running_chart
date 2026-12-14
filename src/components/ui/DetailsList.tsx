import type { ReactNode } from 'react'

export interface DetailsListItem {
  label: string
  value: ReactNode
  hint?: string
}

export interface DetailsListProps {
  items: readonly DetailsListItem[]
  className?: string
}

export default function DetailsList({ items, className = '' }: DetailsListProps) {
  return (
    <dl className={`m-0 flex flex-col gap-y-5 rounded-card bg-table-head px-5 py-4 font-inter text-[13px] leading-4 ${className}`}>
      {items.map((item) => (
        <div key={item.label} className="flex items-start justify-between gap-6">
          <dt className="flex shrink-0 flex-col text-body-text">
            <span>{item.label}:</span>
            {item.hint && <span className="text-[11px] leading-3">{item.hint}</span>}
          </dt>
          <dd className="m-0 max-w-[60%] text-right font-semibold break-words text-heading">{item.value}</dd>
        </div>
      ))}
    </dl>
  )
}
