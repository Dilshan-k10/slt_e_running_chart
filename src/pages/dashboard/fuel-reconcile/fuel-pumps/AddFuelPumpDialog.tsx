import { useId, useState, type FormEvent } from 'react'
import Alert from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import DatePicker from '../../../../components/ui/DatePicker'
import Dialog from '../../../../components/ui/Dialog'
import FormField from '../../../../components/ui/FormField'
import Select from '../../../../components/ui/Select'
import TextInput from '../../../../components/ui/TextInput'
import { FUEL_PUMP_CONFIG } from '../../../../config/fuelPumpConfig'
import { useCurrentUserContext } from '../../../../context/currentUserContext'
import { addFuelPump } from '../../../../services/fuelPumpService'
import type { FuelPump } from '../../../../types/fuelPump'
import { formatDmyDate, todayIsoDate } from '../../../../utils/date'
import { errorMessage } from '../../../../utils/messages'
import {
  emptyFuelPumpForm,
  toNewFuelPumpRequest,
  validateFuelPump,
  type FuelPumpFormErrors,
  type FuelPumpFormField,
  type FuelPumpFormValues,
} from './fuelPumpForm'

export interface AddFuelPumpDialogProps {
  vehicleNo: string
  onClose: () => void
  onSaved: (pump: FuelPump) => void
}

const readOnlyClass = 'read-only:bg-table-head'

const fieldGapClass = 'gap-1.5!'

export default function AddFuelPumpDialog({ vehicleNo, onClose, onSaved }: AddFuelPumpDialogProps) {
  const baseId = useId()
  const fieldId = (field: string) => `${baseId}-${field}`
  const { user } = useCurrentUserContext()
  const autoFill = FUEL_PUMP_CONFIG.autoFillUpdated

  const [values, setValues] = useState<FuelPumpFormValues>(() => emptyFuelPumpForm(user?.serviceNumber ?? '', todayIsoDate()))
  const [errors, setErrors] = useState<FuelPumpFormErrors>({})
  const [saving, setSaving] = useState(false)
  const [saveError, setSaveError] = useState<string | null>(null)

  const setField = <K extends FuelPumpFormField>(field: K, value: FuelPumpFormValues[K]) => {
    setValues((current) => ({ ...current, [field]: value }))
    setErrors((current) => ({ ...current, [field]: undefined }))
  }

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    if (saving) return
    const nextErrors = validateFuelPump(values)
    setErrors(nextErrors)
    if (Object.keys(nextErrors).length > 0) return

    setSaving(true)
    setSaveError(null)
    try {
      onSaved(await addFuelPump(toNewFuelPumpRequest(vehicleNo, values)))
    } catch (reason) {
      setSaveError(`The fuel pump entry was not saved: ${errorMessage(reason)}`)
      setSaving(false)
    }
  }

  const fieldError = (field: FuelPumpFormField) => ({ invalid: errors[field] !== undefined })

  const textField = (field: 'fuelSupplier' | 'invoiceNo', label: string, maxLength: number) => (
    <FormField label={label} htmlFor={fieldId(field)} labelStyle="title" className={fieldGapClass} error={errors[field]}>
      <TextInput
        id={fieldId(field)}
        value={values[field]}
        maxLength={maxLength}
        onChange={(event) => setField(field, event.target.value)}
        {...fieldError(field)}
      />
    </FormField>
  )

  const numberField = (field: 'pumpedLiters' | 'pumpedValue', label: string, step: string) => (
    <FormField label={label} htmlFor={fieldId(field)} labelStyle="title" className={fieldGapClass} error={errors[field]}>
      <TextInput
        id={fieldId(field)}
        type="number"
        inputMode="decimal"
        min="0"
        step={step}
        value={values[field]}
        onChange={(event) => setField(field, event.target.value)}
        {...fieldError(field)}
      />
    </FormField>
  )

  return (
    <Dialog open onClose={onClose} title="Add New Fuel Pump Entry" variant="banner" size="lg" compact dismissible={!saving}>
      <form noValidate onSubmit={(event) => void handleSubmit(event)} className="flex flex-col gap-5">
        {saveError && (
          <Alert tone="error" onDismiss={() => setSaveError(null)}>
            {saveError}
          </Alert>
        )}

        <div className="grid grid-cols-1 gap-x-20 gap-y-4 md:grid-cols-2">
          <FormField label="Vehicle No" htmlFor={fieldId('vehicleNo')} labelStyle="title" className={fieldGapClass}>
            <TextInput id={fieldId('vehicleNo')} value={vehicleNo} readOnly className={readOnlyClass} />
          </FormField>
          <FormField label="Pumped On" htmlFor={fieldId('pumpedOn')} labelStyle="title" className={fieldGapClass} error={errors.pumpedOn}>
            <DatePicker
              id={fieldId('pumpedOn')}
              value={values.pumpedOn}
              onChange={(value) => setField('pumpedOn', value)}
              max={FUEL_PUMP_CONFIG.allowFutureDate ? undefined : todayIsoDate()}
              placeholder="DD/MM/YYYY"
              {...fieldError('pumpedOn')}
            />
          </FormField>

          {numberField('pumpedLiters', 'Liters Pumped (L)', '0.001')}
          {numberField('pumpedValue', 'Pumped Value (Rs)', '0.01')}

          <FormField label="Fuel Type" htmlFor={fieldId('fuelType')} labelStyle="title" className={fieldGapClass} error={errors.fuelType}>
            <Select
              id={fieldId('fuelType')}
              value={values.fuelType}
              onChange={(value) => setField('fuelType', value)}
              options={FUEL_PUMP_CONFIG.fuelTypes}
              {...fieldError('fuelType')}
            />
          </FormField>
          {textField('fuelSupplier', 'Fuel Supplier', FUEL_PUMP_CONFIG.fuelSupplierMaxLength)}

          <FormField label="Info Source" htmlFor={fieldId('infoSource')} labelStyle="title" className={fieldGapClass} error={errors.infoSource}>
            <Select
              id={fieldId('infoSource')}
              value={values.infoSource}
              onChange={(value) => setField('infoSource', value)}
              options={FUEL_PUMP_CONFIG.infoSources.map((source) => ({ value: source.value, label: source.value }))}
              {...fieldError('infoSource')}
            />
          </FormField>
          {textField('invoiceNo', 'Invoice No', FUEL_PUMP_CONFIG.invoiceNoMaxLength)}

          <FormField label="Updated By" htmlFor={fieldId('updatedBy')} labelStyle="title" className={fieldGapClass} error={errors.updatedBy}>
            <TextInput
              id={fieldId('updatedBy')}
              value={values.updatedBy}
              readOnly={autoFill}
              maxLength={FUEL_PUMP_CONFIG.updatedByMaxLength}
              onChange={(event) => setField('updatedBy', event.target.value)}
              className={readOnlyClass}
              {...fieldError('updatedBy')}
            />
          </FormField>
          <FormField label="Updated On" htmlFor={fieldId('updatedOn')} labelStyle="title" className={fieldGapClass} error={errors.updatedOn}>
            {autoFill ? (
              <TextInput
                id={fieldId('updatedOn')}
                value={formatDmyDate(values.updatedOn)}
                readOnly
                className={readOnlyClass}
              />
            ) : (
              <DatePicker
                id={fieldId('updatedOn')}
                value={values.updatedOn}
                onChange={(value) => setField('updatedOn', value)}
                placeholder="DD/MM/YYYY"
                {...fieldError('updatedOn')}
              />
            )}
          </FormField>
        </div>

        <div className="flex flex-col-reverse gap-3 sm:flex-row sm:gap-5">
          <Button type="submit" variant="navy" size="compact" disabled={saving} aria-busy={saving} className="sm:min-w-[64px]">
            {saving ? 'Saving…' : 'Insert'}
          </Button>
          <Button variant="secondary" size="compact" onClick={onClose} disabled={saving} className="sm:min-w-[72px]">
            Cancel
          </Button>
        </div>
      </form>
    </Dialog>
  )
}
