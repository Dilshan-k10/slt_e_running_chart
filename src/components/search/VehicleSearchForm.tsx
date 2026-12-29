import { useId, type FormEvent } from 'react'
import Button from '../ui/Button'
import FormField from '../ui/FormField'
import SearchableSelect from '../ui/SearchableSelect'

export interface VehicleSearchFormProps {
  vehicles: readonly { vehicleNo: string }[] | null
  vehiclesLoading: boolean
  vehicleNo: string
  onVehicleChange: (vehicleNo: string) => void
  onSearch: () => void
  className?: string
}

export default function VehicleSearchForm({
  vehicles,
  vehiclesLoading,
  vehicleNo,
  onVehicleChange,
  onSearch,
  className = '',
}: VehicleSearchFormProps) {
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
      className={`grid grid-cols-1 items-end gap-4 md:grid-cols-[minmax(0,334px)_minmax(0,1fr)] md:gap-x-[61px] ${className}`}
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
