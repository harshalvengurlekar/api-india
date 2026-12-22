using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Api.Data.Repositories.Interfaces;

/// <summary>Reads public cities from the database.</summary>
public interface ICityRepository
{
    /// <summary>One page of cities, and the total number that matched.</summary>
    Task<(List<UrbanLocalBody> Items, int Total)> GetCitiesAsync(int stateCode, int skip, int take, CancellationToken cancellationToken);

    Task<UrbanLocalBody?> GetCityAsync(int code, CancellationToken cancellationToken);
}
