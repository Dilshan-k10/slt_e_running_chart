using Oracle.ManagedDataAccess.Client;

namespace slt_e_running_chart.Data;

public class OracleConnectionFactory(IConfiguration configuration)
{
    public OracleConnection Create()
    {
        var connectionString = configuration.GetConnectionString("Oracle");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Oracle connection is not configured.");
        return new OracleConnection(connectionString);
    }
}
