using System.ComponentModel.DataAnnotations;

namespace ApiIndia.Api.Contracts.Common;

public record PageQuery
{
    public const int MaxPageSize = 200;

    [Range(1, 1_000_000)]
    public int Page { get; set; } = 1;

    [Range(1, MaxPageSize)]
    public int PageSize { get; set; } = 50;

    /// <summary>How many records come before the requested page.</summary>
    public int Skip
    {
        get { return (Page - 1) * PageSize; }
    }
}
