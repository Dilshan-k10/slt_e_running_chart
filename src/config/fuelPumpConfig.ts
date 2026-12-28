import type { Permission } from '../types/permission'

export interface FuelPumpOption {
  value: string
  label: string
}

export type FuelPumpRequiredField = 'pumpedOn' | 'pumpedLiters' | 'pumpedValue' | 'fuelType' | 'infoSource'

interface FuelPumpConfig {
  addPermission: Permission
  fuelTypes: readonly FuelPumpOption[]
  infoSources: readonly FuelPumpOption[]
  defaultInfoSource: string
  pageSize: number
  autoFillUpdated: boolean
  allowFutureDate: boolean
  required: readonly FuelPumpRequiredField[]
  maxLiters: number
  maxValue: number
  fuelTypeMaxLength: number
  infoSourceMaxLength: number
  invoiceNoMaxLength: number
  fuelSupplierMaxLength: number
  updatedByMaxLength: number
  slipRefPrefix: string
  slipRefDigits: number
}

// These rules are waiting for BA confirmation.
export const FUEL_PUMP_CONFIG: FuelPumpConfig = {
  addPermission: 'fuelReconcile',
  fuelTypes: [
    { value: 'PETROL', label: 'Petrol' },
    { value: 'SUPER_PETROL', label: 'Super Petrol' },
    { value: 'DIESEL', label: 'Diesel' },
    { value: 'SUPER_DIESEL', label: 'Super Diesel' },
  ],
  infoSources: [
    { value: 'FUELCARD', label: 'Fuel Card' },
    { value: 'MANUAL', label: 'Manual' },
    { value: 'INVOICE', label: 'Invoice' },
  ],
  defaultInfoSource: 'FUELCARD',
  pageSize: 10,
  autoFillUpdated: true,
  allowFutureDate: false,
  required: ['pumpedOn', 'pumpedLiters', 'pumpedValue', 'fuelType', 'infoSource'],
  maxLiters: 999.999,
  maxValue: 99_999_999.99,
  fuelTypeMaxLength: 20,
  infoSourceMaxLength: 20,
  invoiceNoMaxLength: 20,
  fuelSupplierMaxLength: 50,
  updatedByMaxLength: 10,
  slipRefPrefix: 'FP',
  slipRefDigits: 8,
}

const labelFrom = (options: readonly FuelPumpOption[], value: string | null): string =>
  value ? (options.find((option) => option.value === value)?.label ?? value) : '—'

export const fuelTypeLabel = (value: string | null): string => labelFrom(FUEL_PUMP_CONFIG.fuelTypes, value)

export const infoSourceLabel = (value: string | null): string => labelFrom(FUEL_PUMP_CONFIG.infoSources, value)
