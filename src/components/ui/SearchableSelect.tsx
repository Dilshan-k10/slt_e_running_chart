import { useId, useRef, useState, type FocusEvent, type KeyboardEvent } from 'react'
import CaretDownIcon from './icons/CaretDownIcon'
import CloseIcon from './icons/CloseIcon'
import { fieldClasses } from './fieldStyles'
import { ListboxOption, ListboxPanel } from './Listbox'
import { findMatch, normalizeSearchText } from './searchMatch'
import type { SelectOption } from './Select'

export interface SearchableSelectProps {
  value: string
  onChange: (value: string) => void
  options: readonly SelectOption[]
  id?: string
  placeholder?: string
  disabled?: boolean
  invalid?: boolean
  emptyMessage?: string
  listLabel?: string
  clearLabel?: string
  className?: string
  'aria-describedby'?: string
}

interface FilteredOption {
  option: SelectOption
  match: [number, number] | null
}

function HighlightedLabel({ label, match }: { label: string; match: [number, number] | null }) {
  if (!match) return <>{label}</>
  const [start, end] = match
  return (
    <>
      {label.slice(0, start)}
      <mark className="rounded-sm bg-match text-inherit">{label.slice(start, end)}</mark>
      {label.slice(end)}
    </>
  )
}

export default function SearchableSelect({
  value,
  onChange,
  options,
  id,
  placeholder,
  disabled = false,
  invalid = false,
  emptyMessage = 'No results found',
  listLabel = 'Options',
  clearLabel = 'Clear selection',
  className = '',
  'aria-describedby': ariaDescribedBy,
}: SearchableSelectProps) {
  const [open, setOpen] = useState(false)
  const [query, setQuery] = useState<string | null>(null)
  const [activeIndex, setActiveIndex] = useState(-1)
  const rootRef = useRef<HTMLDivElement>(null)
  const inputRef = useRef<HTMLInputElement>(null)
  const listboxId = useId()
  const optionId = (index: number) => `${listboxId}-option-${index}`

  const selected = options.find((option) => option.value === value) ?? null
  const searching = query !== null && normalizeSearchText(query) !== ''
  const filtered: FilteredOption[] = searching
    ? options.flatMap((option) => {
        const match = findMatch(option.label, query)
        return match ? [{ option, match }] : []
      })
    : options.map((option) => ({ option, match: null }))
  const activeOption = open ? filtered[activeIndex] : undefined

  const openList = () => {
    if (disabled || open) return
    setOpen(true)
    setActiveIndex(Math.max(0, options.findIndex((option) => option.value === value)))
  }

  const closeList = (commitTypedText: boolean) => {
    if (commitTypedText && query !== null) {
      const typed = normalizeSearchText(query)
      const exact = typed ? options.find((option) => normalizeSearchText(option.label) === typed) : undefined
      if (exact && exact.value !== value) onChange(exact.value)
    }
    setOpen(false)
    setQuery(null)
    setActiveIndex(-1)
  }

  const selectOption = (option: SelectOption) => {
    if (option.value !== value) onChange(option.value)
    setOpen(false)
    setQuery(null)
    setActiveIndex(-1)
  }

  const clear = () => {
    onChange('')
    setQuery(null)
    setActiveIndex(-1)
    inputRef.current?.focus()
  }

  const handleKeyDown = (event: KeyboardEvent<HTMLInputElement>) => {
    switch (event.key) {
      case 'ArrowDown':
        event.preventDefault()
        if (!open) openList()
        else setActiveIndex((index) => Math.min(index + 1, filtered.length - 1))
        break
      case 'ArrowUp':
        event.preventDefault()
        if (!open) openList()
        else setActiveIndex((index) => Math.max(index - 1, 0))
        break
      case 'Enter':
        if (!open) break
        event.preventDefault()
        if (activeOption) selectOption(activeOption.option)
        else closeList(true)
        break
      case 'Escape':
        if (!open) break
        event.preventDefault()
        closeList(false)
        break
      case 'Tab':
        if (open) closeList(true)
        break
    }
  }

  const handleBlur = (event: FocusEvent<HTMLInputElement>) => {
    if (rootRef.current?.contains(event.relatedTarget as Node | null)) return
    if (open || query !== null) closeList(true)
  }

  const showClear = value !== '' && !disabled

  return (
    <div ref={rootRef} className={`relative ${className}`}>
      <input
        ref={inputRef}
        id={id}
        type="text"
        role="combobox"
        autoComplete="off"
        autoCorrect="off"
        spellCheck={false}
        aria-autocomplete="list"
        aria-expanded={open}
        aria-controls={listboxId}
        aria-activedescendant={activeOption ? optionId(activeIndex) : undefined}
        aria-invalid={invalid || undefined}
        aria-describedby={ariaDescribedBy}
        disabled={disabled}
        placeholder={placeholder}
        value={query ?? selected?.label ?? ''}
        onChange={(event) => {
          setQuery(event.target.value)
          setOpen(true)
          setActiveIndex(0)
        }}
        onClick={openList}
        onKeyDown={handleKeyDown}
        onBlur={handleBlur}
        className={fieldClasses('md', invalid, `max-sm:text-base ${showClear ? 'pr-16' : 'pr-10'}`)}
      />

      {showClear && (
        <button
          type="button"
          aria-label={clearLabel}
          onClick={clear}
          className="absolute top-1/2 right-9 flex size-6 -translate-y-1/2 cursor-pointer items-center justify-center rounded-md border-0 bg-transparent text-label hover:bg-table-head hover:text-heading focus-visible:outline-2 focus-visible:outline-accent"
        >
          <CloseIcon className="size-3.5" />
        </button>
      )}
      <CaretDownIcon
        className={`pointer-events-none absolute top-1/2 right-5 size-2 -translate-y-1/2 text-label transition-transform ${open ? 'rotate-180' : ''}`}
      />

      <ListboxPanel
        open={open}
        anchorRef={rootRef}
        listboxId={listboxId}
        aria-label={listLabel}
        footer={
          filtered.length === 0 && (
            <p role="status" className="px-4 py-3 font-inter text-xs text-muted-text">
              {emptyMessage}
            </p>
          )
        }
      >
        {filtered.map(({ option, match }, index) => (
          <ListboxOption
            key={option.value}
            id={optionId(index)}
            selected={option.value === value}
            active={index === activeIndex}
            onSelect={() => selectOption(option)}
            onActivate={() => setActiveIndex(index)}
          >
            <HighlightedLabel label={option.label} match={match} />
          </ListboxOption>
        ))}
      </ListboxPanel>
    </div>
  )
}
