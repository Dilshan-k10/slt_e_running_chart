import { useMemo, useState } from 'react'
import { useSearchParams } from 'react-router'
import Button from '../../../../components/ui/Button'
import Card from '../../../../components/ui/Card'
import EmptyState from '../../../../components/ui/EmptyState'
import PageHeader from '../../../../components/ui/PageHeader'
import { HELP_MONTHLY_SUMMARY_PATH } from '../../../../constants/routes'
import { useCurrentUserContext } from '../../../../context/currentUserContext'
import { useAsyncData, type AsyncLoader } from '../../../../hooks/useAsyncData'
import { getMonthlySummaries } from '../../../../services/monthlyTripService'
import type { MonthlySummary } from '../../../../types/monthlyTrip'
import { hasAnyPermission } from '../../../../utils/permissions'
import LastApprovedMonthsDialog from './LastApprovedMonthsDialog'
import { lastMonthOf, monthOptions, parsePeriod, yearOptions } from './monthlyPeriod'
import MonthlyTripsSearchForm from './MonthlyTripsSearchForm'
import MonthlyTripsTable from './MonthlyTripsTable'

const emptyApprovals: ReadonlyMap<string, boolean> = new Map()
const emptyExpanded: ReadonlySet<string> = new Set()

export default function ApproveMonthlyTripsPage() {
  const { user } = useCurrentUserContext()
  const canApprove = hasAnyPermission(user, ['approveMonthlyTrips'])
  const [searchParams, setSearchParams] = useSearchParams()
  const period = parsePeriod(searchParams.get('year'), searchParams.get('month'))
  const queryYear = period ? String(period.year) : ''
  const queryMonth = period ? String(period.month) : ''
  const queryKey = `${queryYear}|${queryMonth}`

  const [draft, setDraft] = useState({ year: queryYear, month: queryMonth })
  const [approvals, setApprovals] = useState(emptyApprovals)
  const [expanded, setExpanded] = useState(emptyExpanded)
  const [syncedQueryKey, setSyncedQueryKey] = useState(queryKey)
  if (syncedQueryKey !== queryKey) {
    setSyncedQueryKey(queryKey)
    setDraft({ year: queryYear, month: queryMonth })
    setApprovals(emptyApprovals)
    setExpanded(emptyExpanded)
  }

  const [lastApprovedOpen, setLastApprovedOpen] = useState(false)

  const loadSummaries = useMemo<AsyncLoader<MonthlySummary[]> | null>(
    () =>
      queryYear && queryMonth
        ? (signal) => getMonthlySummaries(Number(queryYear), Number(queryMonth), signal)
        : null,
    [queryYear, queryMonth],
  )
  const summaries = useAsyncData(loadSummaries)

  const handleYearChange = (year: string) =>
    setDraft((current) => ({
      year,
      month: year && current.month && Number(current.month) > lastMonthOf(Number(year)) ? '' : current.month,
    }))

  const handleSearch = () => {
    if (draft.year === queryYear && draft.month === queryMonth) {
      summaries.reload()
      return
    }
    setSearchParams({ year: draft.year, month: draft.month })
  }

  const handleApprovedChange = (vehicleNo: string, approved: boolean) =>
    setApprovals((current) => new Map(current).set(vehicleNo, approved))

  const handleToggleExpanded = (vehicleNo: string) =>
    setExpanded((current) => {
      const next = new Set(current)
      if (!next.delete(vehicleNo)) next.add(vehicleNo)
      return next
    })

  const isApproved = (summary: MonthlySummary) => approvals.get(summary.vehicleNo) ?? summary.status === 'APPROVED'

  const renderResults = () => {
    if (!period) {
      return (
        <Card padding="strip">
          <EmptyState align="start" message="Select year and month to see Monthly Trips records." />
        </Card>
      )
    }
    if (summaries.isLoading && !summaries.data) {
      return (
        <Card padding="table">
          <EmptyState variant="loading" message="Loading monthly summaries…" />
        </Card>
      )
    }
    if (summaries.error) {
      return (
        <Card padding="table">
          <EmptyState
            variant="error"
            message={summaries.error.message}
            action={
              <Button variant="secondary" size="sm" onClick={summaries.reload}>
                Try again
              </Button>
            }
          />
        </Card>
      )
    }
    if (!summaries.data) return null

    return (
      <Card padding="table" aria-label="Monthly trips" aria-busy={summaries.isLoading}>
        {summaries.data.length === 0 ? (
          <EmptyState message="No monthly summaries for this month" />
        ) : (
          <MonthlyTripsTable
            summaries={summaries.data}
            isApproved={isApproved}
            onApprovedChange={handleApprovedChange}
            canApprove={canApprove}
            expandedVehicles={expanded}
            onToggleExpanded={handleToggleExpanded}
          />
        )}
      </Card>
    )
  }

  return (
    <div className="flex w-full flex-col gap-2.5">
      <Card aria-label="Search monthly trips" className="flex flex-col gap-[22px]">
        <PageHeader
          title="Approve Monthly Trips"
          helpHref={HELP_MONTHLY_SUMMARY_PATH}
          helpLabel="Help: Monthly Summary"
        />
        <MonthlyTripsSearchForm
          year={draft.year}
          month={draft.month}
          yearOptions={yearOptions()}
          monthOptions={monthOptions(draft.year)}
          onYearChange={handleYearChange}
          onMonthChange={(month) => setDraft((current) => ({ ...current, month }))}
          onSearch={handleSearch}
          onViewLastApproved={() => setLastApprovedOpen(true)}
        />
      </Card>

      {renderResults()}

      <LastApprovedMonthsDialog open={lastApprovedOpen} onClose={() => setLastApprovedOpen(false)} />
    </div>
  )
}
