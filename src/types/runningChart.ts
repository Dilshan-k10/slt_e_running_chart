export interface ViewableVehicle {
  vehicleNo: string
}

export interface RunningChartRecord {
  vehicleNo: string
  eventDate: string
  orderNo: number
  purpose: string | null
  startTime: string | null
  endTime: string | null
  startLocation: string | null
  endLocation: string | null
  mileageKm: number
  approvedBy: string | null
  driverName: string | null
}
