import type { NotApprovedVehicle } from '../../../../types/monthlySummaryReport'
import type { ExcelColumn } from '../../../../utils/exportToExcel'

export type NotApprovedColumn = ExcelColumn<NotApprovedVehicle> & { key: string }

export const NOT_APPROVED_COLUMNS: readonly NotApprovedColumn[] = [
  { key: 'vehicleNo', header: 'Vehicle No', value: (row) => row.vehicleNo, width: 14 },
  { key: 'vehicleType', header: 'Vehicle Type', value: (row) => row.vehicleType, width: 14 },
  { key: 'dailyApprover', header: 'Daily Approving Officer', value: (row) => row.dailyApproverName, width: 28 },
  { key: 'monthlyApprover', header: 'Monthly Approving Officer', value: (row) => row.monthlyApproverName, width: 28 },
  { key: 'userDivision', header: 'User Division', value: (row) => row.userDivision, width: 24 },
  { key: 'userSection', header: 'User Section', value: (row) => row.userSection, width: 24 },
]
