import { useCallback, useState } from 'react'
import { Outlet } from 'react-router'
import MobileTopBar from '../components/layout/MobileTopBar'
import Sidebar from '../components/layout/Sidebar'

export default function DashboardLayout() {
  const [menuOpen, setMenuOpen] = useState(false)
  const closeMenu = useCallback(() => setMenuOpen(false), [])

  return (
    <div className="flex h-full bg-slate-100 font-inter text-slate-900">
      <Sidebar open={menuOpen} onClose={closeMenu} />
      <div className="flex min-w-0 flex-1 flex-col">
        <MobileTopBar menuOpen={menuOpen} onMenuClick={() => setMenuOpen(true)} />
        <main className="flex-1 overflow-y-auto">
          <Outlet />
        </main>
      </div>
    </div>
  )
}
