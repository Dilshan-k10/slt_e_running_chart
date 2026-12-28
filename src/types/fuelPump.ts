export interface FuelPump {
  recId: number
  vehicleNo: string
  pumpedOn: string
  pumpedLiters: number | null
  pumpedValue: number | null
  fuelType: string | null
  infoSource: string | null
  updatedBy: string | null
  updatedOn: string | null
  invoiceNo: string | null
  fuelSupplier: string | null
}

export type NewFuelPumpRequest = Omit<FuelPump, 'recId'>
