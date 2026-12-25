using ApiIndia.Api.Services;
using ApiIndia.Api.Services.Interfaces;

namespace ApiIndia.Api.Extensions;

public static class ServiceRegistration
{
    /// <summary>Registers every application service. Add new ones here.</summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IStateService, StateService>();
        services.AddScoped<IDistrictService, DistrictService>();
        services.AddScoped<ISubDistrictService, SubDistrictService>();
        services.AddScoped<IVillageService, VillageService>();
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IHelplineService, HelplineService>();
        services.AddScoped<IHolidayService, HolidayService>();

        return services;
    }
}
