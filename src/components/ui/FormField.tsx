import type { ReactNode } from 'react'

export interface FormFieldProps {
  label: string
  htmlFor: string
  error?: string | null
  hint?: string
  className?: string
  children: ReactNode
}

export default function FormField({ label, htmlFor, error, hint, className = '', children }: FormFieldProps) {
  return (
    <div className={`flex min-w-0 flex-col gap-2.5 ${className}`}>
      <label
        htmlFor={htmlFor}
        className="font-inter text-[11px] leading-normal font-extrabold tracking-[0.5px] text-label uppercase"
      >
        {label}
      </label>
      {children}
      {error ? (
        <p role="alert" className="font-inter text-xs font-medium text-danger-text">
          {error}
        </p>
      ) : (
        hint && <p className="font-inter text-xs text-muted-text">{hint}</p>
      )}
    </div>
  )
}
