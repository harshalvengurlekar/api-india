using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;

namespace ApiIndia.Api.Services.Interfaces;

/// <summary>A null result means the requested place does not exist.</summary>
public interface IDistrictService
{
    Task<DistrictResponse?> GetDistrictAsync(int code, CancellationToken cancellationToken);

    Task<PagedResponse<SubDistrictResponse>?> GetSubDistrictsAsync(int districtCode, PageQuery paging, CancellationToken cancellationToken);
}
