import { Link, Navigate } from 'react-router'
import { filterNavItemsForUser, flattenNavLinks, sidebarMenu } from '../../config/sidebarMenu'
import { useCurrentUserContext } from '../../context/currentUserContext'
import AccessMessage from './AccessMessage'
import UserLoadError from './UserLoadError'

const isHelpPage = (path: string) => path.includes('/help/')

export default function DashboardIndexRedirect() {
  const { user, isLoading, error } = useCurrentUserContext()

  if (isLoading) return null

  if (error || !user) return <UserLoadError error={error} />

  const allowedPages = flattenNavLinks(filterNavItemsForUser(sidebarMenu, user))
  const firstWorkPage = allowedPages.find((page) => !isHelpPage(page.path))
  if (firstWorkPage) return <Navigate to={firstWorkPage.path} replace />

  const firstHelpPage = allowedPages[0]

  return (
    <AccessMessage title="No vehicles assigned">
      <p>
        No vehicles are assigned to you as an approving officer, executive officer or viewer, so there is nothing to
        approve or view yet.
      </p>
      {firstHelpPage && (
        <p className="mt-3">
          <Link to={firstHelpPage.path} className="font-semibold text-brand-green underline">
            Open the help pages
          </Link>
        </p>
      )}
    </AccessMessage>
  )
}
