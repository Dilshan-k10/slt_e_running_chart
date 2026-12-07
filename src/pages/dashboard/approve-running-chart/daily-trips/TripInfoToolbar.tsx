import { useId, type FormEvent } from 'react'
import Button from '../../../../components/ui/Button'
import TextInput from '../../../../components/ui/TextInput'
import type { DriverCheck } from './tripApproval'

export interface TripInfoToolbarProps {
  vehicleNo: string
  date: string
  driverInput: string
  driver: DriverCheck
  driverInvalid: boolean
  canEdit: boolean
  saving: boolean
  onDriverInputChange: (value: string) => void
  onCheckDriver: () => void
  onApprove: () => void
  onDisapprove: () => void
}

const driverMessage = (driver: DriverCheck, invalid: boolean): { text: string; error: boolean } | null => {
  if (driver.status === 'checking') return { text: 'Checking driver…', error: false }
  if (driver.status === 'notFound') return { text: 'No employee found with this service number.', error: true }
  if (driver.status === 'error') return { text: driver.message, error: true }
  if (invalid) return { text: 'Enter the driver SVC No and press Check.', error: true }
  return null
}

export default function TripInfoToolbar({
  vehicleNo,
  date,
  driverInput,
  driver,
  driverInvalid,
  canEdit,
  saving,
  onDriverInputChange,
  onCheckDriver,
  onApprove,
  onDisapprove,
}: TripInfoToolbarProps) {
  const driverInputId = useId()
  const driverMessageId = useId()
  const message = driverMessage(driver, driverInvalid)
  const showError = driverInvalid || driver.status === 'notFound' || driver.status === 'error'

  const handleCheck = (event: FormEvent) => {
    event.preventDefault()
    if (driverInput.trim() && driver.status !== 'checking') onCheckDriver()
  }

  return (
    <div className="grid grid-cols-1 gap-3 md:grid-cols-2 xl:flex xl:flex-wrap xl:items-start xl:gap-4">
      <div
        role="group"
        aria-label="Vehicle and date"
        className="grid h-9 grid-cols-2 divide-x divide-field-border rounded-xl border border-field-border bg-field-bg font-jakarta text-xs leading-4 font-bold whitespace-nowrap text-heading shadow-field"
      >
        <span className="flex items-center justify-center px-6">{vehicleNo}</span>
        <span className="flex items-center justify-center px-6">{date}</span>
      </div>

      <div className="flex flex-col gap-1 xl:w-56">
        <form
          onSubmit={handleCheck}
          className={`flex h-9 overflow-hidden rounded-xl border bg-field-bg shadow-field focus-within:border-navy ${showError ? 'border-danger-text' : 'border-field-border'}`}
        >
          <label htmlFor={driverInputId} className="sr-only">
            Driver SVC No
          </label>
          <TextInput
            bare
            id={driverInputId}
            value={driverInput}
            onChange={(event) => onDriverInputChange(event.target.value)}
            placeholder="Driver SVC No"
            readOnly={!canEdit}
            inputMode="numeric"
            autoComplete="off"
            aria-invalid={showError || undefined}
            aria-describedby={message ? driverMessageId : undefined}
          />
          {canEdit && (
            <button
              type="submit"
              disabled={!driverInput.trim() || driver.status === 'checking'}
              className="shrink-0 cursor-pointer border-0 border-l border-field-border bg-transparent px-4 font-jakarta text-xs leading-4 font-bold text-heading hover:bg-table-head disabled:cursor-not-allowed disabled:opacity-50"
            >
              Check
            </button>
          )}
        </form>
        {message && (
          <p
            id={driverMessageId}
            role={message.error ? 'alert' : 'status'}
            className={`font-inter text-xs font-medium ${message.error ? 'text-danger-text' : 'text-muted-text'}`}
          >
            {message.text}
          </p>
        )}
      </div>

      <TextInput
        readOnly
        value={driver.status === 'found' ? driver.employee.name : ''}
        placeholder="Driver Name"
        aria-label="Driver name"
        className="text-center xl:w-auto xl:min-w-36 xl:flex-1"
      />

      {canEdit && (
        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 md:col-span-2 xl:ml-auto xl:flex">
          <Button variant="navy" size="compact" onClick={onApprove} disabled={saving} className="h-9 whitespace-nowrap">
            Approved &amp; Save Changes
          </Button>
          <Button
            variant="danger-soft"
            size="compact"
            onClick={onDisapprove}
            disabled={saving}
            className="h-9 whitespace-nowrap"
          >
            Disapprove All
          </Button>
        </div>
      )}
    </div>
  )
}
