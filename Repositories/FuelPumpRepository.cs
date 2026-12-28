using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Data;
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Repositories;

public class FuelPumpRepository(OracleConnectionFactory factory)
{
    private const string EligibleVehicles = """
        FROM VDB_ALLCURALLO a
        WHERE a.STATUS <> 'DISPOSED' AND a.VEHICLENO IS NOT NULL
          AND (:isSuperAdmin = 1 OR a.RC_APPR1_SVCNO = :userId OR a.RC_APPR2_SVCNO = :userId
               OR a.LEVEL1_VIEWER = :userId OR a.EXOFFSVCNO = :userId)
        """;

    private static void AddUserParameters(OracleCommand command, string userId, bool isSuperAdmin)
    {
        command.Parameters.Add("isSuperAdmin", OracleDbType.Int32).Value = isSuperAdmin ? 1 : 0;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
    }

    public async Task<List<FuelPumpVehicleDto>> GetVehiclesAsync(string userId, bool isSuperAdmin, CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = "SELECT DISTINCT a.VEHICLENO, a.VEHICLETYPE " + EligibleVehicles + " ORDER BY a.VEHICLENO";
        AddUserParameters(command, userId, isSuperAdmin);
        var vehicles = new List<FuelPumpVehicleDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            vehicles.Add(new FuelPumpVehicleDto(reader.GetString(0), reader.IsDBNull(1) ? null : reader.GetString(1)));
        return vehicles;
    }

    public async Task<bool> HasVehicleAccessAsync(string vehicleNo, string userId, bool isSuperAdmin, CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = "SELECT COUNT(*) " + EligibleVehicles + " AND a.VEHICLENO = :vehicleNo";
        AddUserParameters(command, userId, isSuperAdmin);
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        return Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken)) > 0;
    }

    public async Task<FuelPumpPageDto> SearchAsync(string vehicleNo, string userId, bool isSuperAdmin,
        int page, int pageSize, string sortColumn, bool descending, CancellationToken cancellationToken)
    {
        // Only columns selected by the service are allowed in the ORDER BY clause.
        var orderColumn = sortColumn switch
        {
            "vehicleNo" => "f.VEHICLENO",
            "pumpedLiters" => "f.PUMPED_LITERS",
            "pumpedValue" => "f.PUMPED_VALUE",
            "infoSource" => "f.INFO_SOURCE",
            _ => "f.PUMPED_ON"
        };
        var direction = descending ? "DESC" : "ASC";
        var filter = " FROM RUN_FUELPUMPINFO f WHERE f.VEHICLENO = :vehicleNo AND EXISTS (SELECT 1 " +
                     EligibleVehicles + " AND a.VEHICLENO = f.VEHICLENO)";

        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = "SELECT COUNT(*)" + filter;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        AddUserParameters(command, userId, isSuperAdmin);
        var totalCount = Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));
        command.CommandText = """
            SELECT f.RECID, f.VEHICLENO, f.PUMPED_ON, f.PUMPED_LITERS, f.PUMPED_VALUE,
                   f.FUEL_TYPE, f.FUEL_SUPPLIER, f.INVOICENO, f.INFO_SOURCE, f.UPDATEDBY, f.UPDATEDON
            """ + filter + $" ORDER BY {orderColumn} {direction}, f.RECID DESC OFFSET :rowOffset ROWS FETCH NEXT :pageSize ROWS ONLY";
        command.Parameters.Add("rowOffset", OracleDbType.Int64).Value = ((long)page - 1) * pageSize;
        command.Parameters.Add("pageSize", OracleDbType.Int32).Value = pageSize;
        var items = new List<FuelPumpDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            string? Text(int index) => reader.IsDBNull(index) ? null : reader.GetString(index);
            items.Add(new FuelPumpDto(Convert.ToInt64(reader.GetValue(0)), reader.GetString(1), reader.GetDateTime(2),
                reader.IsDBNull(3) ? null : reader.GetDecimal(3), reader.IsDBNull(4) ? null : reader.GetDecimal(4),
                Text(5), Text(6), Text(7), Text(8), Text(9), reader.IsDBNull(10) ? null : reader.GetDateTime(10)));
        }
        return new FuelPumpPageDto(page, pageSize, totalCount, items);
    }
}
