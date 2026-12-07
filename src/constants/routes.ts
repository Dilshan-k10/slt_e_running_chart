export const ROUTES = {
  home: '/',
  login: '/login',
  dashboard: '/dashboard',
} as const

export const dashboardPath = (segment: string) => `${ROUTES.dashboard}/${segment}`

export const OVERLAY_DURATION_MS = 1500

export const DASHBOARD_SEGMENTS = {
  dailyTrips: 'approve-running-chart/daily-trips',
  helpVehicleTripDetails: 'help/vehicle-trip-details',
} as const

export const DAILY_TRIPS_PATH = dashboardPath(DASHBOARD_SEGMENTS.dailyTrips)

export const HELP_VEHICLE_TRIP_DETAILS_PATH = dashboardPath(DASHBOARD_SEGMENTS.helpVehicleTripDetails)

export const dailyTripsPath = (query?: { vehicleNo: string; month: string }) =>
  query ? `${DAILY_TRIPS_PATH}?${new URLSearchParams(query)}` : DAILY_TRIPS_PATH

export const tripInfoPath = (vehicleNo: string, date: string) =>
  `${DAILY_TRIPS_PATH}/${encodeURIComponent(vehicleNo)}/${date}`
