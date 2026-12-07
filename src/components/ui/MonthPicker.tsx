import { useEffect, useId, useRef, useState } from 'react'
import CalendarIcon from './icons/CalendarIcon'
import ChevronLeftIcon from './icons/ChevronLeftIcon'
import ChevronRightIcon from './icons/ChevronRightIcon'
import { fieldClasses } from './fieldStyles'

export interface MonthPickerProps {
  value: string | null
  onChange: (value: string) => void
  min?: string
  max?: string
  id?: string
  disabled?: boolean
  placeholder?: string
}

const MONTHS = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']

const toMonthValue = (year: number, monthIndex: number) => `${year}-${String(monthIndex + 1).padStart(2, '0')}`

const yearOf = (value: string | null | undefined) => (value ? Number(value.slice(0, 4)) : null)

export default function MonthPicker({ value, onChange, min, max, id, disabled = false, placeholder = 'YYYY-MM' }: MonthPickerProps) {
  const [open, setOpen] = useState(false)
  const [viewYear, setViewYear] = useState(() => yearOf(value) ?? yearOf(max) ?? new Date().getFullYear())
  const rootRef = useRef<HTMLDivElement>(null)
  const popoverId = useId()

  useEffect(() => {
    if (!open) return
    const handlePointer = (event: MouseEvent) => {
      if (!rootRef.current?.contains(event.target as Node)) setOpen(false)
    }
    const handleKey = (event: KeyboardEvent) => {
      if (event.key === 'Escape') setOpen(false)
    }
    document.addEventListener('mousedown', handlePointer)
    document.addEventListener('keydown', handleKey)
    return () => {
      document.removeEventListener('mousedown', handlePointer)
      document.removeEventListener('keydown', handleKey)
    }
  }, [open])

  const toggle = () => {
    if (!open) setViewYear(yearOf(value) ?? yearOf(max) ?? new Date().getFullYear())
    setOpen((current) => !current)
  }

  const minYear = yearOf(min)
  const maxYear = yearOf(max)

  return (
    <div ref={rootRef} className="relative">
      <button
        type="button"
        id={id}
        disabled={disabled}
        aria-haspopup="dialog"
        aria-expanded={open}
        aria-controls={open ? popoverId : undefined}
        onClick={toggle}
        className={fieldClasses('md', false, 'flex cursor-pointer items-center justify-between text-left')}
      >
        <span className={value ? '' : 'text-label/60'}>{value ?? placeholder}</span>
        <CalendarIcon className="size-5 shrink-0 text-label" />
      </button>

      {open && (
        <div
          id={popoverId}
          role="dialog"
          aria-label="Choose month"
          className="absolute top-full left-0 z-30 mt-2 w-72 max-w-[calc(100vw-2rem)] rounded-xl bg-card p-3 text-slate-900 shadow-xl ring-1 ring-table-border"
        >
          <div className="mb-3 flex items-center justify-between">
            <button
              type="button"
              aria-label="Previous year"
              disabled={minYear !== null && viewYear <= minYear}
              onClick={() => setViewYear((year) => year - 1)}
              className="flex size-8 cursor-pointer items-center justify-center rounded-lg border-0 bg-transparent text-heading hover:bg-table-head disabled:cursor-not-allowed disabled:opacity-40"
            >
              <ChevronLeftIcon className="size-4" />
            </button>
            <span className="font-inter text-sm font-bold text-heading" aria-live="polite">
              {viewYear}
            </span>
            <button
              type="button"
              aria-label="Next year"
              disabled={maxYear !== null && viewYear >= maxYear}
              onClick={() => setViewYear((year) => year + 1)}
              className="flex size-8 cursor-pointer items-center justify-center rounded-lg border-0 bg-transparent text-heading hover:bg-table-head disabled:cursor-not-allowed disabled:opacity-40"
            >
              <ChevronRightIcon className="size-4" />
            </button>
          </div>
          <div className="grid grid-cols-3 gap-2">
            {MONTHS.map((label, index) => {
              const monthValue = toMonthValue(viewYear, index)
              const selected = monthValue === value
              const outOfRange = (min !== undefined && monthValue < min) || (max !== undefined && monthValue > max)
              return (
                <button
                  key={label}
                  type="button"
                  disabled={outOfRange}
                  aria-pressed={selected}
                  onClick={() => {
                    onChange(monthValue)
                    setOpen(false)
                  }}
                  className={[
                    'h-9 cursor-pointer rounded-lg border-0 font-inter text-sm font-semibold transition-colors',
                    'disabled:cursor-not-allowed disabled:opacity-40',
                    selected ? 'bg-navy text-white' : 'bg-field-bg text-heading hover:bg-table-head',
                  ].join(' ')}
                >
                  {label}
                </button>
              )
            })}
          </div>
        </div>
      )}
    </div>
  )
}
