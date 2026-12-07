import { TRIP_APPROVAL_CONFIG } from '../../../../config/tripApprovalConfig'
import type { DailyApprovalRequest, Employee, Trip } from '../../../../types/dailyTrip'

export interface TripDraft {
  approved: boolean
  purposeId: string | null
  remark: string | null
}

export type TripDrafts = Record<number, TripDraft>

export type ApprovalAction = 'approve' | 'disapprove'

export type DriverCheck =
  | { status: 'idle' }
  | { status: 'checking' }
  | { status: 'found'; employee: Employee }
  | { status: 'notFound' }
  | { status: 'error'; message: string }

export interface ApprovalIssues {
  driverMissing: boolean
  remarkMissing: number[]
  purposeMissing: number[]
}

export const createDrafts = (trips: readonly Trip[]): TripDrafts =>
  Object.fromEntries(
    trips.map((trip) => [
      trip.tripId,
      { approved: trip.approvalStatus === 'APPROVED', purposeId: trip.purpose, remark: trip.remark },
    ]),
  )

export const isApprovedFor = (action: ApprovalAction, draft: TripDraft) => action === 'approve' && draft.approved

export function findIssues(
  action: ApprovalAction,
  trips: readonly Trip[],
  drafts: TripDrafts,
  driver: DriverCheck,
): ApprovalIssues {
  return {
    driverMissing: action === 'approve' && driver.status !== 'found',
    remarkMissing: TRIP_APPROVAL_CONFIG.remarkRequiredForRejectedOutOfHours
      ? trips
          .filter(
            (trip) =>
              trip.outOfHours && !isApprovedFor(action, drafts[trip.tripId]) && !drafts[trip.tripId].remark?.trim(),
          )
          .map((trip) => trip.tripId)
      : [],
    purposeMissing: TRIP_APPROVAL_CONFIG.purposeRequiredForApproved
      ? trips
          .filter((trip) => isApprovedFor(action, drafts[trip.tripId]) && !drafts[trip.tripId].purposeId)
          .map((trip) => trip.tripId)
      : [],
  }
}

export const hasIssues = (issues: ApprovalIssues) =>
  issues.driverMissing || issues.remarkMissing.length > 0 || issues.purposeMissing.length > 0

export function buildApprovalRequest(
  action: ApprovalAction,
  trips: readonly Trip[],
  drafts: TripDrafts,
  driver: DriverCheck,
): DailyApprovalRequest {
  return {
    driverServiceNo: driver.status === 'found' ? driver.employee.serviceNo : null,
    trips: trips.map((trip) => {
      const draft = drafts[trip.tripId]
      return {
        tripId: trip.tripId,
        approved: isApprovedFor(action, draft),
        purposeId: draft.purposeId,
        remark: draft.remark?.trim() || null,
      }
    }),
  }
}
