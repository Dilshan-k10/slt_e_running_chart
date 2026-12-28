import { fuelSlipFileName, type FuelSlipData } from './fuelSlipData'
import { saveFuelSlipExcel } from './fuelSlipExcel'
import { buildFuelSlipPdf } from './fuelSlipPdf'
import { buildFuelSlipWord } from './fuelSlipWord'
import { saveBlob } from './saveBlob'

export type FuelSlipFormat = 'pdf' | 'excel' | 'word'

export type FuelSlipDownload = (data: FuelSlipData) => Promise<void>

export const downloadFuelSlipPdf: FuelSlipDownload = async (data) => {
  saveBlob(await buildFuelSlipPdf(data), fuelSlipFileName(data, 'pdf'))
}

export const downloadFuelSlipExcel: FuelSlipDownload = (data) => saveFuelSlipExcel(data, fuelSlipFileName(data, 'xlsx'))

export const downloadFuelSlipWord: FuelSlipDownload = async (data) => {
  saveBlob(await buildFuelSlipWord(data), fuelSlipFileName(data, 'docx'))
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
