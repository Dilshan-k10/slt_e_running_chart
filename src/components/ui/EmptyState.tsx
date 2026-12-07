import type { ReactNode } from 'react'

export interface EmptyStateProps {
  variant?: 'empty' | 'loading' | 'error'
  message: ReactNode
  action?: ReactNode
  align?: 'center' | 'start'
}

export default function EmptyState({ variant = 'empty', message, action, align = 'center' }: EmptyStateProps) {
  const centered = align === 'center'
  return (
    <div
      role={variant === 'error' ? 'alert' : 'status'}
      className={`flex flex-col gap-3 font-inter text-sm ${centered ? 'items-center py-10 text-center' : 'items-start py-2'} ${variant === 'error' ? 'text-danger-text' : 'text-body-text'}`}
    >
      <div className="flex items-center gap-3">
        {variant === 'loading' && (
          <span
            aria-hidden="true"
            className="size-5 animate-spin rounded-full border-2 border-field-border border-t-navy"
          />
        )}
        <p>{message}</p>
      </div>
      {action}
    </div>
  )
}
