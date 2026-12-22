using ApiIndia.Api.Data.Geography.Base;

namespace ApiIndia.Api.Data.Geography;

/// <summary>One place covered by an urban local body. Exactly one place code is set.</summary>
public class UlbCoverage : SourcedRecord
{
    public long Id { get; set; }
    public required int LocalBodyCode { get; set; }
    public int? DistrictCode { get; set; }
    public int? SubDistrictCode { get; set; }
    public int? VillageCode { get; set; }
    public string? CoverageType { get; set; }
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
}
