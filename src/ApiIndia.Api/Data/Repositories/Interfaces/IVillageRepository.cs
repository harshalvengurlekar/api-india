using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Api.Data.Repositories.Interfaces;

/// <summary>Reads public villages from the database.</summary>
public interface IVillageRepository
{
    /// <summary>One page of villages, and the total number that matched.</summary>
    Task<(List<Village> Items, int Total)> GetVillagesAsync(int subDistrictCode, int skip, int take, CancellationToken cancellationToken);

    Task<Village?> GetVillageAsync(int code, CancellationToken cancellationToken);
}
