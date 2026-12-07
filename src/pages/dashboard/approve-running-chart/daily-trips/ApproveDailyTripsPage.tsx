import { useMemo, useState } from 'react'
import { useLocation, useSearchParams } from 'react-router'
import Alert from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import Card from '../../../../components/ui/Card'
import EmptyState from '../../../../components/ui/EmptyState'
import PageHeader from '../../../../components/ui/PageHeader'
import { HELP_VEHICLE_TRIP_DETAILS_PATH } from '../../../../constants/routes'
import { useAsyncData, type AsyncLoader } from '../../../../hooks/useAsyncData'
import { getApprovableVehicles, getDailyTrips, getVehicleInfo } from '../../../../services/dailyTripService'
import type { DailyTripSummary, VehicleInfo } from '../../../../types/dailyTrip'
import { currentIsoMonth, isIsoMonth } from '../../../../utils/date'
import DailyTripsSearchForm from './DailyTripsSearchForm'
import DailyTripsTable from './DailyTripsTable'
import type { DailyTripsLocationState } from './flash'
import VehicleInfoLine from './VehicleInfoLine'

interface SearchResults {
  info: VehicleInfo
  days: DailyTripSummary[]
}

export default function ApproveDailyTripsPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const location = useLocation()
  const queryVehicle = searchParams.get('vehicleNo') ?? ''
  const rawMonth = searchParams.get('month') ?? ''
  const queryMonth = isIsoMonth(rawMonth) ? rawMonth : ''
  const hasQuery = queryVehicle !== '' && queryMonth !== ''
  const queryKey = `${queryVehicle}|${queryMonth}`

  const [draft, setDraft] = useState({ vehicleNo: queryVehicle, month: queryMonth })
  const [syncedQueryKey, setSyncedQueryKey] = useState(queryKey)
  if (syncedQueryKey !== queryKey) {
    setSyncedQueryKey(queryKey)
    setDraft({ vehicleNo: queryVehicle, month: queryMonth })
  }

  const [dismissedFlashKey, setDismissedFlashKey] = useState<string | null>(null)
  const flash = (location.state as DailyTripsLocationState | null)?.flash
  const showFlash = flash && dismissedFlashKey !== location.key

  const vehicles = useAsyncData(getApprovableVehicles)
  const vehicleAllowed = vehicles.data?.some((vehicle) => vehicle.vehicleNo === queryVehicle) ?? false

  const loadResults = useMemo<AsyncLoader<SearchResults> | null>(
    () =>
      hasQuery && vehicleAllowed
        ? async (signal) => {
            const [info, days] = await Promise.all([
              getVehicleInfo(queryVehicle, signal),
              getDailyTrips(queryVehicle, queryMonth, signal),
            ])
            return { info, days }
          }
        : null,
    [hasQuery, vehicleAllowed, queryVehicle, queryMonth],
  )
  const results = useAsyncData(loadResults)

  const handleSearch = () => {
    if (draft.vehicleNo === queryVehicle && draft.month === queryMonth) {
      results.reload()
      return
    }
    setSearchParams({ vehicleNo: draft.vehicleNo, month: draft.month })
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
          <EmptyState align="start" message="Select vehicle and month to see Daily Trips records." />
        </Card>
      )
    }
    if (vehicles.isLoading || (vehicleAllowed && results.isLoading && !results.data)) {
      return (
        <Card padding="table">
          <EmptyState variant="loading" message="Loading daily trips…" />
        </Card>
      )
    }
    if (vehicles.error) return null
    if (!vehicleAllowed) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={`Vehicle ${queryVehicle} is not in your list of vehicles for daily approval.`} />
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
      <>
        <Card padding="strip" aria-label="Vehicle details">
          <VehicleInfoLine info={results.data.info} />
        </Card>
        <Card padding="table" aria-label="Daily trips" aria-busy={results.isLoading}>
          {results.data.days.length === 0 ? (
            <EmptyState message="No trips found for this month." />
          ) : (
            <DailyTripsTable days={results.data.days} />
          )}
        </Card>
      </>
    )
  }

  return (
    <div className="flex w-full flex-col gap-2.5">
      {showFlash && (
        <Alert tone={flash.tone} onDismiss={() => setDismissedFlashKey(location.key)}>
          {flash.message}
        </Alert>
      )}

      <Card aria-label="Search daily trips" className="flex flex-col gap-[22px]">
        <PageHeader
          title="Approve Daily Trips"
          helpHref={HELP_VEHICLE_TRIP_DETAILS_PATH}
          helpLabel="Help: Vehicle Trip Details"
        />
        {vehicles.error && (
          <Alert tone="error">
            <div className="flex flex-wrap items-center justify-between gap-3">
              <span>Could not load your vehicles: {vehicles.error.message}</span>
              {retry(vehicles.reload)}
            </div>
          </Alert>
        )}
        <DailyTripsSearchForm
          vehicles={vehicles.data}
          vehiclesLoading={vehicles.isLoading}
          vehicleNo={draft.vehicleNo}
          month={draft.month}
          maxMonth={currentIsoMonth()}
          onVehicleChange={(vehicleNo) => setDraft((current) => ({ ...current, vehicleNo }))}
          onMonthChange={(month) => setDraft((current) => ({ ...current, month }))}
          onSearch={handleSearch}
        />
      </Card>

      {renderResults()}
    </div>
  )
}
