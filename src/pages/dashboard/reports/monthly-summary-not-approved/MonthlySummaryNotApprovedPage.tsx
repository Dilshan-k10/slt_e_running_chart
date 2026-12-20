import { useMemo, useState } from 'react'
import { useSearchParams } from 'react-router'
import Alert from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import Card from '../../../../components/ui/Card'
import EmptyState from '../../../../components/ui/EmptyState'
import PageHeader from '../../../../components/ui/PageHeader'
import { MONTHLY_SUMMARY_REPORT_CONFIG } from '../../../../config/monthlySummaryReportConfig'
import { useAsyncData, type AsyncLoader } from '../../../../hooks/useAsyncData'
import { getMonthlySummaryNotApproved, getRegions } from '../../../../services/monthlySummaryReportService'
import type { NotApprovedVehicle } from '../../../../types/monthlySummaryReport'
import { currentIsoMonth, isIsoMonth } from '../../../../utils/date'
import { exportToExcel } from '../../../../utils/exportToExcel'
import NotApprovedSearchForm from './NotApprovedSearchForm'
import { NOT_APPROVED_COLUMNS } from './notApprovedColumns'
import NotApprovedVehiclesTable from './NotApprovedVehiclesTable'

const errorText = (reason: unknown) => (reason instanceof Error ? reason.message : 'Something went wrong.')

const byVehicleNo = (a: NotApprovedVehicle, b: NotApprovedVehicle) =>
  a.vehicleNo.localeCompare(b.vehicleNo, undefined, { numeric: true })

const fileNamePart = (value: string) => value.replace(/[^A-Za-z0-9_-]+/g, '-')

export default function MonthlySummaryNotApprovedPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const maxMonth = currentIsoMonth()
  const rawMonth = searchParams.get('month') ?? ''
  const queryMonth = isIsoMonth(rawMonth) && rawMonth <= maxMonth ? rawMonth : ''
  const queryRegion = searchParams.get('region') ?? ''
  const hasQuery = queryMonth !== '' && (!MONTHLY_SUMMARY_REPORT_CONFIG.regionRequired || queryRegion !== '')
  const queryKey = `${queryMonth}|${queryRegion}`

  const [draft, setDraft] = useState({ month: queryMonth, region: queryRegion })
  const [syncedQueryKey, setSyncedQueryKey] = useState(queryKey)
  const [exporting, setExporting] = useState(false)
  const [exportError, setExportError] = useState<string | null>(null)

  if (syncedQueryKey !== queryKey) {
    setSyncedQueryKey(queryKey)
    setDraft({ month: queryMonth, region: queryRegion })
    setExportError(null)
  }

  const regions = useAsyncData(getRegions)
  const regionKnown = queryRegion === '' || (regions.data?.some((region) => region.code === queryRegion) ?? false)

  const loadResults = useMemo<AsyncLoader<NotApprovedVehicle[]> | null>(
    () =>
      hasQuery && regionKnown
        ? (signal) => getMonthlySummaryNotApproved(queryMonth, queryRegion || undefined, signal)
        : null,
    [hasQuery, regionKnown, queryMonth, queryRegion],
  )
  const results = useAsyncData(loadResults)
  const rows = useMemo(() => [...(results.data ?? [])].sort(byVehicleNo), [results.data])

  const handleView = () => {
    setExportError(null)
    if (draft.month === queryMonth && draft.region === queryRegion) {
      results.reload()
      return
    }
    setSearchParams(draft.region ? { month: draft.month, region: draft.region } : { month: draft.month })
  }

  const handleExport = async () => {
    setExporting(true)
    setExportError(null)
    try {
      await exportToExcel({
        fileName: `monthly-summary-not-approved-${queryMonth}-${fileNamePart(queryRegion || 'all')}.xlsx`,
        sheetName: 'Not Approved',
        columns: NOT_APPROVED_COLUMNS,
        rows,
      })
    } catch (reason) {
      setExportError(`Could not export the report: ${errorText(reason)}`)
    } finally {
      setExporting(false)
    }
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
          <EmptyState align="start" message="Select Year and Month to see Monthly Summary records." />
        </Card>
      )
    }
    if ((queryRegion !== '' && regions.isLoading) || (regionKnown && results.isLoading && !results.data)) {
      return (
        <Card padding="table">
          <EmptyState variant="loading" message="Loading monthly summary report…" />
        </Card>
      )
    }
    if (queryRegion !== '' && regions.error) return null
    if (!regionKnown) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={`Region ${queryRegion} was not found.`} />
        </Card>
      )
    }
    if (results.error) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={results.error.message} action={retry(results.reload)} />
        </Card>
      )
    }
    if (!results.data) return null

    return (
      <Card
        padding="table"
        aria-label="Monthly summaries not approved"
        aria-busy={results.isLoading}
        className="flex flex-col gap-[22px]"
      >
        {rows.length === 0 ? (
          <EmptyState message="All monthly summaries for this period are approved." />
        ) : (
          <>
            {exportError && (
              <Alert tone="error" onDismiss={() => setExportError(null)}>
                {exportError}
              </Alert>
            )}
            <div className="flex justify-end">
              <Button
                variant="navy"
                size="compact"
                disabled={exporting || results.isLoading}
                onClick={() => void handleExport()}
                leftIcon={<span aria-hidden="true">+</span>}
                className="w-full sm:w-auto"
              >
                {exporting ? 'Exporting…' : 'Export to excel'}
              </Button>
            </div>
            <NotApprovedVehiclesTable rows={rows} />
          </>
        )}
      </Card>
    )
  }

  return (
    <div className="flex w-full flex-col gap-2.5">
      <Card aria-label="Search monthly summary report" className="flex flex-col gap-[22px]">
        <PageHeader title="Monthly Summary" />
        {regions.error && (
          <Alert tone="error">
            <div className="flex flex-wrap items-center justify-between gap-3">
              <span>Could not load regions: {regions.error.message}</span>
              {retry(regions.reload)}
            </div>
          </Alert>
        )}
        <NotApprovedSearchForm
          month={draft.month}
          maxMonth={maxMonth}
          region={draft.region}
          regions={regions.data}
          regionsLoading={regions.isLoading}
          onMonthChange={(month) => setDraft((current) => ({ ...current, month }))}
          onRegionChange={(region) => setDraft((current) => ({ ...current, region }))}
          onView={handleView}
        />
      </Card>

      {renderResults()}
    </div>
  )
}
