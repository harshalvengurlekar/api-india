using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiIndia.Api.Endpoints;

[ApiController]
[Route("v1/districts")]
public class DistrictsController : ControllerBase
{
    private readonly IDistrictService _districtService;

    public DistrictsController(IDistrictService districtService)
    {
        _districtService = districtService;
    }

    [HttpGet("{code:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DistrictResponse>> Get(int code, CancellationToken cancellationToken)
    {
        var district = await _districtService.GetDistrictAsync(code, cancellationToken);
        if (district == null)
        {
            return NotFound();
        }

        return district;
    }

    [HttpGet("{code:int}/subdistricts")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<SubDistrictResponse>>> ListSubDistricts(
        int code, [FromQuery] PageQuery paging, CancellationToken cancellationToken)
    {
        var subDistricts = await _districtService.GetSubDistrictsAsync(code, paging, cancellationToken);
        if (subDistricts == null)
        {
            return NotFound();
        }

        return subDistricts;
    }
}
