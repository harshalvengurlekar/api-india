using ApiIndia.Api.Data;
using ApiIndia.Api.Data.Context;
using Microsoft.AspNetCore.Mvc;

namespace ApiIndia.Api.Endpoints;

[ApiController]
[Route("v1/status")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public ActionResult<StatusResponse> Get()
    {
        return new StatusResponse("ok");
    }

    [HttpGet("db")]
    public async Task<ActionResult<StatusResponse>> GetDatabase(
        [FromServices] ApiIndiaDbContext db, CancellationToken cancellationToken)
    {
        var canConnect = await db.Database.CanConnectAsync(cancellationToken);
        if (!canConnect)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new StatusResponse("unavailable"));
        }

        return new StatusResponse("ok");
    }
}

public record StatusResponse(string Status);
