export interface Region {
  code: string
  name: string
}

export interface NotApprovedVehicle {
  vehicleNo: string
  vehicleType: string | null
  dailyApproverName: string | null
  monthlyApproverName: string | null
  userDivision: string | null
  userSection: string | null
  region: string | null
}
