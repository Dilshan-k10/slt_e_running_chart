export const PERMISSIONS = [
  'approveDailyTrips',
  'approveMonthlyTrips',
  'manualTrips',
  'removeTripData',
  'removeMonthlySummary',
  'fuelReconcile',
  'viewRunningChart',
  'viewApprovingOfficers',
  'viewReports',
  'statusReport',
  'manageUsers',
  'viewHelp',
] as const

export type Permission = (typeof PERMISSIONS)[number]
