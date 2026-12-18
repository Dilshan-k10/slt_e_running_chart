import { lazy, Suspense, useCallback, useState } from 'react'
import { Outlet } from 'react-router'
import CurrentUserSlot from '../components/layout/CurrentUserSlot'
import MobileTopBar from '../components/layout/MobileTopBar'
import Sidebar from '../components/layout/Sidebar'
import TopBar from '../components/layout/TopBar'
import { ToastProvider } from '../components/ui/Toast'
import { MOCK_MODE_ENABLED } from '../config/mockMode'
import CurrentUserProvider from '../context/CurrentUserProvider'
import { useCurrentUserContext } from '../context/currentUserContext'

const MockUserSwitcher =
  import.meta.env.DEV && MOCK_MODE_ENABLED ? lazy(() => import('../components/dev/MockUserSwitcher')) : null

export default function DashboardLayout() {
  return (
    <CurrentUserProvider>
      <ToastProvider>
        <DashboardShell />
      </ToastProvider>
    </CurrentUserProvider>
  )
}

function DashboardShell() {
  const [menuOpen, setMenuOpen] = useState(false)
  const closeMenu = useCallback(() => setMenuOpen(false), [])
  const { user, isLoading, error } = useCurrentUserContext()

  return (
    <div className="flex h-full bg-content-bg font-inter text-slate-900">
      <Sidebar open={menuOpen} onClose={closeMenu} />
      <div className="flex min-w-0 flex-1 flex-col">
        <MobileTopBar
          menuOpen={menuOpen}
          onMenuClick={() => setMenuOpen(true)}
          userSlot={<CurrentUserSlot user={user} isLoading={isLoading} error={error} tone="dark" compact="mobile" />}
        />
        <TopBar user={user} isLoading={isLoading} error={error} />
        <main className="flex-1 overflow-y-auto bg-content-bg p-4 sm:p-6 sm:pt-5 lg:pt-[18px] lg:pr-[35px] lg:pb-[35px] lg:pl-[42px]">
          <Outlet />
        </main>
      </div>
      {MockUserSwitcher && (
        <Suspense fallback={null}>
          <MockUserSwitcher />
        </Suspense>
      )}
    </div>
  )
}
