using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Holidays;
using ApiIndia.Api.Data.Holidays;
using ApiIndia.Api.Data.Repositories.Interfaces;
using ApiIndia.Api.Services.Interfaces;

namespace ApiIndia.Api.Services;

public class HolidayService : IHolidayService
{
    // India has one time zone and no daylight saving.
    private static readonly TimeSpan IndiaOffset = new(5, 30, 0);

    private readonly IHolidayRepository _holidayRepository;
    private readonly IStateRepository _stateRepository;

    public HolidayService(IHolidayRepository holidayRepository, IStateRepository stateRepository)
    {
        _holidayRepository = holidayRepository;
        _stateRepository = stateRepository;
    }

    public async Task<PagedResponse<HolidayResponse>> GetHolidaysAsync(
        PageQuery paging, CancellationToken cancellationToken)
    {
        var result = await _holidayRepository.GetHolidaysAsync(
            paging.Skip, paging.PageSize, cancellationToken);

        return ToResponse(result.Items, paging, result.Total);
    }

    public async Task<PagedResponse<HolidayResponse>> GetNationalHolidaysAsync(
        NationalHolidayQuery query, CancellationToken cancellationToken)
    {
        var result = await _holidayRepository.GetNationalHolidaysAsync(
            query.Year ?? CurrentYearInIndia(), query.Skip, query.PageSize, cancellationToken);

        return ToResponse(result.Items, query, result.Total);
    }

    public async Task<PagedResponse<HolidayResponse>?> GetHolidaysOnAsync(
        DateOnly date, HolidayDateQuery query, CancellationToken cancellationToken)
    {
        if (!await IsKnownStateAsync(query.State, cancellationToken))
        {
            return null;
        }

        var result = await _holidayRepository.GetHolidaysOnAsync(
            date, query.State, query.Skip, query.PageSize, cancellationToken);

        return ToResponse(result.Items, query, result.Total);
    }

    public async Task<PagedResponse<HolidayResponse>?> SearchHolidaysAsync(
        HolidaySearchQuery query, CancellationToken cancellationToken)
    {
        if (!await IsKnownStateAsync(query.State, cancellationToken))
        {
            return null;
        }

        var result = await _holidayRepository.SearchHolidaysAsync(
            query.Name, query.State, query.Year, query.Skip, query.PageSize, cancellationToken);

        return ToResponse(result.Items, query, result.Total);
    }

    private static int CurrentYearInIndia()
    {
        return DateTimeOffset.UtcNow.ToOffset(IndiaOffset).Year;
    }

    // No state at all is fine. A state that was asked for must exist.
    private async Task<bool> IsKnownStateAsync(int? stateCode, CancellationToken cancellationToken)
    {
        return stateCode == null
            || await _stateRepository.GetStateAsync(stateCode.Value, cancellationToken) != null;
    }

    private static PagedResponse<HolidayResponse> ToResponse(List<Holiday> items, PageQuery paging, int total)
    {
        var holidays = items.Select(x => HolidayResponse.FromHoliday(x)).ToList();

        return PagedResponse<HolidayResponse>.Create(holidays, paging, total);
    }
}
