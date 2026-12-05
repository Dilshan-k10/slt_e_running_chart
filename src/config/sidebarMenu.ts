import { dashboardPath } from '../constants/routes'
import type { NavItem, NavLinkItem } from '../types/navigation'

const link = (label: string, segment: string): NavLinkItem => ({
  type: 'link',
  label,
  path: dashboardPath(segment),
})

export const sidebarMenu: NavItem[] = [
  {
    type: 'group',
    label: 'Approve Running Chart',
    children: [
      link('Approve Daily Trips', 'approve-running-chart/daily-trips'),
      link('Approve Monthly Trips', 'approve-running-chart/monthly-trips'),
      link('Manual Trip Info', 'approve-running-chart/manual-trip-info'),
      link('Approving Officers', 'approve-running-chart/approving-officers'),
      link('Remove Monthly Summary', 'approve-running-chart/remove-monthly-summary'),
    ],
  },
  link('View Running Chart', 'view-running-chart'),
  {
    type: 'group',
    label: 'Fuel Reconcile',
    children: [
      link('Balance in Tank', 'fuel-reconcile/balance-in-tank'),
      link('Fuel Pumps', 'fuel-reconcile/fuel-pumps'),
    ],
  },
  {
    type: 'group',
    label: 'Reports',
    children: [link('Monthly Summary Not Approved', 'reports/monthly-summary-not-approved')],
  },
  {
    type: 'group',
    label: 'Help & Workflows',
    children: [
      link('Process Summary', 'help/process-summary'),
      link('Vehicle Trip Details', 'help/vehicle-trip-details'),
      link('Fuel Pumps', 'help/fuel-pumps'),
      link('Monthly Summary', 'help/monthly-summary'),
      link('Restart e-Running Chart process after a Lapse', 'help/restart-after-lapse'),
    ],
  },
]

export const flattenNavLinks = (items: NavItem[]): NavLinkItem[] =>
  items.flatMap((item) => (item.type === 'group' ? item.children : [item]))
