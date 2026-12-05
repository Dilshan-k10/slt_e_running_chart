import { createBrowserRouter, Navigate } from 'react-router'
import { flattenNavLinks, sidebarMenu } from './config/sidebarMenu'
import { ROUTES } from './constants/routes'
import DashboardLayout from './layouts/DashboardLayout'
import HomePage from './pages/HomePage'
import NotFoundPage from './pages/NotFoundPage'
import PlaceholderPage from './pages/dashboard/PlaceholderPage'

const dashboardPages = flattenNavLinks(sidebarMenu)

export const router = createBrowserRouter([
  { path: ROUTES.home, element: <HomePage /> },
  {
    path: ROUTES.dashboard,
    element: <DashboardLayout />,
    children: [
      { index: true, element: <Navigate to={dashboardPages[0].path} replace /> },
      ...dashboardPages.map((page) => ({
        path: page.path,
        element: <PlaceholderPage key={page.path} title={page.label} />,
      })),
    ],
  },
  { path: '*', element: <NotFoundPage /> },
])
