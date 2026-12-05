namespace IMSystem.Web.ViewModels;

public sealed class PaginationVm
{
    public int CurrentPage { get; init; }
    public int PageSize { get; init; }
    public int TotalItems { get; init; }
    public int TotalPages { get; init; }
    public int StartItem { get; init; }
    public int EndItem { get; init; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages && TotalItems > 0;
}

public sealed record PagedListResult<T>(IReadOnlyList<T> Items, PaginationVm Pagination);

public static class PaginationHelper
{
    public const int DefaultPageSize = 10;

    public static PagedListResult<T> GetPage<T>(IReadOnlyList<T> items, int requestedPage)
    {
        var totalItems = items.Count;
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)DefaultPageSize));
        var currentPage = Math.Clamp(requestedPage, 1, totalPages);
        var pageItems = items.Skip((currentPage - 1) * DefaultPageSize).Take(DefaultPageSize).ToArray();

        return new PagedListResult<T>(
            pageItems,
            new PaginationVm
            {
                CurrentPage = currentPage,
                PageSize = DefaultPageSize,
                TotalItems = totalItems,
                TotalPages = totalPages,
                StartItem = totalItems == 0 ? 0 : (currentPage - 1) * DefaultPageSize + 1,
                EndItem = Math.Min(currentPage * DefaultPageSize, totalItems)
            });
    }
}
