import { useCallback, useEffect, useLayoutEffect, useMemo, useRef, useState, type ReactNode } from 'react'
import { createPortal } from 'react-dom'
import CheckIcon from './icons/CheckIcon'
import CloseIcon from './icons/CloseIcon'
import { ToastContext, type ToastApi, type ToastTone } from './useToast'

const AUTO_CLOSE_MS = 4000
const EXIT_MS = 200
const MAX_TOASTS = 3

const SUPPORTS_POPOVER = typeof HTMLElement !== 'undefined' && 'showPopover' in HTMLElement.prototype

interface ToastEntry {
  id: number
  tone: ToastTone
  message: string
  closing: boolean
}

const barClasses: Record<ToastTone, string> = {
  success: 'bg-success',
  error: 'bg-danger-text',
  info: 'bg-navy',
}

function InfoGlyph({ className }: { className: string }) {
  return (
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true" className={className}>
      <path d="M12 11v7" stroke="currentColor" strokeWidth={3} strokeLinecap="round" />
      <circle cx="12" cy="6.5" r="1.75" fill="currentColor" />
    </svg>
  )
}

function ToastIcon({ tone }: { tone: ToastTone }) {
  const glyph = {
    success: <CheckIcon className="size-3.5" />,
    error: <CloseIcon className="size-3" />,
    info: <InfoGlyph className="size-3.5" />,
  }[tone]
  return (
    <span
      aria-hidden="true"
      className={`mt-3 ml-3 flex size-5 shrink-0 items-center justify-center rounded-full text-card ${barClasses[tone]}`}
    >
      {glyph}
    </span>
  )
}

interface ToastItemProps {
  toast: ToastEntry
  onDismiss: (id: number) => void
}

function ToastItem({ toast, onDismiss }: ToastItemProps) {
  const { id, tone, message, closing } = toast
  const autoClose = tone !== 'error'
  const remaining = useRef(AUTO_CLOSE_MS)
  const startedAt = useRef(0)
  const timer = useRef<number | undefined>(undefined)
  const paused = useRef(false)

  const resume = useCallback(() => {
    if (!autoClose || closing) return
    paused.current = false
    startedAt.current = Date.now()
    window.clearTimeout(timer.current)
    timer.current = window.setTimeout(() => onDismiss(id), remaining.current)
  }, [autoClose, closing, id, onDismiss])

  const pause = () => {
    if (!autoClose || paused.current) return
    paused.current = true
    window.clearTimeout(timer.current)
    remaining.current -= Date.now() - startedAt.current
  }

  useEffect(() => {
    resume()
    return () => window.clearTimeout(timer.current)
  }, [resume])

  return (
    <div
      role={tone === 'error' ? 'alert' : 'status'}
      aria-live={tone === 'error' ? 'assertive' : 'polite'}
      onMouseEnter={pause}
      onMouseLeave={resume}
      onFocus={pause}
      onBlur={resume}
      className={`pointer-events-auto flex overflow-hidden rounded-xl border border-table-border bg-card shadow-toast ${
        closing
          ? 'motion-safe:animate-toast-out motion-reduce:animate-toast-fade-out!'
          : 'motion-safe:animate-toast-in motion-reduce:animate-toast-fade-in!'
      }`}
    >
      <span aria-hidden="true" className={`w-1 shrink-0 ${barClasses[tone]}`} />
      <ToastIcon tone={tone} />
      <p className="m-0 min-w-0 flex-1 py-3 pl-2.5 font-inter text-sm leading-5 font-medium break-words text-body-text">
        {message}
      </p>
      <button
        type="button"
        aria-label="Dismiss notification"
        onClick={() => onDismiss(id)}
        className="m-1.5 flex size-7 shrink-0 cursor-pointer items-center justify-center rounded-md border-0 bg-transparent text-muted-text hover:bg-table-head hover:text-heading focus-visible:outline-2 focus-visible:outline-accent"
      >
        <CloseIcon className="size-4" />
      </button>
    </div>
  )
}

export function ToastProvider({ children }: { children: ReactNode }) {
  const [toasts, setToasts] = useState<ToastEntry[]>([])
  const nextId = useRef(0)
  const exitTimers = useRef(new Map<number, number>())
  const viewportRef = useRef<HTMLDivElement>(null)
  const shownId = useRef(0)
  const newestId = toasts[0]?.id

  const dismiss = useCallback((id: number) => {
    if (exitTimers.current.has(id)) return
    setToasts((current) => current.map((toast) => (toast.id === id ? { ...toast, closing: true } : toast)))
    exitTimers.current.set(
      id,
      window.setTimeout(() => {
        exitTimers.current.delete(id)
        setToasts((current) => current.filter((toast) => toast.id !== id))
      }, EXIT_MS),
    )
  }, [])

  useEffect(() => {
    for (const [id, timer] of exitTimers.current) {
      if (!toasts.some((toast) => toast.id === id)) {
        window.clearTimeout(timer)
        exitTimers.current.delete(id)
      }
    }
  }, [toasts])

  useEffect(() => {
    const timers = exitTimers.current
    return () => {
      timers.forEach((timer) => window.clearTimeout(timer))
      timers.clear()
    }
  }, [])

  useLayoutEffect(() => {
    const viewport = viewportRef.current
    if (!viewport || !SUPPORTS_POPOVER) return
    const open = viewport.matches(':popover-open')
    if (newestId === undefined) {
      if (open) viewport.hidePopover()
      return
    }
    const added = newestId > shownId.current
    shownId.current = Math.max(shownId.current, newestId)
    if (open && (!added || !document.querySelector('dialog:modal'))) return
    if (open) viewport.hidePopover()
    viewport.showPopover()
  }, [newestId])

  const show = useCallback((tone: ToastTone, message: string) => {
    const id = ++nextId.current
    setToasts((current) => [{ id, tone, message, closing: false }, ...current].slice(0, MAX_TOASTS))
    return id
  }, [])

  const api = useMemo<ToastApi>(
    () => ({
      success: (message) => show('success', message),
      error: (message) => show('error', message),
      info: (message) => show('info', message),
      dismiss,
    }),
    [show, dismiss],
  )

  return (
    <ToastContext value={api}>
      {children}
      {createPortal(
        <div
          ref={viewportRef}
          popover={SUPPORTS_POPOVER ? 'manual' : undefined}
          className="pointer-events-none fixed inset-x-4 top-16 bottom-auto z-50 m-0 flex h-auto w-auto flex-col gap-2 overflow-visible border-0 bg-transparent p-0 text-inherit lg:inset-x-auto lg:top-[calc(var(--spacing-topbar)+8px)] lg:right-[35px] lg:w-96"
        >
          {toasts.map((toast) => (
            <ToastItem key={toast.id} toast={toast} onDismiss={dismiss} />
          ))}
        </div>,
        document.body,
      )}
    </ToastContext>
  )
}
