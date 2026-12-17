import {
  cloneElement,
  useEffect,
  useId,
  useLayoutEffect,
  useRef,
  useState,
  type FocusEvent,
  type PointerEvent,
  type ReactElement,
} from 'react'
import { createPortal } from 'react-dom'

const SHOW_DELAY = 150
const GAP = 8
const EDGE = 8
const ARROW_INSET = 10

export type TooltipPlacement = 'top' | 'bottom'

export interface TooltipProps {
  content: string
  children: ReactElement<{ 'aria-describedby'?: string }>
  placement?: TooltipPlacement
}

const clamp = (value: number, min: number, max: number) => Math.max(min, Math.min(value, max))

function placeTooltip(tooltip: HTMLElement, arrow: HTMLElement, trigger: HTMLElement, placement: TooltipPlacement) {
  const anchor = trigger.getBoundingClientRect()
  const { width, height } = tooltip.getBoundingClientRect()
  const viewportWidth = document.documentElement.clientWidth
  const viewportHeight = window.innerHeight

  const fitsTop = anchor.top - GAP - height >= EDGE
  const fitsBottom = anchor.bottom + GAP + height <= viewportHeight - EDGE
  const side = placement === 'top' ? (fitsTop || !fitsBottom ? 'top' : 'bottom') : fitsBottom || !fitsTop ? 'bottom' : 'top'

  const center = anchor.left + anchor.width / 2
  const left = clamp(center - width / 2, EDGE, viewportWidth - EDGE - width)

  tooltip.dataset.side = side
  tooltip.style.left = `${left}px`
  tooltip.style.top = `${side === 'top' ? anchor.top - GAP - height : anchor.bottom + GAP}px`
  arrow.style.left = `${clamp(center - left, ARROW_INSET, width - ARROW_INSET)}px`
}

export default function Tooltip({ content, children, placement = 'top' }: TooltipProps) {
  const id = useId()
  const [open, setOpen] = useState(false)
  const triggerRef = useRef<HTMLSpanElement>(null)
  const tooltipRef = useRef<HTMLDivElement>(null)
  const arrowRef = useRef<HTMLSpanElement>(null)
  const timerRef = useRef<number | undefined>(undefined)

  const clearTimer = () => window.clearTimeout(timerRef.current)

  const show = () => {
    clearTimer()
    setOpen(true)
  }

  const hide = () => {
    clearTimer()
    setOpen(false)
  }

  const handlePointerEnter = (event: PointerEvent) => {
    if (event.pointerType !== 'mouse') return
    clearTimer()
    timerRef.current = window.setTimeout(() => setOpen(true), SHOW_DELAY)
  }

  const handleFocus = (event: FocusEvent) => {
    if (event.target instanceof Element && event.target.matches(':focus-visible')) show()
  }

  useEffect(() => clearTimer, [])

  useEffect(() => {
    if (!open) return
    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') setOpen(false)
    }
    document.addEventListener('keydown', handleKeyDown)
    return () => document.removeEventListener('keydown', handleKeyDown)
  }, [open])

  useLayoutEffect(() => {
    const tooltip = tooltipRef.current
    const arrow = arrowRef.current
    const trigger = triggerRef.current
    if (!open || !tooltip || !arrow || !trigger) return
    const place = () => placeTooltip(tooltip, arrow, trigger, placement)
    place()
    window.addEventListener('scroll', place, true)
    window.addEventListener('resize', place)
    return () => {
      window.removeEventListener('scroll', place, true)
      window.removeEventListener('resize', place)
    }
  }, [open, placement, content])

  const describedBy = [children.props['aria-describedby'], open ? id : undefined].filter(Boolean).join(' ') || undefined

  return (
    <>
      <span
        ref={triggerRef}
        className="inline-flex"
        onPointerEnter={handlePointerEnter}
        onPointerLeave={hide}
        onFocus={handleFocus}
        onBlur={hide}
      >
        {cloneElement(children, { 'aria-describedby': describedBy })}
      </span>
      {open &&
        createPortal(
          <div
            ref={tooltipRef}
            id={id}
            role="tooltip"
            className="group pointer-events-none fixed top-0 left-0 z-50 w-max max-w-55 rounded-md bg-navy px-2.5 py-1.5 font-inter text-xs leading-4 font-medium break-words whitespace-normal text-card normal-case shadow-tooltip motion-safe:animate-tooltip-in"
          >
            {content}
            <span
              ref={arrowRef}
              aria-hidden="true"
              className="absolute size-2 -translate-x-1/2 rotate-45 bg-navy group-data-[side=bottom]:-top-1 group-data-[side=top]:-bottom-1"
            />
          </div>,
          document.body,
        )}
    </>
  )
}
