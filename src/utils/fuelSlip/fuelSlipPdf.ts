import type { FuelSlipData } from './fuelSlipData'

const PAGE_WIDTH = 210
const MARGIN = 10
const PADDING = 8
const LABEL_X = MARGIN + PADDING
const VALUE_X = LABEL_X + 52
const RIGHT_X = PAGE_WIDTH - MARGIN - PADDING
const TITLE_SIZE = 14
const BODY_SIZE = 10
const LINE_HEIGHT = 4.5
const ROW_GAP = 8
const BORDER_COLOR = '#e2e8f0'
const TEXT_COLOR = '#0f172a'

export async function buildFuelSlipPdf(data: FuelSlipData): Promise<Blob> {
  const { jsPDF } = await import('jspdf')
  const doc = new jsPDF({ orientation: 'landscape', unit: 'mm', format: 'a5' })
  doc.setProperties({ title: data.title })
  doc.setTextColor(TEXT_COLOR)
  doc.setDrawColor(BORDER_COLOR)
  doc.setLineWidth(0.3)

  let y = MARGIN + 11
  doc.setFont('helvetica', 'bold')
  doc.setFontSize(TITLE_SIZE)
  doc.text(data.title, PAGE_WIDTH / 2, y, { align: 'center', maxWidth: RIGHT_X - LABEL_X })

  y += 13
  doc.setFontSize(BODY_SIZE)
  data.fields.forEach((field, index) => {
    doc.setFont('helvetica', index === 0 ? 'bold' : 'normal')
    const lines: string[] = doc.splitTextToSize(field.value, RIGHT_X - VALUE_X)
    doc.text(`${field.label} :`, LABEL_X, y)
    doc.text(lines, VALUE_X, y)
    y += ROW_GAP + (lines.length - 1) * LINE_HEIGHT
  })

  y += 2
  doc.setFont('helvetica', 'normal')
  const generatedWidth = doc.getTextWidth(data.generatedAt)
  const updatedByLines: string[] = doc.splitTextToSize(data.updatedBy.value, RIGHT_X - generatedWidth - 6 - VALUE_X)
  doc.text(`${data.updatedBy.label} :`, LABEL_X, y)
  doc.text(updatedByLines, VALUE_X, y)
  doc.text(data.generatedAt, RIGHT_X, y, { align: 'right' })
  y += (updatedByLines.length - 1) * LINE_HEIGHT + 7

  doc.line(MARGIN, y, PAGE_WIDTH - MARGIN, y)
  y += 7
  doc.text(data.footer, PAGE_WIDTH / 2, y, { align: 'center' })
  y += 5

  doc.rect(MARGIN, MARGIN, PAGE_WIDTH - MARGIN * 2, y - MARGIN)
  return doc.output('blob')
}
