using ApiIndia.Api.Data;
using ApiIndia.Api.Data.Context;
using ApiIndia.Api.Extensions;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<ApiIndiaDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ApiIndia"))
        .UseSnakeCaseNamingConvention());
builder.Services.AddRepositories();
builder.Services.AddApplicationServices();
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
