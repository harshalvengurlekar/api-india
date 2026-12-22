using ApiIndia.Api.Contracts.Geography;

namespace ApiIndia.Api.Services.Interfaces;

/// <summary>A null result means the requested place does not exist.</summary>
public interface IVillageService
{
    Task<VillageResponse?> GetVillageAsync(int code, CancellationToken cancellationToken);
}
