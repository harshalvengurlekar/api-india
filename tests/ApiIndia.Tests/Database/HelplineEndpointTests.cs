using System.Net;
using System.Net.Http.Json;
using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Helplines;

namespace ApiIndia.Tests.Database;

/// <summary>
/// The list, national and search helpline endpoints, down to PostgreSQL. These tests only read.
/// Opening hours of the test rows:
///   National police 24x7, National women 09:00-18:00, Maharashtra police 20:00-06:00 (overnight),
///   Maharashtra women not known, Goa police 18:00-00:00.
/// </summary>
[Collection(DatabaseCollection.Name)]
public class HelplineEndpointTests(DatabaseFixture fixture)
{
    private const string Police = "National police";
    private const string Women = "National women";
    private const string Night = "Maharashtra police";
    private const string Unknown = "Maharashtra women";
    private const string Evening = "Goa police";

    private readonly HttpClient _client = fixture.CreateClient();

    [Fact]
    public async Task List_has_every_public_helpline_and_takes_no_filters()
    {
        string[] all = [Evening, Night, Unknown, Police, Women];

        Assert.Equal(all, await Names("/v1/helplines"));
        Assert.Equal(all, await Names("/v1/helplines?state=27&category=women"));
    }

    [Fact]
    public async Task National_has_only_national_helplines()
    {
        Assert.Equal([Police, Women], await Names("/v1/helplines/national"));
    }

    [Theory]
    [InlineData("", new[] { Evening, Night, Unknown, Police, Women })]
    [InlineData("name=NATIONAL%20wo", new[] { Women })]
    [InlineData("name=%25", new string[0])]
    [InlineData("state=27", new[] { Night, Unknown, Police, Women })]
    [InlineData("state=30", new[] { Evening, Police, Women })]
    [InlineData("category=women", new[] { Unknown, Women })]
    [InlineData("category=unknown", new string[0])]
    [InlineData("is24x7=true", new[] { Police })]
    [InlineData("is24x7=false", new[] { Evening, Night, Unknown, Women })]
    [InlineData("state=27&category=police&is24x7=false&name=maha", new[] { Night })]
    // openFrom alone: open at that time. Opening time counts, closing time does not.
    [InlineData("openFrom=09:00", new[] { Police, Women })]
    [InlineData("openFrom=18:00", new[] { Evening, Police })]
    [InlineData("openFrom=23:00", new[] { Evening, Night, Police })]
    [InlineData("openFrom=05:59", new[] { Night, Police })]
    [InlineData("openFrom=06:00", new[] { Police })]
    // openTill alone: still open until that time. Closing time counts, opening time does not.
    [InlineData("openTill=18:00", new[] { Police, Women })]
    [InlineData("openTill=19:00", new[] { Evening, Police })]
    [InlineData("openTill=09:00", new[] { Police })]
    [InlineData("openTill=06:00", new[] { Night, Police })]
    [InlineData("openTill=00:00", new[] { Evening, Night, Police })]
    // Both: open for the whole period.
    [InlineData("openFrom=10:00&openTill=12:00", new[] { Police, Women })]
    [InlineData("openFrom=09:00&openTill=18:00", new[] { Police, Women })]
    [InlineData("openFrom=17:00&openTill=19:00", new[] { Police })]
    [InlineData("openFrom=21:00&openTill=23:00", new[] { Evening, Night, Police })]
    [InlineData("openFrom=01:00&openTill=05:00", new[] { Night, Police })]
    [InlineData("openFrom=05:00&openTill=07:00", new[] { Police })]
    // A period across midnight.
    [InlineData("openFrom=23:00&openTill=02:00", new[] { Night, Police })]
    [InlineData("openFrom=22:00&openTill=00:00", new[] { Evening, Night, Police })]
    [InlineData("openFrom=10:00&openTill=09:00", new[] { Police })]
    // The same time twice means open at that time.
    [InlineData("openFrom=09:00&openTill=09:00", new[] { Police, Women })]
    public async Task Search_applies_the_filters(string query, string[] expected)
    {
        Assert.Equal(expected, await Names($"/v1/helplines/search?{query}"));
    }

    [Theory]
    [InlineData("state=99", HttpStatusCode.NotFound)]
    [InlineData("state=33", HttpStatusCode.NotFound)]
    [InlineData("openFrom=25:00", HttpStatusCode.BadRequest)]
    [InlineData("openTill=evening", HttpStatusCode.BadRequest)]
    [InlineData("is24x7=maybe", HttpStatusCode.BadRequest)]
    [InlineData("pageSize=201", HttpStatusCode.BadRequest)]
    public async Task Search_refuses_bad_requests(string query, HttpStatusCode expected)
    {
        var response = await _client.GetAsync($"/v1/helplines/search?{query}");

        Assert.Equal(expected, response.StatusCode);
    }

    private async Task<string[]> Names(string url)
    {
        var page = await _client.GetFromJsonAsync<PagedResponse<HelplineResponse>>(url);

        Assert.Equal(page!.Items.Count, page.Total);
        return [.. page.Items.Select(x => x.Name)];
    }
}
