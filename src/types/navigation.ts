import type { Permission } from './permission'

export interface NavLinkItem {
  type: 'link'
  label: string
  path: string
  requires: readonly Permission[]
}

export interface NavGroup {
  type: 'group'
  label: string
  children: NavLinkItem[]
}

export type NavItem = NavLinkItem | NavGroup
