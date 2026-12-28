import { useMemo, useState } from 'react'
import { useSearchParams } from 'react-router'
import Alert from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import Card from '../../../../components/ui/Card'
import EmptyState from '../../../../components/ui/EmptyState'
import PageHeader from '../../../../components/ui/PageHeader'
import { useCurrentUserContext } from '../../../../context/currentUserContext'
import { useAsyncData, type AsyncLoader } from '../../../../hooks/useAsyncData'
import { getViewableVehicles } from '../../../../services/runningChartService'
import { getTankBalance } from '../../../../services/tankBalanceService'
import type { TankBalanceResult } from '../../../../types/tankBalance'
import ManualTripsSearchForm from '../../approve-running-chart/manual-trips/ManualTripsSearchForm'
import TankBalanceDetails from './TankBalanceDetails'
import TankBalanceForm from './TankBalanceForm'

export default function BalanceInTankPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const queryVehicle = searchParams.get('vehicleNo') ?? ''
  const hasQuery = queryVehicle !== ''

  const { user } = useCurrentUserContext()
  const [draftVehicle, setDraftVehicle] = useState(queryVehicle)
  const [syncedVehicle, setSyncedVehicle] = useState(queryVehicle)
  const [editing, setEditing] = useState(false)

  if (syncedVehicle !== queryVehicle) {
    setSyncedVehicle(queryVehicle)
    setDraftVehicle(queryVehicle)
    setEditing(false)
  }

  const vehicles = useAsyncData(getViewableVehicles)
  const vehicleAllowed = vehicles.data?.some((vehicle) => vehicle.vehicleNo === queryVehicle) ?? false

  const loadBalance = useMemo<AsyncLoader<TankBalanceResult> | null>(
    () => (hasQuery && vehicleAllowed ? (signal) => getTankBalance(queryVehicle, signal) : null),
    [hasQuery, vehicleAllowed, queryVehicle],
  )
  const tankBalance = useAsyncData(loadBalance)

  const reloadDetails = () => {
    setEditing(false)
    tankBalance.reload()
  }

  const handleSearch = () => {
    if (draftVehicle === queryVehicle) {
      reloadDetails()
      return
    }
    setSearchParams({ vehicleNo: draftVehicle })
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
          <EmptyState align="start" message="Select vehicle No to see Tank Balance records." />
        </Card>
      )
    }
    if (vehicles.isLoading || (vehicleAllowed && tankBalance.isLoading)) {
      return (
        <Card padding="table">
          <EmptyState variant="loading" message="Loading tank balance…" />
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
    if (tankBalance.error) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={tankBalance.error.message} action={retry(tankBalance.reload)} />
        </Card>
      )
    }
    if (!tankBalance.data) return null

    const result = tankBalance.data
    const showForm = result.balance ? editing && result.canEdit : result.canInsert

    return (
      <Card padding="table" aria-label="Tank balance">
        {showForm ? (
          <TankBalanceForm
            key={queryVehicle}
            vehicleNo={queryVehicle}
            balance={result.balance}
            fuelConsumptionKmpl={result.fuelConsumptionKmpl}
            serviceNumber={user?.serviceNumber ?? '—'}
            onCancel={result.balance ? () => setEditing(false) : undefined}
            onSaved={reloadDetails}
          />
        ) : (
          <TankBalanceDetails result={result} onEdit={() => setEditing(true)} onCancel={() => setSearchParams({})} />
        )}
      </Card>
    )
  }

  return (
    <div className="flex w-full flex-col gap-2.5">
      <Card aria-label="Search tank balance" className="flex flex-col gap-[22px]">
        <PageHeader title="Balance in Tank" />
        {vehicles.error && (
          <Alert tone="error">
            <div className="flex flex-wrap items-center justify-between gap-3">
              <span>Could not load your vehicles: {vehicles.error.message}</span>
              {retry(vehicles.reload)}
            </div>
          </Alert>
        )}
        <div className="sm:pl-5">
          <ManualTripsSearchForm
            vehicles={vehicles.data}
            vehiclesLoading={vehicles.isLoading}
            vehicleNo={draftVehicle}
            onVehicleChange={setDraftVehicle}
            onSearch={handleSearch}
          />
        </div>
      </Card>

      {renderResults()}
    </div>
  )
}
