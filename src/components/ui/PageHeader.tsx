import type { ReactNode } from 'react'
import { Link } from 'react-router'
import ArrowLeftIcon from './icons/ArrowLeftIcon'
import HelpCircleIcon from './icons/HelpCircleIcon'

export interface PageHeaderProps {
  title: string
  description?: ReactNode
  helpHref?: string
  helpLabel?: string
  backLink?: { to: string; label: string }
}

export default function PageHeader({ title, description, helpHref, helpLabel = 'Help', backLink }: PageHeaderProps) {
  return (
    <header className="flex flex-col gap-2">
      {backLink && (
        <Link
          to={backLink.to}
          className="inline-flex w-fit items-center gap-1.5 rounded-md font-inter text-xs font-semibold text-heading no-underline hover:underline focus-visible:outline-2 focus-visible:outline-accent"
        >
          <ArrowLeftIcon className="size-3.5" />
          {backLink.label}
        </Link>
      )}
      <div className="flex items-start justify-between gap-4">
        <h1 className="font-inter text-base leading-5 font-bold text-heading">{title}</h1>
        {helpHref && (
          <Link
            to={helpHref}
            aria-label={helpLabel}
            title={helpLabel}
            className="-mr-1.5 shrink-0 rounded-full text-accent transition-transform hover:scale-105 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
          >
            <HelpCircleIcon className="size-[25px]" />
          </Link>
        )}
      </div>
      {description && <p className="font-inter text-xs text-body-text">{description}</p>}
    </header>
  )
}
