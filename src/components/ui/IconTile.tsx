import type { ReactNode } from 'react'

export interface IconTileProps {
  children: ReactNode
  className?: string
}

export default function IconTile({ children, className = '' }: IconTileProps) {
  return (
    <span
      className={`inline-flex shrink-0 items-center justify-center rounded-[10px] bg-white/5 p-[7px] ${className}`}
    >
      {children}
    </span>
  )
}
