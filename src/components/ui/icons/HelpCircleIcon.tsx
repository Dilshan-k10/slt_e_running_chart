import type { SVGProps } from 'react'

export default function HelpCircleIcon(props: SVGProps<SVGSVGElement>) {
  return (
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true" {...props}>
      <circle cx="12" cy="12" r="10" stroke="currentColor" strokeWidth={2} />
      <path
        d="M9.1 9a3 3 0 0 1 5.8 1c0 2-3 3-3 3"
        stroke="currentColor"
        strokeWidth={2}
        strokeLinecap="round"
        strokeLinejoin="round"
      />
      <circle cx="12" cy="17" r="1.1" fill="currentColor" />
    </svg>
  )
}
