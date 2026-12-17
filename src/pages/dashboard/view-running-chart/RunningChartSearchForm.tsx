import { useId, type FormEvent } from 'react'
import Button from '../../../components/ui/Button'
import DatePicker from '../../../components/ui/DatePicker'
import FormField from '../../../components/ui/FormField'
import SearchableSelect from '../../../components/ui/SearchableSelect'
import { capsLabelClasses } from '../../../components/ui/fieldStyles'
import type { ViewableVehicle } from '../../../types/runningChart'
import { fromDateLimits, toDateLimits } from './runningChartRange'

export interface RunningChartSearchFormProps {
  vehicles: readonly ViewableVehicle[] | null
  vehiclesLoading: boolean
  vehicleNo: string
  from: string
  to: string
  rangeError: string | null
  canSearch: boolean
  onVehicleChange: (vehicleNo: string) => void
  onFromChange: (from: string) => void
  onToChange: (to: string) => void
  onSearch: () => void
}

export default function RunningChartSearchForm({
  vehicles,
  vehiclesLoading,
  vehicleNo,
  from,
  to,
  rangeError,
  canSearch,
  onVehicleChange,
  onFromChange,
  onToChange,
  onSearch,
}: RunningChartSearchFormProps) {
  const vehicleId = useId()
  const fromId = useId()
  const toId = useId()
  const errorId = useId()
  const noVehicles = vehicles !== null && vehicles.length === 0
  const fromLimits = fromDateLimits(to)
  const toLimits = toDateLimits(from)
  const describedBy = rangeError ? errorId : undefined

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    if (canSearch) onSearch()
  }

  return (
    <form
      onSubmit={handleSubmit}
      className="grid grid-cols-1 items-start gap-4 lg:grid-cols-[minmax(0,334px)_minmax(0,1fr)_auto] lg:gap-x-9"
    >
      <FormField label="Vehicle No" htmlFor={vehicleId} hint={noVehicles ? 'No vehicles are available.' : undefined}>
        <SearchableSelect
          id={vehicleId}
          value={vehicleNo}
          onChange={onVehicleChange}
          disabled={vehiclesLoading || noVehicles || vehicles === null}
          placeholder={vehiclesLoading ? 'Loading vehicles…' : 'Select or type a vehicle'}
          options={(vehicles ?? []).map((vehicle) => ({ value: vehicle.vehicleNo, label: vehicle.vehicleNo }))}
          emptyMessage="No vehicles found"
          listLabel="Vehicles"
          clearLabel="Clear vehicle"
        />
      </FormField>

      <fieldset className="m-0 flex min-w-0 flex-col gap-2.5 border-0 p-0">
        <legend className={`mb-2.5 p-0 ${capsLabelClasses}`}>Date Range</legend>
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:gap-6">
          <div className="flex min-w-0 flex-1 items-center gap-4">
            <label htmlFor={fromId} className={`w-9 shrink-0 sm:w-auto ${capsLabelClasses}`}>
              From
            </label>
            <DatePicker
              id={fromId}
              value={from || null}
              onChange={onFromChange}
              min={fromLimits.min}
              max={fromLimits.max}
              invalid={rangeError !== null}
              aria-describedby={describedBy}
              className="min-w-0 flex-1"
            />
          </div>
          <div className="flex min-w-0 flex-1 items-center gap-4">
            <label htmlFor={toId} className={`w-9 shrink-0 sm:w-auto ${capsLabelClasses}`}>
              To
            </label>
            <DatePicker
              id={toId}
              value={to || null}
              onChange={onToChange}
              min={toLimits.min}
              max={toLimits.max}
              invalid={rangeError !== null}
              aria-describedby={describedBy}
              className="min-w-0 flex-1"
            />
          </div>
        </div>
        {rangeError && (
          <p id={errorId} role="alert" className="font-inter text-xs font-medium text-danger-text">
            {rangeError}
          </p>
        )}
      </fieldset>

      <Button
        type="submit"
        variant="navy"
        size="compact"
        disabled={!canSearch}
        className="w-full lg:mt-[26.5px] lg:w-auto lg:justify-self-end"
      >
        View
      </Button>
    </form>
  )
}
