import { useId, useState } from 'react'
import { useLocation } from 'react-router'
import type { NavLinkItem } from '../../types/navigation'
import ChevronDownIcon from '../ui/icons/ChevronDownIcon'
import SidebarItem from './SidebarItem'

export interface SidebarGroupProps {
  label: string
  items: NavLinkItem[]
  onNavigate?: () => void
}

export default function SidebarGroup({ label, items, onNavigate }: SidebarGroupProps) {
  const { pathname } = useLocation()
  const listId = useId()
  const containsActive = items.some(
    (item) => pathname === item.path || pathname.startsWith(`${item.path}/`),
  )

  const [open, setOpen] = useState(containsActive)
  const [wasActive, setWasActive] = useState(containsActive)

  // Re-open the group when navigation lands on one of its pages.
  if (containsActive !== wasActive) {
    setWasActive(containsActive)
    if (containsActive) setOpen(true)
  }

  return (
    <div>
      <button
        type="button"
        aria-expanded={open}
        aria-controls={listId}
        onClick={() => setOpen((value) => !value)}
        className={[
          'flex h-9 w-full cursor-pointer items-center justify-between rounded-xl border-0 bg-transparent px-3.5 font-jakarta text-xs/4 font-semibold whitespace-nowrap text-sidebar-text transition-colors duration-150',
          'hover:bg-white/5 hover:text-white focus-visible:outline-2 focus-visible:-outline-offset-2 focus-visible:outline-accent',
        ].join(' ')}
      >
        {label}
        <ChevronDownIcon
          className={`size-4 shrink-0 text-sidebar-muted transition-transform duration-200 ${open ? '-scale-y-100' : ''}`}
        />
      </button>

      <div
        id={listId}
        inert={!open}
        className={`grid transition-[grid-template-rows] duration-200 ${open ? 'grid-rows-[1fr]' : 'grid-rows-[0fr]'}`}
      >
        {/* -mr-2.5 widens the list to 216px, past the top-level rows, as in the design. */}
        <div className="-mr-2.5 min-h-0 overflow-hidden">
          <ul className="flex list-none flex-col gap-0.5 pt-2 pl-3.5">
            {items.map((item) => (
              <li key={item.path}>
                <SidebarItem to={item.path} label={item.label} variant="sub" onNavigate={onNavigate} />
              </li>
            ))}
          </ul>
        </div>
      </div>
    </div>
  )
}
