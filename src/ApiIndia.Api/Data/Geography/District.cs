using ApiIndia.Api.Data.Geography.Base;

namespace ApiIndia.Api.Data.Geography;

public class District : Place
{
    public required int StateCode { get; set; }
}
