using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Holidays;
using ApiIndia.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiIndia.Api.Endpoints;

[ApiController]
[Route("v1/holidays")]
public class HolidaysController : ControllerBase
{
    private readonly IHolidayService _holidayService;

    public HolidaysController(IHolidayService holidayService)
    {
        _holidayService = holidayService;
    }

    /// <summary>Every holiday, without filters. Use search to narrow them down.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResponse<HolidayResponse>>> List(
        [FromQuery] PageQuery paging, CancellationToken cancellationToken)
    {
        return await _holidayService.GetHolidaysAsync(paging, cancellationToken);
    }

    [HttpGet("national")]
    public async Task<ActionResult<PagedResponse<HolidayResponse>>> ListNational(
        [FromQuery] NationalHolidayQuery query, CancellationToken cancellationToken)
    {
        return await _holidayService.GetNationalHolidaysAsync(query, cancellationToken);
    }

    /// <summary>The date is written as year-month-day, such as 2027-01-26.</summary>
    [HttpGet("date/{date}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<HolidayResponse>>> ListByDate(
        DateOnly date, [FromQuery] HolidayDateQuery query, CancellationToken cancellationToken)
    {
        var holidays = await _holidayService.GetHolidaysOnAsync(date, query, cancellationToken);
        if (holidays == null)
        {
            return NotFound();
        }

        return holidays;
    }

    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<HolidayResponse>>> Search(
        [FromQuery] HolidaySearchQuery query, CancellationToken cancellationToken)
    {
        var holidays = await _holidayService.SearchHolidaysAsync(query, cancellationToken);
        if (holidays == null)
        {
            return NotFound();
        }

        return holidays;
    }
}
