import { Navigate, Outlet, useLocation } from 'react-router'
import { ROUTES } from '../constants/routes'
import { useAuth } from './authContext'

export default function RequireAuth() {
  const { status } = useAuth()
  const location = useLocation()

  if (status === 'loading') {
    return (
      <div role="status" className="flex h-full items-center justify-center bg-sidebar font-inter text-sm text-sidebar-text">
        Checking your sign-in…
      </div>
    )
  }

  if (status === 'signedOut') {
    const from = `${location.pathname}${location.search}${location.hash}`
    return <Navigate to={ROUTES.login} replace state={{ from }} />
  }

  return <Outlet />
}
