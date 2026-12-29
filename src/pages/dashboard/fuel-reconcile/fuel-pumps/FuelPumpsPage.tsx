import { useMemo, useState } from 'react'
import { useSearchParams } from 'react-router'
import VehicleSearchForm from '../../../../components/search/VehicleSearchForm'
import Alert from '../../../../components/ui/Alert'
import Button from '../../../../components/ui/Button'
import Card from '../../../../components/ui/Card'
import EmptyState from '../../../../components/ui/EmptyState'
import PageHeader from '../../../../components/ui/PageHeader'
import Pagination from '../../../../components/ui/Pagination'
import { useToast } from '../../../../components/ui/useToast'
import { FUEL_PUMP_CONFIG } from '../../../../config/fuelPumpConfig'
import { HELP_FUEL_PUMPS_PATH } from '../../../../constants/routes'
import { useCurrentUserContext } from '../../../../context/currentUserContext'
import { useAsyncData, type AsyncLoader } from '../../../../hooks/useAsyncData'
import { getFuelPumps } from '../../../../services/fuelPumpService'
import { getViewableVehicles } from '../../../../services/vehicleService'
import type { FuelPump } from '../../../../types/fuelPump'
import { formatIsoDate } from '../../../../utils/date'
import { hasAnyPermission } from '../../../../utils/permissions'
import AddFuelPumpDialog from './AddFuelPumpDialog'
import FuelPumpsTable from './FuelPumpsTable'
import FuelSlipDialog from './FuelSlipDialog'
import { pageOfFuelPumps, parsePage } from './fuelPumpPaging'

const emptyExpanded: ReadonlySet<number> = new Set()

export default function FuelPumpsPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const toast = useToast()
  const queryVehicle = searchParams.get('vehicleNo') ?? ''
  const queryPage = parsePage(searchParams.get('page'))
  const hasQuery = queryVehicle !== ''

  const { user } = useCurrentUserContext()
  const canAdd = hasAnyPermission(user, [FUEL_PUMP_CONFIG.addPermission])

  const [draftVehicle, setDraftVehicle] = useState(queryVehicle)
  const [syncedVehicle, setSyncedVehicle] = useState(queryVehicle)
  const [expanded, setExpanded] = useState(emptyExpanded)
  const [addOpen, setAddOpen] = useState(false)
  const [slipPump, setSlipPump] = useState<FuelPump | null>(null)

  if (syncedVehicle !== queryVehicle) {
    setSyncedVehicle(queryVehicle)
    setDraftVehicle(queryVehicle)
    setExpanded(emptyExpanded)
    setAddOpen(false)
    setSlipPump(null)
  }

  const vehicles = useAsyncData(getViewableVehicles)
  const vehicleAllowed = vehicles.data?.some((vehicle) => vehicle.vehicleNo === queryVehicle) ?? false

  const loadPumps = useMemo<AsyncLoader<FuelPump[]> | null>(
    () => (hasQuery && vehicleAllowed ? (signal) => getFuelPumps(queryVehicle, signal) : null),
    [hasQuery, vehicleAllowed, queryVehicle],
  )
  const pumps = useAsyncData(loadPumps)
  const current = useMemo(() => (pumps.data ? pageOfFuelPumps(pumps.data, queryPage) : null), [pumps.data, queryPage])

  const handleSearch = () => {
    if (draftVehicle === queryVehicle) {
      pumps.reload()
      return
    }
    setSearchParams({ vehicleNo: draftVehicle })
  }

  const goToPage = (page: number) => {
    setExpanded(emptyExpanded)
    setSearchParams(page > 1 ? { vehicleNo: queryVehicle, page: String(page) } : { vehicleNo: queryVehicle }, { replace: true })
  }

  const toggleExpanded = (recId: number) =>
    setExpanded((previous) => {
      const next = new Set(previous)
      if (!next.delete(recId)) next.add(recId)
      return next
    })

  const handlePrintSlip = (pump: FuelPump) => setSlipPump(pump)

  const handleSaved = (pump: FuelPump) => {
    setAddOpen(false)
    toast.success(`Fuel pump entry added for ${pump.vehicleNo} on ${formatIsoDate(pump.pumpedOn)}.`)
    goToPage(1)
    pumps.reload()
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
          <EmptyState align="start" message="Select vehicle No to see Fuel Pumps records." />
        </Card>
      )
    }
    if (vehicles.isLoading || (vehicleAllowed && pumps.isLoading && !pumps.data)) {
      return (
        <Card padding="table">
          <EmptyState variant="loading" message="Loading fuel pump records…" />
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
    if (pumps.error) {
      return (
        <Card padding="table">
          <EmptyState variant="error" message={pumps.error.message} action={retry(pumps.reload)} />
        </Card>
      )
    }
    if (!current) return null

    return (
      <Card padding="table" aria-label="Fuel pumps" aria-busy={pumps.isLoading} className="flex flex-col gap-[22px]">
        {canAdd && (
          <div className="flex justify-end">
            <Button variant="success-soft" size="compact" onClick={() => setAddOpen(true)} className="w-full sm:w-auto">
              + ADD NEW
            </Button>
          </div>
        )}
        {current.rows.length === 0 ? (
          <EmptyState message="No fuel pump records for this vehicle" />
        ) : (
          <>
            <FuelPumpsTable
              pumps={current.rows}
              expandedKeys={expanded}
              onToggleExpanded={toggleExpanded}
              onPrint={handlePrintSlip}
            />
            <Pagination
              page={current.page}
              pageCount={current.pageCount}
              onPageChange={goToPage}
              label="Fuel pump pages"
            />
          </>
        )}
      </Card>
    )
  }

  return (
    <div className="flex w-full flex-col gap-2.5">
      <Card aria-label="Search fuel pumps" className="flex flex-col gap-[22px]">
        <PageHeader title="Fuel Pumps" helpHref={HELP_FUEL_PUMPS_PATH} helpLabel="Help: Fuel Pumps" />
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
          className="sm:pl-5"
        />
      </Card>

      {renderResults()}

      {addOpen && canAdd && (
        <AddFuelPumpDialog vehicleNo={queryVehicle} onClose={() => setAddOpen(false)} onSaved={handleSaved} />
      )}

      {slipPump && <FuelSlipDialog key={slipPump.recId} pump={slipPump} onClose={() => setSlipPump(null)} />}
    </div>
  )
}
