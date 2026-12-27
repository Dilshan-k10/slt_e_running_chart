
using slt_e_running_chart.Data;
using slt_e_running_chart.DTOs;
using Oracle.ManagedDataAccess.Client;

namespace slt_e_running_chart.Repositories;

public sealed class ViewRunningChartFiltersRepository(
    OracleConnectionFactory connectionFactory)
{
    public async Task<IReadOnlyList<RunningChartVehicleDto>> GetVehiclesAsync(
        string loggedInUser,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT DISTINCT
                VEHICLENO,
                VEHICLETYPE
            FROM VDB_ALLCURALLO
            WHERE TRIM(USERSVCNO) = :loggedInUser
              AND UPPER(TRIM(STATUS)) = 'ACTIVE'
              AND UPPER(TRIM(ALLOCATION_MODE)) = 'ASSIGNED'
            ORDER BY VEHICLENO
            """;

        var vehicles = new List<RunningChartVehicleDto>();

        await using var connection =
            await connectionFactory.OpenConnectionAsync(cancellationToken);

        await using var command = connection.CreateCommand();

        command.CommandText = sql;
        command.BindByName = true;

        command.Parameters.Add(
            "loggedInUser",
            OracleDbType.Varchar2
        ).Value = loggedInUser.Trim();

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            var vehicleNo = reader["VEHICLENO"]?.ToString() ?? "";
            var vehicleType = reader["VEHICLETYPE"]?.ToString() ?? "";

            vehicles.Add(
                new RunningChartVehicleDto(
                    vehicleNo,
                    vehicleType,
                    $"{vehicleNo} - {vehicleType}"
                )
            );
        }

        return vehicles;
    }
}

