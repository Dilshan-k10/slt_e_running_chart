import type { Feature } from '../types/feature'

/** The six glass cards in the home page feature strip, in display order. */
export const FEATURES: readonly Feature[] = [
  { id: 'vehicle-trip-records', title: 'Vehicle & Trip Records', icon: 'vehicle' },
  { id: 'daily-trip-review', title: 'Daily Trip Review', icon: 'location' },
  { id: 'approval-process', title: 'Approval Process', icon: 'shield' },
  { id: 'monthly-summary', title: 'Monthly Summary', icon: 'calendar' },
  { id: 'fuel-reconciliation', title: 'Fuel Reconciliation', icon: 'fuel' },
  { id: 'reports', title: 'Reports', icon: 'report' },
]
