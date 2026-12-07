import type { ApprovalStatus } from '../../types/dailyTrip'

export interface StatusBadgeProps {
  status: ApprovalStatus
  className?: string
}

const statusStyles: Record<ApprovalStatus, { label: string; classes: string }> = {
  APPROVED: { label: 'Approved', classes: 'bg-success-soft text-success-text border-success-border' },
  PENDING: { label: 'Pending', classes: 'bg-warning-soft text-warning-text border-warning-border' },
  DISAPPROVED: { label: 'Disapproved', classes: 'bg-danger-soft text-danger-text border-danger-border' },
}

export default function StatusBadge({ status, className = '' }: StatusBadgeProps) {
  const { label, classes } = statusStyles[status]
  return (
    <span
      className={`inline-flex h-6 items-center rounded border px-2.5 font-inter text-[11px] leading-4 font-bold whitespace-nowrap uppercase ${classes} ${className}`}
    >
      {label}
    </span>
  )
}
