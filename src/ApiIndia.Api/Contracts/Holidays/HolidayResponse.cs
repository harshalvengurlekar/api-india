using ApiIndia.Api.Data.Holidays;

namespace ApiIndia.Api.Contracts.Holidays;

public sealed record HolidayResponse
{
    public required long Id { get; set; }
    public required string Name { get; set; }
    public required string? HindiName { get; set; }
    public required string? LocalName { get; set; }
    public required DateOnly Date { get; set; }
    public required string HolidayType { get; set; }
    public required bool IsNational { get; set; }
    public required int? StateCode { get; set; }
    public required string SourceUrl { get; set; }
    public required DateTimeOffset LastVerifiedAt { get; set; }

    public static HolidayResponse FromHoliday(Holiday holiday)
    {
        return new()
        {
            Id = holiday.Id,
            Name = holiday.Name,
            HindiName = holiday.HindiName,
            LocalName = holiday.LocalName,
            Date = holiday.Date,
            HolidayType = holiday.HolidayType,
            IsNational = holiday.IsNational,
            StateCode = holiday.StateCode,
            SourceUrl = holiday.SourceUrl,
            LastVerifiedAt = holiday.LastVerifiedAt
        };
    }
}
