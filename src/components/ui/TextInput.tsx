import type { InputHTMLAttributes, Ref } from 'react'
import { fieldClasses, fieldTextClasses, type FieldSize } from './fieldStyles'

export interface TextInputProps extends Omit<InputHTMLAttributes<HTMLInputElement>, 'size'> {
  size?: FieldSize
  invalid?: boolean
  bare?: boolean
  ref?: Ref<HTMLInputElement>
}

export default function TextInput({
  size = 'md',
  invalid = false,
  bare = false,
  type = 'text',
  className = '',
  ...rest
}: TextInputProps) {
  const classes = bare
    ? `block w-full min-w-0 border-0 bg-transparent px-4 outline-none placeholder:text-label/60 ${fieldTextClasses} ${className}`
    : fieldClasses(size, invalid, className)

  return <input type={type} aria-invalid={invalid || undefined} className={classes} {...rest} />
}
