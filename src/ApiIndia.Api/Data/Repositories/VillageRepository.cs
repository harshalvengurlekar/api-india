using ApiIndia.Api.Data.Context;
using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Repositories.Helpers;
using ApiIndia.Api.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Repositories;

public class VillageRepository : IVillageRepository
{
    private readonly ApiIndiaDbContext _db;

    public VillageRepository(ApiIndiaDbContext db)
    {
        _db = db;
    }

    public async Task<(List<Village> Items, int Total)> GetVillagesAsync(
        int subDistrictCode, int skip, int take, CancellationToken cancellationToken)
    {
        return await PublicRecords()
            .Where(x => x.SubDistrictCode == subDistrictCode)
            .ToPageAsync(skip, take, cancellationToken);
    }

    public async Task<Village?> GetVillageAsync(int code, CancellationToken cancellationToken)
    {
        return await PublicRecords()
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    // Every query starts here, so none of them can return records the public should not see.
    private IQueryable<Village> PublicRecords()
    {
        return _db.Villages
            .AsNoTracking()
            .OnlyPublic();
    }
}
