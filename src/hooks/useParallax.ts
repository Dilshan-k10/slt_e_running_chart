import { useEffect, type RefObject } from 'react'

interface ParallaxOptions {
   x?: number
   y?: number
}

const PARALLAX_QUERY = '(hover: hover) and (prefers-reduced-motion: no-preference)'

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
