import { useMemo, type ReactNode } from 'react'
import { useParams } from 'react-router'
import Button from '../../../../components/ui/Button'
import Card from '../../../../components/ui/Card'
import EmptyState from '../../../../components/ui/EmptyState'
import PageHeader from '../../../../components/ui/PageHeader'
import { dailyTripsPath } from '../../../../constants/routes'
import { useCurrentUserContext } from '../../../../context/currentUserContext'
import { useAsyncData } from '../../../../hooks/useAsyncData'
import { ApiError } from '../../../../services/apiClient'
import { getApprovableVehicles, getTripPurposes, getTripsForDay } from '../../../../services/dailyTripService'
import { isIsoDate, monthOf } from '../../../../utils/date'
import { hasAnyPermission } from '../../../../utils/permissions'
import TripApprovalEditor from './TripApprovalEditor'

const INSTRUCTIONS =
  'Click on each trip to toggle between APPROVAL status and finally Press APPROVE & SAVE CHANGES button. All Un-Checked Trips will be marked as NOT-APPROVED'

export default function TripInformationPage() {
  const { vehicleNo = '', date = '' } = useParams()
  const { user } = useCurrentUserContext()
  const validDate = isIsoDate(date)
  const backTo = validDate ? dailyTripsPath({ vehicleNo, month: monthOf(date) }) : dailyTripsPath()

  const load = useMemo(
    () =>
      validDate
        ? async (signal: AbortSignal) => {
            const [day, purposes, vehicles] = await Promise.all([
              getTripsForDay(vehicleNo, date, signal),
              getTripPurposes(signal),
              getApprovableVehicles(signal),
            ])
            return { day, purposes, vehicle: vehicles.find((vehicle) => vehicle.vehicleNo === vehicleNo) ?? null }
          }
        : null,
    [validDate, vehicleNo, date],
  )
  const { data, error, isLoading, reload } = useAsyncData(load)

  const userCanApprove = hasAnyPermission(user, ['approveDailyTrips'])
  const header = (
    <PageHeader title="Trip Information" backLink={{ to: backTo, label: 'Back to Daily Trips' }} description={INSTRUCTIONS} />
  )

  let body: ReactNode
  if (!validDate) {
    body = <EmptyState variant="error" message={`"${date}" is not a valid date. Use YYYY-MM-DD.`} />
  } else if (isLoading) {
    body = <EmptyState variant="loading" message="Loading trips…" />
  } else if (error instanceof ApiError && error.status === 404) {
    body = <EmptyState message="No trips found for this day." />
  } else if (error) {
    body = (
      <EmptyState
        variant="error"
        message={error.message}
        action={
          <Button variant="secondary" size="sm" onClick={reload}>
            Try again
          </Button>
        }
      />
    )
  } else if (data && data.day.trips.length === 0) {
    body = <EmptyState message="No trips found for this day." />
  } else if (data) {
    const viewOnlyMessage = data.day.summary.locked
      ? 'This day is locked (the monthly summary has been approved), so its trips can no longer be changed.'
      : !userCanApprove
        ? 'You can view these trips, but you do not have permission to approve them.'
        : !data.vehicle?.canApprove
          ? 'You are not the daily approving officer for this vehicle, so you can view these trips but not approve them.'
          : null

    return (
      <div className="flex w-full flex-col gap-2.5">
        <TripApprovalEditor
          key={`${vehicleNo}|${date}`}
          vehicleNo={vehicleNo}
          date={date}
          day={data.day}
          purposes={data.purposes}
          canEdit={viewOnlyMessage === null}
          viewOnlyMessage={viewOnlyMessage}
          backTo={backTo}
          header={header}
        />
      </div>
    )
  }

  return (
    <div className="flex w-full flex-col gap-2.5">
      <Card className="flex flex-col gap-[22px]">
        {header}
        {body}
      </Card>
    </div>
  )
}
