using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Api.Contracts.Geography;

public sealed record CityResponse
{
    public required int Code { get; set; }
    public required int StateCode { get; set; }
    public required string Type { get; set; }
    public required string Name { get; set; }
    public required string? LocalName { get; set; }
    public required ValueList<string> Aliases { get; set; }
    public required string SourceUrl { get; set; }
    public required DateTimeOffset LastVerifiedAt { get; set; }

    public static CityResponse FromCity(UrbanLocalBody city)
    {
        return new()
        {
            Code = city.Code,
            StateCode = city.StateCode,
            Type = city.LocalBodyTypeCode,
            Name = city.Name,
            LocalName = city.LocalName,
            Aliases = [.. city.Aliases],
            SourceUrl = city.SourceUrl,
            LastVerifiedAt = city.LastVerifiedAt
        };
    }
}
