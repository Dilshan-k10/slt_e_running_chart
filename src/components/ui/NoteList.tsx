import type { ReactNode } from 'react'

export interface NoteListProps {
  items: readonly ReactNode[]
  className?: string
}

export default function NoteList({ items, className = '' }: NoteListProps) {
  return (
    <ul className={`m-0 flex list-none flex-col gap-2.5 pl-0 font-inter text-xs leading-5 text-heading ${className}`}>
      {items.map((item, index) => (
        <li
          key={index}
          className="relative pl-[18px] before:absolute before:top-[7px] before:left-0 before:size-1.5 before:rounded-full before:bg-navy before:content-['']"
        >
          {item}
        </li>
      ))}
    </ul>
  )
}
