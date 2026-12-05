import type { User } from '../../types/user'
import UserBadge, { UserBadgeSkeleton, type UserBadgeCompact, type UserBadgeTone } from './UserBadge'

export interface CurrentUserSlotProps {
  user: User | null
  isLoading: boolean
  error: Error | null
  tone?: UserBadgeTone
  compact?: UserBadgeCompact
}

export default function CurrentUserSlot({ user, isLoading, error, tone = 'light', compact = 'never' }: CurrentUserSlotProps) {
  if (isLoading) return <UserBadgeSkeleton tone={tone} compact={compact} />

  if (error || !user) {
    return (
      <span
        role="alert"
        title={error?.message}
        className={`font-jakarta text-xs ${tone === 'dark' ? 'text-sidebar-text' : 'text-slate-500'}`}
      >
        User unavailable
      </span>
    )
  }

  return <UserBadge name={user.name} serviceNumber={user.serviceNumber} tone={tone} compact={compact} />
}
