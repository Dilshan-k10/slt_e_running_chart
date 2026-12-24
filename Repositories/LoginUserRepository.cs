using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Data;
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Repositories;

public class LoginUserRepository(OracleConnectionFactory factory)
{
    public async Task<LoginUserDto?> FindActiveByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT u.USER_ID, u.USERNAME, r.ROLE_NAME
            FROM MONICA.USERS u
            JOIN MONICA.USER_ROLES r ON r.ROLE_ID = u.ROLE_ID
            WHERE u.USERNAME = :username AND u.IS_ACTIVE = 1
            """;
        command.Parameters.Add("username", OracleDbType.Varchar2).Value = username;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        return new LoginUserDto(Convert.ToInt64(reader.GetValue(0)), reader.GetString(1), reader.GetString(2));
    }
}
