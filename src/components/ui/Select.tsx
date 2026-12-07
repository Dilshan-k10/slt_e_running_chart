import type { SelectHTMLAttributes } from 'react'
import CaretDownIcon from './icons/CaretDownIcon'
import { fieldClasses, type FieldSize } from './fieldStyles'

export interface SelectOption {
  value: string
  label: string
}

export interface SelectProps
  extends Omit<SelectHTMLAttributes<HTMLSelectElement>, 'value' | 'onChange' | 'size' | 'children'> {
  value: string
  onChange: (value: string) => void
  options: readonly SelectOption[]
  placeholder?: string
  size?: FieldSize
  invalid?: boolean
}

export default function Select({
  value,
  onChange,
  options,
  placeholder,
  size = 'md',
  invalid = false,
  className = '',
  ...rest
}: SelectProps) {
  return (
    <div className={`relative ${className}`}>
      <select
        value={value}
        onChange={(event) => onChange(event.target.value)}
        aria-invalid={invalid || undefined}
        className={fieldClasses(size, invalid, `cursor-pointer appearance-none ${size === 'md' ? 'pr-10' : 'pr-7'}`)}
        {...rest}
      >
        {placeholder !== undefined && <option value="">{placeholder}</option>}
        {options.map((option) => (
          <option key={option.value} value={option.value}>
            {option.label}
          </option>
        ))}
      </select>
      <CaretDownIcon
        className={`pointer-events-none absolute top-1/2 size-2 -translate-y-1/2 text-label ${size === 'md' ? 'right-5' : 'right-3'}`}
      />
    </div>
  )
}
