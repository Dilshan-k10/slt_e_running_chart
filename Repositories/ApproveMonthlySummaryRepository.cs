using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Repositories;

public class ApproveMonthlySummaryRepository(IConfiguration configuration)
{
    private const decimal MinActualKmRun = 0m;
    private const decimal MaxActualKmRun = 99999.99m;

    private OracleConnection CreateConnection() =>
        new(configuration.GetConnectionString("Oracle")
            ?? throw new InvalidOperationException("Oracle connection string is not configured."));

    public async Task<CurrentUserDto?> GetUserAsync(string userId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return null;

        var normalizedUserId = userId.Trim();

        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT TO_CHAR(GROUPID)
            FROM MONICA.RUN_USERS
            WHERE UPPER(USERID) = UPPER(:userId) AND ACTIVE_STATUS = 'ACTIVE'
            """;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = normalizedUserId;

        var group = await command.ExecuteScalarAsync(cancellationToken);
        if (group is not null && group != DBNull.Value)
            return new CurrentUserDto(normalizedUserId, Convert.ToString(group)!, null);

        command.Parameters.Clear();
        command.CommandText = """
            SELECT REGION
            FROM MONICA.RUN_REGIONS
            WHERE UPPER(REGION_HEAD_SVCNO) = UPPER(:userId)
            """;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = normalizedUserId;

        var region = await command.ExecuteScalarAsync(cancellationToken);
        return region is null || region == DBNull.Value
            ? null
            : new CurrentUserDto(normalizedUserId, "GM", Convert.ToString(region));
    }

    public Task<List<MonthlySummaryItemDto>> GetMonthlySummaryAsync(
        CurrentUserDto user,
        int year,
        int month,
        CancellationToken cancellationToken) =>
        SearchMonthlySummaryAsync(user, year, month, vehicleNo: null, status: null, cancellationToken);

    public async Task<List<MonthlySummaryItemDto>> SearchMonthlySummaryAsync(
        CurrentUserDto user,
        int year,
        int month,
        string? vehicleNo,
        string? status,
        CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT m.VEHICLENO,
                   COALESCE(m.VEHICLETYPE, a.VEHICLETYPE) AS VEHICLETYPE,
                   m.APPROVED_KMRUN,
                   m.NOT_APPROVED_KMRUN,
                   m.TOTAL_FUEL_PUMPS,
                   m.TANK_BALANCE_BOM,
                   m.TOTAL_FUEL_CONSUMED,
                   m.TANK_BALANCE_EOM,
                   m.KMPL,
                   m.APPROVEDBY,
                   m.APPROVEDON,
                   m.REMARKS,
                   m.STATUS,
                   m.ACTUAL_KMRUN,
                   m.YEARMON
            FROM MONICA.RUN_MONTHLY_SUMMARY m
            JOIN MONICA.VDB_ALLCURALLO a
                ON a.VEHICLENO = m.VEHICLENO
            WHERE m.SUMMARY_YEAR = :year
              AND m.SUMMARY_MONTH = :month
              AND a.STATUS <> 'DISPOSED'
              AND (:vehicleNo IS NULL OR UPPER(m.VEHICLENO) LIKE '%' || UPPER(:vehicleNo) || '%')
              AND (:status IS NULL OR UPPER(NVL(m.STATUS, '')) = UPPER(:status))
              AND (
                  :groupId = '0'
                  OR UPPER(a.RC_APPR1_SVCNO) = UPPER(:userId)
                  OR UPPER(a.RC_APPR2_SVCNO) = UPPER(:userId)
                  OR UPPER(a.LEVEL1_VIEWER) = UPPER(:userId)
                  OR UPPER(a.EXOFFSVCNO) = UPPER(:userId)
                  OR EXISTS (
                      SELECT 1
                      FROM MONICA.VDB_ALLOCATIONS alloc
                      WHERE alloc.VEHICLENO = m.VEHICLENO
                        AND (
                            UPPER(alloc.RC_APPR1_SVCNO) = UPPER(:userId)
                            OR UPPER(alloc.RC_APPR2_SVCNO) = UPPER(:userId)
                            OR UPPER(alloc.EXOFFSVCNO) = UPPER(:userId)
                        )
                  )
              )
            ORDER BY m.VEHICLENO
            """;

        var normalizedVehicle = string.IsNullOrWhiteSpace(vehicleNo) ? null : vehicleNo.Trim();
        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim();

        command.Parameters.Add("year", OracleDbType.Int32).Value = year;
        command.Parameters.Add("month", OracleDbType.Int32).Value = month;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = (object?)normalizedVehicle ?? DBNull.Value;
        command.Parameters.Add("status", OracleDbType.Varchar2).Value = (object?)normalizedStatus ?? DBNull.Value;
        command.Parameters.Add("groupId", OracleDbType.Varchar2).Value = user.GroupId ?? string.Empty;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = user.UserId ?? string.Empty;

        var defaultYearMon = $"{year:D4}-{month:D2}";
        var items = new List<MonthlySummaryItemDto>();

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(MapMonthlySummaryItem(reader, year, month, defaultYearMon));
        }

        return items;
    }

    public async Task<MonthlySummaryItemDto?> GetVehicleMonthlySummaryAsync(
        CurrentUserDto user,
        string vehicleNo,
        int year,
        int month,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(vehicleNo))
            return null;

        var normalizedVehicleNo = vehicleNo.Trim().ToUpperInvariant();

        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT m.VEHICLENO,
                   COALESCE(m.VEHICLETYPE, a.VEHICLETYPE) AS VEHICLETYPE,
                   m.APPROVED_KMRUN,
                   m.NOT_APPROVED_KMRUN,
                   m.TOTAL_FUEL_PUMPS,
                   m.TANK_BALANCE_BOM,
                   m.TOTAL_FUEL_CONSUMED,
                   m.TANK_BALANCE_EOM,
                   m.KMPL,
                   m.APPROVEDBY,
                   m.APPROVEDON,
                   m.REMARKS,
                   m.STATUS,
                   m.ACTUAL_KMRUN,
                   m.YEARMON
            FROM MONICA.RUN_MONTHLY_SUMMARY m
            JOIN MONICA.VDB_ALLCURALLO a
                ON a.VEHICLENO = m.VEHICLENO
            WHERE UPPER(m.VEHICLENO) = :vehicleNo
              AND m.SUMMARY_YEAR = :year
              AND m.SUMMARY_MONTH = :month
              AND a.STATUS <> 'DISPOSED'
              AND (
                  :groupId = '0'
                  OR UPPER(a.RC_APPR1_SVCNO) = UPPER(:userId)
                  OR UPPER(a.RC_APPR2_SVCNO) = UPPER(:userId)
                  OR UPPER(a.LEVEL1_VIEWER) = UPPER(:userId)
                  OR UPPER(a.EXOFFSVCNO) = UPPER(:userId)
                  OR EXISTS (
                      SELECT 1
                      FROM MONICA.VDB_ALLOCATIONS alloc
                      WHERE alloc.VEHICLENO = m.VEHICLENO
                        AND (
                            UPPER(alloc.RC_APPR1_SVCNO) = UPPER(:userId)
                            OR UPPER(alloc.RC_APPR2_SVCNO) = UPPER(:userId)
                            OR UPPER(alloc.EXOFFSVCNO) = UPPER(:userId)
                        )
                  )
              )
            """;

        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = normalizedVehicleNo;
        command.Parameters.Add("year", OracleDbType.Int32).Value = year;
        command.Parameters.Add("month", OracleDbType.Int32).Value = month;
        command.Parameters.Add("groupId", OracleDbType.Varchar2).Value = user.GroupId ?? string.Empty;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = user.UserId ?? string.Empty;

        var defaultYearMon = $"{month:D2}";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? MapMonthlySummaryItem(reader, year, month, defaultYearMon)
            : null;
    }

    public async Task<List<MonthlySummaryItemDto>> GetVehicleMonthlySummariesAsync(
        CurrentUserDto user,
        string vehicleNo,
        bool approvedOnly,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(vehicleNo))
            return [];

        var normalizedVehicleNo = vehicleNo.Trim().ToUpperInvariant();

        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT m.VEHICLENO,
                   COALESCE(m.VEHICLETYPE, a.VEHICLETYPE) AS VEHICLETYPE,
                   m.APPROVED_KMRUN,
                   m.NOT_APPROVED_KMRUN,
                   m.TOTAL_FUEL_PUMPS,
                   m.TANK_BALANCE_BOM,
                   m.TOTAL_FUEL_CONSUMED,
                   m.TANK_BALANCE_EOM,
                   m.KMPL,
                   m.APPROVEDBY,
                   m.APPROVEDON,
                   m.REMARKS,
                   m.STATUS,
                   m.ACTUAL_KMRUN,
                   m.YEARMON,
                   m.SUMMARY_YEAR,
                   m.SUMMARY_MONTH
            FROM MONICA.RUN_MONTHLY_SUMMARY m
            JOIN MONICA.VDB_ALLCURALLO a
                ON a.VEHICLENO = m.VEHICLENO
            WHERE UPPER(m.VEHICLENO) = :vehicleNo
              AND a.STATUS <> 'DISPOSED'
              AND (:approvedOnly = 0 OR UPPER(NVL(m.STATUS, '')) = 'APPROVED')
              AND (
                  :groupId = '0'
                  OR UPPER(a.RC_APPR1_SVCNO) = UPPER(:userId)
                  OR UPPER(a.RC_APPR2_SVCNO) = UPPER(:userId)
                  OR UPPER(a.LEVEL1_VIEWER) = UPPER(:userId)
                  OR UPPER(a.EXOFFSVCNO) = UPPER(:userId)
                  OR EXISTS (
                      SELECT 1
                      FROM MONICA.VDB_ALLOCATIONS alloc
                      WHERE alloc.VEHICLENO = m.VEHICLENO
                        AND (
                            UPPER(alloc.RC_APPR1_SVCNO) = UPPER(:userId)
                            OR UPPER(alloc.RC_APPR2_SVCNO) = UPPER(:userId)
                            OR UPPER(alloc.EXOFFSVCNO) = UPPER(:userId)
                        )
                  )
              )
            ORDER BY m.SUMMARY_YEAR DESC, m.SUMMARY_MONTH DESC
            """;

        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = normalizedVehicleNo;
        command.Parameters.Add("approvedOnly", OracleDbType.Int32).Value = approvedOnly ? 1 : 0;
        command.Parameters.Add("groupId", OracleDbType.Varchar2).Value = user.GroupId ?? string.Empty;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = user.UserId ?? string.Empty;

        var items = new List<MonthlySummaryItemDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var y = Convert.ToInt32(reader.GetValue(15));
            var m = Convert.ToInt32(reader.GetValue(16));
            items.Add(MapMonthlySummaryItem(reader, y, m, $"{y:D4}-{m:D2}"));
        }

        return items;
    }

    public async Task SaveMonthlySummaryApprovalAsync(
        CurrentUserDto user,
        SaveMonthlySummaryApprovalRequest request,
        CancellationToken cancellationToken)
    {
        var distinctDecisions = request.Decisions
            .Where(d => !string.IsNullOrWhiteSpace(d.VehicleNo))
            .GroupBy(d => d.VehicleNo.Trim().ToUpperInvariant())
            .Select(g => g.Last())
            .ToList();

        if (distinctDecisions.Count == 0)
            throw new InvalidOperationException("At least one vehicle decision is required.");

        foreach (var decision in distinctDecisions)
        {
            if (decision.ActualKmRun is < MinActualKmRun or > MaxActualKmRun)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(decision.ActualKmRun),
                    $"Actual km run for {decision.VehicleNo} must be between {MinActualKmRun} and {MaxActualKmRun}.");
            }
        }

        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            var authorizedVehicles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var vehicleTypes = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

            await using (var authCmd = connection.CreateCommand())
            {
                authCmd.BindByName = true;
                authCmd.Transaction = (OracleTransaction)transaction;
                authCmd.CommandText = """
                    SELECT a.VEHICLENO, a.VEHICLETYPE
                    FROM MONICA.VDB_ALLCURALLO a
                    WHERE a.STATUS <> 'DISPOSED'
                      AND (
                          :groupId = '0'
                          OR UPPER(a.RC_APPR1_SVCNO) = UPPER(:userId)
                          OR UPPER(a.RC_APPR2_SVCNO) = UPPER(:userId)
                          OR UPPER(a.LEVEL1_VIEWER) = UPPER(:userId)
                          OR UPPER(a.EXOFFSVCNO) = UPPER(:userId)
                          OR EXISTS (
                              SELECT 1
                              FROM MONICA.VDB_ALLOCATIONS alloc
                              WHERE alloc.VEHICLENO = a.VEHICLENO
                                AND (
                                    UPPER(alloc.RC_APPR1_SVCNO) = UPPER(:userId)
                                    OR UPPER(alloc.RC_APPR2_SVCNO) = UPPER(:userId)
                                    OR UPPER(alloc.EXOFFSVCNO) = UPPER(:userId)
                                )
                          )
                      )
                    """;
                authCmd.Parameters.Add("groupId", OracleDbType.Varchar2).Value = user.GroupId ?? string.Empty;
                authCmd.Parameters.Add("userId", OracleDbType.Varchar2).Value = user.UserId ?? string.Empty;

                await using var reader = await authCmd.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    var vNo = reader.GetString(0).Trim().ToUpperInvariant();
                    authorizedVehicles.Add(vNo);
                    vehicleTypes[vNo] = reader.IsDBNull(1) ? null : reader.GetString(1);
                }
            }

            if (distinctDecisions.Any(d => !authorizedVehicles.Contains(d.VehicleNo.Trim().ToUpperInvariant())))
                throw new UnauthorizedAccessException("One or more vehicles are not assigned to the current user.");

            var yearMon = $"{request.Year:D4}-{request.Month:D2}";
            var now = DateTime.Now;

            foreach (var decision in distinctDecisions)
            {
                var vNo = decision.VehicleNo.Trim().ToUpperInvariant();
                var vType = vehicleTypes.GetValueOrDefault(vNo);

                if (decision.Approved)
                {
                    await using var checkCmd = connection.CreateCommand();
                    checkCmd.BindByName = true;
                    checkCmd.Transaction = (OracleTransaction)transaction;
                    checkCmd.CommandText = """
                        SELECT REMARKS
                        FROM MONICA.RUN_MONTHLY_SUMMARY
                        WHERE VEHICLENO = :vehicleNo
                          AND SUMMARY_YEAR = :year
                          AND SUMMARY_MONTH = :month
                        """;
                    checkCmd.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vNo;
                    checkCmd.Parameters.Add("year", OracleDbType.Int32).Value = request.Year;
                    checkCmd.Parameters.Add("month", OracleDbType.Int32).Value = request.Month;

                    var existingRemarksObj = await checkCmd.ExecuteScalarAsync(cancellationToken);
                    var existingRemarks = existingRemarksObj is null or DBNull
                        ? null
                        : Convert.ToString(existingRemarksObj);

                    if (!string.IsNullOrWhiteSpace(existingRemarks) &&
                        existingRemarks.Contains("Not all daily journeys", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            $"Vehicle {vNo} cannot be approved because not all daily journeys for {yearMon} are approved.");
                    }
                }

                await using var upsertCmd = connection.CreateCommand();
                upsertCmd.BindByName = true;
                upsertCmd.Transaction = (OracleTransaction)transaction;
                upsertCmd.CommandText = """
                    MERGE INTO MONICA.RUN_MONTHLY_SUMMARY tgt
                    USING (
                        SELECT :vehicleNo AS VEHICLENO,
                               :year AS SUMMARY_YEAR,
                               :month AS SUMMARY_MONTH
                        FROM DUAL
                    ) src
                    ON (
                        tgt.VEHICLENO = src.VEHICLENO
                        AND tgt.SUMMARY_YEAR = src.SUMMARY_YEAR
                        AND tgt.SUMMARY_MONTH = src.SUMMARY_MONTH
                    )
                    WHEN MATCHED THEN
                        UPDATE SET
                            tgt.STATUS = :status,
                            tgt.ACTUAL_KMRUN = COALESCE(:actualKmRun, tgt.ACTUAL_KMRUN),
                            tgt.APPROVEDBY = :approvedBy,
                            tgt.APPROVEDON = :approvedOn,
                            tgt.REMARKS = COALESCE(:remarks, tgt.REMARKS),
                            tgt.YEARMON = COALESCE(tgt.YEARMON, :yearMon)
                    WHEN NOT MATCHED THEN
                        INSERT (
                            VEHICLENO, VEHICLETYPE, SUMMARY_YEAR, SUMMARY_MONTH, YEARMON,
                            ACTUAL_KMRUN, STATUS, APPROVEDBY, APPROVEDON, REMARKS
                        )
                        VALUES (
                            :vehicleNo, :vehicleType, :year, :month, :yearMon,
                            :actualKmRun, :status, :approvedBy, :approvedOn, :remarks
                        )
                    """;

                upsertCmd.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vNo;
                upsertCmd.Parameters.Add("vehicleType", OracleDbType.Varchar2).Value = (object?)vType ?? DBNull.Value;
                upsertCmd.Parameters.Add("year", OracleDbType.Int32).Value = request.Year;
                upsertCmd.Parameters.Add("month", OracleDbType.Int32).Value = request.Month;
                upsertCmd.Parameters.Add("yearMon", OracleDbType.Varchar2).Value = yearMon;
                upsertCmd.Parameters.Add("actualKmRun", OracleDbType.Decimal).Value =
                    decision.ActualKmRun.HasValue ? decision.ActualKmRun.Value : DBNull.Value;
                upsertCmd.Parameters.Add("status", OracleDbType.Varchar2).Value = decision.Approved ? "APPROVED" : "PENDING";
                upsertCmd.Parameters.Add("approvedBy", OracleDbType.Varchar2).Value =
                    decision.Approved ? (object?)user.UserId ?? DBNull.Value : DBNull.Value;
                upsertCmd.Parameters.Add("approvedOn", OracleDbType.Date).Value =
                    decision.Approved ? (object)now : DBNull.Value;
                upsertCmd.Parameters.Add("remarks", OracleDbType.Varchar2).Value =
                    (object?)decision.Remarks ?? DBNull.Value;

                await upsertCmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            try { await transaction.RollbackAsync(cancellationToken); } catch { }
            throw;
        }
    }

    public async Task<List<MonthlySummaryHistoryDto>> GetMonthlySummaryHistoryAsync(
        CurrentUserDto user,
        CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT m.SUMMARY_YEAR,
                   m.SUMMARY_MONTH,
                   MAX(COALESCE(m.YEARMON, TO_CHAR(m.SUMMARY_YEAR, 'FM0000') || '-' || TO_CHAR(m.SUMMARY_MONTH, 'FM00'))) AS YEARMON,
                   COUNT(*) AS TOTAL_RECORDS,
                   SUM(CASE WHEN UPPER(NVL(m.STATUS, '')) = 'APPROVED' THEN 1 ELSE 0 END) AS APPROVED_COUNT,
                   NVL(SUM(CASE WHEN UPPER(NVL(m.STATUS, '')) = 'APPROVED' THEN COALESCE(m.ACTUAL_KMRUN, m.APPROVED_KMRUN) ELSE 0 END), 0) AS TOTAL_APPROVED_KMRUN,
                   NVL(SUM(m.TOTAL_FUEL_CONSUMED), 0) AS TOTAL_FUEL_CONSUMED,
                   MAX(m.APPROVEDON) AS LAST_APPROVED_ON,
                   MAX(m.APPROVEDBY) KEEP (DENSE_RANK LAST ORDER BY m.APPROVEDON NULLS FIRST) AS LAST_APPROVED_BY
            FROM MONICA.RUN_MONTHLY_SUMMARY m
            JOIN MONICA.VDB_ALLCURALLO a ON a.VEHICLENO = m.VEHICLENO
            WHERE a.STATUS <> 'DISPOSED'
              AND (
                  :groupId = '0'
                  OR UPPER(a.RC_APPR1_SVCNO) = UPPER(:userId)
                  OR UPPER(a.RC_APPR2_SVCNO) = UPPER(:userId)
                  OR UPPER(a.LEVEL1_VIEWER) = UPPER(:userId)
                  OR UPPER(a.EXOFFSVCNO) = UPPER(:userId)
                  OR EXISTS (
                      SELECT 1
                      FROM MONICA.VDB_ALLOCATIONS alloc
                      WHERE alloc.VEHICLENO = m.VEHICLENO
                        AND (
                            UPPER(alloc.RC_APPR1_SVCNO) = UPPER(:userId)
                            OR UPPER(alloc.RC_APPR2_SVCNO) = UPPER(:userId)
                            OR UPPER(alloc.EXOFFSVCNO) = UPPER(:userId)
                        )
                  )
              )
            GROUP BY m.SUMMARY_YEAR, m.SUMMARY_MONTH
            ORDER BY m.SUMMARY_YEAR DESC, m.SUMMARY_MONTH DESC
            """;

        command.Parameters.Add("groupId", OracleDbType.Varchar2).Value = user.GroupId ?? string.Empty;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = user.UserId ?? string.Empty;

        var list = new List<MonthlySummaryHistoryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var y = Convert.ToInt32(reader.GetValue(0));
            var m = Convert.ToInt32(reader.GetValue(1));
            list.Add(new MonthlySummaryHistoryDto(
                y,
                m,
                reader.IsDBNull(2) ? $"{y:D4}-{m:D2}" : Convert.ToString(reader.GetValue(2))!,
                Convert.ToInt32(reader.GetValue(3)),
                Convert.ToInt32(reader.GetValue(4)),
                reader.IsDBNull(5) ? 0m : reader.GetDecimal(5),
                reader.IsDBNull(6) ? 0m : reader.GetDecimal(6),
                reader.IsDBNull(7) ? null : reader.GetDateTime(7),
                reader.IsDBNull(8) ? null : reader.GetString(8)));
        }

        return list;
    }

    private static MonthlySummaryItemDto MapMonthlySummaryItem(
        OracleDataReader reader,
        int year,
        int month,
        string defaultYearMon)
    {
        decimal? GetDec(int idx) => reader.IsDBNull(idx) ? null : reader.GetDecimal(idx);
        string? GetStr(int idx) => reader.IsDBNull(idx) ? null : reader.GetString(idx);

        var status = GetStr(12);
        return new MonthlySummaryItemDto(
            reader.GetString(0),
            GetStr(1),
            year,
            month,
            GetStr(14) ?? defaultYearMon,
            GetDec(2),
            GetDec(3),
            GetDec(13),
            GetDec(4),
            GetDec(5),
            GetDec(6),
            GetDec(7),
            GetDec(8),
            status,
            string.Equals(status, "APPROVED", StringComparison.OrdinalIgnoreCase),
            GetStr(11),
            GetStr(9),
            reader.IsDBNull(10) ? null : reader.GetDateTime(10));
    }
}