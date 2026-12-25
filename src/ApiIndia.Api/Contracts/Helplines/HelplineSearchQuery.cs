using System.ComponentModel.DataAnnotations;
using ApiIndia.Api.Contracts.Common;

namespace ApiIndia.Api.Contracts.Helplines;

public sealed record HelplineSearchQuery : PageQuery
{
    /// <summary>Part of the name. Upper and lower case are treated as equal.</summary>
    [StringLength(100)]
    public string? Name { get; set; }

    /// <summary>LGD state code, for national and that state's helplines. Without it, every state's are included.</summary>
    public int? State { get; set; }

    /// <summary>A code from /v1/categories.</summary>
    public string? Category { get; set; }

    public bool? Is24x7 { get; set; }

    /// <summary>
    /// Indian Standard Time, such as 09:00. Alone: lines open at this time.
    /// With openTill: lines open for the whole period.
    /// </summary>
    public TimeOnly? OpenFrom { get; set; }

    /// <summary>Indian Standard Time, such as 18:00. Alone: lines still open until this time.</summary>
    public TimeOnly? OpenTill { get; set; }
}
