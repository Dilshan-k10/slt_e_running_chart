import type { SVGProps } from 'react'

export default function TrashIcon(props: SVGProps<SVGSVGElement>) {
  return (
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true" {...props}>
      <path d="M3 6h18M9 6V4h6v2M5 6l1 15h12l1-15" stroke="currentColor" strokeWidth={2} strokeLinejoin="round" />
      <path d="M10 10v7M14 10v7" stroke="currentColor" strokeWidth={2} strokeLinecap="round" />
    </svg>
  )
}
