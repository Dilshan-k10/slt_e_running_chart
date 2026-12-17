import { Fragment, useEffect, useRef, useState, type Key, type ReactNode } from 'react'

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
  headerCase?: DataTableHeaderCase
  expandedRowKeys?: ReadonlySet<Key>
  renderExpanded?: (row: T) => ReactNode
  scrollHint?: boolean
}

export type DataTableHeaderCase = 'upper' | 'normal'

const alignClasses = { left: 'text-left', center: 'text-center', right: 'text-right' }

const headerCaseClasses: Record<DataTableHeaderCase, string> = {
  upper: 'text-[11px] font-bold uppercase',
  normal: 'text-xs font-semibold',
}

export default function DataTable<T>({
  columns,
  rows,
  getRowKey,
  caption,
  tableClassName = '',
  headerCase = 'upper',
  expandedRowKeys,
  renderExpanded,
  scrollHint = false,
}: DataTableProps<T>) {
  const scrollerRef = useRef<HTMLDivElement>(null)
  const [edges, setEdges] = useState({ start: false, end: false })

  useEffect(() => {
    const scroller = scrollerRef.current
    if (!scrollHint || !scroller) return
    const update = () => {
      const maxScroll = scroller.scrollWidth - scroller.clientWidth
      const start = scroller.scrollLeft > 1
      const end = scroller.scrollLeft < maxScroll - 1
      setEdges((current) => (current.start === start && current.end === end ? current : { start, end }))
    }
    const observer = new ResizeObserver(update)
    observer.observe(scroller)
    if (scroller.firstElementChild) observer.observe(scroller.firstElementChild)
    scroller.addEventListener('scroll', update, { passive: true })
    return () => {
      observer.disconnect()
      scroller.removeEventListener('scroll', update)
    }
  }, [scrollHint])

  const fadeClasses = 'pointer-events-none absolute inset-y-px w-8 from-navy/10 to-transparent transition-opacity duration-200'

  return (
    <div className="relative w-full">
      <div
        ref={scrollerRef}
        className={`@container relative w-full overflow-x-auto border border-table-head ${scrollHint ? 'scrollbar-none' : ''}`}
      >
        <table className={`w-full border-collapse ${tableClassName}`}>
          {caption && <caption className="sr-only">{caption}</caption>}
          <thead>
            <tr className="border border-table-border bg-table-head">
              {columns.map((column) => (
                <th
                  key={column.key}
                  scope="col"
                  className={`h-[44.5px] px-4 py-3.5 align-middle font-jakarta leading-4 text-heading ${headerCaseClasses[headerCase]} ${alignClasses[column.align ?? 'left']} ${column.headerClassName ?? ''}`}
                >
                  {column.header}
                </th>
              ))}
            </tr>
          </thead>
          <tbody className="bg-card">
            {rows.map((row, index) => {
              const rowKey = getRowKey(row)
              const expanded = renderExpanded !== undefined && (expandedRowKeys?.has(rowKey) ?? false)
              return (
                <Fragment key={rowKey}>
                  <tr>
                    {columns.map((column) => (
                      <td
                        key={column.key}
                        className={`h-[58px] px-4 py-2 align-middle font-jakarta text-xs leading-4 font-semibold text-heading ${alignClasses[column.align ?? 'left']} ${column.className ?? ''}`}
                      >
                        {column.cell(row, index)}
                      </td>
                    ))}
                  </tr>
                  {expanded && (
                    <tr>
                      <td colSpan={columns.length} className="px-4 pt-1 pb-4">
                        <div className="sticky left-4 w-[calc(100cqw-2rem)]">{renderExpanded(row)}</div>
                      </td>
                    </tr>
                  )}
                </Fragment>
              )
            })}
          </tbody>
        </table>
      </div>
      {scrollHint && (
        <>
          <span aria-hidden="true" className={`${fadeClasses} left-px bg-linear-to-r ${edges.start ? 'opacity-100' : 'opacity-0'}`} />
          <span aria-hidden="true" className={`${fadeClasses} right-px bg-linear-to-l ${edges.end ? 'opacity-100' : 'opacity-0'}`} />
        </>
      )}
    </div>
  )
}
