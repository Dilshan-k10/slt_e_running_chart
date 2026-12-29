import { FUEL_PUMP_CONFIG, fuelTypeLabel } from '../../config/fuelPumpConfig'
import type { FuelPump } from '../../types/fuelPump'
import { formatDmyDate, formatDmyDateTime, formatGrouped } from '../date'

export interface FuelSlipField {
  label: string
  value: string
}

export interface FuelSlipData {
  title: string
  refNo: string
  fields: FuelSlipField[]
  updatedBy: FuelSlipField
  generatedAt: string
  footer: string
}

const EMPTY = '—'

const FOOTER = 'This is a system generated document and no signature required.'

const orEmpty = (value: string | null | undefined): string => value?.trim() || EMPTY

export const fuelSlipRefNo = (recId: number): string =>
  `${FUEL_PUMP_CONFIG.slipRefPrefix}${String(recId).padStart(FUEL_PUMP_CONFIG.slipRefDigits, '0')}`

export const fuelSlipFileName = (data: FuelSlipData, extension: string): string =>
  `fuel-slip-${data.refNo}.${extension}`

function litersWithFuelType(pump: FuelPump): string {
  const parts = [
    pump.pumpedLiters === null ? null : formatGrouped(pump.pumpedLiters),
    pump.fuelType ? fuelTypeLabel(pump.fuelType).toUpperCase() : null,
  ].filter((part): part is string => part !== null)
  return parts.length > 0 ? parts.join(' - ') : EMPTY
}

export function buildFuelSlipData(pump: FuelPump, now = new Date()): FuelSlipData {
  const refNo = fuelSlipRefNo(pump.recId)
  return {
    title: `Manual Fuel Filling Slip - Ref ${refNo}`,
    refNo,
    fields: [
      { label: 'VEHICLE NO', value: orEmpty(pump.vehicleNo) },
      { label: 'LITERS PUMPED', value: litersWithFuelType(pump) },
      { label: 'VALUE (Rs)', value: pump.pumpedValue === null ? EMPTY : formatGrouped(pump.pumpedValue) },
      { label: 'PUMPED ON', value: orEmpty(formatDmyDate(pump.pumpedOn)) },
      { label: 'INVOICE NO', value: orEmpty(pump.invoiceNo) },
      { label: 'FUEL SUPPLIER', value: orEmpty(pump.fuelSupplier) },
    ],
    updatedBy: { label: 'UPDATED BY', value: orEmpty(pump.updatedBy) },
    generatedAt: formatDmyDateTime(now, { seconds: true }),
    footer: FOOTER,
  }
}
