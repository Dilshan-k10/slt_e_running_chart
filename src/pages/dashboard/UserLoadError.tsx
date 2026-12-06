import { useLocation } from 'react-router'
import { useAuth } from '../../auth/authContext'
import Button from '../../components/ui/Button'
import { ApiError } from '../../services/apiClient'
import AccessMessage from './AccessMessage'

export default function UserLoadError({ error }: { error: Error | null }) {
  const { signInAgain, signOut } = useAuth()
  const location = useLocation()
  const status = error instanceof ApiError ? error.status : null

  if (status === 401) {
    return (
      <AccessMessage title="Please sign in again" role="alert">
        <p>Your session has expired or your account wasn't recognised.</p>
        <Button className="mt-4" onClick={() => signInAgain(`${location.pathname}${location.search}`)}>
          Sign in again
        </Button>
      </AccessMessage>
    )
  }

  if (status === 403) {
    return (
      <AccessMessage title="No access to e-Running Chart" role="alert">
        <p>Your account doesn't have access to e-Running Chart. Contact the system administrator.</p>
        <Button
          variant="secondary"
          className="mt-4"
          onClick={signOut}
        >
          Sign out
        </Button>
      </AccessMessage>
    )
  }

  return (
    <AccessMessage title="Could not load your access" role="alert">
      {error?.message ?? 'Your user details are not available. Please try again later.'}
    </AccessMessage>
  )
}
