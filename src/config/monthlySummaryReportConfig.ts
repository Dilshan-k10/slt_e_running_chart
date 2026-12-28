interface MonthlySummaryReportConfig {
  regionRequired: boolean
  notApproved: {
    includeMissingSummary: boolean
    includeNotApprovedStatus: boolean
  }
}

// These rules are waiting for BA confirmation.
export const MONTHLY_SUMMARY_REPORT_CONFIG: MonthlySummaryReportConfig = {
  regionRequired: false,
  notApproved: {
    includeMissingSummary: true,
    includeNotApprovedStatus: true,
  },
}
