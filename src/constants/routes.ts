export const ROUTES = {
  home: '/',
  login: '/login',
  dashboard: '/dashboard',
} as const

export const dashboardPath = (segment: string) => `${ROUTES.dashboard}/${segment}`

export const OVERLAY_DURATION_MS = 1500

export const DASHBOARD_SEGMENTS = {
  dailyTrips: 'approve-running-chart/daily-trips',
  monthlyTrips: 'approve-running-chart/monthly-trips',
  manualTrips: 'approve-running-chart/manual-trip-info',
  viewRunningChart: 'view-running-chart',
  balanceInTank: 'fuel-reconcile/balance-in-tank',
  fuelPumps: 'fuel-reconcile/fuel-pumps',
  approvingOfficers: 'approve-running-chart/approving-officers',
  removeMonthlySummary: 'approve-running-chart/remove-monthly-summary',
  monthlySummaryNotApproved: 'reports/monthly-summary-not-approved',
  helpVehicleTripDetails: 'help/vehicle-trip-details',
  helpMonthlySummary: 'help/monthly-summary',
  helpFuelPumps: 'help/fuel-pumps',
} as const

export const DAILY_TRIPS_PATH = dashboardPath(DASHBOARD_SEGMENTS.dailyTrips)

export const MONTHLY_TRIPS_PATH = dashboardPath(DASHBOARD_SEGMENTS.monthlyTrips)

export const MANUAL_TRIPS_PATH = dashboardPath(DASHBOARD_SEGMENTS.manualTrips)

export const VIEW_RUNNING_CHART_PATH = dashboardPath(DASHBOARD_SEGMENTS.viewRunningChart)
export const APPROVING_OFFICERS_PATH = dashboardPath(DASHBOARD_SEGMENTS.approvingOfficers)

export const BALANCE_IN_TANK_PATH = dashboardPath(DASHBOARD_SEGMENTS.balanceInTank)

export const REMOVE_MONTHLY_SUMMARY_PATH = dashboardPath(DASHBOARD_SEGMENTS.removeMonthlySummary)

export const MONTHLY_SUMMARY_NOT_APPROVED_PATH = dashboardPath(DASHBOARD_SEGMENTS.monthlySummaryNotApproved)

export const HELP_VEHICLE_TRIP_DETAILS_PATH = dashboardPath(DASHBOARD_SEGMENTS.helpVehicleTripDetails)

export const HELP_MONTHLY_SUMMARY_PATH = dashboardPath(DASHBOARD_SEGMENTS.helpMonthlySummary)

export const FUEL_PUMPS_PATH = dashboardPath(DASHBOARD_SEGMENTS.fuelPumps)

export const HELP_FUEL_PUMPS_PATH = dashboardPath(DASHBOARD_SEGMENTS.helpFuelPumps)

export const dailyTripsPath = (query?: { vehicleNo: string; month: string }) =>
  query ? `${DAILY_TRIPS_PATH}?${new URLSearchParams(query)}` : DAILY_TRIPS_PATH

export const tripInfoPath = (vehicleNo: string, date: string) =>
  `${DAILY_TRIPS_PATH}/${encodeURIComponent(vehicleNo)}/${date}`
