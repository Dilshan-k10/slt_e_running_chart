import { useMemo, useState } from 'react'
import { useSearchParams } from 'react-router'
import Alert, { type AlertTone } from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import Card from '../../../../components/ui/Card'
import ConfirmDialog from '../../../../components/ui/ConfirmDialog'
import EmptyState from '../../../../components/ui/EmptyState'
import PageHeader from '../../../../components/ui/PageHeader'
import { MANUAL_TRIP_CONFIG } from '../../../../config/manualTripConfig'
import { useCurrentUserContext } from '../../../../context/currentUserContext'
import { useAsyncData, type AsyncLoader } from '../../../../hooks/useAsyncData'
import { getApprovableVehicles } from '../../../../services/dailyTripService'
import { deleteManualTrip, getManualTrips } from '../../../../services/manualTripService'
import type { ManualTrip } from '../../../../types/manualTrip'
import { formatSlashDate } from '../../../../utils/date'
import { hasAnyPermission } from '../../../../utils/permissions'
import AddManualTripDialog from './AddManualTripDialog'
import ManualTripsSearchForm from './ManualTripsSearchForm'
import ManualTripsTable from './ManualTripsTable'
import { manualTripKey } from './manualTripLabels'

interface Flash {
  tone: AlertTone
  message: string
}

const errorText = (reason: unknown) => (reason instanceof Error ? reason.message : 'Something went wrong.')

export default function ManualTripInfoPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const queryVehicle = searchParams.get('vehicleNo') ?? ''
  const hasQuery = queryVehicle !== ''

  const { user } = useCurrentUserContext()
  const canAdd = hasAnyPermission(user, [MANUAL_TRIP_CONFIG.addPermission])
  const canDelete = hasAnyPermission(user, [MANUAL_TRIP_CONFIG.deletePermission])

  const [draftVehicle, setDraftVehicle] = useState(queryVehicle)
  const [syncedVehicle, setSyncedVehicle] = useState(queryVehicle)
  const [expanded, setExpanded] = useState<ReadonlySet<string>>(() => new Set())
  const [flash, setFlash] = useState<Flash | null>(null)
  const [addOpen, setAddOpen] = useState(false)
  const [pendingDelete, setPendingDelete] = useState<ManualTrip | null>(null)
  const [deleting, setDeleting] = useState(false)

  if (syncedVehicle !== queryVehicle) {
    setSyncedVehicle(queryVehicle)
    setDraftVehicle(queryVehicle)
    setExpanded(new Set())
    setFlash(null)
    setAddOpen(false)
  }

  const vehicles = useAsyncData(getApprovableVehicles)
  const vehicleAllowed = vehicles.data?.some((vehicle) => vehicle.vehicleNo === queryVehicle) ?? false

  const loadTrips = useMemo<AsyncLoader<ManualTrip[]> | null>(
    () => (hasQuery && vehicleAllowed ? (signal) => getManualTrips(queryVehicle, signal) : null),
    [hasQuery, vehicleAllowed, queryVehicle],
  )
  const trips = useAsyncData(loadTrips)

  const handleSearch = () => {
    setFlash(null)
    if (draftVehicle === queryVehicle) {
      trips.reload()
      return
    }
    setSearchParams({ vehicleNo: draftVehicle })
  }

  const toggleExpanded = (key: string) =>
    setExpanded((current) => {
      const next = new Set(current)
      if (next.has(key)) next.delete(key)
      else next.add(key)
      return next
    })

  const handleSaved = (trip: ManualTrip) => {
    setAddOpen(false)
    setFlash({ tone: 'success', message: `Manual trip added for ${trip.vehicleNo} on ${formatSlashDate(trip.eventDate)}.` })
    trips.reload()
  }

  const confirmDelete = async () => {
    if (!pendingDelete) return
    const trip = pendingDelete
    setDeleting(true)
    try {
      await deleteManualTrip(trip.vehicleNo, trip.eventDate, trip.orderNo)
      setExpanded((current) => {
        const next = new Set(current)
        next.delete(manualTripKey(trip))
        return next
      })
      setFlash({ tone: 'success', message: `Manual trip for ${trip.vehicleNo} on ${formatSlashDate(trip.eventDate)} was deleted.` })
      trips.reload()
    } catch (reason) {
      setFlash({ tone: 'error', message: `Could not delete the manual trip: ${errorText(reason)}` })
    } finally {
      setDeleting(false)
      setPendingDelete(null)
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
          <EmptyState align="start" message="Select vehicle No to see Manual Trips Information records." />
        </Card>
      )
    }
    if (vehicles.isLoading || (vehicleAllowed && trips.isLoading && !trips.data)) {
      return (
        <Card padding="table">
          <EmptyState variant="loading" message="Loading manual trips…" />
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
    if (trips.error) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={trips.error.message} action={retry(trips.reload)} />
        </Card>
      )
    }
    if (!trips.data) return null

    return (
      <Card padding="table" aria-label="Manual trips" aria-busy={trips.isLoading} className="flex flex-col gap-[22px]">
        {canAdd && (
          <div className="flex justify-end">
            <Button variant="success-soft" size="compact" onClick={() => setAddOpen(true)} className="w-full sm:w-auto">
              + ADD NEW
            </Button>
          </div>
        )}
        {trips.data.length === 0 ? (
          <EmptyState message="No manual trips found for this vehicle" />
        ) : (
          <ManualTripsTable
            trips={trips.data}
            expandedKeys={expanded}
            onToggleExpanded={toggleExpanded}
            canDelete={canDelete}
            onDelete={setPendingDelete}
          />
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

      <Card aria-label="Search manual trips" className="flex flex-col gap-[22px]">
        <PageHeader title="Manual Trip Information" />
        {vehicles.error && (
          <Alert tone="error">
            <div className="flex flex-wrap items-center justify-between gap-3">
              <span>Could not load your vehicles: {vehicles.error.message}</span>
              {retry(vehicles.reload)}
            </div>
          </Alert>
        )}
        <ManualTripsSearchForm
          vehicles={vehicles.data}
          vehiclesLoading={vehicles.isLoading}
          vehicleNo={draftVehicle}
          onVehicleChange={setDraftVehicle}
          onSearch={handleSearch}
        />
      </Card>

      {renderResults()}

      {addOpen && canAdd && (
        <AddManualTripDialog vehicleNo={queryVehicle} onClose={() => setAddOpen(false)} onSaved={handleSaved} />
      )}

      <ConfirmDialog
        open={pendingDelete !== null}
        title="Delete manual trip"
        message={
          pendingDelete && (
            <>
              Delete the manual trip for <strong>{pendingDelete.vehicleNo}</strong> on{' '}
              <strong>{formatSlashDate(pendingDelete.eventDate)}</strong>? This cannot be undone.
            </>
          )
        }
        confirmLabel="Delete"
        confirmVariant="danger-soft"
        busy={deleting}
        busyLabel="Deleting…"
        onConfirm={() => void confirmDelete()}
        onCancel={() => setPendingDelete(null)}
      />
    </div>
  )
}
