import { useId } from 'react'
import { Navigate, useLocation, useNavigate } from 'react-router'
import { useAuth } from '../auth/authContext'
import { readReturnTo, toSafeReturnPath } from '../auth/returnTo'
import LoginCard from '../components/login/LoginCard'
import { ROUTES } from '../constants/routes'

export default function LoginPage() {
  const { status } = useAuth()
  const location = useLocation()
  const navigate = useNavigate()
  const titleId = useId()

  const from = toSafeReturnPath((location.state as { from?: unknown } | null)?.from)

  if (status === 'signedIn') return <Navigate to={readReturnTo() ?? from ?? ROUTES.dashboard} replace />

  return (
    <main
      aria-labelledby={titleId}
      className="flex h-full items-center justify-center overflow-y-auto bg-linear-to-br from-sidebar to-[#020c1b] p-3"
    >
      {status === 'loading' ? (
        <p role="status" className="font-inter text-sm text-sidebar-text">
          Checking your sign-in…
        </p>
      ) : (
        <div className="m-auto w-full max-w-[794px]">
          <LoginCard returnTo={from ?? ROUTES.dashboard} titleId={titleId} onClose={() => navigate(ROUTES.home)} />
        </div>
      )}
    </main>
  )
}
