using ApiIndia.Api.Data.Context;
using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Repositories.Helpers;
using ApiIndia.Api.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Repositories;

public class StateRepository : IStateRepository
{
    private readonly ApiIndiaDbContext _db;

    public StateRepository(ApiIndiaDbContext db)
    {
        _db = db;
    }

    public async Task<(List<State> Items, int Total)> GetStatesAsync(
        int skip, int take, CancellationToken cancellationToken)
    {
        return await PublicRecords()
            .ToPageAsync(skip, take, cancellationToken);
    }

    public async Task<State?> GetStateAsync(int code, CancellationToken cancellationToken)
    {
        return await PublicRecords()
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    // Every query starts here, so none of them can return records the public should not see.
    private IQueryable<State> PublicRecords()
    {
        return _db.States
            .AsNoTracking()
            .OnlyPublic();
    }
}
