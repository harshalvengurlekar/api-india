using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Api.Data.Repositories.Interfaces;

/// <summary>Reads public districts from the database.</summary>
public interface IDistrictRepository
{
    /// <summary>One page of districts, and the total number that matched.</summary>
    Task<(List<District> Items, int Total)> GetDistrictsAsync(int stateCode, int skip, int take, CancellationToken cancellationToken);

    Task<District?> GetDistrictAsync(int code, CancellationToken cancellationToken);
}
