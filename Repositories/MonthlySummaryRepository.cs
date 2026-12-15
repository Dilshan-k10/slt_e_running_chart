using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Data;
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Repositories;

public class MonthlySummaryRepository(OracleConnectionFactory factory)
{
    public async Task<string?> GetGroupAsync(string userId, CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = "SELECT TO_CHAR(GROUPID) FROM MONICA.RUN_USERS WHERE UPPER(USERID) = UPPER(:userId) AND ACTIVE_STATUS = 'ACTIVE'";
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
        var group = await command.ExecuteScalarAsync(cancellationToken);
        if (group is not null && group != DBNull.Value) return Convert.ToString(group);
        command.CommandText = "SELECT REGION FROM MONICA.RUN_REGIONS WHERE UPPER(REGION_HEAD_SVCNO) = UPPER(:userId)";
        var region = await command.ExecuteScalarAsync(cancellationToken);
        return region is null || region == DBNull.Value ? null : "GM";
    }

    public async Task<List<ApprovingOfficerDto>> GetApproversAsync(string userId, CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT VEHICLENO, RC_APPR1_SVCNO, RC_APPR1_NAME, RC_APPR2_SVCNO, RC_APPR2_NAME, EXOFFSVCNO, EXOFFNAME
            FROM MONICA.VDB_ALLCURALLO
            WHERE RC_APPR1_SVCNO = :userId OR RC_APPR2_SVCNO = :userId OR EXOFFSVCNO = :userId
            ORDER BY VEHICLENO
            """;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
        var result = new List<ApprovingOfficerDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            string? Text(int i) => reader.IsDBNull(i) ? null : reader.GetString(i);
            result.Add(new ApprovingOfficerDto(reader.GetString(0), Text(1), Text(2), Text(3), Text(4), Text(5), Text(6)));
        }
        return result;
    }

    public async Task<List<ApprovingOfficerDto>> GetAllVehicleApproversAsync(CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT v.VEHICLENO, a.RC_APPR1_SVCNO, a.RC_APPR1_NAME, a.RC_APPR2_SVCNO,
                   a.RC_APPR2_NAME, a.EXOFFSVCNO, a.EXOFFNAME
            FROM MONICA.VDB_ALLVEHICLES v
            LEFT JOIN MONICA.VDB_ALLOCATIONS a
              ON a.VEHICLENO = v.VEHICLENO AND a.ALLOCATION_ENDDATE IS NULL
            ORDER BY v.VEHICLENO, a.ALLOCATION_STARTDATE DESC, a.ALCODE
            """;
        var result = new List<ApprovingOfficerDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            string? Text(int index) => reader.IsDBNull(index) ? null : reader.GetString(index);
            result.Add(new ApprovingOfficerDto(reader.GetString(0), Text(1), Text(2), Text(3), Text(4), Text(5), Text(6)));
        }
        return result;
    }

    public async Task<List<RemovalVehicleDto>> GetRemovalVehiclesAsync(string userId, string group, CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT VEHICLENO, VEHICLETYPE FROM MONICA.VDB_ALLCURALLO
            WHERE STATUS <> 'DISPOSED' AND (:groupId = '0' OR EXOFFSVCNO = :userId)
            ORDER BY VEHICLENO
            """;
        command.Parameters.Add("groupId", OracleDbType.Varchar2).Value = group;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
        var result = new List<RemovalVehicleDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            result.Add(new RemovalVehicleDto(reader.GetString(0), reader.IsDBNull(1) ? null : reader.GetString(1)));
        return result;
    }

    public async Task<List<MonthlySummaryDto>> SearchAsync(string vehicleNo, string userId, string group, CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT s.VEHICLENO, s.APPROVED_KMRUN, s.SUMMARY_YEAR, s.SUMMARY_MONTH,
                   s.APPROVEDBY, s.APPROVEDON, s.YEARMON
            FROM MONICA.RUN_MONTHLY_SUMMARY s
            WHERE s.VEHICLENO = :vehicleNo
              AND EXISTS (SELECT 1 FROM MONICA.VDB_ALLCURALLO a
                          WHERE a.VEHICLENO = s.VEHICLENO AND a.STATUS <> 'DISPOSED'
                            AND (:groupId = '0' OR a.EXOFFSVCNO = :userId))
            ORDER BY s.YEARMON DESC
            """;
        command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
        command.Parameters.Add("groupId", OracleDbType.Varchar2).Value = group;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
        var result = new List<MonthlySummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            result.Add(new MonthlySummaryDto(reader.GetString(0), reader.IsDBNull(1) ? null : reader.GetDecimal(1),
                Convert.ToInt32(reader.GetValue(2)), Convert.ToInt32(reader.GetValue(3)),
                reader.IsDBNull(4) ? null : reader.GetString(4), reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                reader.IsDBNull(6) ? null : Convert.ToString(reader.GetValue(6)), result.Count == 0));
        return result;
    }
}
