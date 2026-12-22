using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Data.Repositories.Interfaces;
using ApiIndia.Api.Services.Interfaces;

namespace ApiIndia.Api.Services;

public class VillageService : IVillageService
{
    private readonly IVillageRepository _villageRepository;

    public VillageService(IVillageRepository villageRepository)
    {
        _villageRepository = villageRepository;
    }

    public async Task<VillageResponse?> GetVillageAsync(int code, CancellationToken cancellationToken)
    {
        var village = await _villageRepository.GetVillageAsync(code, cancellationToken);
        if (village == null)
        {
            return null;
        }

        return VillageResponse.FromVillage(village);
    }
}
