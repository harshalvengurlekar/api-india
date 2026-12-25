using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Api.Contracts.Geography;

public sealed record SubDistrictResponse
{
    public required int Code { get; set; }
    public required int DistrictCode { get; set; }
    public required string Name { get; set; }
    public required string? LocalName { get; set; }
    public required ValueList<string> Aliases { get; set; }
    public required string SourceUrl { get; set; }
    public required DateTimeOffset LastVerifiedAt { get; set; }

    public static SubDistrictResponse FromSubDistrict(SubDistrict subDistrict)
    {
        return new()
        {
            Code = subDistrict.Code,
            DistrictCode = subDistrict.DistrictCode,
            Name = subDistrict.Name,
            LocalName = subDistrict.LocalName,
            Aliases = [.. subDistrict.Aliases],
            SourceUrl = subDistrict.SourceUrl,
            LastVerifiedAt = subDistrict.LastVerifiedAt
        };
    }
}
