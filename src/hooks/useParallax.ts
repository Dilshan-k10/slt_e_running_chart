import { useEffect, type RefObject } from 'react'

interface ParallaxOptions {
  /** Max horizontal shift in px (applied in both directions). */
  x?: number
  /** Max vertical shift in px (applied in both directions). */
  y?: number
}

/** Only devices with a real pointer, and only if the user allows motion. */
const PARALLAX_QUERY = '(hover: hover) and (prefers-reduced-motion: no-preference)'

/**
 * Moves an element slightly opposite to the mouse position.
 * Uses the CSS `translate` property, so it does not fight any
 * `transform` animation on the same element.
 */
export function useParallax<T extends HTMLElement>(
  ref: RefObject<T | null>,
  { x = 18, y = 10 }: ParallaxOptions = {},
) {
  useEffect(() => {
    const el = ref.current
    if (!el) return

    const mq = window.matchMedia(PARALLAX_QUERY)
    let frame = 0
    let pointerX = 0
    let pointerY = 0

    const apply = () => {
      frame = 0
      const dx = pointerX / window.innerWidth - 0.5
      const dy = pointerY / window.innerHeight - 0.5
      el.style.translate = `${-dx * x}px ${-dy * y}px`
    }

    const onMove = (e: MouseEvent) => {
      pointerX = e.clientX
      pointerY = e.clientY
      if (!frame) frame = requestAnimationFrame(apply)
    }

    const start = () => window.addEventListener('mousemove', onMove, { passive: true })
    const stop = () => {
      window.removeEventListener('mousemove', onMove)
      if (frame) cancelAnimationFrame(frame)
      frame = 0
      el.style.translate = ''
    }

    const onQueryChange = () => (mq.matches ? start() : stop())

    if (mq.matches) start()
    mq.addEventListener('change', onQueryChange)

    return () => {
      mq.removeEventListener('change', onQueryChange)
      stop()
    }
  }, [ref, x, y])
}
