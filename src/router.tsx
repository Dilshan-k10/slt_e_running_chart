import type { ReactNode } from 'react'
import { createBrowserRouter } from 'react-router'
import RequireAuth from './auth/RequireAuth'
import RequirePermission from './components/auth/RequirePermission'
import { flattenNavLinks, sidebarMenu } from './config/sidebarMenu'
import {
  APPROVING_OFFICERS_PATH,
  BALANCE_IN_TANK_PATH,
  DAILY_TRIPS_PATH,
  FUEL_PUMPS_PATH,
  MANUAL_TRIPS_PATH,
  MONTHLY_SUMMARY_NOT_APPROVED_PATH,
  MONTHLY_TRIPS_PATH,
  REMOVE_MONTHLY_SUMMARY_PATH,
  ROUTES,
  VIEW_RUNNING_CHART_PATH,
} from './constants/routes'
import DashboardLayout from './layouts/DashboardLayout'
import HomePage from './pages/HomePage'
import LoginPage from './pages/LoginPage'
import NotFoundPage from './pages/NotFoundPage'
import DashboardIndexRedirect from './pages/dashboard/DashboardIndexRedirect'
import PlaceholderPage from './pages/dashboard/PlaceholderPage'
import ApprovingOfficersPage from './pages/dashboard/approve-running-chart/approving-officers/ApprovingOfficersPage'
import ApproveDailyTripsPage from './pages/dashboard/approve-running-chart/daily-trips/ApproveDailyTripsPage'
import TripInformationPage from './pages/dashboard/approve-running-chart/daily-trips/TripInformationPage'
import ManualTripInfoPage from './pages/dashboard/approve-running-chart/manual-trips/ManualTripInfoPage'
import ApproveMonthlyTripsPage from './pages/dashboard/approve-running-chart/monthly-trips/ApproveMonthlyTripsPage'
import BalanceInTankPage from './pages/dashboard/fuel-reconcile/balance-in-tank/BalanceInTankPage'
import ViewRunningChartPage from './pages/dashboard/view-running-chart/ViewRunningChartPage'
import FuelPumpsPage from './pages/dashboard/fuel-reconcile/fuel-pumps/FuelPumpsPage'
import RemoveMonthlySummaryPage from './pages/dashboard/approve-running-chart/remove-monthly-summary/RemoveMonthlySummaryPage'
import MonthlySummaryNotApprovedPage from './pages/dashboard/reports/monthly-summary-not-approved/MonthlySummaryNotApprovedPage'

const dashboardPages = flattenNavLinks(sidebarMenu)

const pageElements: Record<string, ReactNode> = {
  [DAILY_TRIPS_PATH]: <ApproveDailyTripsPage />,
  [MONTHLY_TRIPS_PATH]: <ApproveMonthlyTripsPage />,
  [MANUAL_TRIPS_PATH]: <ManualTripInfoPage />,
  [VIEW_RUNNING_CHART_PATH]: <ViewRunningChartPage />,
  [BALANCE_IN_TANK_PATH]: <BalanceInTankPage />,
  [FUEL_PUMPS_PATH]: <FuelPumpsPage />,
}

const requiresOf = (path: string) => dashboardPages.find((page) => page.path === path)?.requires ?? []

const explicitlyGuardedPaths = [
  APPROVING_OFFICERS_PATH,
  REMOVE_MONTHLY_SUMMARY_PATH,
  MONTHLY_SUMMARY_NOT_APPROVED_PATH,
]

const loopedPages = dashboardPages.filter((page) => !explicitlyGuardedPaths.includes(page.path))

export const router = createBrowserRouter([
  { path: ROUTES.home, element: <HomePage /> },
  { path: ROUTES.login, element: <LoginPage /> },
  {
    element: <RequireAuth />,
    children: [
      {
        path: ROUTES.dashboard,
        element: <DashboardLayout />,
        children: [
          { index: true, element: <DashboardIndexRedirect /> },
          ...loopedPages.map((page) => ({
            path: page.path,
            element: (
              <RequirePermission anyOf={page.requires}>
                {pageElements[page.path] ?? <PlaceholderPage />}
              </RequirePermission>
            ),
          })),
          {
            path: `${DAILY_TRIPS_PATH}/:vehicleNo/:date`,
            element: (
              <RequirePermission anyOf={requiresOf(DAILY_TRIPS_PATH)}>
                <TripInformationPage />
              </RequirePermission>
            ),
          },
          {
            path: APPROVING_OFFICERS_PATH,
            element: (
              <RequirePermission anyOf={requiresOf(APPROVING_OFFICERS_PATH)}>
                <ApprovingOfficersPage />
              </RequirePermission>
            ),
          },
          {
            path: REMOVE_MONTHLY_SUMMARY_PATH,
            element: (
              <RequirePermission anyOf={requiresOf(REMOVE_MONTHLY_SUMMARY_PATH)}>
                <RemoveMonthlySummaryPage />
              </RequirePermission>
            ),
          },
          {
            path: MONTHLY_SUMMARY_NOT_APPROVED_PATH,
            element: (
              <RequirePermission anyOf={requiresOf(MONTHLY_SUMMARY_NOT_APPROVED_PATH)}>
                <MonthlySummaryNotApprovedPage />
              </RequirePermission>
            ),
          },
        ],
      },
    ],
  },
  { path: '*', element: <NotFoundPage /> },
])
