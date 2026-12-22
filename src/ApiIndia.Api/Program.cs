using ApiIndia.Api.Data;
using ApiIndia.Api.Data.Repositories;
using ApiIndia.Api.Data.Repositories.Interfaces;
using ApiIndia.Api.Services;
using ApiIndia.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<ApiIndiaDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ApiIndia"))
        .UseSnakeCaseNamingConvention());
builder.Services.AddScoped<IStateRepository, StateRepository>();
builder.Services.AddScoped<IDistrictRepository, DistrictRepository>();
builder.Services.AddScoped<ISubDistrictRepository, SubDistrictRepository>();
builder.Services.AddScoped<IVillageRepository, VillageRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();

builder.Services.AddScoped<IStateService, StateService>();
builder.Services.AddScoped<IDistrictService, DistrictService>();
builder.Services.AddScoped<ISubDistrictService, SubDistrictService>();
builder.Services.AddScoped<IVillageService, VillageService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // API docs page at /scalar
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "API India v1")); // /swagger
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
