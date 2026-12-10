using System.Net;

namespace AzureAirspace.Tests;

public class HealthEndpointTests(AzureAirspaceApiFactory factory)
{
    [Fact]
    public async Task LivenessIsHealthyWithoutDatabase()
    {
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/health/live", UriKind.Relative),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ReadinessIsUnhealthyWithoutDatabase()
    {
        // The tests run without a database, so readiness must report the instance as not ready.
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/health/ready", UriKind.Relative),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
}