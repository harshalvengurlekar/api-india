using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiIndia.Api.Endpoints;

[ApiController]
[Route("v1/subdistricts")]
public class SubDistrictsController : ControllerBase
{
    private readonly ISubDistrictService _subDistrictService;

    public SubDistrictsController(ISubDistrictService subDistrictService)
    {
        _subDistrictService = subDistrictService;
    }

    [HttpGet("{code:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubDistrictResponse>> Get(int code, CancellationToken cancellationToken)
    {
        var subDistrict = await _subDistrictService.GetSubDistrictAsync(code, cancellationToken);
        if (subDistrict == null)
        {
            return NotFound();
        }

        return subDistrict;
    }

    [HttpGet("{code:int}/villages")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<VillageResponse>>> ListVillages(
        int code, [FromQuery] PageQuery paging, CancellationToken cancellationToken)
    {
        var villages = await _subDistrictService.GetVillagesAsync(code, paging, cancellationToken);
        if (villages == null)
        {
            return NotFound();
        }

        return villages;
    }
}
