using System.Net;
using System.Net.Http.Json;
using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Holidays;

namespace ApiIndia.Tests.Database;

/// <summary>The search, national and by-date holiday endpoints, down to PostgreSQL. These tests only read.</summary>
[Collection(DatabaseCollection.Name)]
public class HolidayEndpointTests(DatabaseFixture fixture)
{
    private readonly HttpClient _client = fixture.CreateClient();

    [Theory]
    // English name, part of it, any case.
    [InlineData("name=maharashtra%20MAY", "Maharashtra May")]
    // Hindi name.
    [InlineData("name=विशेष", "Maharashtra May")]
    // Local name.
    [InlineData("name=दिन", "Maharashtra May")]
    // No state searches every state; no year searches every year.
    [InlineData("name=june", "Goa June")]
    [InlineData("name=day%20of", "First day of 2027,First day of 2028,Last day of 2026,Last day of 2027")]
    [InlineData("name=day%20of&year=2027", "First day of 2027,Last day of 2027")]
    // A state keeps national rows and drops other states.
    [InlineData("name=may&state=27", "Maharashtra May,National May")]
    [InlineData("name=june&state=27", "")]
    // Pending rows stay hidden.
    [InlineData("name=pending", "")]
    // Pattern characters are ordinary text.
    [InlineData("name=%25", "")]
    [InlineData("name=_", "")]
    [InlineData("name=%5C", "")]
    public async Task Search_matches_any_of_the_three_names(string query, string expected)
    {
        Assert.Equal(expected, await Names($"/v1/holidays/search?{query}"));
    }

    [Theory]
    [InlineData("/v1/holidays/national?year=2027", "First day of 2027,National May")]
    [InlineData("/v1/holidays/national?year=2028", "First day of 2028")]
    [InlineData("/v1/holidays/date/2027-05-01", "National May")]
    [InlineData("/v1/holidays/date/2027-05-01?state=27", "National May,Maharashtra May")]
    [InlineData("/v1/holidays/date/2027-05-01?state=30", "National May")]
    [InlineData("/v1/holidays/date/2027-07-01?state=27", "")]
    public async Task National_and_by_date_return_the_right_rows(string url, string expected)
    {
        Assert.Equal(expected, await Names(url));
    }

    [Theory]
    [InlineData("/v1/holidays/search?name=a&year=1800", HttpStatusCode.BadRequest)]
    [InlineData("/v1/holidays/national?year=1800", HttpStatusCode.BadRequest)]
    [InlineData("/v1/holidays/date/2027-02-30", HttpStatusCode.BadRequest)]
    [InlineData("/v1/holidays/date/today", HttpStatusCode.BadRequest)]
    [InlineData("/v1/holidays/search?name=a&state=99", HttpStatusCode.NotFound)]
    [InlineData("/v1/holidays/date/2027-05-01?state=33", HttpStatusCode.NotFound)]
    public async Task Bad_requests_are_refused(string url, HttpStatusCode expected)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(expected, response.StatusCode);
    }

    private async Task<string> Names(string url)
    {
        var page = await _client.GetFromJsonAsync<PagedResponse<HolidayResponse>>(url);

        Assert.Equal(page!.Items.Count, page.Total);
        return string.Join(",", page.Items.Select(x => x.Name));
    }
}
