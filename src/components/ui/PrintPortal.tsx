import { useEffect, type ReactNode } from 'react'
import { createPortal } from 'react-dom'

export interface PrintPortalProps {
  children: ReactNode
}

const PRINT_ONLY_BODY_CLASS = 'print:[&>*:not([data-print-slot])]:hidden'

export default function PrintPortal({ children }: PrintPortalProps) {
  useEffect(() => {
    document.body.classList.add(PRINT_ONLY_BODY_CLASS)
    return () => document.body.classList.remove(PRINT_ONLY_BODY_CLASS)
  }, [])

  return createPortal(
    <div data-print-slot="" className="hidden print:block">
      {children}
    </div>,
    document.body,
  )
}
