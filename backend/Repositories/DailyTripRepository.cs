using ERunningChart.Api.DTOs;
using Oracle.ManagedDataAccess.Client;

namespace ERunningChart.Api.Repositories;

public class DailyTripRepository(IConfiguration configuration)
{
    private OracleConnection CreateConnection() => new(configuration.GetConnectionString("Oracle")
        ?? throw new InvalidOperationException("Oracle connection string is not configured."));

    public async Task<CurrentUserDto?> GetUserAsync(string userId, CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = "SELECT TO_CHAR(GROUPID) FROM MONICA.RUN_USERS WHERE UPPER(USERID) = UPPER(:userId) AND ACTIVE_STATUS = 'ACTIVE'";
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
        var group = await command.ExecuteScalarAsync(cancellationToken);
        if (group is not null && group != DBNull.Value)
            return new CurrentUserDto(userId, Convert.ToString(group)!, null);

        command.CommandText = "SELECT REGION FROM MONICA.RUN_REGIONS WHERE UPPER(REGION_HEAD_SVCNO) = UPPER(:userId)";
        var region = await command.ExecuteScalarAsync(cancellationToken);
        return region is null || region == DBNull.Value ? null : new CurrentUserDto(userId, "GM", Convert.ToString(region));
    }

    public async Task<List<VehicleDto>> GetVehiclesAsync(CurrentUserDto user, CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT VEHICLENO, VEHICLETYPE FROM MONICA.VDB_ALLCURALLO
            WHERE STATUS <> 'DISPOSED'
              AND (:groupId = '0' OR RC_APPR1_SVCNO = :userId OR RC_APPR2_SVCNO = :userId
                   OR LEVEL1_VIEWER = :userId OR EXOFFSVCNO = :userId)
            ORDER BY VEHICLENO
            """;
        command.Parameters.Add("groupId", OracleDbType.Varchar2).Value = user.GroupId;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = user.UserId;
        var vehicles = new List<VehicleDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            vehicles.Add(new VehicleDto(reader.GetString(0), reader.IsDBNull(1) ? "" : reader.GetString(1)));
        return vehicles;
    }

    public async Task<VehicleDetailsDto?> GetVehicleDetailsAsync(string vehicleNo, CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT a.VEHICLENO, v.VEHICLETYPE, v.CATEGORY, v.CATEGORY_TRANSPORT,
                   a.COSTCENTRE, a.ALLOCATION_STARTDATE
            FROM MONICA.VDB_ALLCURALLO a
            JOIN MONICA.VDB_ALLVEHICLES v ON v.VEHICLENO = a.VEHICLENO
            WHERE a.VEHICLENO = :vehicleNo AND v.STATUS <> 'DISPOSED'
            """;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        string? type, category, hiredOwner, costCentre;
        DateTime? allocationDate;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (!await reader.ReadAsync(cancellationToken)) return null;
            type = reader.IsDBNull(1) ? null : reader.GetString(1);
            category = reader.IsDBNull(2) ? null : reader.GetString(2);
            hiredOwner = reader.IsDBNull(3) ? null : reader.GetString(3);
            costCentre = reader.IsDBNull(4) ? null : reader.GetString(4);
            allocationDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5);
        }

        if (costCentre?.Length >= 8)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT ERP_COST_CENTRE FROM MONICA.VDB_OLD_ERP_CC WHERE OLD_COST_CENTRE = :costCentre";
            command.Parameters.Add("costCentre", OracleDbType.Varchar2).Value = costCentre;
            var mapped = await command.ExecuteScalarAsync(cancellationToken);
            if (mapped is not null && mapped != DBNull.Value) costCentre = Convert.ToString(mapped);
        }

        string? costCentreName = null;
        if (!string.IsNullOrEmpty(costCentre))
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT COSTCENTRENAME FROM MONICA.VDB_CC WHERE COSTCENTRE = :costCentre";
            command.Parameters.Add("costCentre", OracleDbType.Varchar2).Value = costCentre;
            var name = await command.ExecuteScalarAsync(cancellationToken);
            if (name is null || name == DBNull.Value)
            {
                command.CommandText = "SELECT USERSECTION FROM MONICA.VDB_COSTCENTRES WHERE COSTCENTRE = :costCentre";
                name = await command.ExecuteScalarAsync(cancellationToken);
            }
            if (name is not null && name != DBNull.Value) costCentreName = Convert.ToString(name);
        }

        return new VehicleDetailsDto(vehicleNo, type, costCentre, costCentreName, category,
            type == "HIRED" ? hiredOwner : "SLT", allocationDate);
    }

    public async Task<PagedResultDto<DailyMileageDto>> GetDaysAsync(string vehicleNo, DateTime? month,
        int page, int pageSize, CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        var filter = " FROM MONICA.RUN_MILEAGEINFO WHERE VEHICLENO = :vehicleNo AND MILEAGE > 0"
            + (month.HasValue
                ? " AND EVENT_DATE >= :startDate AND EVENT_DATE < :endDate"
                : " AND EVENT_DATE >= DATE '2020-01-01'");
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        if (month.HasValue)
        {
            command.Parameters.Add("startDate", OracleDbType.Date).Value = month.Value;
            command.Parameters.Add("endDate", OracleDbType.Date).Value = month.Value.AddMonths(1);
        }
        command.CommandText = "SELECT COUNT(*)" + filter;
        var totalItems = Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));
        command.CommandText = "SELECT EVENT_DATE, DRIVING_DURATION, ROUND(MILEAGE, 2), APPROVAL_STATUS"
            + filter + " ORDER BY EVENT_DATE DESC, ROWID OFFSET :offsetRows ROWS FETCH NEXT :pageSize ROWS ONLY";
        command.Parameters.Add("offsetRows", OracleDbType.Int64).Value = ((long)page - 1) * pageSize;
        command.Parameters.Add("pageSize", OracleDbType.Int32).Value = pageSize;
        var result = new List<DailyMileageDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            result.Add(new DailyMileageDto(reader.GetDateTime(0), reader.IsDBNull(1) ? null : Convert.ToString(reader.GetValue(1)),
                reader.GetDecimal(2), reader.IsDBNull(3) ? null : reader.GetString(3)));
        return new PagedResultDto<DailyMileageDto>(result, page, pageSize, totalItems,
            totalItems / pageSize + (totalItems % pageSize == 0 ? 0 : 1));
    }

    public async Task<List<string>> GetPurposesAsync(CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT PURPOSE FROM MONICA.RUN_TRIP_PURPOSE ORDER BY PURPOSE";
        var result = new List<string>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            if (!reader.IsDBNull(0)) result.Add(reader.GetString(0));
        return result;
    }

    public async Task<string?> GetDriverNameAsync(string serviceNo, CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = "SELECT DISTINCT DRIVER_NAME FROM MONICA.RUN_MILEAGEINFO WHERE DRIVER_SVCNO = :serviceNo";
        command.Parameters.Add("serviceNo", OracleDbType.Varchar2).Value = serviceNo;
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null || result == DBNull.Value ? null : Convert.ToString(result);
    }

    public async Task SaveApprovalAsync(string vehicleNo, DateTime date, CurrentUserDto user,
        ApprovalRequest? approval, DisapproveAllRequest? disapproval, CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();
        try
        {
            await using var command = connection.CreateCommand();
            command.BindByName = true;
            command.Transaction = transaction;
            command.CommandText = "SELECT APPROVAL_STATUS, MILEAGE FROM MONICA.RUN_MILEAGEINFO WHERE VEHICLENO = :vehicleNo AND EVENT_DATE = :eventDate FOR UPDATE";
            command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            command.Parameters.Add("eventDate", OracleDbType.Date).Value = date;
            string? dailyStatus;
            decimal mileage;
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                if (!await reader.ReadAsync(cancellationToken)) throw new InvalidOperationException("Daily mileage record not found.");
                dailyStatus = reader.IsDBNull(0) ? null : reader.GetString(0);
                mileage = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1);
            }

            command.Parameters.Clear();
            command.CommandText = "SELECT COUNT(*) FROM MONICA.RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :vehicleNo AND SUMMARY_YEAR = :year AND SUMMARY_MONTH = :month";
            command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            command.Parameters.Add("year", OracleDbType.Int32).Value = date.Year;
            command.Parameters.Add("month", OracleDbType.Int32).Value = date.Month;
            if (Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0)
                throw new InvalidOperationException("The monthly summary has already been approved.");

            command.Parameters.Clear();
            command.CommandText = "SELECT ORDER_NO, APPROVAL_STATUS FROM MONICA.RUN_CONSOLIDATED_TRIPINFO WHERE VEHICLENO = :vehicleNo AND EVENT_DATE = :eventDate AND MILEAGE > 0 FOR UPDATE";
            command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            command.Parameters.Add("eventDate", OracleDbType.Date).Value = date;
            var trips = new Dictionary<int, string?>();
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                while (await reader.ReadAsync(cancellationToken))
                    trips.Add(Convert.ToInt32(reader.GetValue(0)), reader.IsDBNull(1) ? null : reader.GetString(1));

            if (approval is not null)
            {
                if (trips.Count == 0 || approval.Trips.Count != trips.Count ||
                    approval.Trips.Select(t => t.OrderNo).Distinct().Count() != trips.Count ||
                    approval.Trips.Any(t => !trips.ContainsKey(t.OrderNo)))
                    throw new InvalidOperationException("Submit each current trip exactly once.");

                foreach (var trip in approval.Trips)
                {
                    command.Parameters.Clear();
                    command.CommandText = """
                        UPDATE MONICA.RUN_CONSOLIDATED_TRIPINFO
                        SET APPROVEDON = :approvedOn, APPROVEDBY = :approvedBy, APPROVAL_STATUS = :status,
                            PURPOSE = :purpose, COMMENTS = :comments
                        WHERE VEHICLENO = :vehicleNo AND EVENT_DATE = :eventDate AND ORDER_NO = :orderNo
                        """;
                    command.Parameters.Add("approvedOn", OracleDbType.Date).Value = DateTime.Now;
                    command.Parameters.Add("approvedBy", OracleDbType.Varchar2).Value = user.UserId;
                    command.Parameters.Add("status", OracleDbType.Varchar2).Value = trip.Approved ? "APPROVED" : DBNull.Value;
                    command.Parameters.Add("purpose", OracleDbType.Varchar2).Value = (object?)trip.Purpose ?? DBNull.Value;
                    command.Parameters.Add("comments", OracleDbType.Varchar2).Value = (object?)trip.Comments ?? DBNull.Value;
                    command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
                    command.Parameters.Add("eventDate", OracleDbType.Date).Value = date;
                    command.Parameters.Add("orderNo", OracleDbType.Int32).Value = trip.OrderNo;
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }
            }
            else if (dailyStatus == "APPROVED" || trips.Values.Any(status => status == "APPROVED") || (trips.Count == 0 && mileage > 1m))
                throw new InvalidOperationException("Disapprove all is unavailable for an approved day, an approved trip, or a day with missing trip details.");

            if (disapproval is not null || approval!.Trips.Any(t => t.Approved))
            {
                var driverName = approval?.DriverName ?? disapproval?.DriverName;
                var driverNo = approval?.DriverServiceNo ?? disapproval?.DriverServiceNo;
                command.Parameters.Clear();
                command.CommandText = """
                    UPDATE MONICA.RUN_MILEAGEINFO
                    SET APPROVEDON = :approvedOn, APPROVEDBY = :approvedBy, APPROVAL_STATUS = 'APPROVED',
                        DRIVER_SVCNO = :driverNo, DRIVER_NAME = :driverName, REMARKS = :remarks
                    WHERE VEHICLENO = :vehicleNo AND EVENT_DATE = :eventDate
                    """;
                command.Parameters.Add("approvedOn", OracleDbType.Date).Value = DateTime.Now;
                command.Parameters.Add("approvedBy", OracleDbType.Varchar2).Value = user.UserId;
                command.Parameters.Add("driverNo", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(driverName) ? DBNull.Value : (object?)driverNo?.ToUpperInvariant() ?? DBNull.Value;
                command.Parameters.Add("driverName", OracleDbType.Varchar2).Value = (object?)driverName ?? DBNull.Value;
                command.Parameters.Add("remarks", OracleDbType.Varchar2).Value = disapproval is not null ? "DISAPPROVE ALL" : DBNull.Value;
                command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
                command.Parameters.Add("eventDate", OracleDbType.Date).Value = date;
                await command.ExecuteNonQueryAsync(cancellationToken);
            }
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<TripDayDto> GetTripsAsync(string vehicleNo, DateTime date, CancellationToken cancellationToken)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT DRIVER_SVCNO, DRIVER_NAME FROM MONICA.RUN_MILEAGEINFO
            WHERE VEHICLENO = :vehicleNo AND EVENT_DATE = :eventDate
            """;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        command.Parameters.Add("eventDate", OracleDbType.Date).Value = date;
        string? driver = null, driverName = null;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            if (await reader.ReadAsync(cancellationToken))
            {
                driver = reader.IsDBNull(0) ? null : reader.GetString(0);
                driverName = reader.IsDBNull(1) ? null : reader.GetString(1);
            }
        command.CommandText = """
            SELECT COUNT(*) FROM MONICA.RUN_MONTHLY_SUMMARY
            WHERE VEHICLENO = :vehicleNo AND SUMMARY_YEAR = :year AND SUMMARY_MONTH = :month
            """;
        command.Parameters.Clear();
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        command.Parameters.Add("year", OracleDbType.Int32).Value = date.Year;
        command.Parameters.Add("month", OracleDbType.Int32).Value = date.Month;
        var locked = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0;
        command.CommandText = """
            SELECT ORDER_NO, START_TIME, START_LOCATION, END_TIME, END_LOCATION, ROUND(MILEAGE, 2),
                   DRIVING_DURATION, APPROVAL_STATUS, PURPOSE, COMMENTS
            FROM MONICA.RUN_CONSOLIDATED_TRIPINFO
            WHERE VEHICLENO = :vehicleNo AND EVENT_DATE = :eventDate AND MILEAGE > 0 ORDER BY START_TIME
            """;
        command.Parameters.Clear();
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        command.Parameters.Add("eventDate", OracleDbType.Date).Value = date;
        var trips = new List<TripDto>();
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                string? Text(int index) => reader.IsDBNull(index) ? null : Convert.ToString(reader.GetValue(index));
                trips.Add(new TripDto(Convert.ToInt32(reader.GetValue(0)), Text(1), Text(2), Text(3), Text(4),
                    reader.GetDecimal(5), Text(6), Text(7), Text(8), Text(9)));
            }
        }
        return new TripDayDto(driver, driverName, locked, trips);
    }
}
