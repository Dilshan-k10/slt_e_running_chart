using System.Data;
using ERunningChart.Api.DTOs;
using Oracle.ManagedDataAccess.Client;

namespace ERunningChart.Api.Repositories;

public sealed class ManualTripInfoRepository(IConfiguration configuration)
{
    public async Task<ManualTripEntrySaveStatus> CreateManualTripEntryAsync(
        CreateManualTripEntryRequestDto request,
        string vehicleNo,
        string approvedBy,
        DateOnly eventDate,
        CancellationToken cancellationToken = default)
    {
        var eventDateTime = eventDate.ToDateTime(TimeOnly.MinValue);
        var approvedOn = DateTime.Now;
        await using var connection = await OpenConnectionAsync(cancellationToken);
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        const string summarySql = """
            SELECT COUNT(*)
            FROM RUN_MONTHLY_SUMMARY
            WHERE VEHICLENO = :vehicleNo
              AND SUMMARY_YEAR = :summaryYear
              AND SUMMARY_MONTH = :summaryMonth
            """;

        await using (var command = CreateCommand(summarySql, connection, transaction))
        {
            command.Parameters.Add(
                "vehicleNo",
                OracleDbType.Varchar2,
                vehicleNo,
                ParameterDirection.Input);
            command.Parameters.Add(
                "summaryYear",
                OracleDbType.Int16,
                eventDate.Year,
                ParameterDirection.Input);
            command.Parameters.Add(
                "summaryMonth",
                OracleDbType.Int16,
                eventDate.Month,
                ParameterDirection.Input);

            var approvedSummaryCount = Convert.ToInt32(
                await command.ExecuteScalarAsync(cancellationToken));
            if (approvedSummaryCount > 0)
            {
                return ManualTripEntrySaveStatus.MonthlySummaryApproved;
            }
        }

        if (!string.IsNullOrWhiteSpace(request.Purpose) &&
            !await IsTripPurposeAvailableAsync(
                request.Purpose.Trim(),
                connection,
                transaction,
                cancellationToken))
        {
            return ManualTripEntrySaveStatus.InvalidPurpose;
        }

        const string mileageSql = """
            SELECT MILEAGE
            FROM RUN_MILEAGEINFO
            WHERE VEHICLENO = :vehicleNo
              AND EVENT_DATE = :eventDate
            FOR UPDATE
            """;

        var existingMileageRecord = false;
        await using (var command = CreateCommand(mileageSql, connection, transaction))
        {
            command.Parameters.Add(
                "vehicleNo",
                OracleDbType.Varchar2,
                vehicleNo,
                ParameterDirection.Input);
            command.Parameters.Add(
                "eventDate",
                OracleDbType.Date,
                eventDateTime,
                ParameterDirection.Input);

            var result = await command.ExecuteScalarAsync(cancellationToken);
            existingMileageRecord = result is not null;
        }

        const string tripInfoSql = """
            SELECT COUNT(*)
            FROM RUN_CONSOLIDATED_TRIPINFO
            WHERE VEHICLENO = :vehicleNo
              AND EVENT_DATE = :eventDate
            """;

        await using (var command = CreateCommand(tripInfoSql, connection, transaction))
        {
            command.Parameters.Add(
                "vehicleNo",
                OracleDbType.Varchar2,
                vehicleNo,
                ParameterDirection.Input);
            command.Parameters.Add(
                "eventDate",
                OracleDbType.Date,
                eventDateTime,
                ParameterDirection.Input);

            var tripInfoCount = Convert.ToInt32(
                await command.ExecuteScalarAsync(cancellationToken));
            if (tripInfoCount > 0)
            {
                return ManualTripEntrySaveStatus.EntryAlreadyExists;
            }
        }

        if (existingMileageRecord)
        {
            const string deleteMileageSql = """
                DELETE FROM RUN_MILEAGEINFO
                WHERE VEHICLENO = :vehicleNo
                  AND EVENT_DATE = :eventDate
                """;

            await using var deleteCommand = CreateCommand(deleteMileageSql, connection, transaction);
            deleteCommand.Parameters.Add(
                "vehicleNo",
                OracleDbType.Varchar2,
                vehicleNo,
                ParameterDirection.Input);
            deleteCommand.Parameters.Add(
                "eventDate",
                OracleDbType.Date,
                eventDateTime,
                ParameterDirection.Input);
            await deleteCommand.ExecuteNonQueryAsync(cancellationToken);
        }

        const string insertMileageSql = """
            INSERT INTO RUN_MILEAGEINFO
                (VEHICLENO, EVENT_DATE, MILEAGE, APPROVAL_STATUS, APPROVEDBY,
                 APPROVEDON, DRIVER_SVCNO, DRIVER_NAME, REMARKS, ENTRYTYPE)
            VALUES
                (:vehicleNo, :eventDate, :mileage, 'APPROVED', :approvedBy,
                 :approvedOn, :driverServiceNo, :driverName, :remarks, 'MANUAL')
            """;

        await using (var command = CreateCommand(insertMileageSql, connection, transaction))
        {
            command.Parameters.Add(
                "vehicleNo",
                OracleDbType.Varchar2,
                vehicleNo,
                ParameterDirection.Input);
            command.Parameters.Add(
                "eventDate",
                OracleDbType.Date,
                eventDateTime,
                ParameterDirection.Input);
            command.Parameters.Add(
                "mileage",
                OracleDbType.Decimal,
                request.Mileage,
                ParameterDirection.Input);
            command.Parameters.Add(
                "approvedBy",
                OracleDbType.Varchar2,
                approvedBy,
                ParameterDirection.Input);
            command.Parameters.Add(
                "approvedOn",
                OracleDbType.Date,
                approvedOn,
                ParameterDirection.Input);
            AddNullableVarchar(command, "driverServiceNo", request.DriverServiceNo?.Trim().ToUpperInvariant());
            AddNullableVarchar(command, "driverName", request.DriverName?.Trim());
            AddNullableVarchar(command, "remarks", request.Remarks?.Trim());
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        const string insertTripInfoSql = """
            INSERT INTO RUN_CONSOLIDATED_TRIPINFO
                (VEHICLENO, EVENT_DATE, START_LOCATION, END_LOCATION, MILEAGE,
                 APPROVAL_STATUS, APPROVEDBY, APPROVEDON, PURPOSE, COMMENTS,
                 ENTRYTYPE, ORDER_NO)
            VALUES
                (:vehicleNo, :eventDate, :startLocation, :tripInfo, :mileage,
                 'APPROVED', :approvedBy, :approvedOn, :purpose, :comments,
                 'MANUAL', '1')
            """;

        await using (var command = CreateCommand(insertTripInfoSql, connection, transaction))
        {
            command.Parameters.Add(
                "vehicleNo",
                OracleDbType.Varchar2,
                vehicleNo,
                ParameterDirection.Input);
            command.Parameters.Add(
                "eventDate",
                OracleDbType.Date,
                eventDateTime,
                ParameterDirection.Input);
            command.Parameters.Add(
                "startLocation",
                OracleDbType.Varchar2,
                request.StartLocation.Trim(),
                ParameterDirection.Input);
            command.Parameters.Add(
                "tripInfo",
                OracleDbType.Varchar2,
                request.TripInfo.Trim(),
                ParameterDirection.Input);
            command.Parameters.Add(
                "mileage",
                OracleDbType.Decimal,
                request.Mileage,
                ParameterDirection.Input);
            command.Parameters.Add(
                "approvedBy",
                OracleDbType.Varchar2,
                approvedBy,
                ParameterDirection.Input);
            command.Parameters.Add(
                "approvedOn",
                OracleDbType.Date,
                approvedOn,
                ParameterDirection.Input);
            AddNullableVarchar(command, "purpose", request.Purpose?.Trim());
            AddNullableVarchar(command, "comments", request.Remarks?.Trim());
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return ManualTripEntrySaveStatus.Created;
    }

    public async Task<ManualTripEntryResponseDto?> GetManualTripEntryAsync(
        string vehicleNo,
        DateOnly eventDate,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT VEHICLENO, EVENT_DATE, MILEAGE, ENTRYTYPE
            FROM RUN_MILEAGEINFO
            WHERE VEHICLENO = :vehicleNo
              AND EVENT_DATE = :eventDate
              AND ENTRYTYPE = 'MANUAL'
            """;

        ManualTripRecordDto record;
        await using (var connection = await OpenConnectionAsync(cancellationToken))
        {
            await using var command = CreateCommand(sql, connection);
            command.Parameters.Add(
                "vehicleNo",
                OracleDbType.Varchar2,
                vehicleNo,
                ParameterDirection.Input);
            command.Parameters.Add(
                "eventDate",
                OracleDbType.Date,
                eventDate.ToDateTime(TimeOnly.MinValue),
                ParameterDirection.Input);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            record = new ManualTripRecordDto(
                reader.GetString(0),
                reader.GetDateTime(1),
                Convert.ToDecimal(reader.GetValue(2)),
                reader.IsDBNull(3) ? string.Empty : reader.GetString(3));
        }

        var details = await GetTripDetailsAsync(
            record.VehicleNo,
            record.EventDate,
            cancellationToken);

        return new ManualTripEntryResponseDto(record, details);
    }

    public async Task<IReadOnlyList<ManualTripVehicleDto>> GetEligibleVehiclesAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT VEHICLENO,
                   VEHICLETYPE,
                   (VEHICLENO || ' - ' || VEHICLETYPE) AS VEHICLEDESC
            FROM VDB_ALLCURALLO
            WHERE STATUS != 'DISPOSED'
            ORDER BY VEHICLENO
            """;

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var vehicles = new List<ManualTripVehicleDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            vehicles.Add(new ManualTripVehicleDto(
                reader.GetString(0),
                reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                reader.IsDBNull(2) ? reader.GetString(0) : reader.GetString(2)));
        }

        return vehicles;
    }

    public async Task<ManualTripVehicleDto?> GetEligibleVehicleAsync(
        string vehicleNo,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT VEHICLENO,
                   VEHICLETYPE,
                   (VEHICLENO || ' - ' || VEHICLETYPE) AS VEHICLEDESC
            FROM VDB_ALLCURALLO
            WHERE VEHICLENO = :vehicleNo
              AND STATUS != 'DISPOSED'
            """;

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand(sql, connection);
        command.Parameters.Add(
            "vehicleNo",
            OracleDbType.Varchar2,
            vehicleNo,
            ParameterDirection.Input);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new ManualTripVehicleDto(
            reader.GetString(0),
            reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
            reader.IsDBNull(2) ? reader.GetString(0) : reader.GetString(2));
    }

    public async Task<IReadOnlyList<ManualTripRecordDto>> GetManualTripRecordsAsync(
        string vehicleNo,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT VEHICLENO, EVENT_DATE, MILEAGE, ENTRYTYPE
            FROM RUN_MILEAGEINFO
            WHERE VEHICLENO = :vehicleNo
              AND ENTRYTYPE = 'MANUAL'
            ORDER BY EVENT_DATE DESC
            """;

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand(sql, connection);
        command.Parameters.Add(
            "vehicleNo",
            OracleDbType.Varchar2,
            vehicleNo,
            ParameterDirection.Input);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var records = new List<ManualTripRecordDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            records.Add(new ManualTripRecordDto(
                reader.GetString(0),
                reader.GetDateTime(1),
                Convert.ToDecimal(reader.GetValue(2)),
                reader.IsDBNull(3) ? string.Empty : reader.GetString(3)));
        }

        return records;
    }

    public async Task<ManualTripDetailsDto?> GetTripDetailsAsync(
        string vehicleNo,
        DateTime eventDate,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT START_LOCATION, END_LOCATION, PURPOSE
            FROM RUN_CONSOLIDATED_TRIPINFO
            WHERE VEHICLENO = :vehicleNo
              AND EVENT_DATE = :eventDate
            """;

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand(sql, connection);
        command.Parameters.Add(
            "vehicleNo",
            OracleDbType.Varchar2,
            vehicleNo,
            ParameterDirection.Input);
        command.Parameters.Add(
            "eventDate",
            OracleDbType.Date,
            eventDate,
            ParameterDirection.Input);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new ManualTripDetailsDto(
            reader.IsDBNull(0) ? null : reader.GetString(0),
            reader.IsDBNull(1) ? null : reader.GetString(1),
            reader.IsDBNull(2) ? null : reader.GetString(2));
    }

    public async Task<IReadOnlyList<string>> GetTripPurposesAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT PURPOSE
            FROM RUN_TRIP_PURPOSE
            ORDER BY PURPOSE
            """;

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var purposes = new List<string>();
        while (await reader.ReadAsync(cancellationToken))
        {
            if (!reader.IsDBNull(0))
            {
                purposes.Add(reader.GetString(0));
            }
        }

        return purposes;
    }

    private async Task<OracleConnection> OpenConnectionAsync(
        CancellationToken cancellationToken)
    {
        var connectionString = configuration.GetConnectionString("Oracle");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'Oracle' is not configured. Set ConnectionStrings:Oracle.");
        }

        var connection = new OracleConnection(connectionString);
        var connectionOpened = false;
        try
        {
            await connection.OpenAsync(cancellationToken);
            connectionOpened = true;
            return connection;
        }
        finally
        {
            if (!connectionOpened)
            {
                await connection.DisposeAsync();
            }
        }
    }

    private async Task<bool> IsTripPurposeAvailableAsync(
        string purpose,
        OracleConnection connection,
        OracleTransaction transaction,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT COUNT(*)
            FROM RUN_TRIP_PURPOSE
            WHERE PURPOSE = :purpose
            """;

        await using var command = CreateCommand(sql, connection, transaction);
        command.Parameters.Add(
            "purpose",
            OracleDbType.Varchar2,
            purpose,
            ParameterDirection.Input);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0;
    }

    private static void AddNullableVarchar(OracleCommand command, string name, string? value)
    {
        var parameter = command.Parameters.Add(name, OracleDbType.Varchar2);
        parameter.Direction = ParameterDirection.Input;
        parameter.Value = string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;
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
}

public enum ManualTripEntrySaveStatus
{
    Created,
    MonthlySummaryApproved,
    EntryAlreadyExists,
    InvalidPurpose
}
