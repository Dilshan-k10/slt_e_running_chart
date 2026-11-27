using System.Text.Json;

namespace ERunningChart.Api.Services;

public class HrService(HttpClient client, IConfiguration configuration)
{
    public bool IsConfigured => !string.IsNullOrWhiteSpace(configuration["HrService:BaseUrl"])
        && !string.IsNullOrWhiteSpace(configuration["HrService:AppId"])
        && !string.IsNullOrWhiteSpace(configuration["HrService:AppKey"]);

    public async Task<string?> FindDriverAsync(string serviceNo, CancellationToken cancellationToken)
    {
        if (serviceNo.StartsWith("07", StringComparison.Ordinal)) serviceNo = "CW" + serviceNo;
        var rows = await GetRowsAsync("getEmployeeDetails", "ServiceNumber", serviceNo, cancellationToken);
        if (rows.GetArrayLength() == 0) return null;
        var row = rows[0];
        var initials = row.TryGetProperty("EMPLOYEE_INITIALS", out var first) ? first.ToString() : "";
        var surname = row.TryGetProperty("EMPLOYEE_SURNAME", out var last) ? last.ToString() : "";
        var name = (initials + " " + surname).Trim();
        return name.Length == 0 ? null : name;
    }

    public async Task<string?> GetCostCentreNameAsync(string costCentre, CancellationToken cancellationToken)
    {
        var rows = await GetRowsAsync("getCostCentreName", "CostCentreCode", costCentre, cancellationToken);
        if (rows.GetArrayLength() == 0) return null;
        var fields = rows[0].EnumerateObject();
        return fields.MoveNext() ? fields.Current.Value.ToString() : null;
    }

    private async Task<JsonElement> GetRowsAsync(string operation, string parameter, string value, CancellationToken cancellationToken)
    {
        if (!IsConfigured) throw new InvalidOperationException("The HR service is not configured.");
        var baseUrl = configuration["HrService:BaseUrl"]!.TrimEnd('/');
        var url = $"{baseUrl}/{operation}?{parameter}={Uri.EscapeDataString(value)}" +
                  $"&AppID={Uri.EscapeDataString(configuration["HrService:AppId"]!)}" +
                  $"&AppKey={Uri.EscapeDataString(configuration["HrService:AppKey"]!)}";
        using var response = await client.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"HR service returned HTTP {(int)response.StatusCode}.");
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        var result = json.RootElement.GetProperty("Result");
        if (result.ValueKind == JsonValueKind.String)
        {
            using var nested = JsonDocument.Parse(result.GetString()!);
            return nested.RootElement.Clone();
        }
        return result.Clone();
    }
}
