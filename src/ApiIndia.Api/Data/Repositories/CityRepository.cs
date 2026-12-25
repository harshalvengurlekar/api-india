using ApiIndia.Api.Data.Context;
using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Repositories.Helpers;
using ApiIndia.Api.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Repositories;

public class CityRepository : ICityRepository
{
    private readonly ApiIndiaDbContext _db;

    public CityRepository(ApiIndiaDbContext db)
    {
        _db = db;
    }

    public async Task<(List<UrbanLocalBody> Items, int Total)> GetCitiesAsync(
        int stateCode, int skip, int take, CancellationToken cancellationToken)
    {
        return await PublicRecords()
            .Where(x => x.StateCode == stateCode)
            .ToPageAsync(skip, take, cancellationToken);
    }

    public async Task<UrbanLocalBody?> GetCityAsync(int code, CancellationToken cancellationToken)
    {
        return await PublicRecords()
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    // Every query starts here, so none of them can return records the public should not see.
    private IQueryable<UrbanLocalBody> PublicRecords()
    {
        return _db.UrbanLocalBodies
            .AsNoTracking()
            .OnlyPublic();
    }
}
