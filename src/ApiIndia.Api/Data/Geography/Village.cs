using ApiIndia.Api.Data.Geography.Base;

namespace ApiIndia.Api.Data.Geography;

public class Village : Place
{
    public required int SubDistrictCode { get; set; }
}
