import type { ReactNode, SVGProps } from 'react'
import type { FeatureIconName } from '../../../types/feature'

/** Inner shapes of each 24×24 line icon (stroke = currentColor). */
const ICON_PATHS: Record<FeatureIconName, ReactNode> = {
  vehicle: <path d="M4 15v-3l2-5h12l2 5v3M4 15h16M7 18v-3M17 18v-3" />,
  location: (
    <>
      <circle cx="12" cy="10" r="3" />
      <path d="M12 21c-4-4-6-7-6-11a6 6 0 0112 0c0 4-2 7-6 11z" />
    </>
  ),
  shield: (
    <>
      <path d="M12 3l7 3v5c0 5-3 8-7 10-4-2-7-5-7-10V6z" />
      <path d="M9 12l2 2 4-4" />
    </>
  ),
  calendar: (
    <>
      <rect x="5" y="6" width="14" height="13" rx="2" />
      <path d="M9 4v4M15 4v4M5 11h14M9 15h6" />
    </>
  ),
  fuel: <path d="M12 3c4 5 6 8 6 11a6 6 0 01-12 0c0-3 2-6 6-11z" />,
  report: (
    <>
      <path d="M7 3h7l4 4v14H7z" />
      <path d="M14 3v4h4M10 12h5M10 16h5" />
    </>
  ),
}

interface FeatureIconProps extends SVGProps<SVGSVGElement> {
  name: FeatureIconName
}

/** Line icon for a feature card, picked by name. Decorative (aria-hidden). */
export function FeatureIcon({ name, ...props }: FeatureIconProps) {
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
      {ICON_PATHS[name]}
    </svg>
  )
}
