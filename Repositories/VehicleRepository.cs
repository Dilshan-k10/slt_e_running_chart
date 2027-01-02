using System.Globalization;
using System.Text;
using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Data;
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Repositories;

/// <summary>
/// Queries general vehicle catalog data and user-assigned vehicle allocations from Oracle.
/// </summary>
public sealed class VehicleRepository(OracleConnectionFactory connectionFactory)
{
    private const string OwnershipTypeSql = """
        CASE
            WHEN EXISTS (SELECT 1 FROM VDB_OWNEDVEHICLES o WHERE o.VEHICLENO = v.VEHICLENO) THEN 'OWNED'
            WHEN EXISTS (SELECT 1 FROM VDB_HIREDVEHICLES h WHERE h.VEHICLENO = v.VEHICLENO) THEN 'HIRED'
            WHEN EXISTS (SELECT 1 FROM VDB_LEASEDVEHICLES l WHERE l.VEHICLENO = v.VEHICLENO) THEN 'LEASED'
            WHEN UPPER(v.VEHICLETYPE) IN ('OWNED', 'HIRED', 'LEASED') THEN UPPER(v.VEHICLETYPE)
            ELSE 'OTHER'
        END
        """;

    public async Task<PagedResultDto<VehicleSummaryDto>> GetAllVehiclesAsync(
        string? search,
        string? vehicleType,
        string? category,
        string? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;

        var where = new StringBuilder(" WHERE 1 = 1 ");

        if (!string.IsNullOrWhiteSpace(status))
        {
            where.Append(" AND UPPER(v.STATUS) = UPPER(:status) ");
            command.Parameters.Add("status", OracleDbType.Varchar2).Value = status.Trim();
        }
        else
        {
            where.Append(" AND (v.STATUS IS NULL OR UPPER(v.STATUS) <> 'DISPOSED') ");
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            where.Append(" AND UPPER(v.VEHICLENO) LIKE UPPER(:search) ");
            command.Parameters.Add("search", OracleDbType.Varchar2).Value = $"%{search.Trim()}%";
        }

        if (!string.IsNullOrWhiteSpace(vehicleType))
        {
            where.Append($" AND (UPPER(v.VEHICLETYPE) = UPPER(:vehicleType) OR {OwnershipTypeSql} = UPPER(:vehicleType)) ");
            command.Parameters.Add("vehicleType", OracleDbType.Varchar2).Value = vehicleType.Trim();
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            where.Append(" AND UPPER(v.CATEGORY) = UPPER(:category) ");
            command.Parameters.Add("category", OracleDbType.Varchar2).Value = category.Trim();
        }

        command.CommandText = "SELECT COUNT(*) FROM VDB_ALLVEHICLES v " + where;
        var totalItems = Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));

        command.CommandText = $"""
            SELECT v.VEHICLENO,
                   v.VEHICLETYPE,
                   {OwnershipTypeSql} AS OWNERSHIP_TYPE,
                   v.CATEGORY,
                   v.CATEGORY_TRANSPORT,
                   v.FUELTYPE,
                   v.STATUS
            FROM VDB_ALLVEHICLES v
            {where}
            ORDER BY v.VEHICLENO ASC
            OFFSET :offsetRows ROWS FETCH NEXT :pageSize ROWS ONLY
            """;
        command.Parameters.Add("offsetRows", OracleDbType.Int64).Value = ((long)page - 1) * pageSize;
        command.Parameters.Add("pageSize", OracleDbType.Int32).Value = pageSize;

        var items = new List<VehicleSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new VehicleSummaryDto(
                reader.GetString(0),
                ReadNullableString(reader, 1),
                reader.GetString(2),
                ReadNullableString(reader, 3),
                ReadNullableString(reader, 4),
                ReadNullableString(reader, 5),
                ReadNullableString(reader, 6)));
        }

        return PagedResultDto<VehicleSummaryDto>.Create(items, page, pageSize, totalItems);
    }

    public async Task<PagedResultDto<AssignedVehicleDto>> GetAssignedVehiclesAsync(
        string userId,
        bool isPrivilegedUser,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = CreateAssignedVehiclesCommand(connection, userId, isPrivilegedUser, search, out var where);

        command.CommandText = "SELECT COUNT(*) FROM VDB_ALLCURALLO a " + where;
        var totalItems = Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));

        command.CommandText = $"""
            {AssignedVehiclesSelectSql}
            {where}
            ORDER BY a.VEHICLENO ASC
            OFFSET :offsetRows ROWS FETCH NEXT :pageSize ROWS ONLY
            """;
        command.Parameters.Add("offsetRows", OracleDbType.Int64).Value = ((long)page - 1) * pageSize;
        command.Parameters.Add("pageSize", OracleDbType.Int32).Value = pageSize;

        var items = await ReadAssignedVehiclesAsync(command, userId, isPrivilegedUser, cancellationToken);
        return PagedResultDto<AssignedVehicleDto>.Create(items, page, pageSize, totalItems);
    }

    public async Task<IReadOnlyList<AssignedVehicleDto>> GetAllAssignedVehiclesAsync(
        string userId,
        bool isPrivilegedUser,
        string? search,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = CreateAssignedVehiclesCommand(connection, userId, isPrivilegedUser, search, out var where);

        command.CommandText = $"""
            {AssignedVehiclesSelectSql}
            {where}
            ORDER BY a.VEHICLENO ASC
            """;

        return await ReadAssignedVehiclesAsync(command, userId, isPrivilegedUser, cancellationToken);
    }

    private const string AssignedVehiclesSelectSql = """
        SELECT a.VEHICLENO,
               a.VEHICLETYPE,
               CASE
                   WHEN EXISTS (SELECT 1 FROM VDB_OWNEDVEHICLES o WHERE o.VEHICLENO = a.VEHICLENO) THEN 'OWNED'
                   WHEN EXISTS (SELECT 1 FROM VDB_HIREDVEHICLES h WHERE h.VEHICLENO = a.VEHICLENO) THEN 'HIRED'
                   WHEN EXISTS (SELECT 1 FROM VDB_LEASEDVEHICLES l WHERE l.VEHICLENO = a.VEHICLENO) THEN 'LEASED'
                   WHEN UPPER(a.VEHICLETYPE) IN ('OWNED', 'HIRED', 'LEASED') THEN UPPER(a.VEHICLETYPE)
                   ELSE 'OTHER'
               END AS OWNERSHIP_TYPE,
               a.CATEGORY,
               a.COSTCENTRE,
               a.RC_APPR1_SVCNO,
               a.RC_APPR2_SVCNO,
               a.EXOFFSVCNO,
               a.LEVEL1_VIEWER
        FROM VDB_ALLCURALLO a
        """;

    private static OracleCommand CreateAssignedVehiclesCommand(
        OracleConnection connection,
        string userId,
        bool isPrivilegedUser,
        string? search,
        out string whereClause)
    {
        var command = connection.CreateCommand();
        command.BindByName = true;

        var where = new StringBuilder("""
             WHERE (a.STATUS IS NULL OR UPPER(a.STATUS) <> 'DISPOSED')
               AND (
                    :isPrivileged = 1
                 OR UPPER(TRIM(a.RC_APPR1_SVCNO)) = UPPER(:userId)
                 OR UPPER(TRIM(a.RC_APPR2_SVCNO)) = UPPER(:userId)
                 OR UPPER(TRIM(a.EXOFFSVCNO)) = UPPER(:userId)
                 OR UPPER(TRIM(a.LEVEL1_VIEWER)) = UPPER(:userId)
               )
            """);
        command.Parameters.Add("isPrivileged", OracleDbType.Int32).Value = isPrivilegedUser ? 1 : 0;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;

        if (!string.IsNullOrWhiteSpace(search))
        {
            where.Append(" AND UPPER(a.VEHICLENO) LIKE UPPER(:search) ");
            command.Parameters.Add("search", OracleDbType.Varchar2).Value = $"%{search.Trim()}%";
        }

        whereClause = where.ToString();
        return command;
    }

    private static async Task<List<AssignedVehicleDto>> ReadAssignedVehiclesAsync(
        OracleCommand command,
        string userId,
        bool isPrivilegedUser,
        CancellationToken cancellationToken)
    {
        var items = new List<AssignedVehicleDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var vehicleNo = reader.GetString(0);
            var vehicleType = ReadNullableString(reader, 1);
            var ownershipType = reader.GetString(2);
            var category = ReadNullableString(reader, 3);
            var costCentre = ReadNullableString(reader, 4);
            var appr1 = ReadNullableString(reader, 5);
            var appr2 = ReadNullableString(reader, 6);
            var exOff = ReadNullableString(reader, 7);
            var viewer = ReadNullableString(reader, 8);

            var rolesForVehicle = BuildVehicleRoles(userId, isPrivilegedUser, appr1, appr2, exOff, viewer);
            var canApprove = isPrivilegedUser
                || MatchesUser(userId, appr1)
                || MatchesUser(userId, exOff);

            var suffix = !string.IsNullOrWhiteSpace(vehicleType) ? vehicleType : ownershipType;
            var displayLabel = $"{vehicleNo} - {suffix}";

            items.Add(new AssignedVehicleDto(
                vehicleNo,
                vehicleType,
                ownershipType,
                displayLabel,
                category,
                costCentre,
                canApprove,
                rolesForVehicle));
        }

        return items;
    }

    public async Task<(bool Exists, bool HasAccess, bool CanApprove, VehicleDetailsDto? Details)> GetVehicleAccessAndDetailsAsync(
        string vehicleNo,
        string userId,
        bool isPrivilegedUser,
        CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT a.VEHICLENO,
                   COALESCE(v.VEHICLETYPE, a.VEHICLETYPE) AS VEHICLETYPE,
                   CASE
                       WHEN EXISTS (SELECT 1 FROM VDB_OWNEDVEHICLES o WHERE o.VEHICLENO = a.VEHICLENO) THEN 'OWNED'
                       WHEN EXISTS (SELECT 1 FROM VDB_HIREDVEHICLES h WHERE h.VEHICLENO = a.VEHICLENO) THEN 'HIRED'
                       WHEN EXISTS (SELECT 1 FROM VDB_LEASEDVEHICLES l WHERE l.VEHICLENO = a.VEHICLENO) THEN 'LEASED'
                       WHEN UPPER(COALESCE(v.VEHICLETYPE, a.VEHICLETYPE)) IN ('OWNED', 'HIRED', 'LEASED')
                            THEN UPPER(COALESCE(v.VEHICLETYPE, a.VEHICLETYPE))
                       ELSE 'OTHER'
                   END AS OWNERSHIP_TYPE,
                   COALESCE(v.CATEGORY, a.CATEGORY) AS CATEGORY,
                   COALESCE(v.CATEGORY_TRANSPORT, a.CATEGORY_TRANSPORT) AS CATEGORY_TRANSPORT,
                   a.OWNERNAME,
                   a.COSTCENTRE,
                   a.ALLOCATION_STARTDATE,
                   a.EXOFFSVCNO,
                   a.RC_APPR1_SVCNO,
                   a.RC_APPR2_SVCNO,
                   a.LEVEL1_VIEWER
            FROM VDB_ALLCURALLO a
            LEFT JOIN VDB_ALLVEHICLES v ON UPPER(v.VEHICLENO) = UPPER(a.VEHICLENO)
            WHERE UPPER(a.VEHICLENO) = UPPER(:vehicleNo)
              AND (a.STATUS IS NULL OR UPPER(a.STATUS) <> 'DISPOSED')
            """;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo.Trim();

        string canonicalVehicleNo;
        string? vehicleType, category, categoryTransport, ownerName, costCentre, exOff, appr1, appr2, viewer;
        string ownershipType;
        DateTime? allocationDate;

        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (!await reader.ReadAsync(cancellationToken))
            {
                // Check if it exists in VDB_ALLVEHICLES at all (to distinguish 404 vs unallocated)
                return (false, false, false, null);
            }

            canonicalVehicleNo = reader.GetString(0);
            vehicleType = ReadNullableString(reader, 1);
            ownershipType = reader.GetString(2);
            category = ReadNullableString(reader, 3);
            categoryTransport = ReadNullableString(reader, 4);
            ownerName = ReadNullableString(reader, 5);
            costCentre = ReadNullableString(reader, 6);
            allocationDate = reader.IsDBNull(7) ? null : reader.GetDateTime(7);
            exOff = ReadNullableString(reader, 8);
            appr1 = ReadNullableString(reader, 9);
            appr2 = ReadNullableString(reader, 10);
            viewer = ReadNullableString(reader, 11);
        }

        var hasAccess = isPrivilegedUser
            || MatchesUser(userId, appr1)
            || MatchesUser(userId, appr2)
            || MatchesUser(userId, exOff)
            || MatchesUser(userId, viewer);

        var canApprove = isPrivilegedUser
            || MatchesUser(userId, appr1)
            || MatchesUser(userId, exOff);

        var isExecutiveOfficer = isPrivilegedUser
            || MatchesUser(userId, exOff);

        if (!hasAccess)
        {
            return (true, false, false, null);
        }

        if (costCentre?.Length >= 8)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT ERP_COST_CENTRE FROM VDB_OLD_ERP_CC WHERE OLD_COST_CENTRE = :costCentre";
            command.Parameters.Add("costCentre", OracleDbType.Varchar2).Value = costCentre;
            var mapped = await command.ExecuteScalarAsync(cancellationToken);
            if (mapped is not null && mapped != DBNull.Value)
            {
                costCentre = Convert.ToString(mapped)?.Trim();
            }
        }

        string? costCentreName = null;
        if (!string.IsNullOrWhiteSpace(costCentre))
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT COSTCENTRENAME FROM VDB_CC WHERE COSTCENTRE = :costCentre";
            command.Parameters.Add("costCentre", OracleDbType.Varchar2).Value = costCentre;
            var ccName = await command.ExecuteScalarAsync(cancellationToken);
            if (ccName is null || ccName == DBNull.Value)
            {
                command.CommandText = "SELECT USERSECTION FROM VDB_COSTCENTRES WHERE COSTCENTRE = :costCentre";
                ccName = await command.ExecuteScalarAsync(cancellationToken);
            }

            if (ccName is not null && ccName != DBNull.Value)
            {
                costCentreName = Convert.ToString(ccName)?.Trim();
            }
        }

        var resolvedOwner = !string.IsNullOrWhiteSpace(ownerName)
            ? ownerName
            : ownershipType == "HIRED"
                ? categoryTransport
                : "SLT";

        var details = new VehicleDetailsDto(
            canonicalVehicleNo,
            vehicleType,
            ownershipType,
            costCentre,
            costCentreName,
            category,
            resolvedOwner,
            allocationDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            exOff,
            canApprove,
            isExecutiveOfficer);

        return (true, true, canApprove, details);
    }

    private static IReadOnlyList<string> BuildVehicleRoles(
        string userId,
        bool isPrivilegedUser,
        string? appr1,
        string? appr2,
        string? exOff,
        string? viewer)
    {
        var roles = new List<string>();
        if (isPrivilegedUser) roles.Add("SUPER_OR_ADMIN");
        if (MatchesUser(userId, appr1)) roles.Add("DAILY_APPROVER");
        if (MatchesUser(userId, appr2)) roles.Add("MONTHLY_APPROVER");
        if (MatchesUser(userId, exOff)) roles.Add("EXECUTIVE_OFFICER");
        if (MatchesUser(userId, viewer)) roles.Add("VIEWER");
        return roles;
    }

    private static bool MatchesUser(string userId, string? candidate) =>
        !string.IsNullOrWhiteSpace(candidate)
        && string.Equals(candidate.Trim(), userId.Trim(), StringComparison.OrdinalIgnoreCase);

    private static string? ReadNullableString(OracleDataReader reader, int index) =>
        reader.IsDBNull(index) ? null : reader.GetString(index).Trim();
}
