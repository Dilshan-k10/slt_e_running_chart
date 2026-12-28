using System.Data;
using ERunningChart.Api.Models;
using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Data;

namespace ERunningChart.Api.Repositories;

public sealed class AuthUserRepository(OracleConnectionFactory factory)
{
    public async Task<LoginUser?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT u.USER_ID,
                   u.USERNAME,
                   u.PASSWORD_HASH,
                   r.ROLE_NAME,
                   u.IS_ACTIVE
            FROM ERUN_USERS u
            INNER JOIN ERUN_USER_ROLES r ON r.ROLE_ID = u.ROLE_ID
            WHERE UPPER(u.USERNAME) = UPPER(:username)
            """;

        await using var connection = await factory.OpenConnectionAsync(cancellationToken);

        await using var command = new OracleCommand(sql, connection)
        {
            BindByName = true
        };
        command.Parameters.Add(
            "username",
            OracleDbType.Varchar2,
            username,
            ParameterDirection.Input);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new LoginUser(
            UserId: Convert.ToInt64(reader.GetValue(0)),
            Username: reader.GetString(1),
            PasswordHash: reader.GetString(2),
            RoleName: reader.GetString(3),
            IsActive: Convert.ToInt32(reader.GetValue(4)) == 1);
    }
}
