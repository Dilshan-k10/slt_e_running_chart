import type { ReactNode } from 'react'

export interface DetailsListItem {
  label: string
  value: ReactNode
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
          <dt className="shrink-0 text-body-text">{item.label}:</dt>
          <dd className="m-0 max-w-[60%] text-right font-semibold break-words text-heading">{item.value}</dd>
        </div>
      ))}
    </dl>
  )
}
