using ApiIndia.Api.Data.Geography.Base;

namespace ApiIndia.Api.Data.Geography;

public class UrbanLocalBody : Place
{
    public required int StateCode { get; set; }
    public required string LocalBodyTypeCode { get; set; }
}
