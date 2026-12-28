import { DASHBOARD_SEGMENTS, dashboardPath } from '../constants/routes'
import type { NavItem, NavLinkItem } from '../types/navigation'
import type { Permission } from '../types/permission'
import type { User } from '../types/user'
import { hasAnyPermission } from '../utils/permissions'

const link = (label: string, segment: string, ...requires: Permission[]): NavLinkItem => ({
  type: 'link',
  label,
  path: dashboardPath(segment),
  requires,
})

export const sidebarMenu: NavItem[] = [
  {
    type: 'group',
    label: 'Approve Running Chart',
    children: [
      link('Approve Daily Trips', DASHBOARD_SEGMENTS.dailyTrips, 'approveDailyTrips', 'removeTripData'),
      link('Approve Monthly Trips', DASHBOARD_SEGMENTS.monthlyTrips, 'approveMonthlyTrips', 'removeMonthlySummary'),
      link('Manual Trip Info', 'approve-running-chart/manual-trip-info', 'manualTrips'),
      link('Approving Officers', DASHBOARD_SEGMENTS.approvingOfficers, 'viewApprovingOfficers'),
      link('Remove Monthly Summary', DASHBOARD_SEGMENTS.removeMonthlySummary, 'removeMonthlySummary'),
    ],
  },
  link('View Running Chart', DASHBOARD_SEGMENTS.viewRunningChart, 'viewRunningChart'),
  {
    type: 'group',
    label: 'Fuel Reconcile',
    children: [
      link('Balance in Tank', 'fuel-reconcile/balance-in-tank', 'fuelReconcile'),
      link('Fuel Pumps', DASHBOARD_SEGMENTS.fuelPumps, 'fuelReconcile'),
    ],
  },
  {
    type: 'group',
    label: 'Reports',
    children: [
      link('Monthly Summary Not Approved', DASHBOARD_SEGMENTS.monthlySummaryNotApproved, 'viewReports'),
      link('Status Report', 'reports/status-report', 'statusReport'),
    ],
  },
  {
    type: 'group',
    label: 'Administration',
    children: [link('Users', 'administration/users', 'manageUsers')],
  },
  {
    type: 'group',
    label: 'Help & Workflows',
    children: [
      link('Process Summary', 'help/process-summary', 'viewHelp'),
      link('Vehicle Trip Details', DASHBOARD_SEGMENTS.helpVehicleTripDetails, 'viewHelp'),
      link('Fuel Pumps', DASHBOARD_SEGMENTS.helpFuelPumps, 'viewHelp'),
      link('Monthly Summary', DASHBOARD_SEGMENTS.helpMonthlySummary, 'viewHelp'),
      link('Restart e-Running Chart process after a Lapse', 'help/restart-after-lapse', 'viewHelp'),
    ],
  },
]

export const flattenNavLinks = (items: NavItem[]): NavLinkItem[] =>
  items.flatMap((item) => (item.type === 'group' ? item.children : [item]))

export const filterNavItemsForUser = (items: NavItem[], user: User | null): NavItem[] =>
  items.flatMap((item): NavItem[] => {
    if (item.type === 'link') return hasAnyPermission(user, item.requires) ? [item] : []
    const children = item.children.filter((child) => hasAnyPermission(user, child.requires))
    return children.length > 0 ? [{ ...item, children }] : []
  })
