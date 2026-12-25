using System.ComponentModel.DataAnnotations;
using ApiIndia.Api.Contracts.Common;

namespace ApiIndia.Api.Contracts.Holidays;

public sealed record HolidaySearchQuery : PageQuery
{
    /// <summary>Part of the English, Hindi or local name. Upper and lower case are treated as equal.</summary>
    [StringLength(100)]
    public string? Name { get; set; }

    /// <summary>LGD state code, for national and that state's holidays. Without it, every state's are included.</summary>
    public int? State { get; set; }

    /// <summary>Without it, every year is included.</summary>
    [Range(1900, 2100)]
    public int? Year { get; set; }
}
