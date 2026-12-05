import type { ReactNode } from 'react'
import { NavLink } from 'react-router'

export interface SidebarItemProps {
  to: string
  label: string
  icon?: ReactNode
  variant?: 'top' | 'sub'
  onNavigate?: () => void
}

const variantClasses = {
  top: { base: 'h-9 px-3.5 font-jakarta text-xs/4 whitespace-nowrap', idle: 'rounded-xl text-sidebar-text' },
  sub: { base: 'w-full px-3.5 py-2 font-inter text-[13px]/4', idle: 'rounded-xl text-sidebar-muted' },
}

const activeClasses = 'rounded-[10px] bg-linear-to-r from-brand-green/70 to-sidebar/70 text-white'

export default function SidebarItem({ to, label, icon, variant = 'top', onNavigate }: SidebarItemProps) {
  const styles = variantClasses[variant]

  return (
    <NavLink
      to={to}
      onClick={onNavigate}
      className={({ isActive }) =>
        [
          'flex items-center gap-3 font-semibold no-underline transition-colors duration-150',
          'focus-visible:outline-2 focus-visible:-outline-offset-2 focus-visible:outline-accent',
          styles.base,
          isActive ? activeClasses : `${styles.idle} hover:bg-white/5 hover:text-white`,
        ].join(' ')
      }
    >
      {icon}
      {label}
    </NavLink>
  )
}
