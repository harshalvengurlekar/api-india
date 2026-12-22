using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiIndia.Api.Endpoints;

[ApiController]
[Route("v1/cities")]
public class CitiesController : ControllerBase
{
    private readonly ICityService _cityService;

    public CitiesController(ICityService cityService)
    {
        _cityService = cityService;
    }

    [HttpGet("{code:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CityResponse>> Get(int code, CancellationToken cancellationToken)
    {
        var city = await _cityService.GetCityAsync(code, cancellationToken);
        if (city == null)
        {
            return NotFound();
        }

        return city;
    }
}
