using System.Globalization;
using AzureAirspace.Api.ExceptionHandling;
using AzureAirspace.Application.Airport;
using AzureAirspace.Infrastructure.Persistence;
using Microsoft.Extensions.Options;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

namespace AzureAirspace.Api.Extensions;

/// <summary>
/// Registers the Api project's services.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddOpenApi();

        // Every exception becomes a ProblemDetails response; GlobalExceptionHandler picks the status code.
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        return services;
    }

    public static IServiceCollection AddAirportInfo(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<AirportInfoOptions>()
            .Bind(configuration.GetSection("AirportInfo"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }

    public static IServiceCollection AddSerilogLogging(this IServiceCollection services, IConfiguration configuration)
    {
        // Serilog replaces the logging pipeline. The default providers are removed so the built-in console logger
        // doesn't print every line a second time; OpenTelemetry's provider, added by AddTelemetry, is then the only one.
        services.AddLogging(logging => logging.ClearProviders());

        // The airport's code identifies this service in logs and in telemetry.
        services.AddSerilog(
            (serviceProvider, logger) => logger
                .ReadFrom.Configuration(configuration)
                .ReadFrom.Services(serviceProvider)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("ServiceName", serviceProvider.GetRequiredService<IOptions<AirportInfoOptions>>().Value.Code)
                .WriteTo.Console(
                    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {ServiceName}: {Message:lj}{NewLine}{Exception}",
                    formatProvider: CultureInfo.InvariantCulture,
                    theme: AnsiConsoleTheme.Code),
            // Also hands every event to the other logger providers, i.e. OpenTelemetry's, so logs are exported with their trace id.
            writeToProviders: true);

        return services;
    }

    public static IServiceCollection AddTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenTelemetry()
            // AirportInfo:Code is validated on start, before the telemetry providers are built.
            .ConfigureResource(resource => resource.AddService(serviceName: configuration["AirportInfo:Code"]!))
            .WithTracing(tracing => tracing
                // Probes hit /health/* every few seconds; their traces say nothing, so they're dropped.
                .AddAspNetCoreInstrumentation(options =>
                    options.Filter = context => !context.Request.Path.StartsWithSegments("/health"))
                // EF Core goes through SqlClient, so every query becomes a span.
                .AddSqlClientInstrumentation())
            .WithMetrics(metrics => metrics
                // ASP.NET Core, Kestrel and the runtime publish these meters themselves; listening is enough.
                .AddMeter("Microsoft.AspNetCore.Hosting", "Microsoft.AspNetCore.Server.Kestrel", "System.Runtime"))
            .WithLogging(configureBuilder: null, configureOptions: options => options.IncludeFormattedMessage = true);

        // Exported over OTLP only when an endpoint is set (compose.yaml, launchSettings.json), so tests and
        // runs without a collector don't keep retrying one that isn't there.
        if (!string.IsNullOrWhiteSpace(configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
        {
            services.AddOpenTelemetry().UseOtlpExporter();
        }

        return services;
    }

    public static IServiceCollection AddHealthEndpointChecks(this IServiceCollection services)
    {
        // Checks tagged "ready" run on the readiness probe only; liveness runs no checks.
        services.AddHealthChecks()
            .AddDbContextCheck<AzureAirspaceDbContext>("database", tags: ["ready"]);

        return services;
    }
}