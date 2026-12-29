import type { InputHTMLAttributes, Ref } from 'react'
import { fieldClasses, fieldTextClasses, type FieldSize } from './fieldStyles'

export interface TextInputProps extends Omit<InputHTMLAttributes<HTMLInputElement>, 'size'> {
  size?: FieldSize
  invalid?: boolean
  bare?: boolean
  suffix?: string
  ref?: Ref<HTMLInputElement>
}

export default function TextInput({
  size = 'md',
  invalid = false,
  bare = false,
  suffix,
  type = 'text',
  className = '',
  ...rest
}: TextInputProps) {
  const classes = bare
    ? `block w-full min-w-0 border-0 bg-transparent px-4 outline-none placeholder:text-label/60 ${fieldTextClasses} ${className}`
    : fieldClasses(size, invalid, suffix ? `flex-1 rounded-r-none ${className}` : className)

  const input = <input type={type} aria-invalid={invalid || undefined} className={classes} {...rest} />
  if (!suffix) return input

  return (
    <div className="flex min-w-0">
      {input}
      <span
        aria-hidden="true"
        className={[
          'flex shrink-0 items-center border border-l-0 bg-table-head px-3.5 font-jakarta text-xs leading-4 font-bold text-label',
          size === 'sm' ? 'rounded-r-lg' : 'rounded-r-xl',
          invalid ? 'border-danger-text' : 'border-field-border',
        ].join(' ')}
      >
        {suffix}
      </span>
    </div>
  )
}
