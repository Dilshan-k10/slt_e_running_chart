using System.Data;
using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Data;
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Repositories;

public sealed class TankBalanceRepository(OracleConnectionFactory factory)
{
    public async Task<IReadOnlyList<TankBalanceVehicleDto>> GetEligibleVehiclesAsync(
        string userId,
        string groupId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT v.VEHICLENO,
                   v.VEHICLETYPE,
                   (v.VEHICLENO || ' - ' || v.VEHICLETYPE) AS VEHICLEDESC
            FROM MONICA.VDB_ALLCURALLO v
            WHERE v.STATUS <> 'DISPOSED'
              AND (:groupId = '0'
                   OR v.RC_APPR1_SVCNO = :userId
                   OR v.RC_APPR2_SVCNO = :userId
                   OR v.LEVEL1_VIEWER = :userId
                   OR v.EXOFFSVCNO = :userId)
            ORDER BY v.VEHICLENO
            """;

        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = CreateCommand(sql, connection);
        AddAccessParameters(command, userId, groupId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var vehicles = new List<TankBalanceVehicleDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var vehicleNo = reader.GetString(0);
            vehicles.Add(new TankBalanceVehicleDto(
                vehicleNo,
                reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                reader.IsDBNull(2) ? vehicleNo : reader.GetString(2)));
        }

        return vehicles;
    }

    public async Task<TankBalanceResponseDto?> GetTankBalanceAsync(
        string vehicleNo,
        string userId,
        string groupId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT v.VEHICLENO,
                   v.VEHICLETYPE,
                   tb.ASAT_DATE,
                   tb.BALANCE_LITERS,
                   ov.FUEL_CONSUMPTION_RATE,
                   tb.UPDATEDBY,
                   tb.UPDATEDON
            FROM MONICA.VDB_ALLCURALLO v
            LEFT JOIN MONICA.RUN_TANKBALANCE tb
              ON tb.VEHICLENO = v.VEHICLENO
            LEFT JOIN MONICA.VDB_OWNEDVEHICLES ov
              ON ov.VEHICLENO = v.VEHICLENO
            WHERE v.VEHICLENO = :vehicleNo
              AND v.STATUS <> 'DISPOSED'
              AND (:groupId = '0'
                   OR v.RC_APPR1_SVCNO = :userId
                   OR v.RC_APPR2_SVCNO = :userId
                   OR v.LEVEL1_VIEWER = :userId
                   OR v.EXOFFSVCNO = :userId)
            """;

        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = CreateCommand(sql, connection);
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        AddAccessParameters(command, userId, groupId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new TankBalanceResponseDto(
            reader.GetString(0),
            reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
            reader.IsDBNull(2) ? null : ToDateTimeOffset(reader.GetDateTime(2)),
            reader.IsDBNull(3) ? null : Convert.ToDecimal(reader.GetValue(3)),
            reader.IsDBNull(4) ? null : Convert.ToDecimal(reader.GetValue(4)),
            reader.IsDBNull(5) ? null : reader.GetString(5),
            reader.IsDBNull(6) ? null : ToDateTimeOffset(reader.GetDateTime(6)));
    }

    public async Task<TankBalanceSaveStatus> SaveTankBalanceAsync(
        string vehicleNo,
        string userId,
        string updatedBy,
        string groupId,
        UpdateTankBalanceRequestDto request,
        CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);

        const string eligibilitySql = """
            SELECT COUNT(*)
            FROM MONICA.VDB_ALLCURALLO v
            WHERE v.VEHICLENO = :vehicleNo
              AND v.STATUS <> 'DISPOSED'
              AND (:groupId = '0'
                   OR v.RC_APPR1_SVCNO = :userId
                   OR v.RC_APPR2_SVCNO = :userId
                   OR v.LEVEL1_VIEWER = :userId
                   OR v.EXOFFSVCNO = :userId)
            """;
        await using (var eligibilityCommand = CreateCommand(
                         eligibilitySql,
                         connection,
                         transaction))
        {
            eligibilityCommand.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            AddAccessParameters(eligibilityCommand, userId, groupId);
            var count = Convert.ToInt32(
                await eligibilityCommand.ExecuteScalarAsync(cancellationToken));
            if (count == 0)
            {
                return TankBalanceSaveStatus.VehicleNotEligible;
            }
        }

        const string existingBalanceSql = """
            SELECT COUNT(*)
            FROM MONICA.RUN_TANKBALANCE
            WHERE VEHICLENO = :vehicleNo
            """;
        bool existingBalance;
        await using (var balanceCommand = CreateCommand(
                         existingBalanceSql,
                         connection,
                         transaction))
        {
            balanceCommand.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            existingBalance = Convert.ToInt32(
                await balanceCommand.ExecuteScalarAsync(cancellationToken)) > 0;
        }

        if (existingBalance)
        {
            const string approvedSummarySql = """
                SELECT COUNT(*)
                FROM MONICA.RUN_MONTHLY_SUMMARY
                WHERE VEHICLENO = :vehicleNo
                """;
            await using var summaryCommand = CreateCommand(
                approvedSummarySql,
                connection,
                transaction);
            summaryCommand.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            if (Convert.ToInt32(await summaryCommand.ExecuteScalarAsync(cancellationToken)) > 0)
            {
                return TankBalanceSaveStatus.MonthlySummaryExists;
            }
        }

        const string ownedVehicleSql = """
            SELECT COUNT(*)
            FROM MONICA.VDB_OWNEDVEHICLES
            WHERE VEHICLENO = :vehicleNo
            """;
        await using (var ownedVehicleCommand = CreateCommand(
                         ownedVehicleSql,
                         connection,
                         transaction))
        {
            ownedVehicleCommand.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            if (Convert.ToInt32(
                    await ownedVehicleCommand.ExecuteScalarAsync(cancellationToken)) == 0)
            {
                return TankBalanceSaveStatus.FuelRateUnavailable;
            }
        }

        var asAtDate = request.AsAtDate!.Value.DateTime.Date;
        var updatedOn = DateTime.Now;
        const string tankBalanceSql = """
            MERGE INTO MONICA.RUN_TANKBALANCE target
            USING (SELECT :vehicleNo AS VEHICLENO FROM DUAL) source
               ON (target.VEHICLENO = source.VEHICLENO)
            WHEN MATCHED THEN
                UPDATE SET target.ASAT_DATE = :asAtDate,
                           target.BALANCE_LITERS = :balanceLiters,
                           target.UPDATEDBY = :updatedBy,
                           target.UPDATEDON = :updatedOn
            WHEN NOT MATCHED THEN
                INSERT (VEHICLENO, ASAT_DATE, BALANCE_LITERS, UPDATEDBY, UPDATEDON)
                VALUES (source.VEHICLENO, :asAtDate, :balanceLiters, :updatedBy, :updatedOn)
            """;
        await using (var balanceCommand = CreateCommand(
                         tankBalanceSql,
                         connection,
                         transaction))
        {
            balanceCommand.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            balanceCommand.Parameters.Add("asAtDate", OracleDbType.Date).Value = asAtDate;
            balanceCommand.Parameters.Add("balanceLiters", OracleDbType.Decimal).Value =
                request.BalanceLiters!.Value;
            balanceCommand.Parameters.Add("updatedBy", OracleDbType.Varchar2).Value = updatedBy;
            balanceCommand.Parameters.Add("updatedOn", OracleDbType.Date).Value = updatedOn;
            await balanceCommand.ExecuteNonQueryAsync(cancellationToken);
        }

        const string updateRateSql = """
            UPDATE MONICA.VDB_OWNEDVEHICLES
            SET FUEL_CONSUMPTION_RATE = :rate
            WHERE VEHICLENO = :vehicleNo
            """;
        await using (var rateCommand = CreateCommand(updateRateSql, connection, transaction))
        {
            rateCommand.Parameters.Add("rate", OracleDbType.Decimal).Value =
                request.FuelConsumptionRate!.Value;
            rateCommand.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            await rateCommand.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return TankBalanceSaveStatus.Saved;
    }

    private static OracleCommand CreateCommand(
        string sql,
        OracleConnection connection,
        OracleTransaction? transaction = null) =>
        new(sql, connection)
        {
            BindByName = true,
            Transaction = transaction
        };

    private static void AddAccessParameters(
        OracleCommand command,
        string userId,
        string groupId)
    {
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
        command.Parameters.Add("groupId", OracleDbType.Varchar2).Value = groupId;
    }

    private static DateTimeOffset ToDateTimeOffset(DateTime value) =>
        new(DateTime.SpecifyKind(value, DateTimeKind.Local));
}

public enum TankBalanceSaveStatus
{
    Saved,
    VehicleNotEligible,
    MonthlySummaryExists,
    FuelRateUnavailable
}
