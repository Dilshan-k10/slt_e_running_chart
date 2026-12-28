using System.Globalization;
using System.Text;
using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Data;
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Repositories;

/// <summary>
/// Queries Running Chart and Fuel Slip report datasets from Oracle.
/// </summary>
public sealed class ReportRepository(OracleConnectionFactory connectionFactory)
{
    public async Task<(IReadOnlyList<RunningChartReportRowDto> Rows, decimal TotalMileageKm, string? TotalDrivingDuration)> GetRunningChartDataAsync(
        string vehicleNo,
        DateTime fromDate,
        DateTime toDate,
        string? search,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;

        var where = new StringBuilder("""
             WHERE UPPER(t.VEHICLENO) = UPPER(:vehicleNo)
               AND UPPER(t.APPROVAL_STATUS) = 'APPROVED'
               AND TRUNC(t.EVENT_DATE) BETWEEN TRUNC(:fromDate) AND TRUNC(:toDate)
            """);

        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        command.Parameters.Add("fromDate", OracleDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("toDate", OracleDbType.Date).Value = toDate.Date;

        if (!string.IsNullOrWhiteSpace(search))
        {
            where.Append("""
                   AND (
                        UPPER(NVL(t.START_LOCATION, '')) LIKE UPPER(:search)
                     OR UPPER(NVL(t.END_LOCATION, '')) LIKE UPPER(:search)
                     OR UPPER(NVL(t.PURPOSE, '')) LIKE UPPER(:search)
                     OR UPPER(NVL(t.COMMENTS, '')) LIKE UPPER(:search)
                     OR UPPER(NVL(t.APPROVEDBY, '')) LIKE UPPER(:search)
                     OR UPPER(NVL(m.DRIVER_NAME, '')) LIKE UPPER(:search)
                   )
                """);
            command.Parameters.Add("search", OracleDbType.Varchar2).Value = $"%{search.Trim()}%";
        }

        command.CommandText = $"""
            SELECT t.VEHICLENO,
                   t.EVENT_DATE,
                   t.START_TIME,
                   t.END_TIME,
                   t.START_LOCATION,
                   t.END_LOCATION,
                   ROUND(NVL(t.MILEAGE, 0), 2) AS MILEAGE,
                   t.DRIVING_DURATION,
                   t.ORDER_NO,
                   t.APPROVEDBY,
                   t.PURPOSE,
                   t.COMMENTS,
                   m.DRIVER_NAME
            FROM RUN_CONSOLIDATED_TRIPINFO t
            LEFT JOIN RUN_MILEAGEINFO m
              ON UPPER(t.VEHICLENO) = UPPER(m.VEHICLENO)
             AND TRUNC(t.EVENT_DATE) = TRUNC(m.EVENT_DATE)
            {where}
            ORDER BY TRUNC(t.EVENT_DATE) ASC, t.START_TIME ASC, t.ORDER_NO ASC
            """;

        var rows = new List<RunningChartReportRowDto>();
        decimal totalMileage = 0m;
        var totalDuration = TimeSpan.Zero;
        var hasDuration = false;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var eventDate = reader.GetDateTime(1);
            var mileage = reader.GetDecimal(6);
            var durationText = ReadNullableText(reader, 7);

            totalMileage += mileage;
            if (TimeSpan.TryParse(durationText, CultureInfo.InvariantCulture, out var parsedDuration))
            {
                totalDuration += parsedDuration;
                hasDuration = true;
            }

            rows.Add(new RunningChartReportRowDto(
                reader.GetString(0).Trim(),
                eventDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ReadNullableText(reader, 2),
                ReadNullableText(reader, 3),
                ReadNullableText(reader, 4),
                ReadNullableText(reader, 5),
                mileage,
                durationText,
                Convert.ToInt32(reader.GetValue(8)),
                ReadNullableText(reader, 9),
                ReadNullableText(reader, 10),
                ReadNullableText(reader, 11),
                ReadNullableText(reader, 12)));
        }

        string? formattedTotalDuration = hasDuration
            ? $"{(int)totalDuration.TotalHours:D2}:{totalDuration.Minutes:D2}:{totalDuration.Seconds:D2}"
            : null;

        return (rows, Math.Round(totalMileage, 2), formattedTotalDuration);
    }

    public async Task<FuelSlipReportRowDto?> GetFuelSlipAsync(
        long recId,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT RECID,
                   VEHICLENO,
                   NVL(PUMPED_LITERS, 0),
                   ROUND(NVL(PUMPED_VALUE, 0), 2),
                   FUEL_TYPE,
                   PUMPED_ON,
                   INVOICENO,
                   FUEL_SUPPLIER,
                   UPDATEDBY
            FROM RUN_FUELPUMPINFO
            WHERE RECID = :recId
            """;
        command.Parameters.Add("recId", OracleDbType.Int64).Value = recId;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        var pumpedOn = reader.IsDBNull(5)
            ? string.Empty
            : reader.GetDateTime(5).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        return new FuelSlipReportRowDto(
            Convert.ToInt64(reader.GetValue(0)),
            "FP" + recId.ToString(CultureInfo.InvariantCulture).PadLeft(8, '0'),
            reader.GetString(1).Trim(),
            reader.GetDecimal(2),
            reader.GetDecimal(3),
            ReadNullableText(reader, 4),
            pumpedOn,
            ReadNullableText(reader, 6),
            ReadNullableText(reader, 7),
            ReadNullableText(reader, 8));
    }

    public async Task<IReadOnlyList<RegionOptionDto>> GetRegionsAsync(CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT REGION, REGION_HEAD_SVCNO, REGION_HEAD_NAME
            FROM RUN_REGIONS
            WHERE REGION IS NOT NULL
            ORDER BY REGION ASC
            """;

        var regions = new List<RegionOptionDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var region = reader.GetString(0).Trim();
            var headSvcNo = ReadNullableText(reader, 1);
            var headName = ReadNullableText(reader, 2);
            var label = string.IsNullOrWhiteSpace(headName)
                ? region
                : $"{region.PadRight(10, '-')}{headName}";

            regions.Add(new RegionOptionDto(region, headSvcNo, headName, label));
        }

        return regions;
    }

    public async Task<IReadOnlyList<SummaryNotApprovedRowDto>> GetSummaryNotApprovedAsync(
        int year,
        int month,
        string regionHeadServiceNo,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT VEHICLENO,
                   VEHICLETYPE,
                   RC_APPR1_NAME,
                   RC_APPR2_NAME,
                   USERDIVISION,
                   USERSECTION
            FROM VDB_ALLCURALLO
            WHERE (VEHICLETYPE IS NULL OR UPPER(VEHICLETYPE) <> 'LEASED')
              AND UPPER(TRIM(LEVEL1_VIEWER)) = UPPER(:regionHeadSvcNo)
              AND VEHICLENO NOT IN (
                  SELECT VEHICLENO
                  FROM RUN_MONTHLY_SUMMARY
                  WHERE SUMMARY_YEAR = :summaryYear
                    AND SUMMARY_MONTH = :summaryMonth
              )
            ORDER BY VEHICLETYPE DESC, VEHICLENO ASC
            """;
        command.Parameters.Add("regionHeadSvcNo", OracleDbType.Varchar2).Value = regionHeadServiceNo.Trim();
        command.Parameters.Add("summaryYear", OracleDbType.Int32).Value = year;
        command.Parameters.Add("summaryMonth", OracleDbType.Int32).Value = month;

        var rows = new List<SummaryNotApprovedRowDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            rows.Add(new SummaryNotApprovedRowDto(
                reader.GetString(0).Trim(),
                ReadNullableText(reader, 1),
                ReadNullableText(reader, 2),
                ReadNullableText(reader, 3),
                ReadNullableText(reader, 4),
                ReadNullableText(reader, 5)));
        }

        return rows;
    }

    private static string? ReadNullableText(OracleDataReader reader, int index) =>
        reader.IsDBNull(index) ? null : Convert.ToString(reader.GetValue(index), CultureInfo.InvariantCulture)?.Trim();
}
