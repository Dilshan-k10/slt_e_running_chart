import { useMemo, useState } from 'react'
import { useSearchParams } from 'react-router'
import Alert from '../../../components/ui/Alert'
import Button from '../../../components/ui/Button'
import Card from '../../../components/ui/Card'
import EmptyState from '../../../components/ui/EmptyState'
import PageHeader from '../../../components/ui/PageHeader'
import { useAsyncData, type AsyncLoader } from '../../../hooks/useAsyncData'
import { getRunningChart } from '../../../services/runningChartService'
import { getViewableVehicles } from '../../../services/vehicleService'
import type { RunningChartRecord } from '../../../types/runningChart'
import { isIsoDate } from '../../../utils/date'
import RunningChartSearchForm from './RunningChartSearchForm'
import RunningChartTable from './RunningChartTable'
import { rangeError } from './runningChartRange'

interface SearchValues {
  vehicleNo: string
  from: string
  to: string
}

const sameSearch = (a: SearchValues, b: SearchValues) => a.vehicleNo === b.vehicleNo && a.from === b.from && a.to === b.to

const draftFrom = (query: SearchValues): SearchValues => ({
  vehicleNo: query.vehicleNo,
  from: isIsoDate(query.from) ? query.from : '',
  to: isIsoDate(query.to) ? query.to : '',
})

const byDateAndTime = (a: RunningChartRecord, b: RunningChartRecord) =>
  a.eventDate.localeCompare(b.eventDate) ||
  (a.startTime ?? '').localeCompare(b.startTime ?? '') ||
  a.orderNo - b.orderNo

export default function ViewRunningChartPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const query: SearchValues = {
    vehicleNo: searchParams.get('vehicleNo') ?? '',
    from: searchParams.get('from') ?? '',
    to: searchParams.get('to') ?? '',
  }
  const hasQuery = query.vehicleNo !== '' || query.from !== '' || query.to !== ''
  const queryComplete = query.vehicleNo !== '' && query.from !== '' && query.to !== ''
  const queryError = hasQuery
    ? queryComplete
      ? rangeError(query.from, query.to)
      : 'Select vehicle No and both dates to view Running Chart.'
    : null

  const [draft, setDraft] = useState<SearchValues>(() => draftFrom(query))
  const [synced, setSynced] = useState<SearchValues>(query)
  const [datesEdited, setDatesEdited] = useState(false)

  if (!sameSearch(synced, query)) {
    setSynced(query)
    setDraft(draftFrom(query))
    setDatesEdited(false)
  }

  const vehicles = useAsyncData(getViewableVehicles)
  const vehicleAllowed = vehicles.data?.some((vehicle) => vehicle.vehicleNo === query.vehicleNo) ?? false
  const canLoad = queryComplete && queryError === null && vehicleAllowed

  const loadRecords = useMemo<AsyncLoader<RunningChartRecord[]> | null>(
    () =>
      canLoad
        ? async (signal) => [...(await getRunningChart(query.vehicleNo, query.from, query.to, signal))].sort(byDateAndTime)
        : null,
    [canLoad, query.vehicleNo, query.from, query.to],
  )
  const records = useAsyncData(loadRecords)

  const draftRangeError = rangeError(draft.from, draft.to)
  const canSearch = draft.vehicleNo !== '' && draft.from !== '' && draft.to !== '' && draftRangeError === null

  const updateDraft = (changes: Partial<SearchValues>) => {
    setDraft((current) => ({ ...current, ...changes }))
    if (changes.from !== undefined || changes.to !== undefined) setDatesEdited(true)
  }

  const handleSearch = () => {
    if (sameSearch(draft, query)) {
      records.reload()
      return
    }
    setSearchParams({ vehicleNo: draft.vehicleNo, from: draft.from, to: draft.to })
  }

  const retry = (onRetry: () => void) => (
    <Button variant="secondary" size="sm" onClick={onRetry}>
      Try again
    </Button>
  )

  const renderResults = () => {
    if (!hasQuery) {
      return (
        <Card padding="strip">
          <EmptyState align="start" message="Select vehicle No and date range to view Running Chart." />
        </Card>
      )
    }
    if (queryError) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={queryError} />
        </Card>
      )
    }
    if (vehicles.isLoading || (vehicleAllowed && records.isLoading && !records.data)) {
      return (
        <Card padding="table">
          <EmptyState variant="loading" message="Loading running chart…" />
        </Card>
      )
    }
    if (vehicles.error) return null
    if (!vehicleAllowed) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={`Vehicle ${query.vehicleNo} is not in your list of vehicles.`} />
        </Card>
      )
    }
    if (records.error) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={records.error.message} action={retry(records.reload)} />
        </Card>
      )
    }
    if (!records.data) return null

    return (
      <Card padding="table" aria-label="Running chart" aria-busy={records.isLoading}>
        {records.data.length === 0 ? (
          <EmptyState message="No running chart records for this period" />
        ) : (
          <RunningChartTable records={records.data} />
        )}
      </Card>
    )
  }

  return (
    <div className="flex w-full flex-col gap-2.5">
      <Card aria-label="Search running chart" className="flex flex-col gap-[22px]">
        <PageHeader title="View Running Chart" />
        {vehicles.error && (
          <Alert tone="error">
            <div className="flex flex-wrap items-center justify-between gap-3">
              <span>Could not load your vehicles: {vehicles.error.message}</span>
              {retry(vehicles.reload)}
            </div>
          </Alert>
        )}
        <RunningChartSearchForm
          vehicles={vehicles.data}
          vehiclesLoading={vehicles.isLoading}
          vehicleNo={draft.vehicleNo}
          from={draft.from}
          to={draft.to}
          rangeError={datesEdited ? draftRangeError : null}
          canSearch={canSearch}
          onVehicleChange={(vehicleNo) => updateDraft({ vehicleNo })}
          onFromChange={(from) => updateDraft({ from })}
          onToChange={(to) => updateDraft({ to })}
          onSearch={handleSearch}
        />
      </Card>

      {renderResults()}
    </div>
  )
}
