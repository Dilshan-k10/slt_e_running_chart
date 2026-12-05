import type { ButtonHTMLAttributes, ReactNode, Ref } from 'react'

export type ButtonVariant = 'primary' | 'secondary' | 'ghost'
export type ButtonSize = 'sm' | 'md' | 'lg' | 'icon'

export interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: ButtonVariant
  size?: ButtonSize
  align?: 'center' | 'start'
  fullWidth?: boolean
  leftIcon?: ReactNode
  rightIcon?: ReactNode
  ref?: Ref<HTMLButtonElement>
}

const variantClasses: Record<ButtonVariant, string> = {
  primary: 'bg-accent text-white shadow-sm hover:brightness-110 active:brightness-95',
  secondary: 'bg-white text-sidebar ring-1 ring-slate-300 ring-inset hover:bg-slate-50',
  ghost: 'bg-transparent hover:bg-current/10',
}

const sizeClasses: Record<ButtonSize, string> = {
  sm: 'gap-2 rounded-[10px] px-3 py-1.5 text-xs',
  md: 'gap-3 rounded-xl px-3.5 py-2.5 text-sm',
  lg: 'gap-3 rounded-xl px-5 py-3 text-base',
  icon: 'size-10 rounded-xl',
}

export default function Button({
  variant = 'primary',
  size = 'md',
  align = 'center',
  fullWidth = false,
  leftIcon,
  rightIcon,
  type = 'button',
  className = '',
  children,
  ...rest
}: ButtonProps) {
  const classes = [
    'inline-flex items-center border-0 font-semibold transition-colors duration-150 cursor-pointer',
    'focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent',
    'disabled:pointer-events-none disabled:opacity-50',
    align === 'center' ? 'justify-center' : 'justify-start text-left',
    fullWidth ? 'w-full' : '',
    variantClasses[variant],
    sizeClasses[size],
    className,
  ].join(' ')

  return (
    <button type={type} className={classes} {...rest}>
      {leftIcon}
      {children}
      {rightIcon}
    </button>
  )
}
