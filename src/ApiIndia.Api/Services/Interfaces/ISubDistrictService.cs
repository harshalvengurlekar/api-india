using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;

namespace ApiIndia.Api.Services.Interfaces;

/// <summary>A null result means the requested place does not exist.</summary>
public interface ISubDistrictService
{
    Task<SubDistrictResponse?> GetSubDistrictAsync(int code, CancellationToken cancellationToken);

    Task<PagedResponse<VillageResponse>?> GetVillagesAsync(int subDistrictCode, PageQuery paging, CancellationToken cancellationToken);
}
