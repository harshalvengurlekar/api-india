using System.Net;
using System.Net.Http.Json;
using ApiIndia.Api.Contracts.Categories;
using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Contracts.Helplines;
using ApiIndia.Api.Contracts.Holidays;

namespace ApiIndia.Tests.Database;

/// <summary>Requests that go all the way to PostgreSQL. These tests only read.</summary>
[Collection(DatabaseCollection.Name)]
public class QueryTests(DatabaseFixture fixture)
{
    private readonly HttpClient _client = fixture.CreateClient();

    [Theory]
    [InlineData("/v1/holidays/search?year=2027", "First day of 2027,Goa June,Last day of 2027,Maharashtra May,National May")]
    [InlineData("/v1/holidays/search?state=27&year=2027", "First day of 2027,Last day of 2027,Maharashtra May,National May")]
    [InlineData("/v1/holidays/search?state=30&year=2027", "First day of 2027,Goa June,National May")]
    [InlineData("/v1/holidays/search?year=2030", "")]
    public async Task Holidays_are_filtered_by_state_and_year_and_sorted_by_name(string url, string expected)
    {
        var page = await Get<HolidayResponse>(url);

        Assert.Equal(expected, string.Join(",", page.Items.Select(x => x.Name)));
        Assert.Equal(page.Items.Count, page.Total);
    }

    [Theory]
    [InlineData("/v1/holidays")]
    // The list takes no filters, so these are ignored.
    [InlineData("/v1/holidays?state=27&year=2027")]
    public async Task The_holiday_list_has_every_public_holiday(string url)
    {
        var page = await Get<HolidayResponse>(url);

        Assert.Equal(
            "Last day of 2026,First day of 2027,National May,Maharashtra May,Goa June,Last day of 2027,First day of 2028",
            string.Join(",", page.Items.Select(x => x.Name)));
    }

    [Fact]
    public async Task Paging_returns_the_requested_slice_and_the_full_total()
    {
        var page = await Get<HolidayResponse>("/v1/holidays/search?state=27&year=2027&page=2&pageSize=3");

        Assert.Equal("National May", Assert.Single(page.Items).Name);
        Assert.Equal(4, page.Total);
    }

    [Fact]
    public async Task Indian_scripts_and_opening_times_survive_the_database()
    {
        var holiday = (await Get<HolidayResponse>("/v1/holidays/search?year=2027")).Items[0];
        var helpline = (await Get<HelplineResponse>("/v1/helplines/search?name=maharashtra%20police")).Items[0];

        Assert.Equal("महाराष्ट्र दिवस", holiday.HindiName);
        Assert.Equal("சோதனை", holiday.LocalName);
        Assert.Equal(new TimeOnly(20, 0), helpline.OpensAt);
        Assert.Equal(new TimeOnly(6, 0), helpline.ClosesAt);
    }

    [Fact]
    public async Task Categories_are_sorted_by_name()
    {
        var page = await Get<CategoryResponse>("/v1/categories");

        Assert.Equal(["police", "women"], page.Items.Select(x => x.Code));
    }

    [Fact]
    public async Task Pending_and_abolished_places_are_hidden_and_the_rest_sorted_by_name()
    {
        var states = await Get<StateResponse>("/v1/states");
        var districts = await Get<DistrictResponse>("/v1/states/27/districts");
        var subDistricts = await Get<SubDistrictResponse>("/v1/districts/101/subdistricts");
        var villages = await Get<VillageResponse>("/v1/subdistricts/200/villages");
        var cities = await Get<CityResponse>("/v1/states/27/cities");

        Assert.Equal(["Goa", "Maharashtra"], states.Items.Select(x => x.Name));
        Assert.Equal(["Alpha", "Beta", "Gamma"], districts.Items.Select(x => x.Name));
        Assert.Equal(200, Assert.Single(subDistricts.Items).Code);
        Assert.Equal(300, Assert.Single(villages.Items).Code);
        Assert.Equal(400, Assert.Single(cities.Items).Code);
    }

    [Theory]
    [InlineData("/v1/states/33")]
    [InlineData("/v1/districts/102")]
    [InlineData("/v1/districts/103")]
    [InlineData("/v1/subdistricts/201")]
    [InlineData("/v1/villages/301")]
    [InlineData("/v1/cities/401")]
    [InlineData("/v1/holidays/search?state=33")]
    public async Task A_hidden_record_gives_404(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Database_status_is_ok()
    {
        var response = await _client.GetAsync("/v1/status/db");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<PagedResponse<T>> Get<T>(string url)
    {
        return (await _client.GetFromJsonAsync<PagedResponse<T>>(url))!;
    }
}
