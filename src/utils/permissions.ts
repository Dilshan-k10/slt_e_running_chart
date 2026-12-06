import type { Permission } from '../types/permission'
import type { User } from '../types/user'

export const hasAnyPermission = (user: User | null, required: readonly Permission[]): boolean =>
  user !== null && required.some((permission) => user.permissions.includes(permission))
