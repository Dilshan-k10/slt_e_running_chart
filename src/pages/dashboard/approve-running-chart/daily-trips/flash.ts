import type { AlertTone } from '../../../../components/ui/Alert'

export interface DailyTripsFlash {
  tone: AlertTone
  message: string
}

export interface DailyTripsLocationState {
  flash?: DailyTripsFlash
}
