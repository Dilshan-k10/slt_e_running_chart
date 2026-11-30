import type { SVGProps } from 'react'

/** Line-style car icon used in the brand badge (24×24, stroke = currentColor). */
export function CarIcon(props: SVGProps<SVGSVGElement>) {
  return (
    <svg
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
      focusable="false"
      {...props}
    >
      <path d="M4 15v-3l2-5h12l2 5v3M4 15h16M7 18v-3M17 18v-3" />
    </svg>
  )
}
