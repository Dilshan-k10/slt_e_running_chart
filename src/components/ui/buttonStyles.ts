export type ButtonVariant = 'primary' | 'secondary' | 'ghost' | 'navy' | 'success' | 'success-outline' | 'success-soft' | 'danger-soft' | 'danger-outline'
export type ButtonSize = 'xs' | 'sm' | 'md' | 'lg' | 'icon' | 'compact' | 'tag'

export interface ButtonStyleOptions {
  variant?: ButtonVariant
  size?: ButtonSize
  align?: 'center' | 'start'
  fullWidth?: boolean
  className?: string
}

const variantClasses: Record<ButtonVariant, string> = {
  primary: 'bg-accent text-white shadow-sm hover:brightness-110 active:brightness-95',
  secondary: 'bg-white text-sidebar ring-1 ring-slate-300 ring-inset hover:bg-slate-50',
  ghost: 'bg-transparent hover:bg-current/10',
  navy: 'bg-navy text-white shadow-button hover:brightness-150 active:brightness-95',
  success: 'bg-success text-white shadow-chip hover:brightness-110 active:brightness-95',
  'success-outline': 'bg-card text-success ring-1 ring-success ring-inset hover:bg-success-soft',
  'success-soft': 'bg-success-soft text-success ring-1 ring-success-border ring-inset hover:brightness-105',
  'danger-soft': 'bg-danger-soft text-danger-text ring-1 ring-danger-border ring-inset hover:brightness-105',
  'danger-outline': 'bg-card text-danger ring-1 ring-danger ring-inset hover:bg-danger-faint',
}

const sizeClasses: Record<ButtonSize, string> = {
  xs: 'gap-1 rounded px-2.5 py-1 font-jakarta text-[11px] leading-4 font-bold uppercase',
  sm: 'gap-2 rounded-[10px] px-3 py-1.5 font-inter text-xs font-semibold',
  md: 'gap-3 rounded-xl px-3.5 py-2.5 font-inter text-sm font-semibold',
  lg: 'gap-3 rounded-xl px-5 py-3 font-inter text-base font-semibold',
  icon: 'size-10 rounded-xl font-inter font-semibold',
  compact: 'gap-2 rounded-lg py-[7px] pr-[13px] pl-[17px] font-jakarta text-xs leading-4 font-bold',
  tag: 'gap-1 rounded px-1.5 py-1 font-inter text-xs leading-4 font-medium whitespace-nowrap',
}

export function buttonClasses({
  variant = 'primary',
  size = 'md',
  align = 'center',
  fullWidth = false,
  className = '',
}: ButtonStyleOptions = {}): string {
  return [
    'inline-flex items-center border-0 no-underline transition-colors duration-150 cursor-pointer',
    'focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent',
    'disabled:pointer-events-none disabled:opacity-50 aria-disabled:pointer-events-none aria-disabled:opacity-50',
    align === 'center' ? 'justify-center' : 'justify-start text-left',
    fullWidth ? 'w-full' : '',
    variantClasses[variant],
    sizeClasses[size],
    className,
  ].join(' ')
}
