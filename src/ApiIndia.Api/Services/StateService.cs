using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Data.Repositories.Interfaces;
using ApiIndia.Api.Services.Interfaces;

namespace ApiIndia.Api.Services;

public class StateService : IStateService
{
    private readonly IStateRepository _stateRepository;
    private readonly IDistrictRepository _districtRepository;
    private readonly ICityRepository _cityRepository;

    public StateService(
        IStateRepository stateRepository,
        IDistrictRepository districtRepository,
        ICityRepository cityRepository)
    {
        _stateRepository = stateRepository;
        _districtRepository = districtRepository;
        _cityRepository = cityRepository;
    }

    public async Task<PagedResponse<StateResponse>> GetStatesAsync(
        PageQuery paging, CancellationToken cancellationToken)
    {
        var result = await _stateRepository.GetStatesAsync(paging.Skip, paging.PageSize, cancellationToken);
        var states = result.Items.Select(x => StateResponse.FromState(x)).ToList();

        return PagedResponse<StateResponse>.Create(states, paging, result.Total);
    }

    public async Task<StateResponse?> GetStateAsync(int code, CancellationToken cancellationToken)
    {
        var state = await _stateRepository.GetStateAsync(code, cancellationToken);
        if (state == null)
        {
            return null;
        }

        return StateResponse.FromState(state);
    }

    public async Task<PagedResponse<DistrictResponse>?> GetDistrictsAsync(
        int stateCode, PageQuery paging, CancellationToken cancellationToken)
    {
        if (!await StateExistsAsync(stateCode, cancellationToken))
        {
            return null;
        }

        var result = await _districtRepository.GetDistrictsAsync(stateCode, paging.Skip, paging.PageSize, cancellationToken);
        var districts = result.Items.Select(x => DistrictResponse.FromDistrict(x)).ToList();

        return PagedResponse<DistrictResponse>.Create(districts, paging, result.Total);
    }

    public async Task<PagedResponse<CityResponse>?> GetCitiesAsync(
        int stateCode, PageQuery paging, CancellationToken cancellationToken)
    {
        if (!await StateExistsAsync(stateCode, cancellationToken))
        {
            return null;
        }

        var result = await _cityRepository.GetCitiesAsync(stateCode, paging.Skip, paging.PageSize, cancellationToken);
        var cities = result.Items.Select(x => CityResponse.FromCity(x)).ToList();

        return PagedResponse<CityResponse>.Create(cities, paging, result.Total);
    }

    private async Task<bool> StateExistsAsync(int stateCode, CancellationToken cancellationToken)
    {
        var state = await _stateRepository.GetStateAsync(stateCode, cancellationToken);
        return state != null;
    }
}
