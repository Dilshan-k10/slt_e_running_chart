import type { ApprovalStatus } from '../../types/dailyTrip'
import { APPROVAL_STATUS_LABELS } from '../../utils/approvalStatus'

export interface StatusBadgeProps {
  status: ApprovalStatus
  className?: string
}

const statusClasses: Record<ApprovalStatus, string> = {
  APPROVED: 'bg-success-soft text-success-text border-success-border',
  PENDING: 'bg-warning-soft text-warning-text border-warning-border',
  DISAPPROVED: 'bg-danger-soft text-danger-text border-danger-border',
}

export default function StatusBadge({ status, className = '' }: StatusBadgeProps) {
  const label = APPROVAL_STATUS_LABELS[status]
  const classes = statusClasses[status]
  return (
    <span
      className={`inline-flex h-6 items-center rounded border px-2.5 font-inter text-[11px] leading-4 font-bold whitespace-nowrap uppercase ${classes} ${className}`}
    >
      {label}
    </span>
  )
}
