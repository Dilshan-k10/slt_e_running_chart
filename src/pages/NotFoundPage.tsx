import { useNavigate } from 'react-router'
import Button from '../components/ui/Button'
import { ROUTES } from '../constants/routes'

export default function NotFoundPage() {
  const navigate = useNavigate()

  return (
    <main className="flex h-full flex-col items-center justify-center gap-6 bg-sidebar p-6 text-center font-inter text-white">
      <h1 className="font-jakarta text-3xl font-semibold">Page not found</h1>
      <p className="text-sidebar-muted">The page you are looking for does not exist.</p>
      <Button onClick={() => navigate(ROUTES.home)}>Back to home</Button>
    </main>
  )
}
