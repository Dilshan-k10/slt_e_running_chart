import type { SVGProps } from 'react'

export default function PlusSquareIcon(props: SVGProps<SVGSVGElement>) {
  return (
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true" {...props}>
      <path
        d="M4 4h16v13H9l-5 4V4z"
        stroke="currentColor"
        strokeWidth={2}
        strokeLinejoin="round"
      />
      <path d="M12 7.5v6M9 10.5h6" stroke="currentColor" strokeWidth={2} strokeLinecap="round" />
    </svg>
  )
}
