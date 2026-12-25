using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Api.Contracts.Geography;

public sealed record VillageResponse
{
    public required int Code { get; set; }
    public required int SubDistrictCode { get; set; }
    public required string Name { get; set; }
    public required string? LocalName { get; set; }
    public required ValueList<string> Aliases { get; set; }
    public required string SourceUrl { get; set; }
    public required DateTimeOffset LastVerifiedAt { get; set; }

    public static VillageResponse FromVillage(Village village)
    {
        return new()
        {
            Code = village.Code,
            SubDistrictCode = village.SubDistrictCode,
            Name = village.Name,
            LocalName = village.LocalName,
            Aliases = [.. village.Aliases],
            SourceUrl = village.SourceUrl,
            LastVerifiedAt = village.LastVerifiedAt
        };
    }
}
