using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Api.Contracts.Geography;

public sealed record DistrictResponse
{
    public required int Code { get; set; }
    public required int StateCode { get; set; }
    public required string Name { get; set; }
    public required string? LocalName { get; set; }
    public required ValueList<string> Aliases { get; set; }
    public required string SourceUrl { get; set; }
    public required DateTimeOffset LastVerifiedAt { get; set; }

    public static DistrictResponse FromDistrict(District district)
    {
        return new()
        {
            Code = district.Code,
            StateCode = district.StateCode,
            Name = district.Name,
            LocalName = district.LocalName,
            Aliases = [.. district.Aliases],
            SourceUrl = district.SourceUrl,
            LastVerifiedAt = district.LastVerifiedAt
        };
    }
}
