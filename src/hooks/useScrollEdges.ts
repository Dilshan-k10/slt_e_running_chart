import { useEffect, useState } from 'react'

export function useScrollEdges<T extends HTMLElement>() {
  const [element, setElement] = useState<T | null>(null)
  const [edges, setEdges] = useState({ top: false, bottom: false })

  useEffect(() => {
    if (!element) return

    const update = () => {
      const top = element.scrollTop > 1
      const bottom = element.scrollTop + element.clientHeight < element.scrollHeight - 1
      setEdges((prev) => (prev.top === top && prev.bottom === bottom ? prev : { top, bottom }))
    }

    // ResizeObserver also fires once on observe, which sets the initial state.
    const observer = new ResizeObserver(update)
    observer.observe(element)
    if (element.firstElementChild) observer.observe(element.firstElementChild)
    element.addEventListener('scroll', update, { passive: true })

    return () => {
      observer.disconnect()
      element.removeEventListener('scroll', update)
    }
  }, [element])

  return { ref: setElement, canScrollUp: edges.top, canScrollDown: edges.bottom }
}
