using ApiIndia.Api.Data.Geography.Base;

namespace ApiIndia.Api.Data.Geography;

public class State : Place
{
    public required bool IsUnionTerritory { get; set; }
}
