import type { HTMLAttributes } from 'react'

export type CardPadding = 'default' | 'table' | 'strip' | 'none'

export interface CardProps extends HTMLAttributes<HTMLElement> {
  padding?: CardPadding
}

const paddingClasses: Record<CardPadding, string> = {
  default: 'px-4 pt-[13px] pb-[17px] sm:px-[21px]',
  table: 'px-4 py-5 sm:px-[41px]',
  strip: 'px-4 pt-3.5 pb-4 sm:px-[26px]',
  none: '',
}

export default function Card({ padding = 'default', className = '', ...rest }: CardProps) {
  return <section className={`min-w-0 rounded-card bg-card ${paddingClasses[padding]} ${className}`} {...rest} />
}
