using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Data.Repositories.Interfaces;
using ApiIndia.Api.Services.Interfaces;

namespace ApiIndia.Api.Services;

public class DistrictService : IDistrictService
{
    private readonly IDistrictRepository _districtRepository;
    private readonly ISubDistrictRepository _subDistrictRepository;

    public DistrictService(
        IDistrictRepository districtRepository,
        ISubDistrictRepository subDistrictRepository)
    {
        _districtRepository = districtRepository;
        _subDistrictRepository = subDistrictRepository;
    }

    public async Task<DistrictResponse?> GetDistrictAsync(int code, CancellationToken cancellationToken)
    {
        var district = await _districtRepository.GetDistrictAsync(code, cancellationToken);
        if (district == null)
        {
            return null;
        }

        return DistrictResponse.FromDistrict(district);
    }

    public async Task<PagedResponse<SubDistrictResponse>?> GetSubDistrictsAsync(
        int districtCode, PageQuery paging, CancellationToken cancellationToken)
    {
        var district = await _districtRepository.GetDistrictAsync(districtCode, cancellationToken);
        if (district == null)
        {
            return null;
        }

        var result = await _subDistrictRepository.GetSubDistrictsAsync(districtCode, paging.Skip, paging.PageSize, cancellationToken);
        var subDistricts = result.Items.Select(x => SubDistrictResponse.FromSubDistrict(x)).ToList();

        return PagedResponse<SubDistrictResponse>.Create(subDistricts, paging, result.Total);
    }
}
