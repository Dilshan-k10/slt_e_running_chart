import type { ReactNode } from 'react'
import IconButton from '../ui/IconButton'
import MenuIcon from '../ui/icons/MenuIcon'
import SidebarBrand from './SidebarBrand'

export interface MobileTopBarProps {
  menuOpen: boolean
  onMenuClick: () => void
  userSlot?: ReactNode
}

export default function MobileTopBar({ menuOpen, onMenuClick, userSlot }: MobileTopBarProps) {
  return (
    <header className="flex h-14 shrink-0 items-center gap-2 bg-sidebar px-2 lg:hidden">
      <IconButton
        label="Open menu"
        icon={<MenuIcon className="size-6" />}
        onClick={onMenuClick}
        aria-expanded={menuOpen}
        aria-controls="dashboard-sidebar"
        className="text-sidebar-text hover:text-white"
      />
      <SidebarBrand size="sm" />
      {userSlot && <div className="ml-auto flex min-w-0 items-center pr-2 sm:pr-4">{userSlot}</div>}
    </header>
  )
}
