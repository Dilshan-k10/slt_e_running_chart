import type { ReactNode } from 'react'
import CloseIcon from './icons/CloseIcon'

export type AlertTone = 'success' | 'error' | 'info' | 'notice'

export interface AlertProps {
  tone: AlertTone
  children: ReactNode
  onDismiss?: () => void
}

const toneClasses: Record<AlertTone, string> = {
  success: 'bg-success-soft text-success-text ring-success-border',
  error: 'bg-danger-faint text-danger-text ring-danger-border',
  info: 'bg-warning-soft text-warning-text ring-warning-border',
  notice: 'bg-info-soft text-heading ring-info-border',
}

export default function Alert({ tone, children, onDismiss }: AlertProps) {
  return (
    <div
      role={tone === 'error' ? 'alert' : 'status'}
      className={`flex items-start gap-3 rounded-xl px-4 py-3 font-inter text-sm font-medium ring-1 ring-inset ${toneClasses[tone]}`}
    >
      <div className="min-w-0 flex-1">{children}</div>
      {onDismiss && (
        <button
          type="button"
          aria-label="Dismiss"
          onClick={onDismiss}
          className="-m-1 flex size-7 shrink-0 cursor-pointer items-center justify-center rounded-md border-0 bg-transparent text-current hover:bg-current/10"
        >
          <CloseIcon className="size-4" />
        </button>
      )}
    </div>
  )
}
