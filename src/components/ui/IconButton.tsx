import type { ReactNode } from 'react'
import Button, { type ButtonProps } from './Button'

export interface IconButtonProps
  extends Omit<ButtonProps, 'size' | 'leftIcon' | 'rightIcon' | 'children' | 'aria-label'> {
  label: string
  icon: ReactNode
}

export default function IconButton({ label, icon, variant = 'ghost', ...rest }: IconButtonProps) {
  return (
    <Button variant={variant} size="icon" aria-label={label} {...rest}>
      {icon}
    </Button>
  )
}
