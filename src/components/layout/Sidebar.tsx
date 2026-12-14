import { useEffect, useMemo, useRef } from 'react'
import { filterNavItemsForUser, sidebarMenu } from '../../config/sidebarMenu'
import { useCurrentUserContext } from '../../context/currentUserContext'
import { useAuth } from '../../auth/authContext'
import { useMediaQuery } from '../../hooks/useMediaQuery'
import { useScrollEdges } from '../../hooks/useScrollEdges'
import Button from '../ui/Button'
import IconButton from '../ui/IconButton'
import IconTile from '../ui/IconTile'
import CloseIcon from '../ui/icons/CloseIcon'
import SignOutIcon from '../ui/icons/SignOutIcon'
import SidebarBrand from './SidebarBrand'
import SidebarGroup from './SidebarGroup'
import SidebarItem from './SidebarItem'

export interface SidebarProps {
  open: boolean
  onClose: () => void
}

export default function Sidebar({ open, onClose }: SidebarProps) {
  const isDesktop = useMediaQuery('(min-width: 1024px)')
  const isDrawerOpen = open && !isDesktop
  const closeButtonRef = useRef<HTMLButtonElement>(null)
  const { user } = useCurrentUserContext()
  const { signOut } = useAuth()
  const menuItems = useMemo(() => filterNavItemsForUser(sidebarMenu, user), [user])
  const { ref: menuRef, canScrollUp, canScrollDown } = useScrollEdges<HTMLElement>()

  useEffect(() => {
    if (!isDrawerOpen) return

    closeButtonRef.current?.focus()
    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') onClose()
    }
    window.addEventListener('keydown', handleKeyDown)
    return () => window.removeEventListener('keydown', handleKeyDown)
  }, [isDrawerOpen, onClose])

  const handleSignOut = () => {
    onClose()
    signOut()
  }

  return (
    <>
      <div
        aria-hidden="true"
        onClick={onClose}
        className={`fixed inset-0 z-30 bg-black/50 transition-opacity duration-200 lg:hidden ${
          isDrawerOpen ? 'opacity-100' : 'pointer-events-none opacity-0'
        }`}
      />

      <aside
        id="dashboard-sidebar"
        aria-label="Main navigation"
        role={isDesktop ? undefined : 'dialog'}
        aria-modal={isDrawerOpen || undefined}
        inert={!isDesktop && !open}
        className={[
          'fixed inset-y-0 left-0 z-40 flex w-sidebar max-w-[85vw] flex-col bg-sidebar py-4',
          'transition-transform duration-200 ease-out lg:static lg:z-auto lg:max-w-none lg:translate-x-0',
          open ? 'translate-x-0 shadow-2xl lg:shadow-none' : '-translate-x-full',
        ].join(' ')}
      >
        <div className="pt-10 pl-3.5 lg:pt-6">
          <SidebarBrand />
          <IconButton
            ref={closeButtonRef}
            label="Close menu"
            icon={<CloseIcon className="size-5" />}
            onClick={onClose}
            className="absolute top-2 right-2 text-sidebar-text hover:text-white lg:hidden"
          />
        </div>

        <div className="relative mt-3 min-h-0 flex-1">
          <nav ref={menuRef} className="scrollbar-none h-full overflow-y-auto pt-5 pr-[34px] pb-6">
            <ul className="flex list-none flex-col gap-2 pl-0">
              {menuItems.map((item) => (
                <li key={item.label}>
                  {item.type === 'group' ? (
                    <SidebarGroup label={item.label} items={item.children} onNavigate={onClose} />
                  ) : (
                    <SidebarItem to={item.path} label={item.label} onNavigate={onClose} />
                  )}
                </li>
              ))}
            </ul>
          </nav>
          <div
            aria-hidden="true"
            className={`pointer-events-none absolute inset-x-0 top-0 h-8 bg-linear-to-b from-sidebar to-transparent transition-opacity duration-150 ${
              canScrollUp ? 'opacity-100' : 'opacity-0'
            }`}
          />
          <div
            aria-hidden="true"
            className={`pointer-events-none absolute inset-x-0 bottom-0 h-8 bg-linear-to-t from-sidebar to-transparent transition-opacity duration-150 ${
              canScrollDown ? 'opacity-100' : 'opacity-0'
            }`}
          />
        </div>

        <div>
          <Button
            variant="ghost"
            align="start"
            onClick={handleSignOut}
            leftIcon={
              <IconTile>
                <SignOutIcon className="size-[18px]" />
              </IconTile>
            }
            className="w-[177px] font-inter text-sidebar-text hover:text-white"
          >
            Sign Out
          </Button>
        </div>
      </aside>
    </>
  )
}
