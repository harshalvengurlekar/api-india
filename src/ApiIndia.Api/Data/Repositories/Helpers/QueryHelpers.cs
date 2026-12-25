using ApiIndia.Api.Data.Geography.Base;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Repositories.Helpers;

/// <summary>
/// Query steps that every place repository needs.
/// "T" stands for any kind of place (State, District, Village and so on).
/// </summary>
public static class QueryHelpers
{
    /// <summary>The escape character in the patterns made by ContainsPattern.</summary>
    public const string PatternEscape = "\\";

    /// <summary>
    /// A pattern for "contains this text". % and _ have a special meaning in a pattern,
    /// so they are escaped to be searched for as written.
    /// </summary>
    public static string ContainsPattern(string text)
    {
        var escaped = text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

        return $"%{escaped}%";
    }

    /// <summary>Keeps only the records the public may see: approved, and not abolished.</summary>
    public static IQueryable<T> OnlyPublic<T>(this IQueryable<T> query) where T : Place
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return query.Where(x =>
            x.Status == RecordStatus.Approved &&
            (x.ValidTo == null || x.ValidTo >= today));
    }

    /// <summary>Returns one page of places sorted by name, and the total number that matched.</summary>
    public static async Task<(List<T> Items, int Total)> ToPageAsync<T>(
        this IQueryable<T> query, int skip, int take, CancellationToken cancellationToken) where T : Place
    {
        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Code)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, total);
    }
}
