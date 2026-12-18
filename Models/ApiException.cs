namespace slt_e_running_chart.Models;

/// <summary>
/// Represents a domain or validation error mapped to an HTTP ProblemDetails response.
/// </summary>
public sealed class ApiException(int statusCode, string title, string detail) : Exception(detail)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
}
