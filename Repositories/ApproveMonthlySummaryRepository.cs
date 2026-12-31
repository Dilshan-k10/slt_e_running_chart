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

           private static void AddUserScopeParameters(OracleCommand command, CurrentUserDto user)
{
    var isElevated = user.IsElevatedAccess ||
        string.Equals(user.RoleName?.Trim(), "SUPER_ADMIN", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(user.RoleName?.Trim(), "Super admin", StringComparison.OrdinalIgnoreCase);

    var serviceNo = !string.IsNullOrWhiteSpace(user.ServiceNo)
        ? user.ServiceNo.Trim()
        : user.UserId?.Trim();

    command.Parameters.Add("isElevated", OracleDbType.Int32).Value = isElevated ? 1 : 0;
    command.Parameters.Add("userId", OracleDbType.Varchar2).Value =
        string.IsNullOrWhiteSpace(serviceNo) ? DBNull.Value : serviceNo;
}

    public async Task<CurrentUserDto?> GetUserAsync(string userId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return null;

        var normalizedUserId = userId.Trim();
        if (!int.TryParse(normalizedUserId, out var numericUserId))
            return null;

        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT u.USER_ID, u.USERNAME, u.ROLE_ID, r.ROLE_NAME
            FROM ERUN_USERS u
            JOIN ERUN_USER_ROLES r
                ON r.ROLE_ID = u.ROLE_ID
            WHERE u.USER_ID = :userId
              AND u.IS_ACTIVE = 1
            """;
        command.Parameters.Add("userId", OracleDbType.Int32).Value = numericUserId;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            return null;

        var dbUserId = reader.IsDBNull(0) ? normalizedUserId : Convert.ToString(reader.GetValue(0))!.Trim();
        var roleId = reader.IsDBNull(2) ? (int?)null : Convert.ToInt32(reader.GetValue(2));
        var roleName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3).Trim();
        var isElevated =
            string.Equals(roleName, "SUPER_ADMIN", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(roleName, "Super admin", StringComparison.OrdinalIgnoreCase);

        return new CurrentUserDto(dbUserId, roleId, roleName, null, isElevated);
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
            FROM RUN_MONTHLY_SUMMARY m
            JOIN VDB_ALLCURALLO a
                ON a.VEHICLENO = m.VEHICLENO
            WHERE m.SUMMARY_YEAR = :year
              AND m.SUMMARY_MONTH = :month
              AND NVL(a.STATUS, '') <> 'DISPOSED'
              AND (:vehicleNo IS NULL OR UPPER(m.VEHICLENO) LIKE '%' || UPPER(:vehicleNo) || '%')
              AND (:status IS NULL OR UPPER(NVL(m.STATUS, '')) = UPPER(:status))
              AND (
                  :isElevated = 1
                  OR a.EXOFFSVCNO = :userId
                  OR a.RC_APPR1_SVCNO = :userId
                  OR a.RC_APPR2_SVCNO = :userId
              )
            ORDER BY m.VEHICLENO
            """;

        var normalizedVehicle = string.IsNullOrWhiteSpace(vehicleNo) ? null : vehicleNo.Trim();
        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim();

        command.Parameters.Add("year", OracleDbType.Int32).Value = year;
        command.Parameters.Add("month", OracleDbType.Int32).Value = month;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = (object?)normalizedVehicle ?? DBNull.Value;
        command.Parameters.Add("status", OracleDbType.Varchar2).Value = (object?)normalizedStatus ?? DBNull.Value;
        AddUserScopeParameters(command, user);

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
            FROM RUN_MONTHLY_SUMMARY m
            JOIN VDB_ALLCURALLO a
                ON a.VEHICLENO = m.VEHICLENO
            WHERE UPPER(m.VEHICLENO) = :vehicleNo
              AND m.SUMMARY_YEAR = :year
              AND m.SUMMARY_MONTH = :month
              AND NVL(a.STATUS, '') <> 'DISPOSED'
              AND (
                  :isElevated = 1
                  OR a.EXOFFSVCNO = :userId
                  OR a.RC_APPR1_SVCNO = :userId
                  OR a.RC_APPR2_SVCNO = :userId
              )
            """;

        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = normalizedVehicleNo;
        command.Parameters.Add("year", OracleDbType.Int32).Value = year;
        command.Parameters.Add("month", OracleDbType.Int32).Value = month;
        AddUserScopeParameters(command, user);

        var defaultYearMon = $"{year:D4}-{month:D2}";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? MapMonthlySummaryItem(reader, year, month, defaultYearMon)
            : null;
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
                    SELECT a.VEHICLENO,
                           a.VEHICLETYPE
                    FROM VDB_ALLCURALLO a
                    WHERE NVL(a.STATUS, '') <> 'DISPOSED'
                      AND (
                          :isElevated = 1
                          OR a.EXOFFSVCNO = :userId
                          OR a.RC_APPR1_SVCNO = :userId
                          OR a.RC_APPR2_SVCNO = :userId
                      )
                    """;
                AddUserScopeParameters(authCmd, user);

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
                        FROM RUN_MONTHLY_SUMMARY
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
                    MERGE INTO RUN_MONTHLY_SUMMARY tgt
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

                var approvedByValue = decision.Approved && !string.IsNullOrWhiteSpace(user.UserId)
                    ? user.UserId.Trim()[..Math.Min(user.UserId.Trim().Length, 10)]
                    : null;

                upsertCmd.Parameters.Add("approvedBy", OracleDbType.Varchar2).Value =
                    (object?)approvedByValue ?? DBNull.Value;

                upsertCmd.Parameters.Add("approvedOn", OracleDbType.Date).Value =
                    decision.Approved ? (object)now : DBNull.Value;
                upsertCmd.Parameters.Add("remarks", OracleDbType.Varchar2).Value =
                    (object?)decision.Remarks ?? DBNull.Value;

                await upsertCmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            try
            {
                await transaction.RollbackAsync(CancellationToken.None);
            }
            catch (Exception rollbackEx)
            {
                throw new AggregateException("Approval failed and transaction rollback also failed.", ex, rollbackEx);
            }

            throw;
        }
    }

    public async Task<List<SummaryHistoryVehicleMonthDto>> GetSummaryHistoryAsync(
        CurrentUserDto user,
        int? year,
        int? month,
        CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            WITH RankedApproved AS (
                SELECT m.VEHICLENO,
                       m.SUMMARY_YEAR,
                       m.SUMMARY_MONTH,
                       COALESCE(
                           NULLIF(TRIM(m.YEARMON), ''),
                           LPAD(TO_CHAR(m.SUMMARY_YEAR), 4, '0') || '-' || LPAD(TO_CHAR(m.SUMMARY_MONTH), 2, '0')
                       ) AS LAST_APPROVED_SUMMARY_MONTH,
                       ROW_NUMBER() OVER (
                           PARTITION BY m.VEHICLENO
                           ORDER BY m.SUMMARY_YEAR DESC, m.SUMMARY_MONTH DESC, m.APPROVEDON DESC NULLS LAST
                       ) AS RN
                FROM RUN_MONTHLY_SUMMARY m
                JOIN VDB_ALLCURALLO a
                    ON a.VEHICLENO = m.VEHICLENO
                WHERE UPPER(NVL(m.STATUS, '')) = 'APPROVED'
                  AND NVL(a.STATUS, '') <> 'DISPOSED'
                  AND (
                      :isElevated = 1
                      OR a.EXOFFSVCNO = :userId
                      OR a.RC_APPR1_SVCNO = :userId
                      OR a.RC_APPR2_SVCNO = :userId
                  )
            )
            SELECT VEHICLENO,
                   LAST_APPROVED_SUMMARY_MONTH
            FROM RankedApproved
            WHERE RN = 1
              AND (:year IS NULL OR SUMMARY_YEAR = :year)
              AND (:month IS NULL OR SUMMARY_MONTH = :month)
            ORDER BY VEHICLENO
            """;

        AddUserScopeParameters(command, user);
        command.Parameters.Add("year", OracleDbType.Int32).Value = year.HasValue ? year.Value : DBNull.Value;
        command.Parameters.Add("month", OracleDbType.Int32).Value = month.HasValue ? month.Value : DBNull.Value;

        var items = new List<SummaryHistoryVehicleMonthDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var vehicleNo = reader.GetString(0).Trim();
            var yearMon = reader.IsDBNull(1)
                ? (year.HasValue && month.HasValue ? $"{year.Value:D4}-{month.Value:D2}" : string.Empty)
                : reader.GetString(1).Trim();

            items.Add(new SummaryHistoryVehicleMonthDto(vehicleNo, yearMon));
        }

        return items;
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