using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiIndia.Api.Endpoints;

[ApiController]
[Route("v1/villages")]
public class VillagesController : ControllerBase
{
    private readonly IVillageService _villageService;

    public VillagesController(IVillageService villageService)
    {
        _villageService = villageService;
    }

    [HttpGet("{code:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VillageResponse>> Get(int code, CancellationToken cancellationToken)
    {
        var village = await _villageService.GetVillageAsync(code, cancellationToken);
        if (village == null)
        {
            return NotFound();
        }

        return village;
    }
}
