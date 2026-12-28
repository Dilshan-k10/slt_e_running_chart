import type { FuelSlipData } from './fuelSlipData'

const CONTENT_WIDTH = 9026
const LABEL_WIDTH = 2600
const GENERATED_WIDTH = 2400
const VALUE_WIDTH = CONTENT_WIDTH - LABEL_WIDTH - GENERATED_WIDTH
const FONT = 'Arial'
const BODY_SIZE = 20
const TITLE_SIZE = 28
const BORDER_COLOR = 'E2E8F0'

export async function buildFuelSlipWord(data: FuelSlipData): Promise<Blob> {
  const { AlignmentType, BorderStyle, Document, Packer, Paragraph, Table, TableCell, TableRow, TextRun, WidthType } =
    await import('docx')

  const none = { style: BorderStyle.NONE, size: 0, color: 'FFFFFF' }
  const noBorders = { top: none, bottom: none, left: none, right: none, insideHorizontal: none, insideVertical: none }

  const cell = (text: string, width: number, options: { bold?: boolean; right?: boolean; span?: number } = {}) =>
    new TableCell({
      width: { size: width, type: WidthType.DXA },
      columnSpan: options.span,
      children: [
        new Paragraph({
          alignment: options.right ? AlignmentType.RIGHT : AlignmentType.LEFT,
          spacing: { after: 160 },
          children: [new TextRun({ text, bold: options.bold })],
        }),
      ],
    })

  const rows = [
    ...data.fields.map(
      (field, index) =>
        new TableRow({
          children: [
            cell(`${field.label} :`, LABEL_WIDTH, { bold: index === 0 }),
            cell(field.value, VALUE_WIDTH + GENERATED_WIDTH, { bold: index === 0, span: 2 }),
          ],
        }),
    ),
    new TableRow({
      children: [
        cell(`${data.updatedBy.label} :`, LABEL_WIDTH),
        cell(data.updatedBy.value, VALUE_WIDTH),
        cell(data.generatedAt, GENERATED_WIDTH, { right: true }),
      ],
    }),
  ]

  const doc = new Document({
    title: data.title,
    styles: { default: { document: { run: { font: FONT, size: BODY_SIZE } } } },
    sections: [
      {
        children: [
          new Paragraph({
            alignment: AlignmentType.CENTER,
            spacing: { after: 360 },
            children: [new TextRun({ text: data.title, bold: true, size: TITLE_SIZE })],
          }),
          new Table({
            width: { size: CONTENT_WIDTH, type: WidthType.DXA },
            columnWidths: [LABEL_WIDTH, VALUE_WIDTH, GENERATED_WIDTH],
            borders: noBorders,
            rows,
          }),
          new Paragraph({
            alignment: AlignmentType.CENTER,
            spacing: { before: 240 },
            border: { top: { style: BorderStyle.SINGLE, size: 6, color: BORDER_COLOR, space: 8 } },
            children: [new TextRun(data.footer)],
          }),
        ],
      },
    ],
  })

  return Packer.toBlob(doc)
}
