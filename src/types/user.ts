import type { Permission } from './permission'

export type AccessLevel = 'superUser' | 'administrator' | 'normalUser' | 'viewOnly'

export interface User {
  serviceNumber: string
  name: string
  accessLevel: AccessLevel
  permissions: Permission[]
}
