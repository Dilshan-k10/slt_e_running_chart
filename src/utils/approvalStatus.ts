import type { ApprovalStatus } from '../types/dailyTrip'

export const tripStatusAfterSave = (approved: boolean): ApprovalStatus => (approved ? 'APPROVED' : 'DISAPPROVED')

export const dayStatusAfterSave = (trips: readonly { approved: boolean }[]): ApprovalStatus =>
  trips.some((trip) => trip.approved) ? 'APPROVED' : 'DISAPPROVED'
