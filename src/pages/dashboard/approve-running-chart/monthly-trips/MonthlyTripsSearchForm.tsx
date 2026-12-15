import { useId, type FormEvent } from 'react'
import Button from '../../../../components/ui/Button'
import FormField from '../../../../components/ui/FormField'
import MonthPicker from '../../../../components/ui/MonthPicker'

export interface MonthlyTripsSearchFormProps {
  month: string
  minMonth: string
  maxMonth: string
  onMonthChange: (month: string) => void
  onSearch: () => void
  onViewLastApproved: () => void
}

export default function MonthlyTripsSearchForm({
  month,
  minMonth,
  maxMonth,
  onMonthChange,
  onSearch,
  onViewLastApproved,
}: MonthlyTripsSearchFormProps) {
  const monthId = useId()
  const canSearch = month !== ''

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    if (canSearch) onSearch()
  }

  return (
    <form
      onSubmit={handleSubmit}
      className="flex flex-col gap-4 lg:flex-row lg:flex-wrap lg:items-center lg:gap-x-[50px] lg:pl-[19px]"
    >
      <FormField label="Select Year & Month" htmlFor={monthId} className="lg:flex-row lg:items-center lg:gap-[35px]">
        <div className="lg:w-[335px]">
          <MonthPicker id={monthId} value={month || null} onChange={onMonthChange} min={minMonth} max={maxMonth} />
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
