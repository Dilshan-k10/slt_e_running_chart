interface RunningChartConfig {
  approvedOnly: boolean
  maxRangeDays: number
  allowFutureDates: boolean
}

// These rules are waiting for BA confirmation.
export const RUNNING_CHART_CONFIG: RunningChartConfig = {
  approvedOnly: true,
  maxRangeDays: 93,
  allowFutureDates: false,
}
