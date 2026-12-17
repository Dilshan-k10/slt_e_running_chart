interface RunningChartConfig {
  approvedOnly: boolean
  sameMonthOnly: boolean
  allowFutureDates: boolean
}

// These rules are waiting for BA confirmation.
export const RUNNING_CHART_CONFIG: RunningChartConfig = {
  approvedOnly: true,
  sameMonthOnly: true,
  allowFutureDates: false,
}
