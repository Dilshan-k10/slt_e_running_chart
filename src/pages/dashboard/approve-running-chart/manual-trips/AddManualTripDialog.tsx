import { useEffect, useId, useMemo, useRef, useState, type FormEvent } from 'react'
import Alert from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import DatePicker from '../../../../components/ui/DatePicker'
import Dialog from '../../../../components/ui/Dialog'
import FormField from '../../../../components/ui/FormField'
import Select from '../../../../components/ui/Select'
import TextInput from '../../../../components/ui/TextInput'
import { MANUAL_TRIP_CONFIG } from '../../../../config/manualTripConfig'
import { useAsyncData, type AsyncLoader } from '../../../../hooks/useAsyncData'
import { ApiError } from '../../../../services/apiClient'
import { getEmployee, getTripPurposes, getVehicleInfo } from '../../../../services/dailyTripService'
import { addManualTrip } from '../../../../services/manualTripService'
import type { TripPurpose, VehicleInfo } from '../../../../types/dailyTrip'
import type { ManualTrip } from '../../../../types/manualTrip'
import { todayIsoDate } from '../../../../utils/date'
import {
  EMPTY_MANUAL_TRIP_FORM,
  toNewManualTripRequest,
  validateManualTrip,
  type DriverCheck,
  type ManualTripFormErrors,
  type ManualTripFormField,
  type ManualTripFormValues,
} from './manualTripForm'

export interface AddManualTripDialogProps {
  vehicleNo: string
  onClose: () => void
  onSaved: (trip: ManualTrip) => void
}

interface DialogContext {
  info: VehicleInfo
  purposes: TripPurpose[]
}

const IDLE_DRIVER: DriverCheck = { status: 'idle', checkedServiceNo: '', message: null }

const NO_EMPLOYEE = 'No employee found'

const fieldGapClass = 'gap-1.5!'

const errorText = (reason: unknown) => (reason instanceof Error ? reason.message : 'Something went wrong.')

export default function AddManualTripDialog({ vehicleNo, onClose, onSaved }: AddManualTripDialogProps) {
  const baseId = useId()
  const fieldId = (field: string) => `${baseId}-${field}`

  const [values, setValues] = useState<ManualTripFormValues>(EMPTY_MANUAL_TRIP_FORM)
  const [errors, setErrors] = useState<ManualTripFormErrors>({})
  const [driver, setDriver] = useState<DriverCheck>(IDLE_DRIVER)
  const [driverName, setDriverName] = useState('')
  const [saving, setSaving] = useState(false)
  const [saveError, setSaveError] = useState<string | null>(null)
  const lookupRef = useRef<AbortController | null>(null)

  useEffect(() => () => lookupRef.current?.abort(), [])

  const loadContext = useMemo<AsyncLoader<DialogContext>>(
    () => async (signal) => {
      const [info, purposes] = await Promise.all([
        getVehicleInfo(vehicleNo, signal),
        MANUAL_TRIP_CONFIG.purposeInput === 'list' ? getTripPurposes(signal) : Promise.resolve([]),
      ])
      return { info, purposes: [...purposes].sort((a, b) => a.order - b.order) }
    },
    [vehicleNo],
  )
  const context = useAsyncData(loadContext)
  const hired = context.data?.info.hired ?? false

  const setField = <K extends ManualTripFormField>(field: K, value: ManualTripFormValues[K]) => {
    setValues((current) => ({ ...current, [field]: value }))
    setErrors((current) => ({ ...current, [field]: undefined }))
  }

  const checkDriver = async (raw: string): Promise<DriverCheck> => {
    const serviceNo = raw.trim()
    if (!serviceNo) {
      lookupRef.current?.abort()
      setDriver(IDLE_DRIVER)
      setDriverName('')
      return IDLE_DRIVER
    }
    if (serviceNo === driver.checkedServiceNo && (driver.status === 'found' || driver.status === 'notFound')) return driver

    lookupRef.current?.abort()
    const controller = new AbortController()
    lookupRef.current = controller
    const checking: DriverCheck = { status: 'checking', checkedServiceNo: serviceNo, message: null }
    setDriver(checking)
    setDriverName('')

    let next: DriverCheck
    try {
      const employee = await getEmployee(serviceNo, controller.signal)
      next = { status: 'found', checkedServiceNo: serviceNo, message: null }
      if (!controller.signal.aborted) setDriverName(employee.name)
    } catch (reason) {
      if (controller.signal.aborted) return checking
      next =
        reason instanceof ApiError && reason.status === 404
          ? { status: 'notFound', checkedServiceNo: serviceNo, message: NO_EMPLOYEE }
          : { status: 'error', checkedServiceNo: serviceNo, message: `Could not check the driver: ${errorText(reason)}` }
    }
    if (controller.signal.aborted) return checking
    setDriver(next)
    setErrors((current) => ({ ...current, driverServiceNo: next.message ?? undefined }))
    return next
  }

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    if (saving || !context.data) return
    const driverCheck = await checkDriver(values.driverServiceNo)
    const nextErrors = validateManualTrip(values, hired, driverCheck)
    setErrors(nextErrors)
    if (Object.keys(nextErrors).length > 0) return

    setSaving(true)
    setSaveError(null)
    try {
      onSaved(await addManualTrip(toNewManualTripRequest(vehicleNo, values)))
    } catch (reason) {
      setSaveError(errorText(reason))
      setSaving(false)
    }
  }

  const fieldError = (field: ManualTripFormField) => ({ invalid: errors[field] !== undefined })

  const driverInput = (
    <TextInput
      id={fieldId('driverServiceNo')}
      value={values.driverServiceNo}
      inputMode="numeric"
      maxLength={10}
      autoComplete="off"
      onChange={(event) => {
        setField('driverServiceNo', event.target.value)
        if (event.target.value.trim() !== driver.checkedServiceNo) {
          lookupRef.current?.abort()
          setDriver(IDLE_DRIVER)
          setDriverName('')
        }
      }}
      onBlur={MANUAL_TRIP_CONFIG.driverLookup === 'blur' ? (event) => void checkDriver(event.target.value) : undefined}
      {...fieldError('driverServiceNo')}
    />
  )

  return (
    <Dialog
      open
      onClose={onClose}
      title="Add New Manual Trip Entry"
      variant="banner"
      size="lg"
      compact
      dismissible={!saving}
    >
      <form id={fieldId('form')} noValidate onSubmit={(event) => void handleSubmit(event)} className="flex flex-col gap-5">
        {context.error && (
          <Alert tone="error">
            <div className="flex flex-wrap items-center justify-between gap-3">
              <span>Could not load the form details: {context.error.message}</span>
              <Button variant="secondary" size="sm" onClick={context.reload}>
                Try again
              </Button>
            </div>
          </Alert>
        )}
        {saveError && (
          <Alert tone="error" onDismiss={() => setSaveError(null)}>
            {saveError}
          </Alert>
        )}

        <div className="grid grid-cols-1 gap-x-20 gap-y-4 md:grid-cols-2">
          <div className="flex flex-col gap-4">
            <FormField label="Vehicle No" htmlFor={fieldId('vehicleNo')} labelStyle="title" className={fieldGapClass}>
              <TextInput id={fieldId('vehicleNo')} value={vehicleNo} readOnly className="read-only:bg-table-head" />
            </FormField>
            <FormField label="Event Date" htmlFor={fieldId('eventDate')} labelStyle="title" className={fieldGapClass} error={errors.eventDate}>
              <DatePicker
                id={fieldId('eventDate')}
                value={values.eventDate}
                onChange={(value) => setField('eventDate', value)}
                max={MANUAL_TRIP_CONFIG.allowFutureEventDate ? undefined : todayIsoDate()}
                {...fieldError('eventDate')}
              />
            </FormField>
            <FormField label="Total Run (Km)" htmlFor={fieldId('mileage')} labelStyle="title" className={fieldGapClass} error={errors.mileage}>
              <TextInput
                id={fieldId('mileage')}
                type="number"
                inputMode="decimal"
                min="0"
                step="0.001"
                value={values.mileage}
                onChange={(event) => setField('mileage', event.target.value)}
                {...fieldError('mileage')}
              />
            </FormField>
            <FormField label="Start Location" htmlFor={fieldId('startLocation')} labelStyle="title" className={fieldGapClass} error={errors.startLocation}>
              <TextInput
                id={fieldId('startLocation')}
                value={values.startLocation}
                maxLength={MANUAL_TRIP_CONFIG.startLocationMaxLength}
                onChange={(event) => setField('startLocation', event.target.value)}
                {...fieldError('startLocation')}
              />
            </FormField>
            <FormField
              label="Trip Info"
              labelHint="(Separated by comma)"
              htmlFor={fieldId('tripInfo')}
              labelStyle="title" className={fieldGapClass}
              error={errors.tripInfo}
            >
              <TextInput
                id={fieldId('tripInfo')}
                value={values.tripInfo}
                maxLength={MANUAL_TRIP_CONFIG.tripInfoMaxLength}
                onChange={(event) => setField('tripInfo', event.target.value)}
                {...fieldError('tripInfo')}
              />
            </FormField>
          </div>

          <div className="flex flex-col gap-4">
            <FormField label="Purpose" htmlFor={fieldId('purpose')} labelStyle="title" className={fieldGapClass} error={errors.purpose}>
              {MANUAL_TRIP_CONFIG.purposeInput === 'list' ? (
                <Select
                  id={fieldId('purpose')}
                  value={values.purpose}
                  onChange={(value) => setField('purpose', value)}
                  options={(context.data?.purposes ?? []).map((purpose) => ({ value: purpose.label, label: purpose.label }))}
                  placeholder={context.isLoading ? 'Loading…' : ''}
                  disabled={!context.data}
                  clearable
                  clearLabel="Clear purpose"
                  {...fieldError('purpose')}
                />
              ) : (
                <TextInput
                  id={fieldId('purpose')}
                  value={values.purpose}
                  maxLength={MANUAL_TRIP_CONFIG.purposeMaxLength}
                  onChange={(event) => setField('purpose', event.target.value)}
                  {...fieldError('purpose')}
                />
              )}
            </FormField>
            <FormField
              label="Driver SVC no:"
              labelHint="(Not required for Hired vehicles)"
              htmlFor={fieldId('driverServiceNo')}
              labelStyle="title" className={fieldGapClass}
              error={errors.driverServiceNo}
            >
              {MANUAL_TRIP_CONFIG.driverLookup === 'button' ? (
                <div className="flex gap-2">
                  {driverInput}
                  <Button
                    variant="secondary"
                    size="sm"
                    disabled={!values.driverServiceNo.trim() || driver.status === 'checking'}
                    onClick={() => void checkDriver(values.driverServiceNo)}
                  >
                    Check
                  </Button>
                </div>
              ) : (
                driverInput
              )}
            </FormField>
            <FormField label="Driver Name" htmlFor={fieldId('driverName')} labelStyle="title" className={fieldGapClass}>
              <TextInput
                id={fieldId('driverName')}
                value={driverName}
                readOnly
                tabIndex={-1}
                placeholder={driver.status === 'checking' ? 'Checking…' : ''}
                aria-live="polite"
              />
            </FormField>
            <FormField label="Remarks" htmlFor={fieldId('remarks')} labelStyle="title" className={fieldGapClass} error={errors.remarks}>
              <TextInput
                id={fieldId('remarks')}
                value={values.remarks}
                maxLength={MANUAL_TRIP_CONFIG.remarksMaxLength}
                onChange={(event) => setField('remarks', event.target.value)}
                {...fieldError('remarks')}
              />
            </FormField>
          </div>
        </div>

        <div className="flex flex-col-reverse gap-3 sm:flex-row sm:gap-5">
          <Button
            type="submit"
            variant="navy"
            size="compact"
            disabled={saving || !context.data}
            aria-busy={saving}
            className="sm:min-w-[64px]"
          >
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
