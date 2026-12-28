import type { ReactNode } from 'react'

export interface TankBalanceLayoutProps {
  children: ReactNode
  note?: ReactNode
  actions?: ReactNode
}

export default function TankBalanceLayout({ children, note, actions }: TankBalanceLayoutProps) {
  return (
    <div className="grid grid-cols-1 gap-x-7 gap-y-5 xl:grid-cols-2">
      <div className="min-w-0">{children}</div>
      {(note || actions) && (
        <div className="flex min-w-0 flex-col gap-5 xl:col-start-1 xl:row-start-2">
          {note}
          {actions && <div className="flex flex-wrap gap-6">{actions}</div>}
        </div>
      )}
      <aside className="min-w-0 rounded-card bg-table-head px-5 py-8 font-inter text-xs leading-5 text-muted-text xl:col-start-2 xl:row-start-1 xl:self-center">
        Fuel pumps / running KMs on the same day as the "AS AT DATE" will not be considered for total fuel pumps / total
        KM runs in the monthly summary. Therefore, enter the tank balance as at the end of the "AS AT DATE".
      </aside>
    </div>
  )
}
