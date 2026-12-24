import { useId, type FormEvent } from 'react'
import Button from '../../../../components/ui/Button'
import FormField from '../../../../components/ui/FormField'
import MonthPicker from '../../../../components/ui/MonthPicker'
import Select from '../../../../components/ui/Select'
import { MONTHLY_SUMMARY_REPORT_CONFIG } from '../../../../config/monthlySummaryReportConfig'
import type { Region } from '../../../../types/monthlySummaryReport'

export interface NotApprovedSearchFormProps {
  month: string
  maxMonth: string
  region: string
  regions: readonly Region[] | null
  regionsLoading: boolean
  onMonthChange: (month: string) => void
  onRegionChange: (region: string) => void
  onView: () => void
}

export default function NotApprovedSearchForm({
  month,
  maxMonth,
  region,
  regions,
  regionsLoading,
  onMonthChange,
  onRegionChange,
  onView,
}: NotApprovedSearchFormProps) {
  const monthId = useId()
  const regionId = useId()
  const { regionRequired } = MONTHLY_SUMMARY_REPORT_CONFIG
  const canView = month !== '' && (!regionRequired || region !== '')

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    if (canView) onView()
  }

  const regionPlaceholder = () => {
    if (regionsLoading) return 'Loading regions…'
    return regionRequired ? 'Select a region' : 'All regions'
  }

  return (
    <form
      onSubmit={handleSubmit}
      className="grid grid-cols-1 items-end gap-4 md:grid-cols-[minmax(0,334px)_minmax(0,420px)_auto] md:gap-x-[61px] lg:pl-[19px]"
    >
      <FormField label="Select Year & Month" htmlFor={monthId}>
        <MonthPicker id={monthId} value={month || null} onChange={onMonthChange} max={maxMonth} />
      </FormField>
      <FormField label="Region" htmlFor={regionId}>
        <Select
          id={regionId}
          value={region}
          onChange={onRegionChange}
          options={(regions ?? []).map((item) => ({ value: item.code, label: item.name }))}
          placeholder={regionPlaceholder()}
          disabled={regions === null}
          clearable={!regionRequired}
          clearLabel="Clear region"
        />
      </FormField>
      <Button type="submit" variant="navy" size="compact" disabled={!canView} className="w-full md:w-auto md:justify-self-start">
        View
      </Button>
    </form>
  )
}
