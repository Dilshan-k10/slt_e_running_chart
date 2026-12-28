import { useId, type FormEvent } from 'react'
import Button from '../../../../components/ui/Button'
import FormField from '../../../../components/ui/FormField'
import SearchableSelect from '../../../../components/ui/SearchableSelect'
import type { ApprovableVehicle } from '../../../../types/dailyTrip'

export interface ManualTripsSearchFormProps {
  vehicles: readonly Pick<ApprovableVehicle, 'vehicleNo'>[] | null
  vehiclesLoading: boolean
  vehicleNo: string
  onVehicleChange: (vehicleNo: string) => void
  onSearch: () => void
}

export default function ManualTripsSearchForm({
  vehicles,
  vehiclesLoading,
  vehicleNo,
  onVehicleChange,
  onSearch,
}: ManualTripsSearchFormProps) {
  const vehicleId = useId()
  const noVehicles = vehicles !== null && vehicles.length === 0
  const canSearch = vehicleNo !== ''

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    if (canSearch) onSearch()
  }

  return (
    <form
      onSubmit={handleSubmit}
      className="grid grid-cols-1 items-end gap-4 md:grid-cols-[minmax(0,334px)_minmax(0,1fr)] md:gap-x-[61px]"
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
      <Button type="submit" variant="navy" size="compact" disabled={!canSearch} className="w-full md:w-auto md:justify-self-start">
        Search
      </Button>
    </form>
  )
}
