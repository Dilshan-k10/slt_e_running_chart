import type { Key, ReactNode } from 'react'

export interface DataTableColumn<T> {
  key: string
  header: ReactNode
  cell: (row: T, index: number) => ReactNode
  align?: 'left' | 'center' | 'right'
  className?: string
  headerClassName?: string
}

export interface DataTableProps<T> {
  columns: readonly DataTableColumn<T>[]
  rows: readonly T[]
  getRowKey: (row: T) => Key
  caption?: string
  tableClassName?: string
}

const alignClasses = { left: 'text-left', center: 'text-center', right: 'text-right' }

export default function DataTable<T>({ columns, rows, getRowKey, caption, tableClassName = '' }: DataTableProps<T>) {
  return (
    <div className="w-full overflow-x-auto border border-table-head">
      <table className={`w-full border-collapse ${tableClassName}`}>
        {caption && <caption className="sr-only">{caption}</caption>}
        <thead>
          <tr className="border border-table-border bg-table-head">
            {columns.map((column) => (
              <th
                key={column.key}
                scope="col"
                className={`h-[44.5px] px-4 py-3.5 align-middle font-jakarta text-[11px] leading-4 font-bold text-heading uppercase ${alignClasses[column.align ?? 'left']} ${column.headerClassName ?? ''}`}
              >
                {column.header}
              </th>
            ))}
          </tr>
        </thead>
        <tbody className="bg-card">
          {rows.map((row, index) => (
            <tr key={getRowKey(row)}>
              {columns.map((column) => (
                <td
                  key={column.key}
                  className={`h-[58px] px-4 py-2 align-middle font-jakarta text-xs leading-4 font-semibold text-heading ${alignClasses[column.align ?? 'left']} ${column.className ?? ''}`}
                >
                  {column.cell(row, index)}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
