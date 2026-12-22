using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Data.Repositories.Interfaces;
using ApiIndia.Api.Services.Interfaces;

namespace ApiIndia.Api.Services;

public class CityService : ICityService
{
    private readonly ICityRepository _cityRepository;

    public CityService(ICityRepository cityRepository)
    {
        _cityRepository = cityRepository;
    }

    public async Task<CityResponse?> GetCityAsync(int code, CancellationToken cancellationToken)
    {
        var city = await _cityRepository.GetCityAsync(code, cancellationToken);
        if (city == null)
        {
            return null;
        }

        return CityResponse.FromCity(city);
    }
}
