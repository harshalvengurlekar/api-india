using ApiIndia.Api.Data.Context;
using ApiIndia.Api.Data.Geography.Base;
using ApiIndia.Api.Data.Helplines;
using ApiIndia.Api.Data.Repositories.Filters;
using ApiIndia.Api.Data.Repositories.Helpers;
using ApiIndia.Api.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Repositories;

public class HelplineRepository : IHelplineRepository
{
    private readonly ApiIndiaDbContext _db;

    public HelplineRepository(ApiIndiaDbContext db)
    {
        _db = db;
    }

    public async Task<(List<Helpline> Items, int Total)> GetHelplinesAsync(
        HelplineFilter filter, int skip, int take, CancellationToken cancellationToken)
    {
        var query = PublicRecords();

        if (filter.NationalOnly)
        {
            query = query.Where(x => x.IsNational);
        }

        if (!string.IsNullOrEmpty(filter.Name))
        {
            var pattern = QueryHelpers.ContainsPattern(filter.Name);
            query = query.Where(x => EF.Functions.ILike(x.Name, pattern, QueryHelpers.PatternEscape));
        }

        if (filter.StateCode != null)
        {
            query = query.Where(x => x.IsNational || x.StateCode == filter.StateCode);
        }

        if (!string.IsNullOrEmpty(filter.CategoryCode))
        {
            query = query.Where(x => x.CategoryCode == filter.CategoryCode);
        }

        if (filter.Is24x7 != null)
        {
            query = query.Where(x => x.Is24x7 == filter.Is24x7);
        }

        query = WhereOpen(query, filter.OpenFrom, filter.OpenTill);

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

    // A line is open from OpensAt up to ClosesAt. When ClosesAt is not later than OpensAt, it runs overnight.
    // 24x7 lines always match. Lines with unknown hours never do, as their times are empty.
    private static IQueryable<Helpline> WhereOpen(IQueryable<Helpline> query, TimeOnly? openFrom, TimeOnly? openTill)
    {
        if (openFrom != null && openTill != null && openFrom != openTill)
        {
            var from = openFrom.Value;
            var till = openTill.Value;

            // A period such as 23:00 to 02:00 crosses midnight, so only an overnight line can cover it.
            if (till < from)
            {
                return query.Where(x => x.Is24x7
                    || (x.ClosesAt <= x.OpensAt && x.OpensAt <= from && till <= x.ClosesAt));
            }

            // An overnight line can cover the period in its evening part or in its morning part.
            return query.Where(x => x.Is24x7
                || (x.ClosesAt > x.OpensAt && x.OpensAt <= from && till <= x.ClosesAt)
                || (x.ClosesAt <= x.OpensAt && (x.OpensAt <= from || till <= x.ClosesAt)));
        }

        if (openFrom != null)
        {
            var time = openFrom.Value;

            // Open at this moment. A line that closes exactly then does not count.
            return query.Where(x => x.Is24x7
                || (x.ClosesAt > x.OpensAt && x.OpensAt <= time && time < x.ClosesAt)
                || (x.ClosesAt <= x.OpensAt && (x.OpensAt <= time || time < x.ClosesAt)));
        }

        if (openTill != null)
        {
            var time = openTill.Value;

            // Still open up to this moment. A line that closes exactly then counts.
            return query.Where(x => x.Is24x7
                || (x.ClosesAt > x.OpensAt && x.OpensAt < time && time <= x.ClosesAt)
                || (x.ClosesAt <= x.OpensAt && (x.OpensAt < time || time <= x.ClosesAt)));
        }

        return query;
    }

    // Every query starts here, so none of them can return records the public should not see.
    private IQueryable<Helpline> PublicRecords()
    {
        return _db.Helplines
            .AsNoTracking()
            .Where(x => x.Status == RecordStatus.Approved);
    }
}
