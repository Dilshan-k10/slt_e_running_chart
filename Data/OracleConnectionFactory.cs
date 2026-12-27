using System.Text.RegularExpressions;
using Oracle.ManagedDataAccess.Client;

namespace slt_e_running_chart.Data;

/// <summary>
/// Creates Oracle database connections using configured connection strings.
/// </summary>
public sealed partial class OracleConnectionFactory(IConfiguration configuration)
{
    [GeneratedRegex("^[A-Za-z_][A-Za-z0-9_$#]*$", RegexOptions.CultureInvariant)]
    private static partial Regex ValidOracleIdentifierPattern();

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

        var schema = configuration["Oracle:Schema"]?.Trim();
        if (!string.IsNullOrWhiteSpace(schema))
        {
            if (!ValidOracleIdentifierPattern().IsMatch(schema))
            {
                throw new InvalidOperationException($"Configured Oracle:Schema '{schema}' is not a valid Oracle identifier.");
            }

            await using var command = connection.CreateCommand();
            command.CommandText = $"ALTER SESSION SET CURRENT_SCHEMA = {schema.ToUpperInvariant()}";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        return connection;
    }
}
