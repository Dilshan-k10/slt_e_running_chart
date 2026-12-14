import { useEffect, useLayoutEffect, useRef, type ReactNode, type RefObject } from 'react'
import CheckIcon from './icons/CheckIcon'

const VIEWPORT_GUTTER = 16
const PANEL_GAP = 4

function placePanel(panel: HTMLElement, anchor: HTMLElement, fitContent: boolean) {
  const anchorRect = anchor.getBoundingClientRect()
  const viewportWidth = document.documentElement.clientWidth
  const viewportHeight = window.innerHeight
  const maxWidth = viewportWidth - 2 * VIEWPORT_GUTTER

  panel.style.minWidth = `${Math.min(anchorRect.width, maxWidth)}px`
  if (!fitContent) panel.style.width = `${Math.min(anchorRect.width, maxWidth)}px`

  const { width, height } = panel.getBoundingClientRect()
  const spaceBelow = viewportHeight - anchorRect.bottom - PANEL_GAP - VIEWPORT_GUTTER
  const spaceAbove = anchorRect.top - PANEL_GAP - VIEWPORT_GUTTER
  const openAbove = height > spaceBelow && spaceAbove > spaceBelow
  const left = Math.max(VIEWPORT_GUTTER, Math.min(anchorRect.left, viewportWidth - VIEWPORT_GUTTER - width))

  panel.style.left = `${left}px`
  panel.style.top = `${openAbove ? anchorRect.top - PANEL_GAP - height : anchorRect.bottom + PANEL_GAP}px`
}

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

  useLayoutEffect(() => {
    const panel = panelRef.current
    const anchor = anchorRef.current
    if (!open || !panel || !anchor) return
    const place = () => placePanel(panel, anchor, fitContent)
    place()
    const observer = new ResizeObserver(place)
    observer.observe(panel)
    observer.observe(anchor)
    window.addEventListener('scroll', place, true)
    window.addEventListener('resize', place)
    return () => {
      observer.disconnect()
      window.removeEventListener('scroll', place, true)
      window.removeEventListener('resize', place)
    }
  }, [open, anchorRef, fitContent])

  return (
    <div
      ref={panelRef}
      hidden={!open}
      onMouseDown={(event) => event.preventDefault()}
      className={`fixed z-50 max-w-[calc(100vw-2rem)] overflow-hidden rounded-xl bg-card shadow-xl ring-1 ring-table-border ${fitContent ? 'w-max' : ''}`}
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
        'flex min-h-8 cursor-pointer items-center justify-between gap-3 rounded-lg px-3 py-2 font-jakarta text-xs leading-4 font-bold text-heading max-sm:min-h-10 max-sm:py-3 max-sm:text-sm',
        active ? 'bg-table-head' : '',
      ].join(' ')}
    >
      <span className="min-w-0 truncate">{children}</span>
      {selected && <CheckIcon className="size-3.5 shrink-0 text-success" />}
    </li>
  )
}
