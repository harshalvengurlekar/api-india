using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Api.Data.Repositories.Interfaces;

/// <summary>Reads public subDistricts from the database.</summary>
public interface ISubDistrictRepository
{
    /// <summary>One page of subDistricts, and the total number that matched.</summary>
    Task<(List<SubDistrict> Items, int Total)> GetSubDistrictsAsync(int districtCode, int skip, int take, CancellationToken cancellationToken);

    Task<SubDistrict?> GetSubDistrictAsync(int code, CancellationToken cancellationToken);
}
