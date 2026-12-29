/** A row of RUN_TANKBALANCE. */
export interface TankBalance {
  vehicleNo: string
  asAtDate: string | null
  balanceLiters: number | null
  updatedBy: string | null
  updatedOn: string | null
}

export interface TankBalanceResult {
  /** The balance of the current month (the latest open period), chosen by the backend. */
  balance: TankBalance | null
  previousBalance?: TankBalance | null
  /** The vehicle's current rate (VDB_OWNEDVEHICLES.FUEL_CONSUMPTION_RATE), not part of the balance row. */
  fuelConsumptionKmpl: number | null
  canInsert: boolean
  canEdit: boolean
  reason?: string | null
}

export interface TankBalanceEntry {
  vehicleNo: string
  asAtDate: string
  balanceLiters: number
  /** Sent separately from the balance; the backend decides whether it may update the vehicle's rate. */
  fuelConsumptionKmpl: number
}

export interface TankBalanceUpdate extends TankBalanceEntry {
  /** AS AT DATE of the row being edited, because RUN_TANKBALANCE has no primary key. */
  originalAsAtDate: string | null
}
