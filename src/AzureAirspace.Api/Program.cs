using System.Globalization;
using AzureAirspace.Api.ExceptionHandling;
using AzureAirspace.Application;
using AzureAirspace.Application.Airport;
using AzureAirspace.Infrastructure;
using AzureAirspace.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture, theme: AnsiConsoleTheme.Code)
    .CreateBootstrapLogger();

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

    builder.Services.AddControllers();
    builder.Services.AddOpenApi();
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // Checks tagged "ready" run on the readiness probe only; liveness runs no checks.
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<AzureAirspaceDbContext>("database", tags: ["ready"]);

    builder.Services.AddOptions<AirportInfoOptions>()
        .Bind(builder.Configuration.GetSection("AirportInfo"))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    // The airport's code identifies this service in logs, and later in telemetry.
    builder.Services.AddSerilog((serviceProvider, logger) => logger
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(serviceProvider)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("ServiceName", serviceProvider.GetRequiredService<IOptions<AirportInfoOptions>>().Value.Code)
        .WriteTo.Console(
            outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {ServiceName}: {Message:lj}{NewLine}{Exception}",
            formatProvider: CultureInfo.InvariantCulture,
            theme: AnsiConsoleTheme.Code));

    WebApplication app = builder.Build();

    // TODO: log /health/* requests at Verbose so orchestrator probes don't flood the request log.
    app.UseSerilogRequestLogging();
    app.UseExceptionHandler();

    if (app.Environment.IsDevelopment())
    {
        using IServiceScope scope = app.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AzureAirspaceDbContext>().Database.MigrateAsync();

        app.MapOpenApi();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Azure Airspace API v1"));
    }

    app.UseAuthorization();
    app.MapControllers();

    app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
    app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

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