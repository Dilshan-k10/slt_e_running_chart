import { useMemo, useState } from 'react'
import { useSearchParams } from 'react-router'
import Alert, { type AlertTone } from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import Card from '../../../../components/ui/Card'
import ConfirmDialog from '../../../../components/ui/ConfirmDialog'
import EmptyState from '../../../../components/ui/EmptyState'
import PageHeader from '../../../../components/ui/PageHeader'
import { HELP_MONTHLY_SUMMARY_PATH } from '../../../../constants/routes'
import { useCurrentUserContext } from '../../../../context/currentUserContext'
import { useAsyncData, type AsyncLoader } from '../../../../hooks/useAsyncData'
import { getMonthlySummaries, saveMonthlyApproval } from '../../../../services/monthlyTripService'
import type { MonthlyApprovalChange, MonthlySummary } from '../../../../types/monthlyTrip'
import { MONTH_NAMES } from '../../../../utils/date'
import { errorMessage, plural } from '../../../../utils/messages'
import { hasAnyPermission } from '../../../../utils/permissions'
import LastApprovedMonthsDialog from './LastApprovedMonthsDialog'
import { lastMonthOf, monthOptions, parsePeriod, yearOptions } from './monthlyPeriod'
import MonthlyTripsSearchForm from './MonthlyTripsSearchForm'
import MonthlyTripsTable from './MonthlyTripsTable'

const emptyApprovals: ReadonlyMap<string, boolean> = new Map()
const emptyExpanded: ReadonlySet<string> = new Set()

interface Flash {
  tone: AlertTone
  message: string
}

function confirmMessage(changes: readonly MonthlyApprovalChange[]): string {
  const approved = changes.filter((change) => change.approved).length
  const notApproved = changes.length - approved
  if (notApproved === 0) return `${plural(approved, 'vehicle')} will be approved.`
  if (approved === 0) return `${plural(notApproved, 'vehicle')} will be set to not approved.`
  return `${plural(approved, 'vehicle')} will be approved and ${notApproved} will be set to not approved.`
}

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
  const [confirming, setConfirming] = useState(false)
  const [saving, setSaving] = useState(false)
  const [flash, setFlash] = useState<Flash | null>(null)
  const [syncedQueryKey, setSyncedQueryKey] = useState(queryKey)
  if (syncedQueryKey !== queryKey) {
    setSyncedQueryKey(queryKey)
    setDraft({ year: queryYear, month: queryMonth })
    setApprovals(emptyApprovals)
    setExpanded(emptyExpanded)
    setFlash(null)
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

  const changes: MonthlyApprovalChange[] = (summaries.data ?? []).flatMap((summary) => {
    const approved = approvals.get(summary.vehicleNo)
    return summary.approvable && approved !== undefined && approved !== (summary.status === 'APPROVED')
      ? [{ vehicleNo: summary.vehicleNo, approved }]
      : []
  })

  const requestSave = () => {
    setFlash(null)
    setConfirming(true)
  }

  const save = async () => {
    setSaving(true)
    try {
      await saveMonthlyApproval(Number(queryYear), Number(queryMonth), { approvals: changes })
      setApprovals(emptyApprovals)
      setFlash({
        tone: 'success',
        message: `Monthly approvals for ${MONTH_NAMES[Number(queryMonth) - 1]} ${queryYear} were saved.`,
      })
      summaries.reload()
    } catch (reason) {
      setFlash({ tone: 'error', message: `The approvals were not saved: ${errorMessage(reason)}` })
    } finally {
      setSaving(false)
      setConfirming(false)
    }
  }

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
          <div className="flex flex-col gap-4">
            {canApprove && (
              <div className="flex justify-end">
                <Button
                  variant="navy"
                  size="compact"
                  onClick={requestSave}
                  disabled={summaries.isLoading || saving || changes.length === 0}
                  className="whitespace-nowrap"
                >
                  Approved &amp; Save Changes
                </Button>
              </div>
            )}
            <MonthlyTripsTable
              summaries={summaries.data}
              isApproved={isApproved}
              onApprovedChange={handleApprovedChange}
              canApprove={canApprove}
              expandedVehicles={expanded}
              onToggleExpanded={handleToggleExpanded}
            />
          </div>
        )}
      </Card>
    )
  }

  return (
    <div className="flex w-full flex-col gap-2.5">
      {flash && (
        <Alert tone={flash.tone} onDismiss={() => setFlash(null)}>
          {flash.message}
        </Alert>
      )}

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

      <ConfirmDialog
        open={confirming}
        title="Approve and save changes?"
        message={confirmMessage(changes)}
        confirmLabel="Approve & Save"
        busy={saving}
        busyLabel="Saving…"
        onConfirm={save}
        onCancel={() => setConfirming(false)}
      />
    </div>
  )
}
