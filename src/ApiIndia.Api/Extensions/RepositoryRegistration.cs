using ApiIndia.Api.Data.Repositories;
using ApiIndia.Api.Data.Repositories.Interfaces;

namespace ApiIndia.Api.Extensions;

public static class RepositoryRegistration
{
    /// <summary>Registers every repository. Add new ones here.</summary>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IStateRepository, StateRepository>();
        services.AddScoped<IDistrictRepository, DistrictRepository>();
        services.AddScoped<ISubDistrictRepository, SubDistrictRepository>();
        services.AddScoped<IVillageRepository, VillageRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IHelplineRepository, HelplineRepository>();
        services.AddScoped<IHolidayRepository, HolidayRepository>();

        return services;
    }
}
