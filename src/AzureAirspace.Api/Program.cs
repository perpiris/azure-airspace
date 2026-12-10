using System.Globalization;
using AzureAirspace.Api.Extensions;
using AzureAirspace.Application;
using AzureAirspace.Infrastructure;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

// Logs startup failures before the real logger exists; AddSerilogLogging replaces it once the host is built.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture, theme: AnsiConsoleTheme.Code)
    .CreateBootstrapLogger();

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

    builder.Services
        .AddSerilogLogging(builder.Configuration)
        .AddTelemetry(builder.Configuration)
        .AddAirportInfo(builder.Configuration)
        .AddApplication()
        .AddInfrastructure(builder.Configuration)
        .AddApi()
        .AddHealthEndpointChecks();

    WebApplication app = builder.Build();

    await app.ApplyMigrationsInDevelopmentAsync();

    // The middleware order matters, so it stays here where it can be read top to bottom.
    app.UseRequestLogging();    // outermost, so it logs the final status code (after exceptions become ProblemDetails)
    app.UseExceptionHandler();  // catches exceptions from everything after it
    app.UseApiDocumentation();  // OpenAPI and Swagger UI, Development only
    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthEndpoints();

    await app.RunAsync();
    return 0;
}
catch (Exception exception) when (exception is not HostAbortedException)
{
    Log.Fatal(exception, "API terminated unexpectedly");
    return -1;
}
finally
{
    Log.CloseAndFlush();
}