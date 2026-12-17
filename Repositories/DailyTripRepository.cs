using System.Globalization;
using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Data;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Models;

namespace slt_e_running_chart.Repositories;

/// <summary>
/// Queries and updates daily mileages, trip details, trip purposes, and driver lookups in Oracle.
/// </summary>
public sealed class DailyTripRepository(OracleConnectionFactory connectionFactory)
{
    private static readonly TimeSpan OfficialStart = new(7, 0, 0);
    private static readonly TimeSpan OfficialEnd = new(19, 0, 0);

    public async Task<PagedResultDto<DailyMileageSummaryDto>> SearchDailyMileagesAsync(
        string vehicleNo,
        DateTime? monthStart,
        string sortBy,
        string sortDir,
        int page,
        int pageSize,
        bool canRemoveByUser,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;

        var filterSql = " FROM MONICA.RUN_MILEAGEINFO m WHERE UPPER(m.VEHICLENO) = UPPER(:vehicleNo) AND m.MILEAGE > 0 "
            + (monthStart.HasValue
                ? " AND m.EVENT_DATE >= :startDate AND m.EVENT_DATE < :endDate "
                : " AND m.EVENT_DATE >= DATE '2020-01-01' ");

        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        if (monthStart.HasValue)
        {
            command.Parameters.Add("startDate", OracleDbType.Date).Value = monthStart.Value;
            command.Parameters.Add("endDate", OracleDbType.Date).Value = monthStart.Value.AddMonths(1);
        }

        command.CommandText = "SELECT COUNT(*)" + filterSql;
        var totalItems = Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));

        var orderBySql = BuildOrderByClause(sortBy, sortDir);
        command.CommandText = $"""
            SELECT m.VEHICLENO,
                   m.EVENT_DATE,
                   m.DRIVING_DURATION,
                   ROUND(NVL(m.MILEAGE, 0), 2),
                   m.APPROVAL_STATUS,
                   m.APPROVEDBY,
                   m.APPROVEDON,
                   m.DRIVER_SVCNO,
                   m.DRIVER_NAME,
                   m.REMARKS,
                   m.ENTRYTYPE,
                   CASE
                       WHEN EXISTS (
                           SELECT 1
                           FROM MONICA.RUN_MONTHLY_SUMMARY ms
                           WHERE UPPER(ms.VEHICLENO) = UPPER(m.VEHICLENO)
                             AND ms.SUMMARY_YEAR = EXTRACT(YEAR FROM m.EVENT_DATE)
                             AND ms.SUMMARY_MONTH = EXTRACT(MONTH FROM m.EVENT_DATE)
                       ) THEN 1 ELSE 0
                   END AS IS_LOCKED
            {filterSql}
            {orderBySql}
            OFFSET :offsetRows ROWS FETCH NEXT :pageSize ROWS ONLY
            """;
        command.Parameters.Add("offsetRows", OracleDbType.Int64).Value = ((long)page - 1) * pageSize;
        command.Parameters.Add("pageSize", OracleDbType.Int32).Value = pageSize;

        var items = new List<DailyMileageSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(MapDailyMileageSummary(reader, canRemoveByUser));
        }

        return PagedResultDto<DailyMileageSummaryDto>.Create(items, page, pageSize, totalItems);
    }

    public async Task<DayTripsResponseDto?> GetTripsForDayAsync(
        string vehicleNo,
        string? vehicleType,
        string ownershipType,
        DateTime eventDate,
        bool canRemoveByUser,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;

        var summary = await ReadDailyMileageSummaryAsync(
            connection,
            vehicleNo,
            eventDate,
            canRemoveByUser,
            cancellationToken);

        command.CommandText = """
            SELECT ORDER_NO,
                   START_TIME,
                   START_LOCATION,
                   START_LOCATION_LATITUDE,
                   START_LOCATION_LONGITUDE,
                   END_TIME,
                   END_LOCATION,
                   END_LOCATION_LATITUDE,
                   END_LOCATION_LONGITUDE,
                   ROUND(NVL(MILEAGE, 0), 2),
                   DRIVING_DURATION,
                   APPROVAL_STATUS,
                   PURPOSE,
                   COMMENTS
            FROM MONICA.RUN_CONSOLIDATED_TRIPINFO
            WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
              AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
              AND MILEAGE > 0
            ORDER BY START_TIME ASC, ORDER_NO ASC
            """;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;

        var trips = new List<TripInfoDto>();
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                var startTime = ReadNullableText(reader, 1);
                var endTime = ReadNullableText(reader, 5);
                var rawStatus = ReadNullableText(reader, 11);

                trips.Add(new TripInfoDto(
                    Convert.ToInt32(reader.GetValue(0)),
                    startTime,
                    ReadNullableText(reader, 2),
                    ReadNullableText(reader, 3),
                    ReadNullableText(reader, 4),
                    endTime,
                    ReadNullableText(reader, 6),
                    ReadNullableText(reader, 7),
                    ReadNullableText(reader, 8),
                    reader.GetDecimal(9),
                    ReadNullableText(reader, 10),
                    NormalizeStatus(rawStatus),
                    ReadNullableText(reader, 12),
                    ReadNullableText(reader, 13),
                    IsOutOfHours(startTime, endTime)));
            }
        }

        if (summary is null && trips.Count == 0)
        {
            return null;
        }

        if (summary is null)
        {
            var isLocked = await IsMonthLockedAsync(connection, vehicleNo, eventDate, cancellationToken);
            var totalMileage = trips.Sum(t => t.MileageKm);
            summary = new DailyMileageSummaryDto(
                vehicleNo,
                eventDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                eventDate.DayOfWeek.ToString().ToUpperInvariant(),
                null,
                totalMileage,
                "PENDING",
                null,
                null,
                null,
                null,
                null,
                null,
                isLocked,
                canRemoveByUser && !isLocked);
        }

        return new DayTripsResponseDto(
            summary,
            vehicleType,
            ownershipType,
            string.Equals(ownershipType, "OWNED", StringComparison.OrdinalIgnoreCase),
            trips.Count > 0,
            trips);
    }

    public async Task<IReadOnlyList<TripPurposeDto>> GetTripPurposesAsync(CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT PURPOSE, NVL(ORDERNO, 999)
            FROM MONICA.RUN_TRIP_PURPOSE
            WHERE PURPOSE IS NOT NULL
            ORDER BY NVL(ORDERNO, 999) ASC, PURPOSE ASC
            """;

        var purposes = new List<TripPurposeDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var purpose = reader.GetString(0).Trim();
            var order = Convert.ToInt32(reader.GetValue(1));
            purposes.Add(new TripPurposeDto(
                purpose,
                purpose,
                order,
                string.Equals(purpose, "OTHERS", StringComparison.OrdinalIgnoreCase)));
        }

        return purposes;
    }

    public async Task<(string? Name, string? Status)> FindDriverAsync(string serviceNo, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT DRIVERNAME, STATUS
            FROM MONICA.VDB_DRIVERDETAILS
            WHERE UPPER(TRIM(DRIVERSVCNO)) = UPPER(:serviceNo)
            """;
        command.Parameters.Add("serviceNo", OracleDbType.Varchar2).Value = serviceNo;

        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (await reader.ReadAsync(cancellationToken))
            {
                return (ReadNullableText(reader, 0), ReadNullableText(reader, 1));
            }
        }

        command.Parameters.Clear();
        command.CommandText = """
            SELECT DRIVER_NAME
            FROM MONICA.RUN_MILEAGEINFO
            WHERE UPPER(TRIM(DRIVER_SVCNO)) = UPPER(:serviceNo)
              AND DRIVER_NAME IS NOT NULL
            FETCH FIRST 1 ROWS ONLY
            """;
        command.Parameters.Add("serviceNo", OracleDbType.Varchar2).Value = serviceNo;

        var fallbackName = await command.ExecuteScalarAsync(cancellationToken);
        if (fallbackName is not null && fallbackName != DBNull.Value)
        {
            return (Convert.ToString(fallbackName)?.Trim(), "ACTIVE");
        }

        return (null, null);
    }

    public async Task<DailyMileageSummaryDto> SaveApprovalAsync(
        string vehicleNo,
        DateTime eventDate,
        string approverUserId,
        string ownershipType,
        bool canRemoveByUser,
        ApproveDailyTripsRequestDto? approvalRequest,
        DisapproveAllTripsRequestDto? disapproveAllRequest,
        string? resolvedDriverServiceNo,
        string? resolvedDriverName,
        IReadOnlySet<string> validPurposes,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = connection.BeginTransaction();

        try
        {
            await using var command = connection.CreateCommand();
            command.BindByName = true;
            command.Transaction = transaction;

            command.CommandText = """
                SELECT APPROVAL_STATUS, NVL(MILEAGE, 0)
                FROM MONICA.RUN_MILEAGEINFO
                WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                  AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                FOR UPDATE
                """;
            command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;

            string? dailyRawStatus = null;
            decimal dailyMileage = 0m;
            bool mileageRowExists;
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                mileageRowExists = await reader.ReadAsync(cancellationToken);
                if (mileageRowExists)
                {
                    dailyRawStatus = ReadNullableText(reader, 0);
                    dailyMileage = reader.GetDecimal(1);
                }
            }

            if (await IsMonthLockedAsync(connection, vehicleNo, eventDate, cancellationToken, transaction))
            {
                throw new ApiException(StatusCodes.Status409Conflict, "Month Locked",
                    $"Cannot modify {eventDate:yyyy-MM-dd} because the monthly summary for {eventDate:yyyy-MM} is already approved.");
            }

            command.Parameters.Clear();
            command.CommandText = """
                SELECT ORDER_NO, APPROVAL_STATUS, START_TIME, END_TIME, ROUND(NVL(MILEAGE, 0), 2)
                FROM MONICA.RUN_CONSOLIDATED_TRIPINFO
                WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                  AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                  AND MILEAGE > 0
                FOR UPDATE
                """;
            command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;

            var existingTrips = new Dictionary<int, (string? RawStatus, bool OutOfHours, decimal Mileage)>();
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    var orderNo = Convert.ToInt32(reader.GetValue(0));
                    var status = ReadNullableText(reader, 1);
                    var startTime = ReadNullableText(reader, 2);
                    var endTime = ReadNullableText(reader, 3);
                    var tripMileage = reader.GetDecimal(4);
                    existingTrips[orderNo] = (status, IsOutOfHours(startTime, endTime), tripMileage);
                }
            }

            if (!mileageRowExists && existingTrips.Count == 0)
            {
                throw new ApiException(StatusCodes.Status404NotFound, "Daily Mileage Not Found",
                    $"No daily mileage or trip record exists for vehicle '{vehicleNo}' on {eventDate:yyyy-MM-dd}.");
            }

            var now = DateTime.Now;

            if (approvalRequest is not null)
            {
                if (existingTrips.Count == 0)
                {
                    throw new ApiException(StatusCodes.Status422UnprocessableEntity, "No Trip Details Available",
                        $"No trip details exist for vehicle '{vehicleNo}' on {eventDate:yyyy-MM-dd}. Add a manual trip entry first.");
                }

                var submittedIds = approvalRequest.Trips.Select(t => t.TripId).ToList();
                if (submittedIds.Count != existingTrips.Count
                    || submittedIds.Distinct().Count() != existingTrips.Count
                    || submittedIds.Any(id => !existingTrips.ContainsKey(id)))
                {
                    throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Invalid Trip Selection",
                        "You must submit an approval decision for every current trip on this day exactly once.");
                }

                var anyApproved = approvalRequest.Trips.Any(t => t.Approved);
                var isHiredVehicle = string.Equals(ownershipType, "HIRED", StringComparison.OrdinalIgnoreCase);

                if (anyApproved && string.Equals(ownershipType, "OWNED", StringComparison.OrdinalIgnoreCase)
                    && string.IsNullOrWhiteSpace(resolvedDriverServiceNo))
                {
                    throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Driver Required",
                        "A verified driver service number is required when approving trips for an OWNED vehicle.");
                }

                var effectiveDriverServiceNo = isHiredVehicle ? null : resolvedDriverServiceNo;
                var effectiveDriverName = isHiredVehicle ? null : resolvedDriverName;

                foreach (var item in approvalRequest.Trips)
                {
                    var purpose = string.IsNullOrWhiteSpace(item.Purpose) ? null : item.Purpose.Trim();
                    var comments = string.IsNullOrWhiteSpace(item.Comments) ? null : item.Comments.Trim();

                    if (comments?.Length > 100)
                    {
                        throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Validation Failed",
                            $"Trip {item.TripId}: comments cannot exceed 100 characters.");
                    }

                    if (purpose is not null && !validPurposes.Contains(purpose))
                    {
                        throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Invalid Purpose",
                            $"Trip {item.TripId}: '{purpose}' is not a valid trip purpose.");
                    }

                    if (string.Equals(purpose, "OTHERS", StringComparison.OrdinalIgnoreCase)
                        && string.IsNullOrWhiteSpace(comments))
                    {
                        throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Comments Required",
                            $"Trip {item.TripId}: comments are required when purpose is 'OTHERS'.");
                    }

                    if (existingTrips[item.TripId].OutOfHours && !item.Approved && string.IsNullOrWhiteSpace(comments))
                    {
                        throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Comments Required",
                            $"Trip {item.TripId}: comments are required when disapproving an out-of-hours trip.");
                    }

                    command.Parameters.Clear();
                    command.CommandText = """
                        UPDATE MONICA.RUN_CONSOLIDATED_TRIPINFO
                        SET APPROVEDON = :approvedOn,
                            APPROVEDBY = :approvedBy,
                            APPROVAL_STATUS = :status,
                            PURPOSE = :purpose,
                            COMMENTS = :comments
                        WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                          AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                          AND ORDER_NO = :orderNo
                        """;
                    command.Parameters.Add("approvedOn", OracleDbType.Date).Value = now;
                    command.Parameters.Add("approvedBy", OracleDbType.Varchar2).Value = approverUserId;
                    command.Parameters.Add("status", OracleDbType.Varchar2).Value = item.Approved ? "APPROVED" : "DISAPPROVED";
                    command.Parameters.Add("purpose", OracleDbType.Varchar2).Value = (object?)purpose ?? DBNull.Value;
                    command.Parameters.Add("comments", OracleDbType.Varchar2).Value = (object?)comments ?? DBNull.Value;
                    command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
                    command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;
                    command.Parameters.Add("orderNo", OracleDbType.Int32).Value = item.TripId;
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }

                await UpsertDailyMileageRowAsync(
                    command,
                    mileageRowExists,
                    vehicleNo,
                    eventDate,
                    existingTrips.Values.Sum(t => t.Mileage),
                    anyApproved ? "APPROVED" : "DISAPPROVED",
                    approverUserId,
                    now,
                    effectiveDriverServiceNo,
                    effectiveDriverName,
                    anyApproved ? null : "ALL TRIPS DISAPPROVED",
                    cancellationToken);
            }
            else if (disapproveAllRequest is not null)
            {
                if (string.Equals(dailyRawStatus, "APPROVED", StringComparison.OrdinalIgnoreCase)
                    || existingTrips.Values.Any(t => string.Equals(t.RawStatus, "APPROVED", StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ApiException(StatusCodes.Status409Conflict, "Disapprove All Unavailable",
                        "Disapprove all cannot be used when the day or any of its trips are already approved.");
                }

                if (existingTrips.Count == 0 && dailyMileage > 1m)
                {
                    throw new ApiException(StatusCodes.Status422UnprocessableEntity, "No Trip Details Available",
                        "Disapprove all is unavailable when trip details are missing for a day with mileage.");
                }

                var remarks = string.IsNullOrWhiteSpace(disapproveAllRequest.Remarks)
                    ? "DISAPPROVE ALL"
                    : disapproveAllRequest.Remarks.Trim();

                command.Parameters.Clear();
                command.CommandText = """
                    UPDATE MONICA.RUN_CONSOLIDATED_TRIPINFO
                    SET APPROVEDON = :approvedOn,
                        APPROVEDBY = :approvedBy,
                        APPROVAL_STATUS = 'DISAPPROVED'
                    WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                      AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                      AND MILEAGE > 0
                    """;
                command.Parameters.Add("approvedOn", OracleDbType.Date).Value = now;
                command.Parameters.Add("approvedBy", OracleDbType.Varchar2).Value = approverUserId;
                command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
                command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;
                await command.ExecuteNonQueryAsync(cancellationToken);

                await UpsertDailyMileageRowAsync(
                    command,
                    mileageRowExists,
                    vehicleNo,
                    eventDate,
                    existingTrips.Values.Sum(t => t.Mileage),
                    "DISAPPROVED",
                    approverUserId,
                    now,
                    resolvedDriverServiceNo,
                    resolvedDriverName,
                    remarks,
                    cancellationToken);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        await using var refreshConnection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var updated = await ReadDailyMileageSummaryAsync(
            refreshConnection,
            vehicleNo,
            eventDate,
            canRemoveByUser,
            cancellationToken);
        return updated ?? throw new InvalidOperationException("Updated daily mileage summary could not be reloaded.");
    }

    public async Task<RemoveTripResponseDto> RemoveDailyTripsAsync(
        string vehicleNo,
        DateTime eventDate,
        string deletedBy,
        string reason,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = connection.BeginTransaction();
        var deletedOn = DateTime.Now;

        try
        {
            await using var command = connection.CreateCommand();
            command.BindByName = true;
            command.Transaction = transaction;

            command.CommandText = """
                SELECT APPROVAL_STATUS
                FROM MONICA.RUN_MILEAGEINFO
                WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                  AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                FOR UPDATE
                """;
            command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;

            var mileageCount = 0;
            var hasApprovedMileage = false;
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    mileageCount++;
                    var rawStatus = ReadNullableText(reader, 0);
                    if (string.Equals(rawStatus, "APPROVED", StringComparison.OrdinalIgnoreCase))
                    {
                        hasApprovedMileage = true;
                    }
                }
            }

            command.Parameters.Clear();
            command.CommandText = """
                SELECT APPROVAL_STATUS
                FROM MONICA.RUN_CONSOLIDATED_TRIPINFO
                WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                  AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                FOR UPDATE
                """;
            command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;

            var tripCount = 0;
            var hasApprovedTrip = false;
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    tripCount++;
                    var rawStatus = ReadNullableText(reader, 0);
                    if (string.Equals(rawStatus, "APPROVED", StringComparison.OrdinalIgnoreCase))
                    {
                        hasApprovedTrip = true;
                    }
                }
            }

            if (mileageCount == 0 && tripCount == 0)
            {
                throw new ApiException(StatusCodes.Status404NotFound, "Daily Mileage Not Found",
                    $"No daily mileage or trip records exist for vehicle '{vehicleNo}' on {eventDate:yyyy-MM-dd}.");
            }

            if (hasApprovedMileage || hasApprovedTrip)
            {
                throw new ApiException(StatusCodes.Status409Conflict, "Cannot Remove Approved Trips",
                    $"Trip details for '{vehicleNo}' on {eventDate:yyyy-MM-dd} are already approved and cannot be removed.");
            }

            if (await IsMonthLockedAsync(connection, vehicleNo, eventDate, cancellationToken, transaction))
            {
                throw new ApiException(StatusCodes.Status409Conflict, "Month Locked",
                    $"Cannot remove trips for {eventDate:yyyy-MM-dd} because the monthly summary for {eventDate:yyyy-MM} is already approved.");
            }

            var archivedTripCount = 0;
            if (tripCount > 0)
            {
                command.Parameters.Clear();
                command.CommandText = """
                    INSERT INTO MONICA.RUN_CONSOLIDATED_DELTED
                        (VEHICLENO, EVENT_DATE, START_TIME, START_LOCATION_LATITUDE, START_LOCATION_LONGITUDE,
                         START_LOCATION, END_TIME, END_LOCATION_LATITUDE, END_LOCATION_LONGITUDE, END_LOCATION,
                         MILEAGE, DRIVING_DURATION, ORDER_NO)
                    SELECT VEHICLENO, EVENT_DATE, START_TIME, START_LOCATION_LATITUDE, START_LOCATION_LONGITUDE,
                           START_LOCATION, END_TIME, END_LOCATION_LATITUDE, END_LOCATION_LONGITUDE, END_LOCATION,
                           MILEAGE, DRIVING_DURATION, ORDER_NO
                    FROM MONICA.RUN_CONSOLIDATED_TRIPINFO
                    WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                      AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                    """;
                command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
                command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;
                archivedTripCount = await command.ExecuteNonQueryAsync(cancellationToken);

                command.Parameters.Clear();
                command.CommandText = """
                    DELETE FROM MONICA.RUN_CONSOLIDATED_TRIPINFO
                    WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                      AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                    """;
                command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
                command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            var archivedMileageCount = 0;
            if (mileageCount > 0)
            {
                command.Parameters.Clear();
                command.CommandText = """
                    INSERT INTO MONICA.RUN_MILEAGEINFO_DELTED
                        (VEHICLENO, EVENT_DATE, DRIVING_DURATION, MILEAGE, APPROVAL_STATUS,
                         APPROVEDBY, APPROVEDON, DRIVER_SVCNO, DRIVER_NAME, REMARKS, ENTRYTYPE,
                         DELETEDBY, DELETEDON, REASON)
                    SELECT VEHICLENO, EVENT_DATE, DRIVING_DURATION, MILEAGE, APPROVAL_STATUS,
                           APPROVEDBY, APPROVEDON, DRIVER_SVCNO, DRIVER_NAME, REMARKS, ENTRYTYPE,
                           :deletedBy, :deletedOn, :reason
                    FROM MONICA.RUN_MILEAGEINFO
                    WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                      AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                    """;
                command.Parameters.Add("deletedBy", OracleDbType.Varchar2).Value = deletedBy;
                command.Parameters.Add("deletedOn", OracleDbType.Date).Value = deletedOn;
                command.Parameters.Add("reason", OracleDbType.Varchar2).Value = reason;
                command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
                command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;
                archivedMileageCount = await command.ExecuteNonQueryAsync(cancellationToken);

                command.Parameters.Clear();
                command.CommandText = """
                    DELETE FROM MONICA.RUN_MILEAGEINFO
                    WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                      AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                    """;
                command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
                command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            transaction.Commit();

            return new RemoveTripResponseDto(
                vehicleNo,
                eventDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                archivedMileageCount,
                archivedTripCount,
                deletedBy,
                deletedOn.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                reason,
                $"Trip details for {eventDate:yyyy-MM-dd} archived and removed successfully.");
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static async Task UpsertDailyMileageRowAsync(
        OracleCommand command,
        bool mileageRowExists,
        string vehicleNo,
        DateTime eventDate,
        decimal computedMileage,
        string dailyStatus,
        string approverUserId,
        DateTime approvedOn,
        string? driverServiceNo,
        string? driverName,
        string? remarks,
        CancellationToken cancellationToken)
    {
        command.Parameters.Clear();
        if (mileageRowExists)
        {
            command.CommandText = """
                UPDATE MONICA.RUN_MILEAGEINFO
                SET APPROVEDON = :approvedOn,
                    APPROVEDBY = :approvedBy,
                    APPROVAL_STATUS = :dailyStatus,
                    DRIVER_SVCNO = :driverNo,
                    DRIVER_NAME = :driverName,
                    REMARKS = :remarks
                WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
                  AND TRUNC(EVENT_DATE) = TRUNC(:eventDate)
                """;
        }
        else
        {
            command.CommandText = """
                INSERT INTO MONICA.RUN_MILEAGEINFO
                    (VEHICLENO, EVENT_DATE, MILEAGE, APPROVAL_STATUS, APPROVEDBY, APPROVEDON, DRIVER_SVCNO, DRIVER_NAME, REMARKS)
                VALUES
                    (:vehicleNo, TRUNC(:eventDate), :mileage, :dailyStatus, :approvedBy, :approvedOn, :driverNo, :driverName, :remarks)
                """;
            command.Parameters.Add("mileage", OracleDbType.Decimal).Value = computedMileage;
        }

        command.Parameters.Add("approvedOn", OracleDbType.Date).Value = approvedOn;
        command.Parameters.Add("approvedBy", OracleDbType.Varchar2).Value = approverUserId;
        command.Parameters.Add("dailyStatus", OracleDbType.Varchar2).Value = dailyStatus;
        command.Parameters.Add("driverNo", OracleDbType.Varchar2).Value = (object?)driverServiceNo ?? DBNull.Value;
        command.Parameters.Add("driverName", OracleDbType.Varchar2).Value = (object?)driverName ?? DBNull.Value;
        command.Parameters.Add("remarks", OracleDbType.Varchar2).Value = (object?)remarks ?? DBNull.Value;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task<DailyMileageSummaryDto?> ReadDailyMileageSummaryAsync(
        OracleConnection connection,
        string vehicleNo,
        DateTime eventDate,
        bool canRemoveByUser,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT m.VEHICLENO,
                   m.EVENT_DATE,
                   m.DRIVING_DURATION,
                   ROUND(NVL(m.MILEAGE, 0), 2),
                   m.APPROVAL_STATUS,
                   m.APPROVEDBY,
                   m.APPROVEDON,
                   m.DRIVER_SVCNO,
                   m.DRIVER_NAME,
                   m.REMARKS,
                   m.ENTRYTYPE,
                   CASE
                       WHEN EXISTS (
                           SELECT 1
                           FROM MONICA.RUN_MONTHLY_SUMMARY ms
                           WHERE UPPER(ms.VEHICLENO) = UPPER(m.VEHICLENO)
                             AND ms.SUMMARY_YEAR = EXTRACT(YEAR FROM m.EVENT_DATE)
                             AND ms.SUMMARY_MONTH = EXTRACT(MONTH FROM m.EVENT_DATE)
                       ) THEN 1 ELSE 0
                   END AS IS_LOCKED
            FROM MONICA.RUN_MILEAGEINFO m
            WHERE UPPER(m.VEHICLENO) = UPPER(:vehicleNo)
              AND TRUNC(m.EVENT_DATE) = TRUNC(:eventDate)
            """;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        command.Parameters.Add("eventDate", OracleDbType.Date).Value = eventDate;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? MapDailyMileageSummary(reader, canRemoveByUser) : null;
    }

    private static async Task<bool> IsMonthLockedAsync(
        OracleConnection connection,
        string vehicleNo,
        DateTime eventDate,
        CancellationToken cancellationToken,
        OracleTransaction? transaction = null)
    {
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.Transaction = transaction;
        command.CommandText = """
            SELECT COUNT(*)
            FROM MONICA.RUN_MONTHLY_SUMMARY
            WHERE UPPER(VEHICLENO) = UPPER(:vehicleNo)
              AND SUMMARY_YEAR = :year
              AND SUMMARY_MONTH = :month
            """;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        command.Parameters.Add("year", OracleDbType.Int32).Value = eventDate.Year;
        command.Parameters.Add("month", OracleDbType.Int32).Value = eventDate.Month;
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0;
    }

    private static DailyMileageSummaryDto MapDailyMileageSummary(OracleDataReader reader, bool canRemoveByUser)
    {
        var eventDate = reader.GetDateTime(1);
        var approvedOn = reader.IsDBNull(6)
            ? null
            : reader.GetDateTime(6).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var status = NormalizeStatus(ReadNullableText(reader, 4));
        var locked = Convert.ToInt32(reader.GetValue(11)) > 0;
        var canRemove = canRemoveByUser
            && !locked
            && !string.Equals(status, "APPROVED", StringComparison.OrdinalIgnoreCase);

        return new DailyMileageSummaryDto(
            reader.GetString(0).Trim(),
            eventDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            eventDate.DayOfWeek.ToString().ToUpperInvariant(),
            ReadNullableText(reader, 2),
            reader.GetDecimal(3),
            status,
            ReadNullableText(reader, 5),
            approvedOn,
            ReadNullableText(reader, 7),
            ReadNullableText(reader, 8),
            ReadNullableText(reader, 9),
            ReadNullableText(reader, 10),
            locked,
            canRemove);
    }

    private static string BuildOrderByClause(string sortBy, string sortDir)
    {
        var direction = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";
        var column = sortBy.ToLowerInvariant() switch
        {
            "eventdate" => "m.EVENT_DATE",
            "drivingduration" => "m.DRIVING_DURATION",
            "mileagekm" => "m.MILEAGE",
            "approvalstatus" => "NVL(m.APPROVAL_STATUS, 'PENDING')",
            _ => "m.EVENT_DATE"
        };

        return $" ORDER BY {column} {direction}, m.EVENT_DATE DESC, m.ROWID ASC ";
    }

    private static string NormalizeStatus(string? rawStatus)
    {
        if (string.IsNullOrWhiteSpace(rawStatus))
        {
            return "PENDING";
        }

        return rawStatus.Trim().ToUpperInvariant() switch
        {
            "APPROVED" => "APPROVED",
            "DISAPPROVED" => "DISAPPROVED",
            _ => "PENDING"
        };
    }

    private static bool IsOutOfHours(string? startTime, string? endTime)
    {
        var startOut = TimeSpan.TryParse(startTime, CultureInfo.InvariantCulture, out var start)
            && (start < OfficialStart || start > OfficialEnd);
        var endOut = TimeSpan.TryParse(endTime, CultureInfo.InvariantCulture, out var end)
            && (end < OfficialStart || end > OfficialEnd);
        return startOut || endOut;
    }

    private static string? ReadNullableText(OracleDataReader reader, int index) =>
        reader.IsDBNull(index) ? null : Convert.ToString(reader.GetValue(index), CultureInfo.InvariantCulture)?.Trim();
}
