using ApiIndia.Api.Data.Context;
using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Repositories.Helpers;
using ApiIndia.Api.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Repositories;

public class SubDistrictRepository : ISubDistrictRepository
{
    private readonly ApiIndiaDbContext _db;

    public SubDistrictRepository(ApiIndiaDbContext db)
    {
        _db = db;
    }

    public async Task<(List<SubDistrict> Items, int Total)> GetSubDistrictsAsync(
        int districtCode, int skip, int take, CancellationToken cancellationToken)
    {
        return await PublicRecords()
            .Where(x => x.DistrictCode == districtCode)
            .ToPageAsync(skip, take, cancellationToken);
    }

    public async Task<SubDistrict?> GetSubDistrictAsync(int code, CancellationToken cancellationToken)
    {
        return await PublicRecords()
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    // Every query starts here, so none of them can return records the public should not see.
    private IQueryable<SubDistrict> PublicRecords()
    {
        return _db.SubDistricts
            .AsNoTracking()
            .OnlyPublic();
    }
}
