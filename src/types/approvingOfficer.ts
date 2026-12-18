export interface Officer {
  serviceNo: string
  name: string
}

export interface VehicleApprovingOfficers {
  vehicleNo: string
  dailyOfficer: Officer | null
  monthlyOfficer: Officer | null
  executiveOfficer: Officer | null
}
