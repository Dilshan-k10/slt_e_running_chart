import Alert from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import DetailsList from '../../../../components/ui/DetailsList'
import EmptyState from '../../../../components/ui/EmptyState'
import type { TankBalanceResult } from '../../../../types/tankBalance'
import { formatDmyDate, formatDmyDateTime } from '../../../../utils/date'
import TankBalanceLayout from './TankBalanceLayout'

export interface TankBalanceDetailsProps {
  result: TankBalanceResult
  onEdit: () => void
  onCancel: () => void
}

const withUnit = (value: number | null, unit: string) => (value === null ? '—' : `${value} ${unit}`)

export default function TankBalanceDetails({ result, onEdit, onCancel }: TankBalanceDetailsProps) {
  const { balance, fuelConsumptionKmpl, canEdit, reason } = result
  const note = reason && <Alert tone="notice">{reason}</Alert>

  if (!balance) {
    return (
      <TankBalanceLayout note={note}>
        <div className="rounded-card bg-table-head px-5 py-4">
          <EmptyState message="No balance recorded for this month." />
        </div>
      </TankBalanceLayout>
    )
  }

  const items = [
    { label: 'Vehicle No', value: balance.vehicleNo },
    { label: 'AS AT DATE', value: formatDmyDate(balance.asAtDate) || '—' },
    {
      label: 'Balance in Tank (L)',
      value: <span className="text-success">{withUnit(balance.balanceLiters, 'Liters')}</span>,
    },
    { label: 'Fuel Consumption Rate (KMPL)', value: withUnit(fuelConsumptionKmpl, 'KMPL') },
    { label: 'Updated By', value: <span className="text-body-text">{balance.updatedBy ?? '—'}</span> },
    {
      label: 'Updated On',
      value: <span className="text-body-text">{formatDmyDateTime(balance.updatedOn) || '—'}</span>,
    },
  ]

  return (
    <TankBalanceLayout
      note={note}
      actions={
        canEdit && (
          <>
            <Button variant="navy" size="compact" onClick={onEdit}>
              Edit Tank Balance
            </Button>
            <Button variant="secondary" size="compact" onClick={onCancel}>
              Cancel
            </Button>
          </>
        )
      }
    >
      <DetailsList items={items} />
    </TankBalanceLayout>
  )
}
