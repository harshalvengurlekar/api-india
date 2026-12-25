using ApiIndia.Api.Data.Holidays;

namespace ApiIndia.Api.Data.Repositories.Interfaces;

/// <summary>Reads public holidays from the database.</summary>
public interface IHolidayRepository
{
    /// <summary>One page of every holiday, sorted by date, and the total number there are.</summary>
    Task<(List<Holiday> Items, int Total)> GetHolidaysAsync(int skip, int take, CancellationToken cancellationToken);

    /// <summary>One page of the year's national holidays, and the total number that matched.</summary>
    Task<(List<Holiday> Items, int Total)> GetNationalHolidaysAsync(
        int year, int skip, int take, CancellationToken cancellationToken);

    /// <summary>National holidays on the date plus those of the state, if one is given.</summary>
    Task<(List<Holiday> Items, int Total)> GetHolidaysOnAsync(
        DateOnly date, int? stateCode, int skip, int take, CancellationToken cancellationToken);

    /// <summary>
    /// Holidays matching the filters that are given. The name may be part of the English, Hindi or local name.
    /// A state keeps national holidays and that state's. Results are sorted by name.
    /// </summary>
    Task<(List<Holiday> Items, int Total)> SearchHolidaysAsync(
        string? name, int? stateCode, int? year, int skip, int take, CancellationToken cancellationToken);
}
