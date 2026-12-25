using ApiIndia.Api.Contracts.Common;

namespace ApiIndia.Api.Contracts.Holidays;

public sealed record HolidayDateQuery : PageQuery
{
    /// <summary>LGD state code. Without it, only national holidays are returned.</summary>
    public int? State { get; set; }
}
