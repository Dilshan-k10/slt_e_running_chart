import { useRef, useState, type ReactNode } from 'react'
import { useNavigate } from 'react-router'
import Alert from '../../../../components/ui/Alert'
import Card from '../../../../components/ui/Card'
import ConfirmDialog from '../../../../components/ui/ConfirmDialog'
import { TRIP_APPROVAL_CONFIG } from '../../../../config/tripApprovalConfig'
import { ApiError } from '../../../../services/apiClient'
import { getEmployee, saveDailyApproval } from '../../../../services/dailyTripService'
import type { DayTrips, TripPurpose } from '../../../../types/dailyTrip'
import { dayStatusAfterSave } from '../../../../utils/approvalStatus'
import type { DailyTripsLocationState } from './flash'
import {
  buildApprovalRequest,
  createDrafts,
  findIssues,
  hasIssues,
  type ApprovalAction,
  type DriverCheck,
  type TripDraft,
  type TripDrafts,
} from './tripApproval'
import TripApprovalTable from './TripApprovalTable'
import TripInfoToolbar from './TripInfoToolbar'
import TripRemarkDialog from './TripRemarkDialog'

export interface TripApprovalEditorProps {
  vehicleNo: string
  date: string
  day: DayTrips
  purposes: readonly TripPurpose[]
  canEdit: boolean
  viewOnlyMessage: string | null
  backTo: string
  header: ReactNode
}

const plural = (count: number, word: string) => `${count} ${word}${count === 1 ? '' : 's'}`

const errorMessage = (reason: unknown) => (reason instanceof Error ? reason.message : 'Something went wrong.')

export default function TripApprovalEditor({
  vehicleNo,
  date,
  day,
  purposes,
  canEdit,
  viewOnlyMessage,
  backTo,
  header,
}: TripApprovalEditorProps) {
  const navigate = useNavigate()
  const { trips, summary } = day
  const [drafts, setDrafts] = useState<TripDrafts>(() => createDrafts(trips))
  const [driverInput, setDriverInput] = useState(summary.driverServiceNo ?? '')
  const [driver, setDriver] = useState<DriverCheck>(() =>
    summary.driverServiceNo && summary.driverName
      ? { status: 'found', employee: { serviceNo: summary.driverServiceNo, name: summary.driverName } }
      : { status: 'idle' },
  )
  const [attempted, setAttempted] = useState<ApprovalAction | null>(null)
  const [confirming, setConfirming] = useState<ApprovalAction | null>(null)
  const [remarkTripId, setRemarkTripId] = useState<number | null>(null)
  const [saving, setSaving] = useState(false)
  const [saveError, setSaveError] = useState<string | null>(null)
  const checkSequence = useRef(0)

  const issues = attempted ? findIssues(attempted, trips, drafts, driver) : null

  const updateDraft = (tripId: number, change: Partial<TripDraft>) =>
    setDrafts((current) => ({ ...current, [tripId]: { ...current[tripId], ...change } }))

  const updateAll = (change: Partial<TripDraft>) =>
    setDrafts((current) =>
      Object.fromEntries(Object.entries(current).map(([tripId, draft]) => [tripId, { ...draft, ...change }])),
    )

  const handleDriverInputChange = (value: string) => {
    checkSequence.current += 1
    setDriverInput(value)
    setDriver({ status: 'idle' })
  }

  const checkDriver = async () => {
    const sequence = ++checkSequence.current
    setDriver({ status: 'checking' })
    try {
      const employee = await getEmployee(driverInput.trim())
      if (sequence === checkSequence.current) setDriver({ status: 'found', employee })
    } catch (reason) {
      if (sequence !== checkSequence.current) return
      setDriver(
        reason instanceof ApiError && reason.status === 404
          ? { status: 'notFound' }
          : { status: 'error', message: `Could not check the driver: ${errorMessage(reason)}` },
      )
    }
  }

  const requestSave = (action: ApprovalAction) => {
    setAttempted(action)
    setSaveError(null)
    if (!hasIssues(findIssues(action, trips, drafts, driver))) setConfirming(action)
  }

  const save = async () => {
    if (!confirming) return
    setSaving(true)
    setSaveError(null)
    try {
      const result = await saveDailyApproval(vehicleNo, date, buildApprovalRequest(confirming, trips, drafts, driver))
      const state: DailyTripsLocationState = {
        flash: {
          tone: 'success',
          message: `Trips for ${vehicleNo} on ${date} were saved. Day status: ${result.approvalStatus}.`,
        },
      }
      navigate(backTo, { state })
    } catch (reason) {
      setSaving(false)
      setConfirming(null)
      setSaveError(`The trips were not saved: ${errorMessage(reason)}`)
    }
  }

  const approvedCount = trips.filter((trip) => drafts[trip.tripId].approved).length
  const confirmMessage =
    confirming === 'disapprove'
      ? `All ${plural(trips.length, 'trip')} will be marked as not approved and the day will be saved as DISAPPROVED.`
      : `${plural(approvedCount, 'trip')} will be approved and ${plural(trips.length - approvedCount, 'trip')} marked as not approved. The day will be saved as ${dayStatusAfterSave(trips.map((trip) => drafts[trip.tripId]))}.`

  const issueMessages = issues
    ? [
        issues.driverMissing && 'Check the driver SVC No before approving.',
        issues.remarkMissing.length > 0 &&
          `Add a remark to ${plural(issues.remarkMissing.length, 'out-of-hours trip')} set to NO (use the + button).`,
        issues.purposeMissing.length > 0 &&
          `Choose a purpose for ${plural(issues.purposeMissing.length, 'approved trip')}.`,
      ].filter((message): message is string => Boolean(message))
    : []

  const remarkTrip = trips.find((trip) => trip.tripId === remarkTripId) ?? null

  return (
    <>
      {viewOnlyMessage && <Alert tone="info">{viewOnlyMessage}</Alert>}
      {saveError && (
        <Alert tone="error" onDismiss={() => setSaveError(null)}>
          {saveError}
        </Alert>
      )}
      {issueMessages.length > 0 && (
        <Alert tone="error">
          <ul className="m-0 list-disc pl-5">
            {issueMessages.map((message) => (
              <li key={message}>{message}</li>
            ))}
          </ul>
        </Alert>
      )}

      <Card aria-label="Driver and actions" className="flex flex-col gap-[22px]">
        {header}
        <TripInfoToolbar
          vehicleNo={vehicleNo}
          date={date}
          driverInput={driverInput}
          driver={driver}
          driverInvalid={issues?.driverMissing ?? false}
          canEdit={canEdit}
          saving={saving}
          onDriverInputChange={handleDriverInputChange}
          onCheckDriver={checkDriver}
          onApprove={() => requestSave('approve')}
          onDisapprove={() => requestSave('disapprove')}
        />
      </Card>

      <Card padding="table" aria-label="Trips">
        <TripApprovalTable
          trips={trips}
          drafts={drafts}
          purposes={purposes}
          canEdit={canEdit}
          remarkMissing={issues?.remarkMissing ?? []}
          purposeMissing={issues?.purposeMissing ?? []}
          onToggle={(tripId, approved) => updateDraft(tripId, { approved })}
          onToggleAll={(approved) => updateAll({ approved })}
          onPurposeChange={(tripId, purposeId) => updateDraft(tripId, { purposeId })}
          onPurposeChangeAll={(purposeId) => updateAll({ purposeId })}
          onOpenRemark={setRemarkTripId}
        />
      </Card>

      {remarkTrip && (
        <TripRemarkDialog
          key={remarkTrip.tripId}
          trip={remarkTrip}
          remark={drafts[remarkTrip.tripId].remark}
          required={
            TRIP_APPROVAL_CONFIG.remarkRequiredForRejectedOutOfHours &&
            remarkTrip.outOfHours &&
            !drafts[remarkTrip.tripId].approved
          }
          readOnly={!canEdit}
          maxLength={TRIP_APPROVAL_CONFIG.remarkMaxLength}
          onSave={(remark) => {
            updateDraft(remarkTrip.tripId, { remark })
            setRemarkTripId(null)
          }}
          onClose={() => setRemarkTripId(null)}
        />
      )}

      <ConfirmDialog
        open={confirming !== null}
        title={confirming === 'disapprove' ? 'Disapprove all trips?' : 'Approve and save changes?'}
        message={confirmMessage}
        confirmLabel={confirming === 'disapprove' ? 'Disapprove All' : 'Approve & Save'}
        confirmVariant={confirming === 'disapprove' ? 'danger-soft' : 'navy'}
        busy={saving}
        onConfirm={save}
        onCancel={() => setConfirming(null)}
      />
    </>
  )
}
