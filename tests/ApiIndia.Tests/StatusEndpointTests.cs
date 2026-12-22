using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ApiIndia.Tests;

public class StatusEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Get_status_returns_ok()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/v1/status");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("""{"status":"ok"}""", await response.Content.ReadAsStringAsync());
    }
}
