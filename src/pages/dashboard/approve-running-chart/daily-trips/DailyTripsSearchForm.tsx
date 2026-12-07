import { useId, type FormEvent } from 'react'
import Button from '../../../../components/ui/Button'
import FormField from '../../../../components/ui/FormField'
import MonthPicker from '../../../../components/ui/MonthPicker'
import SearchableSelect from '../../../../components/ui/SearchableSelect'
import type { ApprovableVehicle } from '../../../../types/dailyTrip'

export interface DailyTripsSearchFormProps {
  vehicles: readonly ApprovableVehicle[] | null
  vehiclesLoading: boolean
  vehicleNo: string
  month: string
  maxMonth: string
  onVehicleChange: (vehicleNo: string) => void
  onMonthChange: (month: string) => void
  onSearch: () => void
}

export default function DailyTripsSearchForm({
  vehicles,
  vehiclesLoading,
  vehicleNo,
  month,
  maxMonth,
  onVehicleChange,
  onMonthChange,
  onSearch,
}: DailyTripsSearchFormProps) {
  const vehicleId = useId()
  const monthId = useId()
  const noVehicles = vehicles !== null && vehicles.length === 0
  const canSearch = vehicleNo !== '' && month !== ''

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    if (canSearch) onSearch()
  }

  return (
    <form
      onSubmit={handleSubmit}
      className="grid grid-cols-1 items-end gap-4 md:grid-cols-[minmax(0,334px)_minmax(0,334px)_minmax(0,1fr)] md:gap-x-[61px]"
    >
      <FormField
        label="Vehicle No"
        htmlFor={vehicleId}
        hint={noVehicles ? 'No vehicles are assigned to you for daily approval.' : undefined}
      >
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
      <FormField label="Month/Year" htmlFor={monthId}>
        <MonthPicker id={monthId} value={month || null} onChange={onMonthChange} max={maxMonth} />
      </FormField>
      <Button type="submit" variant="navy" size="compact" disabled={!canSearch} className="w-full md:w-auto md:justify-self-center">
        Search
      </Button>
    </form>
  )
}
