using System.Data;
using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Data;

namespace slt_e_running_chart.Repositories;

public enum RemovalResult { Removed, NotFound, NotLatest, NotAllowed }

public class MonthlySummaryRemovalRepository(OracleConnectionFactory factory)
{
    public async Task<RemovalResult> RemoveAsync(string vehicleNo, string? yearMonth, string userId, bool isSuperAdmin,
        string reason, CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            await using var command = connection.CreateCommand();
            command.BindByName = true;
            command.Transaction = transaction;
            command.CommandText = """
                SELECT COUNT(*) FROM MONICA.VDB_ALLCURALLO
                WHERE VEHICLENO = :vehicleNo AND STATUS <> 'DISPOSED'
                  AND (:isSuperAdmin = 1 OR EXOFFSVCNO = :userId)
                """;
            command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            command.Parameters.Add("isSuperAdmin", OracleDbType.Int32).Value = isSuperAdmin ? 1 : 0;
            command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;
            if (Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) == 0)
                return RemovalResult.NotAllowed;

            command.Parameters.Clear();
            command.CommandText = """
                SELECT YEARMON FROM MONICA.RUN_MONTHLY_SUMMARY
                WHERE VEHICLENO = :vehicleNo ORDER BY YEARMON DESC FOR UPDATE
                """;
            command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
            var months = new List<string>();
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                while (await reader.ReadAsync(cancellationToken))
                {
                    if (reader.IsDBNull(0)) throw new InvalidOperationException("Summary has no year-month value.");
                    months.Add(reader.GetString(0));
                }
            if (months.Count == 0) return RemovalResult.NotFound;
            if (months.Distinct(StringComparer.Ordinal).Count() != months.Count)
                throw new InvalidOperationException("Duplicate summary year-month values require review.");
            if (yearMonth is not null && !months.Contains(yearMonth, StringComparer.Ordinal)) return RemovalResult.NotFound;
            if (yearMonth is not null && months[0] != yearMonth) return RemovalResult.NotLatest;

            foreach (var month in yearMonth is null ? months : [yearMonth])
            {
                command.Parameters.Clear();
                command.CommandText = """
                    INSERT INTO MONICA.RUN_MONTHLY_SUMMARY_DELTED
                      (VEHICLENO, VEHICLETYPE, APPROVED_KMRUN, NOT_APPROVED_KMRUN, TOTAL_FUEL_PUMPS,
                       TANK_BALANCE_BOM, TOTAL_FUEL_CONSUMED, TANK_BALANCE_EOM, KMPL, APPROVEDBY,
                       APPROVEDON, SUMMARY_YEAR, SUMMARY_MONTH, REMARKS, STATUS, ACTUAL_KMRUN, YEARMON,
                       DELETEDBY, DELETEDON, REASON)
                    SELECT VEHICLENO, VEHICLETYPE, APPROVED_KMRUN, NOT_APPROVED_KMRUN, TOTAL_FUEL_PUMPS,
                           TANK_BALANCE_BOM, TOTAL_FUEL_CONSUMED, TANK_BALANCE_EOM, KMPL, APPROVEDBY,
                           APPROVEDON, SUMMARY_YEAR, SUMMARY_MONTH, REMARKS, STATUS, ACTUAL_KMRUN, YEARMON,
                           :deletedBy, SYSDATE, :reason
                    FROM MONICA.RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :vehicleNo AND YEARMON = :yearMonth
                    """;
                command.Parameters.Add("deletedBy", OracleDbType.Varchar2).Value = userId;
                command.Parameters.Add("reason", OracleDbType.Varchar2).Value = reason;
                command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
                command.Parameters.Add("yearMonth", OracleDbType.Varchar2).Value = month;
                if (await command.ExecuteNonQueryAsync(cancellationToken) != 1)
                    throw new InvalidOperationException("Could not archive exactly one summary.");

                command.Parameters.Clear();
                command.CommandText = "DELETE FROM MONICA.RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :vehicleNo AND YEARMON = :yearMonth";
                command.Parameters.Add("vehicleNo", OracleDbType.Varchar2).Value = vehicleNo;
                command.Parameters.Add("yearMonth", OracleDbType.Varchar2).Value = month;
                if (await command.ExecuteNonQueryAsync(cancellationToken) != 1)
                    throw new InvalidOperationException("Could not remove exactly one summary.");
            }
            transaction.Commit();
            return RemovalResult.Removed;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
