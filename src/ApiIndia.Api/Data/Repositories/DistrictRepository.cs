using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Repositories.Helpers;
using ApiIndia.Api.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Repositories;

public class DistrictRepository : IDistrictRepository
{
    private readonly ApiIndiaDbContext _db;

    public DistrictRepository(ApiIndiaDbContext db)
    {
        _db = db;
    }

    public async Task<(List<District> Items, int Total)> GetDistrictsAsync(
        int stateCode, int skip, int take, CancellationToken cancellationToken)
    {
        return await PublicDistricts()
            .Where(x => x.StateCode == stateCode)
            .ToPageAsync(skip, take, cancellationToken);
    }

    public async Task<District?> GetDistrictAsync(int code, CancellationToken cancellationToken)
    {
        return await PublicDistricts()
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    // Every query starts here, so none of them can return records the public should not see.
    private IQueryable<District> PublicDistricts()
    {
        return _db.Districts
            .AsNoTracking()
            .OnlyPublic();
    }
}
