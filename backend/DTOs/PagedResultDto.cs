namespace ERunningChart.Api.DTOs;

public record PagedResultDto<T>(IReadOnlyList<T> Items, int Page, int PageSize, long TotalItems, long TotalPages);
