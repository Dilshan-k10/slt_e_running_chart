export type FieldSize = 'md' | 'sm'

const sizeClasses: Record<FieldSize, string> = {
  md: 'h-9 rounded-xl pr-4 pl-9',
  sm: 'h-[30px] rounded-lg px-3',
}

export const capsLabelClasses = 'font-inter text-[11px] leading-normal font-extrabold tracking-[0.5px] text-label uppercase'

export const fieldTextClasses = 'font-jakarta text-xs leading-4 font-bold text-heading'

export function fieldClasses(size: FieldSize = 'md', invalid = false, className = ''): string {
  return [
    'block w-full min-w-0 border bg-field-bg shadow-field outline-none transition-colors',
    fieldTextClasses,
    'placeholder:text-label/60',
    'focus-visible:border-navy focus-visible:ring-2 focus-visible:ring-navy/15',
    'disabled:cursor-not-allowed disabled:opacity-60 read-only:cursor-default',
    invalid ? 'border-danger-text' : 'border-field-border',
    sizeClasses[size],
    className,
  ].join(' ')
}
