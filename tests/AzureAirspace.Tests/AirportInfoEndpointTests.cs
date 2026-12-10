using System.Net;
using System.Net.Http.Json;
using AzureAirspace.Api.Contracts.Responses;

namespace AzureAirspace.Tests;

public class AirportInfoEndpointTests(AzureAirspaceApiFactory factory)
{
    [Fact]
    public async Task GetAirportInfoReturnsConfiguredAirport()
    {
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/api/airport-info", UriKind.Relative),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        AirportInfoResponse? airport = await response.Content.ReadFromJsonAsync<AirportInfoResponse>(
            TestContext.Current.CancellationToken);

        Assert.NotNull(airport);
        Assert.Equal("TST", airport.Code);
        Assert.Equal("Test Airport", airport.Name);
        Assert.Equal("Europe/Athens", airport.TimeZone);
    }
}