using ApiIndia.Api.Data.Geography.Base;

namespace ApiIndia.Api.Data.Geography;

public class SubDistrict : Place
{
    public required int DistrictCode { get; set; }
}
