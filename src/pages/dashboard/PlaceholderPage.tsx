import { useLocation } from 'react-router'

export interface PlaceholderPageProps {
  title: string
}

export default function PlaceholderPage({ title }: PlaceholderPageProps) {
  const { pathname } = useLocation()

  return (
    <section className="p-6 lg:p-10">
      <h1 className="font-jakarta text-2xl font-semibold text-sidebar">{title}</h1>
      <div className="mt-6 rounded-2xl border border-dashed border-slate-300 bg-white p-8 text-sm text-slate-500 lg:p-12">
        <p>This page is a placeholder.</p>
        <p className="mt-2 font-mono text-xs text-slate-400">{pathname}</p>
      </div>
    </section>
  )
}
