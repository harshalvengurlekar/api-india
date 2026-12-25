using System.Net;
using System.Net.Http.Json;
using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Helplines;
using ApiIndia.Api.Contracts.Holidays;
using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Helplines;
using ApiIndia.Api.Data.Holidays;
using ApiIndia.Api.Data.Repositories.Filters;
using ApiIndia.Api.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace ApiIndia.Tests;

public class HelplineAndHolidayEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly FakeHelplineRepository _helplines = new();
    private readonly FakeHolidayRepository _holidays = new();

    public HelplineAndHolidayEndpointTests(WebApplicationFactory<Program> factory)
    {
        // Swap the database for fakes, so these tests cover routing, the services and the responses.
        _client = factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<IStateRepository, FakeStateRepository>();
                services.AddSingleton<IHelplineRepository>(_helplines);
                services.AddSingleton<IHolidayRepository>(_holidays);
            }))
            .CreateClient();
    }

    [Fact]
    public async Task Passes_the_search_filters_and_paging_to_the_repository()
    {
        var page = await _client.GetFromJsonAsync<PagedResponse<HelplineResponse>>(
            "/v1/helplines/search?name=a&state=27&category=police&is24x7=false&openFrom=09:00&openTill=18:00&page=2&pageSize=10");

        var expected = new HelplineFilter
        {
            Name = "a", StateCode = 27, CategoryCode = "police", Is24x7 = false,
            OpenFrom = new TimeOnly(9, 0), OpenTill = new TimeOnly(18, 0)
        };
        Assert.Equal((expected, 10, 10), _helplines.LastQuery);
        Assert.Equal(new TimeOnly(9, 0), Assert.Single(page!.Items).OpensAt);
    }

    [Fact]
    public async Task Holidays_keep_names_in_Indian_scripts()
    {
        var page = await _client.GetFromJsonAsync<PagedResponse<HolidayResponse>>("/v1/holidays/search?state=27&year=2027");

        var holiday = Assert.Single(page!.Items);
        Assert.Equal("महाराष्ट्र दिवस", holiday.HindiName);
        Assert.Equal("महाराष्ट्र दिन", holiday.LocalName);
        Assert.Equal((27, 2027), _holidays.LastQuery);
    }

    [Fact]
    public async Task Holidays_default_to_the_current_year_in_India()
    {
        var before = DateTimeOffset.UtcNow.ToOffset(new TimeSpan(5, 30, 0)).Year;
        await _client.GetAsync("/v1/holidays/national");
        var after = DateTimeOffset.UtcNow.ToOffset(new TimeSpan(5, 30, 0)).Year;

        Assert.InRange(_holidays.LastQuery.Year!.Value, before, after);
    }

    [Theory]
    [InlineData("/v1/helplines/search?state=99")]
    [InlineData("/v1/holidays/search?state=99")]
    public async Task Unknown_state_gives_404(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("/v1/helplines?pageSize=201")]
    [InlineData("/v1/holidays/search?year=1800")]
    [InlineData("/v1/holidays/search?state=abc")]
    public async Task Invalid_query_gives_400(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private class FakeStateRepository : IStateRepository
    {
        public Task<(List<State> Items, int Total)> GetStatesAsync(
            int skip, int take, CancellationToken cancellationToken)
        {
            return Task.FromResult((new List<State>(), 0));
        }

        public Task<State?> GetStateAsync(int code, CancellationToken cancellationToken)
        {
            var state = code != 27 ? null : new State
            {
                Code = 27, Name = "Maharashtra", IsUnionTerritory = false,
                SourceUrl = "test", FetchedAt = default, LastVerifiedAt = default
            };

            return Task.FromResult(state);
        }
    }

    private class FakeHelplineRepository : IHelplineRepository
    {
        public (HelplineFilter Filter, int Skip, int Take) LastQuery { get; private set; }

        public Task<(List<Helpline> Items, int Total)> GetHelplinesAsync(
            HelplineFilter filter, int skip, int take, CancellationToken cancellationToken)
        {
            LastQuery = (filter, skip, take);

            var helpline = new Helpline
            {
                Name = "Police", Number = "000", CategoryCode = "police",
                Is24x7 = false, OpensAt = new TimeOnly(9, 0), ClosesAt = new TimeOnly(18, 0),
                IsTollFree = true, IsNational = false, StateCode = 27,
                SourceUrl = "test", FetchedAt = default, LastVerifiedAt = default
            };

            return Task.FromResult((new List<Helpline> { helpline }, 11));
        }
    }

    private class FakeHolidayRepository : IHolidayRepository
    {
        public (int? StateCode, int? Year) LastQuery { get; private set; }

        public Task<(List<Holiday> Items, int Total)> SearchHolidaysAsync(
            string? name, int? stateCode, int? year, int skip, int take, CancellationToken cancellationToken)
        {
            LastQuery = (stateCode, year);

            var holiday = new Holiday
            {
                Name = "Maharashtra Day", HindiName = "महाराष्ट्र दिवस", LocalName = "महाराष्ट्र दिन",
                Date = new DateOnly(2027, 5, 1), HolidayType = HolidayTypes.Public,
                IsNational = false, StateCode = 27,
                SourceUrl = "test", FetchedAt = default, LastVerifiedAt = default
            };

            return Task.FromResult((new List<Holiday> { holiday }, 1));
        }

        public Task<(List<Holiday> Items, int Total)> GetNationalHolidaysAsync(
            int year, int skip, int take, CancellationToken cancellationToken)
        {
            LastQuery = (null, year);

            return Task.FromResult((new List<Holiday>(), 0));
        }

        // The tests with a real database cover these two.
        public Task<(List<Holiday> Items, int Total)> GetHolidaysAsync(
            int skip, int take, CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }

        public Task<(List<Holiday> Items, int Total)> GetHolidaysOnAsync(
            DateOnly date, int? stateCode, int skip, int take, CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }
    }
}
