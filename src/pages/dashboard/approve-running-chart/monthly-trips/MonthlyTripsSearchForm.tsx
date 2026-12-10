import { useId, type FormEvent } from 'react'
import Button from '../../../../components/ui/Button'
import FormField from '../../../../components/ui/FormField'
import Select, { type SelectOption } from '../../../../components/ui/Select'

export interface MonthlyTripsSearchFormProps {
  year: string
  month: string
  yearOptions: readonly SelectOption[]
  monthOptions: readonly SelectOption[]
  onYearChange: (year: string) => void
  onMonthChange: (month: string) => void
  onSearch: () => void
  onViewLastApproved: () => void
}

export default function MonthlyTripsSearchForm({
  year,
  month,
  yearOptions,
  monthOptions,
  onYearChange,
  onMonthChange,
  onSearch,
  onViewLastApproved,
}: MonthlyTripsSearchFormProps) {
  const yearId = useId()
  const canSearch = year !== '' && month !== ''

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    if (canSearch) onSearch()
  }

  return (
    <form
      onSubmit={handleSubmit}
      className="flex flex-col gap-4 lg:flex-row lg:flex-wrap lg:items-center lg:gap-x-[50px] lg:pl-[19px]"
    >
      <FormField label="Select Year & Month" htmlFor={yearId} className="lg:flex-row lg:items-center lg:gap-[35px]">
        <div className="grid grid-cols-2 gap-4 lg:flex lg:gap-[35px]">
          <Select
            id={yearId}
            aria-label="Year"
            value={year}
            onChange={onYearChange}
            options={yearOptions}
            placeholder=""
            className="lg:w-[150px]"
          />
          <Select
            aria-label="Month"
            value={month}
            onChange={onMonthChange}
            options={monthOptions}
            placeholder=""
            className="lg:w-[150px]"
          />
        </div>
      </FormField>
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center lg:gap-[50px]">
        <Button type="submit" variant="navy" size="compact" disabled={!canSearch} className="lg:ml-[23px]">
          Search
        </Button>
        <Button variant="secondary" size="compact" onClick={onViewLastApproved}>
          View Last Approved Summary Months
        </Button>
      </div>
    </form>
  )
}
