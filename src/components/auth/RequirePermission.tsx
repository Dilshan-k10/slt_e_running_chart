import type { ReactNode } from 'react'
import { useCurrentUserContext } from '../../context/currentUserContext'
import AccessMessage from '../../pages/dashboard/AccessMessage'
import type { Permission } from '../../types/permission'
import { hasAnyPermission } from '../../utils/permissions'
import UserLoadError from '../../pages/dashboard/UserLoadError'

export interface RequirePermissionProps {
  anyOf: readonly Permission[]
  children: ReactNode
}

export default function RequirePermission({ anyOf, children }: RequirePermissionProps) {
  const { user, isLoading, error } = useCurrentUserContext()

  if (isLoading) return null

  if (error || !user) return <UserLoadError error={error} />

  if (!hasAnyPermission(user, anyOf)) {
    return (
      <AccessMessage title="No access" role="alert">
        You do not have permission to open this page.
      </AccessMessage>
    )
  }

  return children
}
