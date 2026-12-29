import type { ReactNode } from 'react'
import { capsLabelClasses } from './fieldStyles'

export type FormFieldLabelStyle = 'caps' | 'title' | 'plain'
export type FormFieldLayout = 'stacked' | 'inline'
export type FormFieldHintTone = 'muted' | 'success'

export interface FormFieldProps {
  label: string
  htmlFor: string
  error?: string | null
  hint?: string
  labelHint?: string
  labelStyle?: FormFieldLabelStyle
  layout?: FormFieldLayout
  hintTone?: FormFieldHintTone
  hintAlign?: 'start' | 'end'
  className?: string
  children: ReactNode
}

const labelClasses: Record<FormFieldLabelStyle, string> = {
  caps: capsLabelClasses,
  title: 'font-jakarta text-sm leading-tight font-bold text-heading',
  plain: 'font-inter text-[13px] leading-4 text-body-text',
}

const gapClasses: Record<FormFieldLabelStyle, string> = {
  caps: 'gap-2.5',
  title: 'gap-2',
  plain: 'gap-2',
}

const hintClasses: Record<FormFieldHintTone, string> = {
  muted: 'text-muted-text',
  success: 'text-success-strong',
}

export default function FormField({
  label,
  htmlFor,
  error,
  hint,
  labelHint,
  labelStyle = 'caps',
  layout = 'stacked',
  hintTone = 'muted',
  hintAlign = 'start',
  className = '',
  children,
}: FormFieldProps) {
  const inline = layout === 'inline'

  const control = (
    <>
      {children}
      {error ? (
        <p role="alert" className="font-inter text-xs font-medium text-danger-text">
          {error}
        </p>
      ) : (
        hint && (
          <p
            className={`font-inter text-xs ${hintClasses[hintTone]} ${hintAlign === 'end' ? 'self-end text-right sm:whitespace-nowrap' : ''}`}
          >
            {hint}
          </p>
        )
      )}
    </>
  )

  return (
    <div
      className={`flex min-w-0 flex-col ${gapClasses[labelStyle]} ${inline ? 'sm:grid sm:grid-cols-2 sm:items-start sm:gap-x-4' : ''} ${className}`}
    >
      <label htmlFor={htmlFor} className={`flex flex-col ${inline ? 'sm:pt-2.5' : ''}`}>
        <span className={labelClasses[labelStyle]}>{label}</span>
        {labelHint && <span className="font-jakarta text-[11px] leading-tight font-semibold text-label">{labelHint}</span>}
      </label>
      {inline ? <div className="flex min-w-0 flex-col gap-2">{control}</div> : control}
    </div>
  )
}
