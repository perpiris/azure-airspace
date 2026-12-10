using AzureAirspace.Tests;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

[assembly: AssemblyFixture(typeof(AzureAirspaceApiFactory))]

namespace AzureAirspace.Tests;

/// <summary>
/// One API instance shared by every test in this assembly. Program.cs sets up Serilog's static
/// bootstrap logger, which can be frozen only once per process, so the app must start only once.
/// </summary>
public sealed class AzureAirspaceApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // Start the app before any test runs. Left to the first CreateClient call, test classes running
    // in parallel can each start it, because WebApplicationFactory's lazy start is not thread-safe.
    public ValueTask InitializeAsync()
    {
        StartServer();
        return ValueTask.CompletedTask;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Not Development: that environment migrates the database on startup, and tests run without one.
        builder
            .UseEnvironment("Testing")
            .UseSetting("AirportInfo:Code", "TST")
            .UseSetting("AirportInfo:Name", "Test Airport")
            .UseSetting("AirportInfo:TimeZone", "Europe/Athens")
            // Nothing listens on port 1, so readiness reports the database as unreachable.
            .UseSetting("ConnectionStrings:Database", "Server=localhost,1;Database=AzureAirspace;Connect Timeout=1;TrustServerCertificate=True");
    }
}