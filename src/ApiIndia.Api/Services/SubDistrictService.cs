using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Data.Repositories.Interfaces;
using ApiIndia.Api.Services.Interfaces;

namespace ApiIndia.Api.Services;

public class SubDistrictService : ISubDistrictService
{
    private readonly ISubDistrictRepository _subDistrictRepository;
    private readonly IVillageRepository _villageRepository;

    public SubDistrictService(
        ISubDistrictRepository subDistrictRepository,
        IVillageRepository villageRepository)
    {
        _subDistrictRepository = subDistrictRepository;
        _villageRepository = villageRepository;
    }

    public async Task<SubDistrictResponse?> GetSubDistrictAsync(int code, CancellationToken cancellationToken)
    {
        var subDistrict = await _subDistrictRepository.GetSubDistrictAsync(code, cancellationToken);
        if (subDistrict == null)
        {
            return null;
        }

        return SubDistrictResponse.FromSubDistrict(subDistrict);
    }

    public async Task<PagedResponse<VillageResponse>?> GetVillagesAsync(
        int subDistrictCode, PageQuery paging, CancellationToken cancellationToken)
    {
        var subDistrict = await _subDistrictRepository.GetSubDistrictAsync(subDistrictCode, cancellationToken);
        if (subDistrict == null)
        {
            return null;
        }

        var result = await _villageRepository.GetVillagesAsync(subDistrictCode, paging.Skip, paging.PageSize, cancellationToken);
        var villages = result.Items.Select(x => VillageResponse.FromVillage(x)).ToList();

        return PagedResponse<VillageResponse>.Create(villages, paging, result.Total);
    }
}
