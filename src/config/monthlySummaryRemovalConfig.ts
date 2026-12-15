import type { Permission } from '../types/permission'

interface MonthlySummaryRemovalConfig {
  removePermission: Permission
  sequentialRemoval: boolean
}

// These rules are waiting for BA confirmation.
export const MONTHLY_SUMMARY_REMOVAL_CONFIG: MonthlySummaryRemovalConfig = {
  removePermission: 'removeMonthlySummary',
  sequentialRemoval: true,
}

export const canRemoveSummaryAt = (index: number): boolean =>
  !MONTHLY_SUMMARY_REMOVAL_CONFIG.sequentialRemoval || index === 0
