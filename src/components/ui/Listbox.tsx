import { useEffect, useRef, type ReactNode, type RefObject } from 'react'
import { listboxOptionClasses, listboxPanelClasses, useAnchoredPanel } from './anchoredPanel'
import CheckIcon from './icons/CheckIcon'

export interface ListboxPanelProps {
  open: boolean
  anchorRef: RefObject<HTMLElement | null>
  listboxId: string
  'aria-label'?: string
  'aria-labelledby'?: string
  fitContent?: boolean
  footer?: ReactNode
  children: ReactNode
}

export function ListboxPanel({
  open,
  anchorRef,
  listboxId,
  'aria-label': ariaLabel,
  'aria-labelledby': ariaLabelledBy,
  fitContent = false,
  footer,
  children,
}: ListboxPanelProps) {
  const panelRef = useRef<HTMLDivElement>(null)
  useAnchoredPanel(panelRef, anchorRef, open, fitContent)

  return (
    <div
      ref={panelRef}
      hidden={!open}
      onMouseDown={(event) => event.preventDefault()}
      className={`${listboxPanelClasses} ${fitContent ? 'w-max' : ''}`}
    >
      <ul
        id={listboxId}
        role="listbox"
        aria-label={ariaLabel}
        aria-labelledby={ariaLabelledBy}
        tabIndex={-1}
        className="m-0 max-h-[min(16rem,50vh)] list-none overflow-y-auto overscroll-contain p-1"
      >
        {open && children}
      </ul>
      {open && footer}
    </div>
  )
}

export interface ListboxOptionProps {
  id: string
  selected: boolean
  active: boolean
  onSelect: () => void
  onActivate: () => void
  'aria-label'?: string
  children: ReactNode
}

export function ListboxOption({
  id,
  selected,
  active,
  onSelect,
  onActivate,
  'aria-label': ariaLabel,
  children,
}: ListboxOptionProps) {
  const ref = useRef<HTMLLIElement>(null)

  useEffect(() => {
    if (active) ref.current?.scrollIntoView({ block: 'nearest' })
  }, [active])

  return (
    <li
      ref={ref}
      id={id}
      role="option"
      aria-selected={selected}
      aria-label={ariaLabel}
      onClick={onSelect}
      onMouseMove={() => {
        if (!active) onActivate()
      }}
      className={[
        listboxOptionClasses,
        active ? 'bg-table-head' : '',
      ].join(' ')}
    >
      <span className="min-w-0 truncate">{children}</span>
      {selected && <CheckIcon className="size-3.5 shrink-0 text-success" />}
    </li>
  )
}
