import { useEffect, useId, useRef, useState } from 'react'
import { MONTH_NAMES, formatDmyDate, toIsoDate, todayIsoDate } from '../../utils/date'
import CalendarIcon from './icons/CalendarIcon'
import ChevronLeftIcon from './icons/ChevronLeftIcon'
import ChevronRightIcon from './icons/ChevronRightIcon'
import { fieldClasses } from './fieldStyles'

export interface DatePickerProps {
  value: string | null
  onChange: (value: string) => void
  min?: string
  max?: string
  id?: string
  disabled?: boolean
  invalid?: boolean
  placeholder?: string
  popoverAlign?: 'start' | 'end'
  className?: string
  'aria-describedby'?: string
}

const WEEKDAY_LABELS = ['Su', 'Mo', 'Tu', 'We', 'Th', 'Fr', 'Sa']

interface ViewMonth {
  year: number
  month: number
}

const viewOf = (value: string | null | undefined): ViewMonth | null =>
  value ? { year: Number(value.slice(0, 4)), month: Number(value.slice(5, 7)) - 1 } : null

const currentView = (): ViewMonth => {
  const now = new Date()
  return { year: now.getFullYear(), month: now.getMonth() }
}

const monthKey = ({ year, month }: ViewMonth) => year * 12 + month

const shiftMonth = ({ year, month }: ViewMonth, delta: number): ViewMonth => {
  const index = year * 12 + month + delta
  return { year: Math.floor(index / 12), month: index % 12 }
}

export default function DatePicker({
  value,
  onChange,
  min,
  max,
  id,
  disabled = false,
  invalid = false,
  placeholder = 'DD/MM/YYYY',
  popoverAlign = 'start',
  className = '',
  'aria-describedby': describedBy,
}: DatePickerProps) {
  const initialView = () => viewOf(value) ?? viewOf(max) ?? currentView()
  const [open, setOpen] = useState(false)
  const [view, setView] = useState<ViewMonth>(initialView)
  const rootRef = useRef<HTMLDivElement>(null)
  const popoverId = useId()

  useEffect(() => {
    if (!open) return
    const handlePointer = (event: MouseEvent) => {
      if (!rootRef.current?.contains(event.target as Node)) setOpen(false)
    }
    const handleKey = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        event.preventDefault()
        event.stopPropagation()
        setOpen(false)
      }
    }
    document.addEventListener('mousedown', handlePointer)
    document.addEventListener('keydown', handleKey, true)
    return () => {
      document.removeEventListener('mousedown', handlePointer)
      document.removeEventListener('keydown', handleKey, true)
    }
  }, [open])

  const toggle = () => {
    if (!open) setView(initialView())
    setOpen((current) => !current)
  }

  const minView = viewOf(min)
  const maxView = viewOf(max)
  const firstWeekday = new Date(view.year, view.month, 1).getDay()
  const daysInMonth = new Date(view.year, view.month + 1, 0).getDate()
  const today = todayIsoDate()

  return (
    <div ref={rootRef} className={`relative ${className}`}>
      <button
        type="button"
        id={id}
        disabled={disabled}
        aria-haspopup="dialog"
        aria-expanded={open}
        aria-controls={open ? popoverId : undefined}
        aria-invalid={invalid || undefined}
        aria-describedby={describedBy}
        onClick={toggle}
        className={fieldClasses('md', invalid, 'flex cursor-pointer items-center justify-between text-left')}
      >
        <span className={value ? '' : 'font-medium text-label/80'}>{formatDmyDate(value) || placeholder}</span>
        <CalendarIcon className="size-5 shrink-0 text-label" />
      </button>

      {open && (
        <div
          id={popoverId}
          role="dialog"
          aria-label="Choose date"
          className={`absolute top-full z-30 mt-2 w-72 max-w-[calc(100vw-2rem)] rounded-xl bg-card p-3 text-slate-900 shadow-xl ring-1 ring-table-border ${popoverAlign === 'end' ? 'right-0' : 'left-0'}`}
        >
          <div className="mb-3 flex items-center justify-between">
            <button
              type="button"
              aria-label="Previous month"
              disabled={minView !== null && monthKey(view) <= monthKey(minView)}
              onClick={() => setView((current) => shiftMonth(current, -1))}
              className="flex size-8 cursor-pointer items-center justify-center rounded-lg border-0 bg-transparent text-heading hover:bg-table-head disabled:cursor-not-allowed disabled:opacity-40"
            >
              <ChevronLeftIcon className="size-4" />
            </button>
            <span className="font-inter text-sm font-bold text-heading" aria-live="polite">
              {MONTH_NAMES[view.month]} {view.year}
            </span>
            <button
              type="button"
              aria-label="Next month"
              disabled={maxView !== null && monthKey(view) >= monthKey(maxView)}
              onClick={() => setView((current) => shiftMonth(current, 1))}
              className="flex size-8 cursor-pointer items-center justify-center rounded-lg border-0 bg-transparent text-heading hover:bg-table-head disabled:cursor-not-allowed disabled:opacity-40"
            >
              <ChevronRightIcon className="size-4" />
            </button>
          </div>
          <div className="grid grid-cols-7 gap-1">
            {WEEKDAY_LABELS.map((label) => (
              <span key={label} className="flex h-7 items-center justify-center font-inter text-[11px] font-bold text-label">
                {label}
              </span>
            ))}
            {Array.from({ length: firstWeekday }, (_, index) => (
              <span key={`blank-${index}`} />
            ))}
            {Array.from({ length: daysInMonth }, (_, index) => {
              const day = index + 1
              const dayValue = toIsoDate(view.year, view.month, day)
              const selected = dayValue === value
              const outOfRange = (min !== undefined && dayValue < min) || (max !== undefined && dayValue > max)
              return (
                <button
                  key={dayValue}
                  type="button"
                  disabled={outOfRange}
                  aria-pressed={selected}
                  aria-label={formatDmyDate(dayValue)}
                  onClick={() => {
                    onChange(dayValue)
                    setOpen(false)
                  }}
                  className={[
                    'h-8 cursor-pointer rounded-lg border-0 font-inter text-xs font-semibold transition-colors',
                    'disabled:cursor-not-allowed disabled:opacity-40',
                    selected
                      ? 'bg-navy text-white'
                      : `bg-field-bg text-heading hover:bg-table-head ${dayValue === today ? 'ring-1 ring-navy ring-inset' : ''}`,
                  ].join(' ')}
                >
                  {day}
                </button>
              )
            })}
          </div>
        </div>
      )}
    </div>
  )
}
