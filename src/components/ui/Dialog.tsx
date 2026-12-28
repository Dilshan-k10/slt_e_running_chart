import { useEffect, useId, useRef, type ReactNode } from 'react'
import CloseIcon from './icons/CloseIcon'

export type DialogVariant = 'default' | 'banner'
export type DialogSize = 'md' | 'lg'

export interface DialogProps {
  open: boolean
  onClose: () => void
  title: string
  children: ReactNode
  footer?: ReactNode
  dismissible?: boolean
  variant?: DialogVariant
  size?: DialogSize
  compact?: boolean
}

const sizeClasses: Record<DialogSize, string> = {
  md: 'w-[min(92vw,30rem)]',
  lg: 'w-[min(94vw,56rem)]',
}

export default function Dialog({
  open,
  onClose,
  title,
  children,
  footer,
  dismissible = true,
  variant = 'default',
  size = 'md',
  compact = false,
}: DialogProps) {
  const ref = useRef<HTMLDialogElement>(null)
  const titleId = useId()
  const banner = variant === 'banner'

  useEffect(() => {
    const dialog = ref.current
    if (!dialog) return
    if (open && !dialog.open) dialog.showModal()
    if (!open && dialog.open) dialog.close()
  }, [open])

  const closeButton = dismissible && (
    <button
      type="button"
      aria-label="Close"
      onClick={onClose}
      className={
        banner
          ? 'flex size-8 shrink-0 cursor-pointer items-center justify-center rounded-lg border-0 bg-transparent text-white hover:bg-white/10'
          : '-m-1 flex size-8 shrink-0 cursor-pointer items-center justify-center rounded-lg border-0 bg-transparent text-label hover:bg-table-head'
      }
    >
      <CloseIcon className={banner ? 'size-6' : 'size-5'} />
    </button>
  )

  return (
    <dialog
      ref={ref}
      aria-labelledby={titleId}
      onCancel={(event) => {
        event.preventDefault()
        if (dismissible) onClose()
      }}
      onClick={(event) => {
        if (dismissible && event.target === event.currentTarget) onClose()
      }}
      className={`m-auto max-h-[92dvh] overflow-y-auto ${sizeClasses[size]} border-0 bg-card p-0 font-inter text-slate-900 shadow-2xl backdrop:bg-navy/50 ${banner ? 'rounded-none' : 'rounded-2xl'}`}
    >
      {banner ? (
        <>
          <div className="sticky top-0 z-10 flex items-center justify-between gap-4 bg-navy px-5 py-3.5 sm:px-7">
            <h2 id={titleId} className="font-jakarta text-lg font-bold text-white">
              {title}
            </h2>
            {closeButton}
          </div>
          <div className={`flex flex-col gap-6 px-5 sm:px-14 ${compact ? 'py-5' : 'py-6 sm:py-8'}`}>
            <div className="text-sm text-body-text">{children}</div>
            {footer && <div className="flex flex-col-reverse gap-2 sm:flex-row sm:justify-start sm:gap-5">{footer}</div>}
          </div>
        </>
      ) : (
        <div className={`flex flex-col gap-4 p-5 ${compact ? '' : 'sm:p-6'}`}>
          <div className="flex items-start justify-between gap-4">
            <h2 id={titleId} className="text-lg font-bold text-heading">
              {title}
            </h2>
            {closeButton}
          </div>
          <div className="text-sm text-body-text">{children}</div>
          {footer && <div className="flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">{footer}</div>}
        </div>
      )}
    </dialog>
  )
}
