using System.ComponentModel.DataAnnotations;
using ApiIndia.Api.Contracts.Common;

namespace ApiIndia.Api.Contracts.Holidays;

public sealed record NationalHolidayQuery : PageQuery
{
    /// <summary>Defaults to the current year in India.</summary>
    [Range(1900, 2100)]
    public int? Year { get; set; }
}
