import { getInitials } from '../../utils/getInitials'

export type UserBadgeTone = 'light' | 'dark'
export type UserBadgeCompact = 'never' | 'mobile' | 'always'

export interface UserBadgeProps {
  name: string
  serviceNumber: string
  tone?: UserBadgeTone
  compact?: UserBadgeCompact
  className?: string
}

const textVisibility: Record<UserBadgeCompact, string> = {
  never: 'flex',
  mobile: 'sr-only sm:not-sr-only sm:flex',
  always: 'sr-only',
}

const nameTone: Record<UserBadgeTone, string> = {
  light: 'text-sidebar',
  dark: 'text-white',
}

const serviceNumberTone: Record<UserBadgeTone, string> = {
  light: 'text-user-meta',
  dark: 'text-sidebar-text',
}

export default function UserBadge({
  name,
  serviceNumber,
  tone = 'light',
  compact = 'never',
  className = '',
}: UserBadgeProps) {
  return (
    <div className={`flex items-start gap-3 font-jakarta ${className}`}>
      <span
        aria-hidden="true"
        className="flex size-8 shrink-0 items-center justify-center rounded-full bg-avatar text-xs leading-4 font-bold text-white shadow-[0_1px_2px_0_rgb(0_0_0/0.05)]"
      >
        {getInitials(name)}
      </span>
      <div className={`min-w-0 flex-col ${textVisibility[compact]}`}>
        <span className={`whitespace-nowrap text-xs leading-[15px] font-semibold ${nameTone[tone]}`}>{name}</span>
        <span className={`whitespace-nowrap text-[10px] leading-4 font-normal ${serviceNumberTone[tone]}`}>
          <span className="sr-only">Service number </span>
          {serviceNumber}
        </span>
      </div>
    </div>
  )
}

export interface UserBadgeSkeletonProps {
  tone?: UserBadgeTone
  compact?: UserBadgeCompact
  className?: string
}

const skeletonTone: Record<UserBadgeTone, string> = {
  light: 'bg-slate-300/70',
  dark: 'bg-white/15',
}

const skeletonTextVisibility: Record<UserBadgeCompact, string> = {
  never: 'flex',
  mobile: 'hidden sm:flex',
  always: 'hidden',
}

export function UserBadgeSkeleton({ tone = 'light', compact = 'never', className = '' }: UserBadgeSkeletonProps) {
  return (
    <div role="status" className={`flex animate-pulse items-start gap-3 ${className}`}>
      <span className="sr-only">Loading user</span>
      <span aria-hidden="true" className={`size-8 shrink-0 rounded-full ${skeletonTone[tone]}`} />
      <div aria-hidden="true" className={`flex-col gap-1.5 pt-0.5 ${skeletonTextVisibility[compact]}`}>
        <span className={`h-2.5 w-28 rounded ${skeletonTone[tone]}`} />
        <span className={`h-2 w-12 rounded ${skeletonTone[tone]}`} />
      </div>
    </div>
  )
}
