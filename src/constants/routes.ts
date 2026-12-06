export const ROUTES = {
  home: '/',
  login: '/login',
  dashboard: '/dashboard',
} as const

export const dashboardPath = (segment: string) => `${ROUTES.dashboard}/${segment}`

export const OVERLAY_DURATION_MS = 1500
