export type ExcelValue = string | number | null

export interface ExcelColumn<T> {
  header: string
  value: (row: T) => ExcelValue
  width?: number
}

export interface ExportToExcelOptions<T> {
  fileName: string
  sheetName?: string
  columns: readonly ExcelColumn<T>[]
  rows: readonly T[]
}

const MAX_SHEET_NAME_LENGTH = 31

const toCell = (value: ExcelValue) => (value === '' ? null : value)

const withExtension = (fileName: string) => (fileName.toLowerCase().endsWith('.xlsx') ? fileName : `${fileName}.xlsx`)

export async function exportToExcel<T>({ fileName, sheetName = 'Sheet1', columns, rows }: ExportToExcelOptions<T>): Promise<void> {
  const { default: writeXlsxFile } = await import('write-excel-file/browser')
  const header = columns.map((column) => ({ value: column.header, fontWeight: 'bold' as const }))
  const body = rows.map((row) => columns.map((column) => toCell(column.value(row))))
  await writeXlsxFile([header, ...body], {
    sheet: sheetName.slice(0, MAX_SHEET_NAME_LENGTH),
    columns: columns.map((column) => ({ width: column.width ?? Math.max(12, column.header.length + 2) })),
    stickyRowsCount: 1,
  }).toFile(withExtension(fileName))
}
