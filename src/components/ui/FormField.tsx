import type { ReactNode } from 'react'

export type FormFieldLabelStyle = 'caps' | 'title'

export interface FormFieldProps {
  label: string
  htmlFor: string
  error?: string | null
  hint?: string
  labelHint?: string
  labelStyle?: FormFieldLabelStyle
  className?: string
  children: ReactNode
}

const labelClasses: Record<FormFieldLabelStyle, string> = {
  caps: 'font-inter text-[11px] leading-normal font-extrabold tracking-[0.5px] text-label uppercase',
  title: 'font-jakarta text-sm leading-tight font-bold text-heading',
}

const gapClasses: Record<FormFieldLabelStyle, string> = {
  caps: 'gap-2.5',
  title: 'gap-2',
}

export default function FormField({
  label,
  htmlFor,
  error,
  hint,
  labelHint,
  labelStyle = 'caps',
  className = '',
  children,
}: FormFieldProps) {
  return (
    <div className={`flex min-w-0 flex-col ${gapClasses[labelStyle]} ${className}`}>
      <label htmlFor={htmlFor} className="flex flex-col">
        <span className={labelClasses[labelStyle]}>{label}</span>
        {labelHint && <span className="font-jakarta text-[11px] leading-tight font-semibold text-label">{labelHint}</span>}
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
