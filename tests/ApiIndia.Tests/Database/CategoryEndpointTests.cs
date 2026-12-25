using System.Net;
using System.Net.Http.Json;
using ApiIndia.Api.Contracts.Categories;
using ApiIndia.Api.Contracts.Common;

namespace ApiIndia.Tests.Database;

/// <summary>The list and search category endpoints, down to PostgreSQL. These tests only read.</summary>
[Collection(DatabaseCollection.Name)]
public class CategoryEndpointTests(DatabaseFixture fixture)
{
    private readonly HttpClient _client = fixture.CreateClient();

    [Theory]
    [InlineData("/v1/categories", new[] { "police", "women" })]
    // The list takes no filters.
    [InlineData("/v1/categories?name=women", new[] { "police", "women" })]
    [InlineData("/v1/categories/search", new[] { "police", "women" })]
    [InlineData("/v1/categories/search?name=WOM", new[] { "women" })]
    [InlineData("/v1/categories/search?name=unknown", new string[0])]
    [InlineData("/v1/categories/search?name=%25", new string[0])]
    public async Task List_and_search_return_the_right_categories(string url, string[] expected)
    {
        var page = await _client.GetFromJsonAsync<PagedResponse<CategoryResponse>>(url);

        Assert.Equal(expected, page!.Items.Select(x => x.Code));
        Assert.Equal(expected.Length, page.Total);
    }

    [Fact]
    public async Task A_name_that_is_too_long_gives_400()
    {
        var response = await _client.GetAsync($"/v1/categories/search?name={new string('a', 101)}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
