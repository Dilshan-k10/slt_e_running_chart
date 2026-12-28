interface TankBalanceConfig {
  enforceFirstWeek: boolean
  allowFutureAsAtDate: boolean
  autoFillUpdatedFields: boolean
}

// These rules are waiting for BA confirmation.
export const TANK_BALANCE_CONFIG: TankBalanceConfig = {
  enforceFirstWeek: false,
  allowFutureAsAtDate: false,
  autoFillUpdatedFields: true,
}
