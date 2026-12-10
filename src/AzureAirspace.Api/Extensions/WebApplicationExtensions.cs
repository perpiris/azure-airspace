using AzureAirspace.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;

namespace AzureAirspace.Api.Extensions;

/// <summary>
/// Configures the Api project's middleware and endpoints.
/// </summary>
public static class WebApplicationExtensions
{
    // Development only. Other environments apply migrations as a separate deployment step (ADR-0004).
    public static async Task ApplyMigrationsInDevelopmentAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        // The DbContext is scoped and there's no request yet, so a scope is created just for this.
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AzureAirspaceDbContext>().Database.MigrateAsync();
    }

    public static WebApplication UseRequestLogging(this WebApplication app)
    {
        // One log line per request. Probes hit /health/* every few seconds, so those lines are Verbose and
        // don't flood the log; a failing check is still logged at Error by the health check service.
        app.UseSerilogRequestLogging(options => options.GetLevel = (httpContext, _, exception) =>
            httpContext.Request.Path.StartsWithSegments("/health") ? LogEventLevel.Verbose
            : exception is not null || httpContext.Response.StatusCode >= StatusCodes.Status500InternalServerError ? LogEventLevel.Error
            : LogEventLevel.Information);

        return app;
    }

    public static WebApplication UseApiDocumentation(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return app;
        }

        app.MapOpenApi();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Azure Airspace API v1"));

        return app;
    }

    public static WebApplication MapHealthEndpoints(this WebApplication app)
    {
        // Liveness runs no checks: it only shows the process is serving requests.
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

        return app;
    }
}