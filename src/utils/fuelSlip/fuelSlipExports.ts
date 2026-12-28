import type { FuelSlipData } from './fuelSlipData'

export type FuelSlipFormat = 'pdf' | 'excel' | 'word'

export type FuelSlipDownload = (data: FuelSlipData) => Promise<void>

export class FuelSlipExportUnavailableError extends Error {
  readonly formatLabel: string

  constructor(formatLabel: string) {
    super(`${formatLabel} download isn't available yet.`)
    this.name = 'FuelSlipExportUnavailableError'
    this.formatLabel = formatLabel
  }
}

export const downloadFuelSlipPdf: FuelSlipDownload = async () => {
  throw new FuelSlipExportUnavailableError('PDF')
}

export const downloadFuelSlipExcel: FuelSlipDownload = async () => {
  throw new FuelSlipExportUnavailableError('Excel')
}

export const downloadFuelSlipWord: FuelSlipDownload = async () => {
  throw new FuelSlipExportUnavailableError('Word')
}

export interface FuelSlipFormatOption {
  key: FuelSlipFormat
  label: string
  download: FuelSlipDownload
}

export const FUEL_SLIP_FORMATS: readonly FuelSlipFormatOption[] = [
  { key: 'pdf', label: 'PDF', download: downloadFuelSlipPdf },
  { key: 'excel', label: 'Excel', download: downloadFuelSlipExcel },
  { key: 'word', label: 'Word', download: downloadFuelSlipWord },
]

export const printFuelSlip = (): void => window.print()
