using ApiIndia.Api.Data.Categories;
using ApiIndia.Api.Data.Context;
using ApiIndia.Api.Data.Repositories.Helpers;
using ApiIndia.Api.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApiIndiaDbContext _db;

    public CategoryRepository(ApiIndiaDbContext db)
    {
        _db = db;
    }

    public async Task<(List<Category> Items, int Total)> GetCategoriesAsync(
        string? name, int skip, int take, CancellationToken cancellationToken)
    {
        var query = _db.Categories.AsNoTracking();

        if (!string.IsNullOrEmpty(name))
        {
            var pattern = QueryHelpers.ContainsPattern(name);
            query = query.Where(x => EF.Functions.ILike(x.Name, pattern, QueryHelpers.PatternEscape));
        }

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
