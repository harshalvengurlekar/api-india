using System.Net;
using System.Net.Http.Json;
using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Data;
using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Repositories;
using ApiIndia.Api.Data.Repositories.Interfaces;
using ApiIndia.Api.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace ApiIndia.Tests;

public class GeographyEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public GeographyEndpointTests(WebApplicationFactory<Program> factory)
    {
        // Swap the database for in-memory lists, so these tests cover routing, service and paging.
        _client = factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<IStateRepository, FakeStateRepository>();
                services.AddSingleton<IDistrictRepository, FakeDistrictRepository>();
                services.AddSingleton<ISubDistrictRepository, FakeSubDistrictRepository>();
                services.AddSingleton<IVillageRepository, FakeVillageRepository>();
                services.AddSingleton<ICityRepository, FakeCityRepository>();
            }))
            .CreateClient();
    }

    [Fact]
    public async Task Lists_states_one_page_at_a_time()
    {
        var page = await _client.GetFromJsonAsync<PagedResponse<StateResponse>>("/v1/states?page=2&pageSize=1");

        Assert.Equal(2, page!.Total);
        Assert.Equal("Maharashtra", Assert.Single(page.Items).Name);
    }

    [Fact]
    public async Task Lists_only_the_districts_of_the_state()
    {
        var page = await _client.GetFromJsonAsync<PagedResponse<DistrictResponse>>("/v1/states/27/districts");

        Assert.Equal("Sindhudurg", Assert.Single(page!.Items).Name);
    }

    [Fact]
    public async Task Existing_parent_with_no_children_gives_an_empty_list()
    {
        var page = await _client.GetFromJsonAsync<PagedResponse<DistrictResponse>>("/v1/states/30/districts");

        Assert.Empty(page!.Items);
    }

    [Theory]
    [InlineData("/v1/states/99")]
    [InlineData("/v1/states/99/districts")]
    [InlineData("/v1/districts/99/subdistricts")]
    [InlineData("/v1/subdistricts/99/villages")]
    [InlineData("/v1/villages/99")]
    [InlineData("/v1/cities/99")]
    public async Task Unknown_code_gives_404(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("/v1/states?page=0")]
    [InlineData("/v1/states?pageSize=201")]
    public async Task Invalid_paging_gives_400(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private class FakeStateRepository : IStateRepository
    {
        private readonly List<State> _states = [NewState(27, "Maharashtra"), NewState(30, "Goa")];

        public Task<(List<State> Items, int Total)> GetStatesAsync(
            int skip, int take, CancellationToken cancellationToken)
        {
            var matches = _states.OrderBy(x => x.Name).ToList();
            var items = matches.Skip(skip).Take(take).ToList();

            return Task.FromResult((items, matches.Count));
        }

        public Task<State?> GetStateAsync(int code, CancellationToken cancellationToken)
        {
            return Task.FromResult(_states.FirstOrDefault(x => x.Code == code));
        }

        private static State NewState(int code, string name)
        {
            return new State
            {
                Code = code, Name = name, IsUnionTerritory = false,
                SourceUrl = "test", FetchedAt = default, LastVerifiedAt = default
            };
        }
    }

    private class FakeDistrictRepository : IDistrictRepository
    {
        private readonly List<District> _districts = [
            new District
            {
                Code = 495, StateCode = 27, Name = "Sindhudurg",
                SourceUrl = "test", FetchedAt = default, LastVerifiedAt = default
            }
        ];

        public Task<(List<District> Items, int Total)> GetDistrictsAsync(
            int stateCode, int skip, int take, CancellationToken cancellationToken)
        {
            var matches = _districts.Where(x => x.StateCode == stateCode).OrderBy(x => x.Name).ToList();
            var items = matches.Skip(skip).Take(take).ToList();

            return Task.FromResult((items, matches.Count));
        }

        public Task<District?> GetDistrictAsync(int code, CancellationToken cancellationToken)
        {
            return Task.FromResult(_districts.FirstOrDefault(x => x.Code == code));
        }
    }

    private class FakeSubDistrictRepository : ISubDistrictRepository
    {
        private readonly List<SubDistrict> _subDistricts = [];

        public Task<(List<SubDistrict> Items, int Total)> GetSubDistrictsAsync(
            int districtCode, int skip, int take, CancellationToken cancellationToken)
        {
            var matches = _subDistricts.Where(x => x.DistrictCode == districtCode).OrderBy(x => x.Name).ToList();
            var items = matches.Skip(skip).Take(take).ToList();

            return Task.FromResult((items, matches.Count));
        }

        public Task<SubDistrict?> GetSubDistrictAsync(int code, CancellationToken cancellationToken)
        {
            return Task.FromResult(_subDistricts.FirstOrDefault(x => x.Code == code));
        }
    }

    private class FakeVillageRepository : IVillageRepository
    {
        private readonly List<Village> _villages = [];

        public Task<(List<Village> Items, int Total)> GetVillagesAsync(
            int subDistrictCode, int skip, int take, CancellationToken cancellationToken)
        {
            var matches = _villages.Where(x => x.SubDistrictCode == subDistrictCode).OrderBy(x => x.Name).ToList();
            var items = matches.Skip(skip).Take(take).ToList();

            return Task.FromResult((items, matches.Count));
        }

        public Task<Village?> GetVillageAsync(int code, CancellationToken cancellationToken)
        {
            return Task.FromResult(_villages.FirstOrDefault(x => x.Code == code));
        }
    }

    private class FakeCityRepository : ICityRepository
    {
        private readonly List<UrbanLocalBody> _cities = [];

        public Task<(List<UrbanLocalBody> Items, int Total)> GetCitiesAsync(
            int stateCode, int skip, int take, CancellationToken cancellationToken)
        {
            var matches = _cities.Where(x => x.StateCode == stateCode).OrderBy(x => x.Name).ToList();
            var items = matches.Skip(skip).Take(take).ToList();

            return Task.FromResult((items, matches.Count));
        }

        public Task<UrbanLocalBody?> GetCityAsync(int code, CancellationToken cancellationToken)
        {
            return Task.FromResult(_cities.FirstOrDefault(x => x.Code == code));
        }
    }
}
