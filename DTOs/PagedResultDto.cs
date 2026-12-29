namespace slt_e_running_chart.DTOs;

/// <summary>
/// Standard paginated response envelope used across list and search endpoints.
/// </summary>
public sealed record PagedResultDto<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    long TotalItems,
    int TotalPages,
    bool HasPreviousPage,
    bool HasNextPage)
{
    public static PagedResultDto<T> Create(IReadOnlyList<T> items, int page, int pageSize, long totalItems)
    {
        var totalPages = totalItems == 0
            ? 0
            : (int)Math.Ceiling(totalItems / (double)pageSize);

        return new PagedResultDto<T>(
            items,
            page,
            pageSize,
            totalItems,
            totalPages,
            page > 1 && totalPages > 0,
            page < totalPages);
    }
}
