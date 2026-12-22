using ApiIndia.Api.Data.Geography.Base;

namespace ApiIndia.Api.Data.Geography;

public class CensusCode : PlaceFact
{
    public required short CensusYear { get; set; }
    public required string Code { get; set; }
}
