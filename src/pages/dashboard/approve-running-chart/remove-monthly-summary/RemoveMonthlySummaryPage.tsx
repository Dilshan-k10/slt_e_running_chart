import { useMemo, useState } from 'react'
import { useSearchParams } from 'react-router'
import Alert from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import Card from '../../../../components/ui/Card'
import ConfirmDialog from '../../../../components/ui/ConfirmDialog'
import EmptyState from '../../../../components/ui/EmptyState'
import PageHeader from '../../../../components/ui/PageHeader'
import { useToast } from '../../../../components/ui/useToast'
import { MONTHLY_SUMMARY_REMOVAL_CONFIG } from '../../../../config/monthlySummaryRemovalConfig'
import { useCurrentUserContext } from '../../../../context/currentUserContext'
import { useAsyncData, type AsyncLoader } from '../../../../hooks/useAsyncData'
import { getApprovableVehicles } from '../../../../services/dailyTripService'
import {
  getApprovedSummaries,
  removeAllSummaries,
  removeSummary,
} from '../../../../services/monthlySummaryRemovalService'
import type { ApprovedMonthlySummary } from '../../../../types/monthlyTrip'
import { MONTH_NAMES } from '../../../../utils/date'
import { hasAnyPermission } from '../../../../utils/permissions'
import VehicleSearchForm from '../../../../components/search/VehicleSearchForm'
import ApprovedSummariesTable from './ApprovedSummariesTable'

type PendingRemoval = { kind: 'one'; summary: ApprovedMonthlySummary } | { kind: 'all' }

const WARNING =
  'Summary approval can be removed sequentially. If all records need to be removed at once, press remove all button. Once removed, records can not be recovered.'

const errorText = (reason: unknown) => (reason instanceof Error ? reason.message : 'Something went wrong.')

const monthLabel = (summary: ApprovedMonthlySummary) =>
  `${MONTH_NAMES[summary.summaryMonth - 1]} ${summary.summaryYear}`

export default function RemoveMonthlySummaryPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const queryVehicle = searchParams.get('vehicleNo') ?? ''
  const hasQuery = queryVehicle !== ''

  const { user } = useCurrentUserContext()
  const canRemove = hasAnyPermission(user, [MONTHLY_SUMMARY_REMOVAL_CONFIG.removePermission])

  const [draftVehicle, setDraftVehicle] = useState(queryVehicle)
  const [syncedVehicle, setSyncedVehicle] = useState(queryVehicle)
  const toast = useToast()
  const [pending, setPending] = useState<PendingRemoval | null>(null)
  const [removing, setRemoving] = useState(false)
  const [removeError, setRemoveError] = useState<string | null>(null)

  if (syncedVehicle !== queryVehicle) {
    setSyncedVehicle(queryVehicle)
    setDraftVehicle(queryVehicle)
    setPending(null)
    setRemoveError(null)
  }

  const vehicles = useAsyncData(getApprovableVehicles)
  const vehicleAllowed = vehicles.data?.some((vehicle) => vehicle.vehicleNo === queryVehicle) ?? false

  const loadSummaries = useMemo<AsyncLoader<ApprovedMonthlySummary[]> | null>(
    () => (hasQuery && vehicleAllowed ? (signal) => getApprovedSummaries(queryVehicle, signal) : null),
    [hasQuery, vehicleAllowed, queryVehicle],
  )
  const summaries = useAsyncData(loadSummaries)
  const rows = summaries.data ?? []

  const handleSearch = () => {
    if (draftVehicle === queryVehicle) {
      summaries.reload()
      return
    }
    setSearchParams({ vehicleNo: draftVehicle })
  }

  const closeDialog = () => {
    setPending(null)
    setRemoveError(null)
  }

  const cancelRemoval = () => {
    const failed = removeError !== null
    closeDialog()
    if (failed) summaries.reload()
  }

  const confirmRemoval = async () => {
    if (!pending) return
    setRemoving(true)
    setRemoveError(null)
    try {
      if (pending.kind === 'one') {
        const { summary } = pending
        await removeSummary(summary.vehicleNo, summary.summaryYear, summary.summaryMonth)
        toast.success(`Monthly summary for ${summary.vehicleNo} (${monthLabel(summary)}) was removed.`)
      } else {
        const { removedCount } = await removeAllSummaries(queryVehicle)
        toast.success(
          removedCount === 1
            ? `1 monthly summary for ${queryVehicle} was removed.`
            : `${removedCount} monthly summaries for ${queryVehicle} were removed.`,
        )
      }
      closeDialog()
      summaries.reload()
    } catch (reason) {
      const what = pending.kind === 'one' ? 'the monthly summary' : 'the monthly summaries'
      setRemoveError(`Could not remove ${what}: ${errorText(reason)}`)
    } finally {
      setRemoving(false)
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
          <EmptyState align="start" message="Select vehicle No to remove Monthly Trips Summary records." />
        </Card>
      )
    }
    if (vehicles.isLoading || (vehicleAllowed && summaries.isLoading && !summaries.data)) {
      return (
        <Card padding="table">
          <EmptyState variant="loading" message="Loading approved monthly summaries…" />
        </Card>
      )
    }
    if (vehicles.error) return null
    if (!vehicleAllowed) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={`Vehicle ${queryVehicle} is not in your list of vehicles.`} />
        </Card>
      )
    }
    if (summaries.error) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={summaries.error.message} action={retry(summaries.reload)} />
        </Card>
      )
    }
    if (!summaries.data) return null

    return (
      <Card
        padding="table"
        aria-label="Approved monthly summaries"
        aria-busy={summaries.isLoading}
        className="flex flex-col gap-[22px]"
      >
        {rows.length === 0 ? (
          <EmptyState message="No approved monthly summaries for this vehicle" />
        ) : (
          <>
            {canRemove && (
              <>
                <p className="font-inter text-sm font-medium text-danger">{WARNING}</p>
                <div className="flex justify-end">
                  <Button
                    variant="danger-soft"
                    size="compact"
                    onClick={() => setPending({ kind: 'all' })}
                    className="w-full sm:w-auto"
                  >
                    Remove All
                  </Button>
                </div>
              </>
            )}
            <ApprovedSummariesTable
              summaries={rows}
              canRemove={canRemove}
              onRemove={(summary) => setPending({ kind: 'one', summary })}
            />
          </>
        )}
      </Card>
    )
  }

  const renderConfirmText = () => {
    if (!pending) return null
    if (pending.kind === 'one') {
      const { summary } = pending
      return (
        <>
          Remove the approved monthly summary for <strong>{summary.yearMon}</strong> ({monthLabel(summary)}) of{' '}
          <strong>{summary.vehicleNo}</strong>? Once removed, it cannot be recovered.
        </>
      )
    }
    const latest = rows[0]
    const earliest = rows[rows.length - 1]
    return (
      <>
        Remove all <strong>{rows.length}</strong> approved monthly{' '}
        {rows.length === 1 ? 'summary' : 'summaries'} for <strong>{queryVehicle}</strong>
        {latest && earliest && ` (${earliest.yearMon} to ${latest.yearMon})`}? Every approved month for this vehicle
        will be removed at once and cannot be recovered.
      </>
    )
  }

  const renderConfirmMessage = () => (
    <div className="flex flex-col gap-4">
      <p>{renderConfirmText()}</p>
      {removeError && <Alert tone="error">{removeError}</Alert>}
    </div>
  )

  return (
    <div className="flex w-full flex-col gap-2.5">
      <Card aria-label="Search approved monthly summaries" className="flex flex-col gap-[22px]">
        <PageHeader title="Remove Monthly Summary" />
        {vehicles.error && (
          <Alert tone="error">
            <div className="flex flex-wrap items-center justify-between gap-3">
              <span>Could not load your vehicles: {vehicles.error.message}</span>
              {retry(vehicles.reload)}
            </div>
          </Alert>
        )}
        <VehicleSearchForm
          vehicles={vehicles.data}
          vehiclesLoading={vehicles.isLoading}
          vehicleNo={draftVehicle}
          onVehicleChange={setDraftVehicle}
          onSearch={handleSearch}
        />
      </Card>

      {renderResults()}

      <ConfirmDialog
        open={pending !== null && canRemove}
        title={pending?.kind === 'all' ? 'Remove all monthly summaries' : 'Remove monthly summary'}
        message={renderConfirmMessage()}
        confirmLabel={pending?.kind === 'all' ? 'Remove all' : 'Remove'}
        confirmVariant="danger-soft"
        busy={removing}
        busyLabel="Removing…"
        onConfirm={() => void confirmRemoval()}
        onCancel={cancelRemoval}
      />
    </div>
  )
}
