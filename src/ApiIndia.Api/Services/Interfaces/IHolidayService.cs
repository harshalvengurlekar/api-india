using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Holidays;

namespace ApiIndia.Api.Services.Interfaces;

/// <summary>A null result means the requested state does not exist.</summary>
public interface IHolidayService
{
    Task<PagedResponse<HolidayResponse>> GetHolidaysAsync(PageQuery paging, CancellationToken cancellationToken);

    Task<PagedResponse<HolidayResponse>> GetNationalHolidaysAsync(
        NationalHolidayQuery query, CancellationToken cancellationToken);

    Task<PagedResponse<HolidayResponse>?> GetHolidaysOnAsync(
        DateOnly date, HolidayDateQuery query, CancellationToken cancellationToken);

    Task<PagedResponse<HolidayResponse>?> SearchHolidaysAsync(
        HolidaySearchQuery query, CancellationToken cancellationToken);
}
