using System.ComponentModel.DataAnnotations;
using ApiIndia.Api.Contracts.Common;

namespace ApiIndia.Api.Contracts.Categories;

public sealed record CategorySearchQuery : PageQuery
{
    /// <summary>Part of the name. Upper and lower case are treated as equal.</summary>
    [StringLength(100)]
    public string? Name { get; set; }
}
