export interface PaginationProps {
  page: number
  pageCount: number
  onPageChange: (page: number) => void
  label?: string
  maxVisible?: number
}

function visiblePages(page: number, pageCount: number, maxVisible: number): number[] {
  const count = Math.min(pageCount, maxVisible)
  const start = Math.min(Math.max(1, page - Math.floor((count - 1) / 2)), pageCount - count + 1)
  return Array.from({ length: count }, (_, index) => start + index)
}

export default function Pagination({ page, pageCount, onPageChange, label = 'Pagination', maxVisible = 10 }: PaginationProps) {
  if (pageCount <= 1) return null

  return (
    <nav aria-label={label} className="flex justify-center">
      <ul className="m-0 flex list-none flex-wrap justify-center gap-2 p-0">
        {visiblePages(page, pageCount, maxVisible).map((number) => {
          const current = number === page
          return (
            <li key={number}>
              <button
                type="button"
                aria-current={current ? 'page' : undefined}
                aria-label={`Page ${number}`}
                onClick={() => {
                  if (!current) onPageChange(number)
                }}
                className={`inline-flex h-[22px] min-w-[22px] cursor-pointer items-center justify-center rounded-[3px] border px-1 font-inter text-xs leading-none font-medium transition-colors duration-150 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent ${
                  current
                    ? 'border-success bg-success text-white'
                    : 'border-success bg-card text-success-text hover:bg-success-soft'
                }`}
              >
                {number}
              </button>
            </li>
          )
        })}
      </ul>
    </nav>
  )
}
