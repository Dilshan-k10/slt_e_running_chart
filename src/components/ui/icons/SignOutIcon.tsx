import type { SVGProps } from 'react'

export default function SignOutIcon(props: SVGProps<SVGSVGElement>) {
  return (
    <svg viewBox="0 0 18 18" fill="none" aria-hidden="true" {...props}>
      <g stroke="currentColor" strokeWidth={2.2}>
        <path d="M6.75 15.75h-3a1.5 1.5 0 0 1-1.5-1.5V3.75a1.5 1.5 0 0 1 1.5-1.5h3" />
        <path d="M12 12.75L15.75 9 12 5.25" />
        <path d="M15.75 9h-9" />
      </g>
    </svg>
  )
}
