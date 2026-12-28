using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Services;

/// <summary>
/// Builds valid PDF, Excel (OpenXML .xlsx), and Word (OpenXML .docx) export files for reports.
/// </summary>
public static class ReportExportBuilder
{
    public sealed record ExportedFile(byte[] Content, string ContentType, string FileName);

    public static ExportedFile Build(
        string normalizedFormat,
        string baseFileName,
        ReportParametersDto parameters,
        ReportSummaryDto summary,
        IReadOnlyList<RunningChartReportRowDto>? runningChartRows,
        FuelSlipReportRowDto? fuelSlip)
    {
        var headers = runningChartRows is not null
            ? new[]
            {
                "Date", "Order No", "Start Time", "End Time", "Start Location", "End Location",
                "Mileage (km)", "Duration", "Purpose", "Comments", "Approved By", "Driver Name"
            }
            : new[]
            {
                "Ref No", "Vehicle No", "Pumped On", "Fuel Type", "Liters", "Value", "Invoice No", "Supplier", "Updated By"
            };

        var tableRows = BuildStringRows(runningChartRows, fuelSlip);
        var metadataLines = BuildMetadataLines(parameters, summary);

        return normalizedFormat switch
        {
            "EXCELOPENXML" => new ExportedFile(
                BuildXlsx(parameters.Title, metadataLines, headers, tableRows),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{baseFileName}.xlsx"),
            "WORDOPENXML" => new ExportedFile(
                BuildDocx(parameters.Title, metadataLines, headers, tableRows),
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                $"{baseFileName}.docx"),
            "PDF" => new ExportedFile(
                BuildPdf(parameters.Title, metadataLines, headers, tableRows),
                "application/pdf",
                $"{baseFileName}.pdf"),
            _ => throw new InvalidOperationException($"Unsupported export format '{normalizedFormat}'.")
        };
    }

    public static ExportedFile BuildSummaryNotApprovedExcel(
        string sheetName,
        string title,
        string baseFileName,
        IReadOnlyList<SummaryNotApprovedRowDto> rows)
    {
        var headers = new[]
        {
            "VEHICLENO",
            "VEHICLETYPE",
            "RC_APPR1_NAME",
            "RC_APPR2_NAME",
            "USERDIVISION",
            "USERSECTION"
        };

        var tableRows = rows.Select(r => new[]
        {
            r.VehicleNo,
            r.VehicleType ?? string.Empty,
            r.RcAppr1Name ?? string.Empty,
            r.RcAppr2Name ?? string.Empty,
            r.UserDivision ?? string.Empty,
            r.UserSection ?? string.Empty
        }).ToList();

        return new ExportedFile(
            BuildXlsx(sheetName, [title], headers, tableRows, includeBlankRowBeforeHeaders: false),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"{baseFileName}.xlsx");
    }

    private static List<string[]> BuildStringRows(
        IReadOnlyList<RunningChartReportRowDto>? runningChartRows,
        FuelSlipReportRowDto? fuelSlip)
    {
        var rows = new List<string[]>();
        if (runningChartRows is not null)
        {
            foreach (var r in runningChartRows)
            {
                rows.Add([
                    r.EventDate,
                    r.OrderNo.ToString(CultureInfo.InvariantCulture),
                    r.StartTime ?? string.Empty,
                    r.EndTime ?? string.Empty,
                    r.StartLocation ?? string.Empty,
                    r.EndLocation ?? string.Empty,
                    r.MileageKm.ToString("0.00", CultureInfo.InvariantCulture),
                    r.DrivingDuration ?? string.Empty,
                    r.Purpose ?? string.Empty,
                    r.Comments ?? string.Empty,
                    r.ApprovedBy ?? string.Empty,
                    r.DriverName ?? string.Empty
                ]);
            }
        }
        else if (fuelSlip is not null)
        {
            rows.Add([
                fuelSlip.RefNo,
                fuelSlip.VehicleNo,
                fuelSlip.PumpedOn,
                fuelSlip.FuelType ?? string.Empty,
                fuelSlip.PumpedLiters.ToString("0.##", CultureInfo.InvariantCulture),
                fuelSlip.PumpedValue.ToString("0.00", CultureInfo.InvariantCulture),
                fuelSlip.InvoiceNo ?? string.Empty,
                fuelSlip.FuelSupplier ?? string.Empty,
                fuelSlip.UpdatedBy ?? string.Empty
            ]);
        }

        return rows;
    }

    private static List<string> BuildMetadataLines(ReportParametersDto parameters, ReportSummaryDto summary)
    {
        var lines = new List<string>
        {
            "SRI LANKA TELECOM PLC - e-Running Chart",
            $"Title: {parameters.Title}"
        };

        if (!string.IsNullOrWhiteSpace(parameters.VehicleNo))
        {
            lines.Add($"Vehicle No: {parameters.VehicleNo}    Office: {parameters.Office ?? "SLT"}");
        }

        if (!string.IsNullOrWhiteSpace(parameters.FromDate) && !string.IsNullOrWhiteSpace(parameters.ToDate))
        {
            lines.Add($"Period: {parameters.FromDate} to {parameters.ToDate}");
        }

        lines.Add($"Total Records: {summary.TotalRecords}    Total Mileage (km): {summary.TotalMileageKm:0.00}");
        return lines;
    }

    private static byte[] BuildXlsx(
        string sheetName,
        IReadOnlyList<string> metadataLines,
        IReadOnlyList<string> headers,
        IReadOnlyList<string[]> rows,
        bool includeBlankRowBeforeHeaders = true)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            AddZipEntry(archive, "[Content_Types].xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                  <Default Extension="xml" ContentType="application/xml"/>
                  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
                  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
                </Types>
                """);

            AddZipEntry(archive, "_rels/.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
                </Relationships>
                """);

            AddZipEntry(archive, "xl/workbook.xml", $"""
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"
                          xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
                  <sheets>
                    <sheet name="{EscapeXml(SanitizeSheetName(sheetName))}" sheetId="1" r:id="rId1"/>
                  </sheets>
                </workbook>
                """);

            AddZipEntry(archive, "xl/_rels/workbook.xml.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
                </Relationships>
                """);

            var sheet = new StringBuilder();
            sheet.Append("""
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
                  <sheetData>
                """);

            var rowIndex = 1;
            foreach (var line in metadataLines)
            {
                AppendXlsxRow(sheet, rowIndex++, [line]);
            }

            if (includeBlankRowBeforeHeaders)
            {
                rowIndex++; // blank separator row
            }
            AppendXlsxRow(sheet, rowIndex++, headers);
            foreach (var dataRow in rows)
            {
                AppendXlsxRow(sheet, rowIndex++, dataRow);
            }

            sheet.Append("</sheetData></worksheet>");
            AddZipEntry(archive, "xl/worksheets/sheet1.xml", sheet.ToString());
        }

        return stream.ToArray();
    }

    private static void AppendXlsxRow(StringBuilder sb, int rowIndex, IReadOnlyList<string> values)
    {
        sb.Append($"<row r=\"{rowIndex}\">");
        for (var col = 0; col < values.Count; col++)
        {
            var cellRef = $"{ToColumnLetters(col)}{rowIndex}";
            sb.Append($"<c r=\"{cellRef}\" t=\"inlineStr\"><is><t>{EscapeXml(values[col])}</t></is></c>");
        }
        sb.Append("</row>");
    }

    private static byte[] BuildDocx(
        string title,
        IReadOnlyList<string> metadataLines,
        IReadOnlyList<string> headers,
        IReadOnlyList<string[]> rows)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            AddZipEntry(archive, "[Content_Types].xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                  <Default Extension="xml" ContentType="application/xml"/>
                  <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>
                </Types>
                """);

            AddZipEntry(archive, "_rels/.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/>
                </Relationships>
                """);

            var doc = new StringBuilder();
            doc.Append("""
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
                  <w:body>
                """);

            foreach (var line in metadataLines)
            {
                doc.Append($"<w:p><w:r><w:t>{EscapeXml(line)}</w:t></w:r></w:p>");
            }

            doc.Append("<w:tbl><w:tblPr><w:tblBorders><w:top w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"auto\"/><w:left w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"auto\"/><w:bottom w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"auto\"/><w:right w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"auto\"/><w:insideH w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"auto\"/><w:insideV w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"auto\"/></w:tblBorders></w:tblPr>");
            AppendDocxRow(doc, headers);
            foreach (var row in rows)
            {
                AppendDocxRow(doc, row);
            }

            doc.Append("</w:tbl>");
            doc.Append("""
                    <w:sectPr>
                      <w:pgSz w:w="15840" w:h="12240" w:orient="landscape"/>
                      <w:pgMar w:top="1440" w:right="1440" w:bottom="1440" w:left="1440"/>
                    </w:sectPr>
                  </w:body>
                </w:document>
                """);

            AddZipEntry(archive, "word/document.xml", doc.ToString());
        }

        return stream.ToArray();
    }

    private static void AppendDocxRow(StringBuilder sb, IReadOnlyList<string> values)
    {
        sb.Append("<w:tr>");
        foreach (var value in values)
        {
            sb.Append($"<w:tc><w:p><w:r><w:t>{EscapeXml(value)}</w:t></w:r></w:p></w:tc>");
        }
        sb.Append("</w:tr>");
    }

    private static byte[] BuildPdf(
        string title,
        IReadOnlyList<string> metadataLines,
        IReadOnlyList<string> headers,
        IReadOnlyList<string[]> rows)
    {
        // US Letter Landscape: 279.4 mm x 215.9 mm -> 792 x 612 pt, 25.4 mm margins -> 72 pt
        var lines = new List<string>(metadataLines)
        {
            string.Empty,
            string.Join(" | ", headers),
            new string('-', 110)
        };

        if (rows.Count == 0)
        {
            lines.Add("(No matching records found for the selected parameters.)");
        }
        else
        {
            foreach (var row in rows)
            {
                lines.Add(string.Join(" | ", row));
            }
        }

        const int linesPerPage = 38;
        var pageChunks = new List<List<string>>();
        for (var i = 0; i < lines.Count; i += linesPerPage)
        {
            pageChunks.Add(lines.Skip(i).Take(linesPerPage).ToList());
        }

        var objects = new List<string>
        {
            "<< /Type /Catalog /Pages 2 0 R >>"
        };

        var pageObjectIds = new List<int>();
        var nextObjId = 4; // 1=Catalog, 2=Pages, 3=Font
        foreach (var _ in pageChunks)
        {
            pageObjectIds.Add(nextObjId);
            nextObjId += 2; // Page + Content stream
        }

        var kids = string.Join(" ", pageObjectIds.Select(id => $"{id} 0 R"));
        objects.Add($"<< /Type /Pages /Count {pageObjectIds.Count} /Kids [{kids}] >>");
        objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>");

        for (var p = 0; p < pageChunks.Count; p++)
        {
            var contentObjId = pageObjectIds[p] + 1;
            objects.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 792 612] /Resources << /Font << /F1 3 0 R >> >> /Contents {contentObjId} 0 R >>");

            var streamText = new StringBuilder();
            streamText.AppendLine("BT");
            streamText.AppendLine("/F1 8 Tf");
            streamText.AppendLine("72 540 Td");
            streamText.AppendLine("11 TL");

            foreach (var line in pageChunks[p])
            {
                var truncated = line.Length > 130 ? line[..130] : line;
                streamText.AppendLine($"({EscapePdfAscii(truncated)}) Tj T*");
            }

            streamText.AppendLine($"(Page {p + 1} of {pageChunks.Count} - {EscapePdfAscii(title)}) Tj");
            streamText.AppendLine("ET");

            var content = streamText.ToString();
            var contentByteLength = Encoding.ASCII.GetByteCount(content);
            objects.Add($"<< /Length {contentByteLength} >>\nstream\n{content}endstream");
        }

        using var ms = new MemoryStream();
        WriteAscii(ms, "%PDF-1.4\n");

        var offsets = new List<long> { 0 };
        for (var i = 0; i < objects.Count; i++)
        {
            offsets.Add(ms.Position);
            WriteAscii(ms, $"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
        }

        var xrefPosition = ms.Position;
        WriteAscii(ms, $"xref\n0 {objects.Count + 1}\n");
        WriteAscii(ms, "0000000000 65535 f \n");
        for (var i = 1; i <= objects.Count; i++)
        {
            WriteAscii(ms, $"{offsets[i]:D10} 00000 n \n");
        }

        WriteAscii(ms, $"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefPosition}\n%%EOF\n");
        return ms.ToArray();
    }

    private static void AddZipEntry(ZipArchive archive, string entryPath, string content)
    {
        var entry = archive.CreateEntry(entryPath, CompressionLevel.Fastest);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        writer.Write(content);
    }

    private static void WriteAscii(Stream stream, string text)
    {
        var bytes = Encoding.ASCII.GetBytes(text);
        stream.Write(bytes, 0, bytes.Length);
    }

    private static string EscapeXml(string value) =>
        SecurityElement.Escape(value) ?? string.Empty;

    private static string EscapePdfAscii(string value)
    {
        var sb = new StringBuilder(value.Length);
        foreach (var ch in value)
        {
            var safe = ch is >= ' ' and <= '~' ? ch : '?';
            switch (safe)
            {
                case '\\':
                    sb.Append("\\\\");
                    break;
                case '(':
                    sb.Append("\\(");
                    break;
                case ')':
                    sb.Append("\\)");
                    break;
                default:
                    sb.Append(safe);
                    break;
            }
        }
        return sb.ToString();
    }

    private static string SanitizeSheetName(string title)
    {
        var invalid = new HashSet<char>(['\\', '/', '?', '*', '[', ']', ':']);
        var cleaned = new string(title.Where(c => !invalid.Contains(c)).Take(31).ToArray()).Trim();
        return string.IsNullOrWhiteSpace(cleaned) ? "Report" : cleaned;
    }

    private static string ToColumnLetters(int index)
    {
        var sb = new StringBuilder();
        var n = index;
        while (n >= 0)
        {
            sb.Insert(0, (char)('A' + (n % 26)));
            n = (n / 26) - 1;
        }
        return sb.ToString();
    }
}
