namespace ApiIndia.Api.Contracts.Common;

/// <summary>One page of a list. "T" is the type of the items, just like in List&lt;T&gt;.</summary>
public sealed record PagedResponse<T>
{
    public required ValueList<T> Items { get; set; }
    public required int Page { get; set; }
    public required int PageSize { get; set; }
    public required int Total { get; set; }

    /// <summary>Builds a response from one page of items and the page that was asked for.</summary>
    public static PagedResponse<T> Create(List<T> items, PageQuery paging, int total)
    {
        return new PagedResponse<T>
        {
            Items = [.. items],
            Page = paging.Page,
            PageSize = paging.PageSize,
            Total = total
        };
    }
}
