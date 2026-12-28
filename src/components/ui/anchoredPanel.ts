import { useLayoutEffect, type RefObject } from 'react'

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

export function useAnchoredPanel(
  panelRef: RefObject<HTMLElement | null>,
  anchorRef: RefObject<HTMLElement | null>,
  open: boolean,
  fitContent = false,
) {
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
  }, [open, panelRef, anchorRef, fitContent])
}

export const listboxPanelClasses = 'fixed z-50 max-w-[calc(100vw-2rem)] overflow-hidden rounded-xl bg-card shadow-xl ring-1 ring-table-border'

export const listboxOptionClasses =
  'flex min-h-8 cursor-pointer items-center justify-between gap-3 rounded-lg px-3 py-2 font-jakarta text-xs leading-4 font-bold text-heading max-sm:min-h-10 max-sm:py-3 max-sm:text-sm'
