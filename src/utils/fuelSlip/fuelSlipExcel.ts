import type { FuelSlipData } from './fuelSlipData'

const SHEET_NAME = 'Fuel Slip'
const COLUMN_WIDTHS = [18, 34, 24]

export async function saveFuelSlipExcel(data: FuelSlipData, fileName: string): Promise<void> {
  const { default: writeXlsxFile } = await import('write-excel-file/browser')
  const bold = { fontWeight: 'bold' as const }
  const line = { bottomBorderStyle: 'thin' as const, bottomBorderColor: '#e2e8f0' }

  const rows = [
    [{ value: data.title, ...bold, fontSize: 14, align: 'center' as const, columnSpan: 3 }, null, null],
    [null, null, null],
    ...data.fields.map((field, index) => [
      { value: `${field.label} :`, ...(index === 0 ? bold : {}) },
      { value: field.value, ...(index === 0 ? bold : {}), columnSpan: 2 },
      null,
    ]),
    [
      { value: `${data.updatedBy.label} :` },
      { value: data.updatedBy.value },
      { value: data.generatedAt, align: 'right' as const },
    ],
    [line, line, line],
    [{ value: data.footer, align: 'center' as const, columnSpan: 3 }, null, null],
  ]

  await writeXlsxFile(rows, {
    sheet: SHEET_NAME,
    columns: COLUMN_WIDTHS.map((width) => ({ width })),
  }).toFile(fileName)
}
