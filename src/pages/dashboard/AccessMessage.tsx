import type { ReactNode } from 'react'

export interface AccessMessageProps {
  title: string
  children: ReactNode
  role?: 'alert' | 'status'
}

export default function AccessMessage({ title, children, role = 'status' }: AccessMessageProps) {
  return (
    <section role={role} className="flex min-h-full flex-col items-center justify-center gap-3 p-6 text-center">
      <h1 className="font-jakarta text-2xl font-semibold text-sidebar">{title}</h1>
      <div className="max-w-md font-inter text-sm text-slate-600">{children}</div>
    </section>
  )
}
