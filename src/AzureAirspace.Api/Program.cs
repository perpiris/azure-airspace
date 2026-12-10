using System.Globalization;
using AzureAirspace.Api.Extensions;
using AzureAirspace.Application;
using AzureAirspace.Infrastructure;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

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

    app.UseRequestLogging();
    app.UseExceptionHandler();
    app.UseApiDocumentation();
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