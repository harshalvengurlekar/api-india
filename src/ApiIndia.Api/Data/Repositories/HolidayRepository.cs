using ApiIndia.Api.Data.Context;
using ApiIndia.Api.Data.Geography.Base;
using ApiIndia.Api.Data.Holidays;
using ApiIndia.Api.Data.Repositories.Helpers;
using ApiIndia.Api.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Repositories;

public class HolidayRepository : IHolidayRepository
{
    private readonly ApiIndiaDbContext _db;

    public HolidayRepository(ApiIndiaDbContext db)
    {
        _db = db;
    }

    public async Task<(List<Holiday> Items, int Total)> GetHolidaysAsync(
        int skip, int take, CancellationToken cancellationToken)
    {
        return await ToPageByDateAsync(PublicRecords(), skip, take, cancellationToken);
    }

    public async Task<(List<Holiday> Items, int Total)> GetNationalHolidaysAsync(
        int year, int skip, int take, CancellationToken cancellationToken)
    {
        var query = InYear(PublicRecords(), year)
            .Where(x => x.IsNational);

        return await ToPageByDateAsync(query, skip, take, cancellationToken);
    }

    public async Task<(List<Holiday> Items, int Total)> GetHolidaysOnAsync(
        DateOnly date, int? stateCode, int skip, int take, CancellationToken cancellationToken)
    {
        var query = PublicRecords()
            .Where(x => x.IsNational || x.StateCode == stateCode)
            .Where(x => x.Date == date);

        return await ToPageByDateAsync(query, skip, take, cancellationToken);
    }

    public async Task<(List<Holiday> Items, int Total)> SearchHolidaysAsync(
        string? name, int? stateCode, int? year, int skip, int take, CancellationToken cancellationToken)
    {
        var query = PublicRecords();

        if (!string.IsNullOrEmpty(name))
        {
            var pattern = QueryHelpers.ContainsPattern(name);

            query = query
                .Where(x => EF.Functions.ILike(x.Name, pattern, QueryHelpers.PatternEscape)
                    || EF.Functions.ILike(x.HindiName!, pattern, QueryHelpers.PatternEscape)
                    || EF.Functions.ILike(x.LocalName!, pattern, QueryHelpers.PatternEscape));
        }

        if (stateCode != null)
        {
            query = query.Where(x => x.IsNational || x.StateCode == stateCode);
        }

        if (year != null)
        {
            query = InYear(query, year.Value);
        }

        var total = await query.CountAsync(cancellationToken);

        // Id only settles equal names, so that a row cannot repeat or go missing between pages.
        var items = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    private static IQueryable<Holiday> InYear(IQueryable<Holiday> query, int year)
    {
        var firstDay = new DateOnly(year, 1, 1);
        var lastDay = new DateOnly(year, 12, 31);

        return query.Where(x => x.Date >= firstDay && x.Date <= lastDay);
    }

    private static async Task<(List<Holiday> Items, int Total)> ToPageByDateAsync(
        IQueryable<Holiday> query, int skip, int take, CancellationToken cancellationToken)
    {
        var total = await query.CountAsync(cancellationToken);

        // By date, with the national row first when two fall on the same day.
        var items = await query
            .OrderBy(x => x.Date)
            .ThenByDescending(x => x.IsNational)
            .ThenBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    // Every query starts here, so none of them can return records the public should not see.
    private IQueryable<Holiday> PublicRecords()
    {
        return _db.Holidays
            .AsNoTracking()
            .Where(x => x.Status == RecordStatus.Approved);
    }
}
