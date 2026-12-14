import type { User } from '../../types/user'
import CurrentUserSlot from './CurrentUserSlot'

export interface TopBarProps {
  user: User | null
  isLoading: boolean
  error: Error | null
}

export default function TopBar({ user, isLoading, error }: TopBarProps) {
  return (
    <header className="hidden h-topbar shrink-0 items-start justify-end bg-content-bg pt-[19px] pr-[35px] pl-[42px] lg:flex">
      <CurrentUserSlot user={user} isLoading={isLoading} error={error} />
    </header>
  )
}
