import { useEffect, useId, useRef, useState, type FocusEvent, type KeyboardEvent } from 'react'
import CaretDownIcon from './icons/CaretDownIcon'
import CloseIcon from './icons/CloseIcon'
import { fieldClasses, type FieldSize } from './fieldStyles'
import { ListboxOption, ListboxPanel } from './Listbox'

export interface SelectOption {
  value: string
  label: string
}

export interface SelectProps {
  value: string
  onChange: (value: string) => void
  options: readonly SelectOption[]
  placeholder?: string
  size?: FieldSize
  invalid?: boolean
  disabled?: boolean
  clearable?: boolean
  clearLabel?: string
  id?: string
  className?: string
  'aria-label'?: string
  'aria-labelledby'?: string
  'aria-describedby'?: string
}

const TYPEAHEAD_RESET_MS = 500
const PAGE_STEP = 10

export default function Select({
  value,
  onChange,
  options,
  placeholder,
  size = 'md',
  invalid = false,
  disabled = false,
  clearable = false,
  clearLabel = 'Clear selection',
  id,
  className = '',
  'aria-label': ariaLabel,
  'aria-labelledby': ariaLabelledBy,
  'aria-describedby': ariaDescribedBy,
}: SelectProps) {
  const [open, setOpen] = useState(false)
  const [activeIndex, setActiveIndex] = useState(-1)
  const rootRef = useRef<HTMLDivElement>(null)
  const triggerRef = useRef<HTMLButtonElement>(null)
  const typeahead = useRef({ text: '', timer: 0 })
  const listboxId = useId()
  const optionId = (index: number) => `${listboxId}-option-${index}`

  const selectedIndex = options.findIndex((item) => item.value === value)
  const selected = selectedIndex >= 0 ? options[selectedIndex] : null
  const lastIndex = options.length - 1

  useEffect(() => () => window.clearTimeout(typeahead.current.timer), [])

  const openList = (index = Math.max(0, selectedIndex)) => {
    if (disabled || options.length === 0) return
    setOpen(true)
    setActiveIndex(index)
  }

  const closeList = () => {
    setOpen(false)
    setActiveIndex(-1)
  }

  const selectIndex = (index: number) => {
    const item = options[index]
    if (item && item.value !== value) onChange(item.value)
    closeList()
  }

  const findByTypeahead = (char: string): number => {
    const state = typeahead.current
    window.clearTimeout(state.timer)
    state.timer = window.setTimeout(() => {
      state.text = ''
    }, TYPEAHEAD_RESET_MS)
    state.text += char.toLowerCase()

    const repeated = state.text.length > 1 && [...state.text].every((letter) => letter === state.text[0])
    const search = repeated ? state.text[0] : state.text
    const from = open ? activeIndex : selectedIndex
    const start = search.length === 1 ? from + 1 : Math.max(from, 0)
    for (let offset = 0; offset < options.length; offset += 1) {
      const index = (start + offset) % options.length
      if (options[index].label.toLowerCase().startsWith(search)) return index
    }
    return -1
  }

  const handleKeyDown = (event: KeyboardEvent<HTMLButtonElement>) => {
    const { key, altKey, ctrlKey, metaKey } = event
    const typing = typeahead.current.text !== ''

    if (!open) {
      if (key === 'ArrowDown' || key === 'ArrowUp' || key === 'Enter' || key === ' ') {
        event.preventDefault()
        openList()
      } else if (key === 'Home') {
        event.preventDefault()
        openList(0)
      } else if (key === 'End') {
        event.preventDefault()
        openList(lastIndex)
      } else if (key.length === 1 && !ctrlKey && !metaKey && !altKey) {
        const match = findByTypeahead(key)
        if (match >= 0) openList(match)
      }
      return
    }

    switch (key) {
      case 'ArrowDown':
        event.preventDefault()
        setActiveIndex((index) => Math.min(index + 1, lastIndex))
        return
      case 'ArrowUp':
        event.preventDefault()
        if (altKey) selectIndex(activeIndex)
        else setActiveIndex((index) => Math.max(index - 1, 0))
        return
      case 'Home':
        event.preventDefault()
        setActiveIndex(0)
        return
      case 'End':
        event.preventDefault()
        setActiveIndex(lastIndex)
        return
      case 'PageDown':
        event.preventDefault()
        setActiveIndex((index) => Math.min(index + PAGE_STEP, lastIndex))
        return
      case 'PageUp':
        event.preventDefault()
        setActiveIndex((index) => Math.max(index - PAGE_STEP, 0))
        return
      case 'Enter':
        event.preventDefault()
        selectIndex(activeIndex)
        return
      case ' ':
        event.preventDefault()
        if (typing) {
          const match = findByTypeahead(key)
          if (match >= 0) setActiveIndex(match)
        } else {
          selectIndex(activeIndex)
        }
        return
      case 'Escape':
        event.preventDefault()
        closeList()
        return
      case 'Tab':
        selectIndex(activeIndex)
        return
    }

    if (key.length === 1 && !ctrlKey && !metaKey && !altKey) {
      const match = findByTypeahead(key)
      if (match >= 0) setActiveIndex(match)
    }
  }

  const handleBlur = (event: FocusEvent<HTMLButtonElement>) => {
    if (rootRef.current?.contains(event.relatedTarget as Node | null)) return
    if (open) closeList()
  }

  const clear = () => {
    closeList()
    onChange('')
    triggerRef.current?.focus()
  }

  const hasLabel = selected !== null && selected.label !== ''
  const shownText = hasLabel ? selected.label : placeholder
  const showClear = clearable && value !== '' && !disabled
  const paddingRight = size === 'md' ? (showClear ? 'pr-16' : 'pr-10') : showClear ? 'pr-12' : 'pr-7'

  return (
    <div ref={rootRef} className={`relative ${className}`}>
      <button
        ref={triggerRef}
        type="button"
        id={id}
        role="combobox"
        aria-haspopup="listbox"
        aria-expanded={open}
        aria-controls={listboxId}
        aria-activedescendant={open && activeIndex >= 0 ? optionId(activeIndex) : undefined}
        aria-label={ariaLabel}
        aria-labelledby={ariaLabelledBy}
        aria-describedby={ariaDescribedBy}
        aria-invalid={invalid || undefined}
        disabled={disabled}
        onClick={() => (open ? closeList() : openList())}
        onKeyDown={handleKeyDown}
        onBlur={handleBlur}
        className={fieldClasses(
          size,
          invalid,
          `flex cursor-pointer items-center text-left ${paddingRight}`,
        )}
      >
        <span className={`min-w-0 truncate ${hasLabel ? '' : 'text-label/60'}`}>{shownText}</span>
      </button>
      {showClear && (
        <button
          type="button"
          aria-label={clearLabel}
          onClick={clear}
          className={`absolute top-1/2 flex size-6 -translate-y-1/2 cursor-pointer items-center justify-center rounded-md border-0 bg-transparent text-label hover:bg-table-head hover:text-heading focus-visible:outline-2 focus-visible:outline-accent ${size === 'md' ? 'right-9' : 'right-6'}`}
        >
          <CloseIcon className="size-3.5" />
        </button>
      )}
      <CaretDownIcon
        className={`pointer-events-none absolute top-1/2 size-2 -translate-y-1/2 text-label transition-transform ${size === 'md' ? 'right-5' : 'right-3'} ${open ? 'rotate-180' : ''}`}
      />

      <ListboxPanel
        open={open}
        anchorRef={rootRef}
        listboxId={listboxId}
        aria-label={ariaLabel}
        aria-labelledby={ariaLabel ? undefined : (ariaLabelledBy ?? id)}
        fitContent
      >
        {options.map((item, index) => (
          <ListboxOption
            key={item.value}
            id={optionId(index)}
            selected={index === selectedIndex}
            active={index === activeIndex}
            onSelect={() => selectIndex(index)}
            onActivate={() => setActiveIndex(index)}
          >
            {item.label}
          </ListboxOption>
        ))}
      </ListboxPanel>
    </div>
  )
}
