using Oracle.ManagedDataAccess.Client;

namespace slt_e_running_chart.Data;

/// <summary>
/// Creates Oracle database connections using configured connection strings.
/// </summary>
public sealed class OracleConnectionFactory(IConfiguration configuration)
{
    public OracleConnection Create()
    {
        var connectionString = configuration.GetConnectionString("Oracle")
            ?? configuration.GetConnectionString("OracleConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Oracle connection string is not configured. Set ConnectionStrings:Oracle or ConnectionStrings:OracleConnection in User Secrets or appsettings.Local.json.");
        }

        return new OracleConnection(connectionString);
    }

    public async Task<OracleConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        var connection = Create();
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
