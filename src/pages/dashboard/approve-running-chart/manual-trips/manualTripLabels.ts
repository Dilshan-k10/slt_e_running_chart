import type { ManualTrip, ManualTripKey } from '../../../../types/manualTrip'

export const manualTripKey = ({ vehicleNo, eventDate, orderNo }: ManualTripKey): string =>
  `${vehicleNo}|${eventDate}|${orderNo}`

export const entryTypeLabel = (trip: Pick<ManualTrip, 'entryType'>): string =>
  trip.entryType.charAt(0) + trip.entryType.slice(1).toLowerCase()
