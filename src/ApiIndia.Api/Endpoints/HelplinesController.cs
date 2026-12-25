using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Helplines;
using ApiIndia.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiIndia.Api.Endpoints;

[ApiController]
[Route("v1/helplines")]
public class HelplinesController : ControllerBase
{
    private readonly IHelplineService _helplineService;

    public HelplinesController(IHelplineService helplineService)
    {
        _helplineService = helplineService;
    }

    /// <summary>Every helpline, without filters. Use search to narrow them down.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResponse<HelplineResponse>>> List(
        [FromQuery] PageQuery paging, CancellationToken cancellationToken)
    {
        return await _helplineService.GetHelplinesAsync(paging, cancellationToken);
    }

    [HttpGet("national")]
    public async Task<ActionResult<PagedResponse<HelplineResponse>>> ListNational(
        [FromQuery] PageQuery paging, CancellationToken cancellationToken)
    {
        return await _helplineService.GetNationalHelplinesAsync(paging, cancellationToken);
    }

    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<HelplineResponse>>> Search(
        [FromQuery] HelplineSearchQuery query, CancellationToken cancellationToken)
    {
        var helplines = await _helplineService.SearchHelplinesAsync(query, cancellationToken);
        if (helplines == null)
        {
            return NotFound();
        }

        return helplines;
    }
}
