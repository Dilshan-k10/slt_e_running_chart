import { useId, useState, type FormEvent } from 'react'
import Alert from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import DatePicker from '../../../../components/ui/DatePicker'
import DetailsList from '../../../../components/ui/DetailsList'
import FormField from '../../../../components/ui/FormField'
import TextInput from '../../../../components/ui/TextInput'
import Tooltip from '../../../../components/ui/Tooltip'
import { useToast } from '../../../../components/ui/useToast'
import { TANK_BALANCE_CONFIG } from '../../../../config/tankBalanceConfig'
import { insertTankBalance, updateTankBalance } from '../../../../services/tankBalanceService'
import type { TankBalance } from '../../../../types/tankBalance'
import { formatDmyDateTime, todayIsoDate } from '../../../../utils/date'
import TankBalanceLayout from './TankBalanceLayout'
import {
  hasErrors,
  hasTankBalanceChanges,
  initialTankBalanceValues,
  toTankBalanceEntry,
  validateTankBalance,
  type TankBalanceFormValues,
} from './tankBalanceValues'

export interface TankBalanceFormProps {
  vehicleNo: string
  balance: TankBalance | null
  fuelConsumptionKmpl: number | null
  serviceNumber: string
  onCancel?: () => void
  onSaved: () => void
}

const errorText = (reason: unknown) => (reason instanceof Error ? reason.message : 'Something went wrong.')

function bannerText(balance: TankBalance | null): string {
  if (!balance) return 'No balance recorded for this month yet.'
  const updatedOn = formatDmyDateTime(balance.updatedOn)
  return updatedOn ? `Editing the current balance (last updated ${updatedOn}).` : 'Editing the current balance.'
}

export default function TankBalanceForm({
  vehicleNo,
  balance,
  fuelConsumptionKmpl,
  serviceNumber,
  onCancel,
  onSaved,
}: TankBalanceFormProps) {
  const baseId = useId()
  const toast = useToast()
  const initialValues = initialTankBalanceValues(balance, fuelConsumptionKmpl)
  const [values, setValues] = useState(initialValues)
  const [submitted, setSubmitted] = useState(false)
  const [saving, setSaving] = useState(false)

  const unchanged = balance !== null && !hasTankBalanceChanges(values, balance, fuelConsumptionKmpl)
  const errors = submitted ? validateTankBalance(values) : {}

  const update = (changes: Partial<TankBalanceFormValues>) => setValues((current) => ({ ...current, ...changes }))

  const handleCancel = () => {
    setValues(initialValues)
    setSubmitted(false)
    onCancel?.()
  }

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    if (saving || unchanged) return
    setSubmitted(true)
    if (hasErrors(validateTankBalance(values))) return
    const entry = toTankBalanceEntry(vehicleNo, values)
    setSaving(true)
    try {
      if (balance) await updateTankBalance({ ...entry, originalAsAtDate: balance.asAtDate })
      else await insertTankBalance(entry)
      toast.success(`Tank balance ${balance ? 'updated' : 'inserted'} for ${vehicleNo}.`)
      onSaved()
    } catch (reason) {
      toast.error(`Could not ${balance ? 'update' : 'insert'} the tank balance: ${errorText(reason)}`)
    } finally {
      setSaving(false)
    }
  }

  const submitLabel = balance ? (saving ? 'Updating…' : 'Update') : saving ? 'Inserting…' : 'Insert'
  const submitButton = (
    <Button type="submit" variant="navy" size="compact" disabled={saving} aria-disabled={unchanged || undefined}>
      {submitLabel}
    </Button>
  )

  return (
    <form noValidate aria-label="Tank balance" aria-busy={saving} onSubmit={(event) => void handleSubmit(event)}>
      <TankBalanceLayout
        actions={
          <>
            {unchanged ? <Tooltip content="Change a value to update.">{submitButton}</Tooltip> : submitButton}
            <Button variant="secondary" size="compact" disabled={saving} onClick={handleCancel}>
              Cancel
            </Button>
          </>
        }
      >
        <div className="flex flex-col gap-4 rounded-card bg-table-head px-5 py-4">
          <Alert tone="notice">{bannerText(balance)}</Alert>
          <DetailsList bare items={[{ label: 'Vehicle No', value: vehicleNo }]} />
          <FormField
            label="AS AT DATE:"
            htmlFor={`${baseId}-asAtDate`}
            layout="inline"
            labelStyle="plain"
            hint="Enter a day in the first week of the month."
            hintTone="success"
            hintAlign="end"
            error={errors.asAtDate}
          >
            <DatePicker
              id={`${baseId}-asAtDate`}
              value={values.asAtDate}
              onChange={(asAtDate) => update({ asAtDate })}
              max={TANK_BALANCE_CONFIG.allowFutureAsAtDate ? undefined : todayIsoDate()}
              disabled={saving}
              invalid={Boolean(errors.asAtDate)}
              popoverAlign="end"
            />
          </FormField>
          <FormField
            label="Balance in Tank (L):"
            htmlFor={`${baseId}-balanceLiters`}
            layout="inline"
            labelStyle="plain"
            error={errors.balanceLiters}
          >
            <TextInput
              id={`${baseId}-balanceLiters`}
              value={values.balanceLiters}
              onChange={(event) => update({ balanceLiters: event.target.value })}
              inputMode="decimal"
              autoComplete="off"
              placeholder="0.00"
              suffix="L"
              disabled={saving}
              invalid={Boolean(errors.balanceLiters)}
              className="text-right"
            />
          </FormField>
          <FormField
            label="Fuel Consumption Rate (KMPL):"
            htmlFor={`${baseId}-fuelConsumptionKmpl`}
            layout="inline"
            labelStyle="plain"
            error={errors.fuelConsumptionKmpl}
          >
            <TextInput
              id={`${baseId}-fuelConsumptionKmpl`}
              value={values.fuelConsumptionKmpl}
              onChange={(event) => update({ fuelConsumptionKmpl: event.target.value })}
              inputMode="decimal"
              autoComplete="off"
              placeholder="0.0"
              suffix="KMPL"
              disabled={saving}
              invalid={Boolean(errors.fuelConsumptionKmpl)}
              className="text-right"
            />
          </FormField>
          {TANK_BALANCE_CONFIG.autoFillUpdatedFields && (
            <DetailsList
              bare
              items={[
                { label: 'Updated By', value: serviceNumber },
                {
                  label: 'Updated On',
                  value: <span className="font-normal text-body-text italic">Set when saved</span>,
                },
              ]}
            />
          )}
        </div>
      </TankBalanceLayout>
    </form>
  )
}
