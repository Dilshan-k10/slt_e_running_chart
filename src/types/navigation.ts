export interface NavLinkItem {
  type: 'link'
  label: string
  path: string
}

export interface NavGroup {
  type: 'group'
  label: string
  children: NavLinkItem[]
}

export type NavItem = NavLinkItem | NavGroup
