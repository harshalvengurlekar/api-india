using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;

namespace ApiIndia.Api.Services.Interfaces;

/// <summary>A null result means the requested place does not exist.</summary>
public interface IStateService
{
    Task<PagedResponse<StateResponse>> GetStatesAsync(PageQuery paging, CancellationToken cancellationToken);

    Task<StateResponse?> GetStateAsync(int code, CancellationToken cancellationToken);

    Task<PagedResponse<DistrictResponse>?> GetDistrictsAsync(int stateCode, PageQuery paging, CancellationToken cancellationToken);

    Task<PagedResponse<CityResponse>?> GetCitiesAsync(int stateCode, PageQuery paging, CancellationToken cancellationToken);
}
