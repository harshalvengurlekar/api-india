using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiIndia.Api.Endpoints;

[ApiController]
[Route("v1/states")]
public class StatesController : ControllerBase
{
    private readonly IStateService _stateService;

    public StatesController(IStateService stateService)
    {
        _stateService = stateService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<StateResponse>>> List(
        [FromQuery] PageQuery paging, CancellationToken cancellationToken)
    {
        return await _stateService.GetStatesAsync(paging, cancellationToken);
    }

    [HttpGet("{code:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StateResponse>> Get(int code, CancellationToken cancellationToken)
    {
        var state = await _stateService.GetStateAsync(code, cancellationToken);
        if (state == null)
        {
            return NotFound();
        }

        return state;
    }

    [HttpGet("{code:int}/districts")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<DistrictResponse>>> ListDistricts(
        int code, [FromQuery] PageQuery paging, CancellationToken cancellationToken)
    {
        var districts = await _stateService.GetDistrictsAsync(code, paging, cancellationToken);
        if (districts == null)
        {
            return NotFound();
        }

        return districts;
    }

    [HttpGet("{code:int}/cities")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<CityResponse>>> ListCities(
        int code, [FromQuery] PageQuery paging, CancellationToken cancellationToken)
    {
        var cities = await _stateService.GetCitiesAsync(code, paging, cancellationToken);
        if (cities == null)
        {
            return NotFound();
        }

        return cities;
    }
}
