namespace ApiIndia.Api.Data.Geography.Base;

/// <summary>A row about exactly one of the five kinds of place.</summary>
public abstract class PlaceFact : SourcedRecord
{
    public long Id { get; set; }
    public int? StateCode { get; set; }
    public int? DistrictCode { get; set; }
    public int? SubDistrictCode { get; set; }
    public int? VillageCode { get; set; }
    public int? LocalBodyCode { get; set; }
}
