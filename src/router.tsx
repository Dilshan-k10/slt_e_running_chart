import { createBrowserRouter } from 'react-router'
import RequireAuth from './auth/RequireAuth'
import RequirePermission from './components/auth/RequirePermission'
import { flattenNavLinks, sidebarMenu } from './config/sidebarMenu'
import { ROUTES } from './constants/routes'
import DashboardLayout from './layouts/DashboardLayout'
import HomePage from './pages/HomePage'
import LoginPage from './pages/LoginPage'
import NotFoundPage from './pages/NotFoundPage'
import DashboardIndexRedirect from './pages/dashboard/DashboardIndexRedirect'
import PlaceholderPage from './pages/dashboard/PlaceholderPage'

const dashboardPages = flattenNavLinks(sidebarMenu)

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
          ...dashboardPages.map((page) => ({
            path: page.path,
            element: (
              <RequirePermission anyOf={page.requires}>
                <PlaceholderPage />
              </RequirePermission>
            ),
          })),
        ],
      },
    ],
  },
  { path: '*', element: <NotFoundPage /> },
])
