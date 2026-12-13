// These rules are waiting for BA confirmation.
export const TRIP_APPROVAL_CONFIG = {
  showPurposeColumn: true,
  purposeRequiredForApproved: false,
  showRemarkButton: true,
  remarkRequiredForRejectedOutOfHours: true,
  remarkMaxLength: 100,
} as const
